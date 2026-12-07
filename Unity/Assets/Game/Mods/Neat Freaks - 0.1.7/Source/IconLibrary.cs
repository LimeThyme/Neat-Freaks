using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Globalization;
using FullSerializer;
using DaggerfallConnect;
using DaggerfallWorkshop;
using DaggerfallWorkshop.Game.Items;

namespace NeatFreaks
{
    public sealed class IconDefinition
    {
        // A request address belongs to the registry. An asset owns its source
        // pixels, so several addresses can share decoding and rendered results.
        public string AssetKey, PackDirectory, File, Mode;
        public int Declaration, Schema;
        public bool Shared;
        internal IconProcessing Processing;
        internal PngIcon Decoded;
        internal bool Failed;
        public string Key { get { return AssetKey; } }
    }

    // Keep the registry independent of graphics so actual loading, failure and
    // cache lifecycle can be tested without substituting Unity or the DFU dye code.
    public sealed class IconLibrary<T>
    {
        public const int MaxIcons = 512;
        public const int MaxPacks = 128;
        public const int MaxManifestBytes = 256 * 1024;
        readonly Dictionary<string, IconDefinition> entries = new Dictionary<string, IconDefinition>();
        readonly HashSet<IconDefinition> assets = new HashSet<IconDefinition>();
        readonly Dictionary<int, int> archiveCounts = new Dictionary<int, int>();
        long nextAssetId;
        readonly Dictionary<string, T> cache = new Dictionary<string, T>();
        readonly Func<int, bool> includeArchive;
        readonly DFPalette palette;
        readonly Func<PngIcon, DyeColors, T> render;
        readonly Action<T> release;
        readonly Action<string> log;
        readonly Action<string> diagnostic;
        readonly Action<string> summary;
        public int FilteredArchives { get; private set; }
        public int Count { get { return entries.Count; } }
        public int UniqueAssetCount { get { return assets.Count; } }
        // Counts registrations, not decoded images. Useful when a selected archive
        // has no supplied folder or reaches the unchanged global mapping limit.
        public int CountForArchive(int archive)
        {
            int count;
            return archiveCounts.TryGetValue(archive, out count) ? count : 0;
        }
        public int CachedCount { get { return cache.Count; } }

        public IconLibrary(DFPalette palette, Func<PngIcon, DyeColors, T> render, Action<T> release, Action<string> log, Action<string> diagnostic = null, Func<int, bool> includeArchive = null, Action<string> summary = null)
        { this.summary = summary ?? (_ => { }); this.includeArchive = includeArchive ?? (_ => true); this.palette = palette; this.render = render; this.release = release; this.log = log; this.diagnostic = diagnostic ?? (_ => { }); }

        static fsData Field(fsData obj, string name)
        {
            fsData value;
            if (!obj.IsDictionary || !obj.AsDictionary.TryGetValue(name, out value)) throw new InvalidDataException("Missing field: " + name);
            return value;
        }
        static int Number(fsData obj, string name, int min, int max)
        {
            var value = Field(obj, name);
            if (!value.IsInt64 || value.AsInt64 < min || value.AsInt64 > max) throw new InvalidDataException("Invalid integer: " + name);
            return (int)value.AsInt64;
        }
        static string Text(fsData obj, string name)
        {
            var value = Field(obj, name);
            if (!value.IsString || string.IsNullOrWhiteSpace(value.AsString)) throw new InvalidDataException("Invalid string: " + name);
            return value.AsString;
        }

        // JSON booleans are preferred; quoted mixed-case values accommodate hand
        // editing without accepting unrelated values such as 1, yes or missing fields.
        static bool Boolean(fsData obj, string name)
        {
            var value = Field(obj, name);
            if (value.IsBool) return value.AsBool;
            if (value.IsString && string.Equals(value.AsString, "true", StringComparison.OrdinalIgnoreCase)) return true;
            if (value.IsString && string.Equals(value.AsString, "false", StringComparison.OrdinalIgnoreCase)) return false;
            throw new InvalidDataException(name + " must be true or false.");
        }

        // Log the author's settings separately from the resulting pixels. An off
        // switch can preserve valid indexes or leave RGB unchanged; those outcomes
        // must not look like old schema modes or imply native processing always ran.
        static string SettingsDescription(string mode, IconProcessing policy)
        {
            return "auto-indexing enabled=" + (mode == "auto" ? "true" : "false") +
                "; palette-processing type=" + (policy == IconProcessing.Clothing ? "clothing" : "equipment");
        }
        static string SourceDescription(IconDefinition entry)
        {
            if (entry.Decoded.Indexed == null) return "PNG colours unchanged; native palette processing bypassed";
            return entry.Mode == "auto" ? "auto-indexed DFU palette" : "existing DFU palette indexes preserved";
        }

        // Permit only pack-relative PNGs. Reject links too, including parent components:
        // lexical containment alone would permit a junction to escape the pack folder.
        public static void CheckNoLinks(string path) { CheckNoLinks(path, null); }

        // A scan shares ancestors across hundreds of PNGs. Remember only parents
        // that passed the complete walk; never cache a failed or missing path.
        // The leaf is always checked. Real reads use a fresh walk, so this small
        // scan-local shortcut cannot carry stale trust into later image requests.
        public static void CheckNoLinks(string path, HashSet<string> checkedParents)
        {
            string current = Path.GetFullPath(path);
            var passed = checkedParents == null ? null : new List<string>();
            bool leaf = true;
            while (!string.IsNullOrEmpty(current))
            {
                if (!leaf && checkedParents != null && checkedParents.Contains(current)) break;
                if (File.Exists(current) || Directory.Exists(current))
                {
                    if ((File.GetAttributes(current) & FileAttributes.ReparsePoint) != 0)
                        throw new InvalidDataException("Symlinks/junctions are unsupported: " + current);
                    if (passed != null) passed.Add(current);
                }
                leaf = false;
                current = Path.GetDirectoryName(current);
            }
            if (passed != null) foreach (string value in passed) checkedParents.Add(value);
        }
        // Monotonic timings separate disk checks from image work; wall-clock log
        // gaps also include unrelated game activity and cannot prove a bottleneck.
        static string Milliseconds(Stopwatch watch)
        { return watch.Elapsed.TotalMilliseconds.ToString("F3", CultureInfo.InvariantCulture); }

        static byte[] ReadBounded(string path, int limit)
        {
            CheckNoLinks(path);
            // Check and read through the same stream; a changing file cannot bypass the cap.
            using (var stream = File.OpenRead(path))
            {
                if (stream.Length < 1 || stream.Length > limit) throw new InvalidDataException("File size outside allowed range: " + path);
                byte[] bytes = new byte[(int)stream.Length];
                int read = 0, n;
                while (read < bytes.Length && (n = stream.Read(bytes, read, bytes.Length - read)) > 0) read += n;
                if (read != bytes.Length || stream.ReadByte() != -1) throw new InvalidDataException("File changed while reading: " + path);
                return bytes;
            }
        }

        public void LoadDirectory(string root)
        {
            var scanTime = Stopwatch.StartNew();
            Clear();
            try
            {
                CheckNoLinks(root);
                if (!Directory.Exists(root)) { log("Pack directory missing: " + root + ". Install packs under StreamingAssets/Textures/NeatFreaks, then reload."); return; }
                // Sort pack folders so duplicate priority is reproducible. One-level
                // discovery avoids accidentally treating nested authoring files as packs.
                string[] folders = Directory.GetDirectories(root);
                Array.Sort(folders, StringComparer.Ordinal);
                int count = 0;
                foreach (string folder in folders)
                {
                    string manifest = Path.Combine(folder, "pack.json");
                    if (!File.Exists(manifest)) continue;
                    if (++count > MaxPacks) { log("Pack limit reached (128); remaining packs skipped."); break; }
                    try
                    {
                        byte[] raw = ReadBounded(manifest, MaxManifestBytes);
                        string json = new UTF8Encoding(false, true).GetString(raw).TrimStart('\ufeff');
                        LoadManifest(folder, json);
                    }
                    catch (Exception ex) { log("Pack skipped: " + manifest + ": " + ex.Message); }
                }
            }
            catch (Exception ex) { log("Pack scan failed: " + root + ": " + ex.Message); }
            finally { diagnostic("Timing: pack scan ms=" + Milliseconds(scanTime)); }
        }

        public void LoadManifest(string directory, string json)
        {
            // Read fields explicitly: missing or wrong JSON values must fail clearly,
            // rather than quietly using defaults that point at the wrong archive.
            fsData document;
            var parsed = fsJsonParser.Parse(json, out document);
            if (parsed.Failed) throw new InvalidDataException("Invalid JSON: " + parsed.FormattedMessages);
            // Reject old manifests explicitly; guessing their intent would hide migration mistakes.
            var version = Field(document, "schemaVersion");
            if (!version.IsInt64 || (version.AsInt64 != 3 && version.AsInt64 != 4))
                throw new InvalidDataException("schemaVersion must be 3 or 4. Schema 2 is unsupported; see the pack README for migration.");
            int schema = (int)version.AsInt64;
            var archives = Field(document, "archives");
            if (!archives.IsList || archives.AsList.Count == 0 || archives.AsList.Count > 128)
                throw new InvalidDataException("archives must contain 1..128 folders.");
            diagnostic("Pack discovered: " + Path.Combine(directory, "pack.json"));
            var checkedParents = new HashSet<string>(StringComparer.Ordinal);
            int row = 0;
            foreach (fsData value in archives.AsList)
            {
                row++;
                var archiveTime = Stopwatch.StartNew();
                var validationTime = new Stopwatch();
                try
                {
                    string folder = Text(value, "folder");
                    int[] sources;
                    if (schema == 3) sources = new[] { ArchiveSelection.ParseFolder(folder) };
                    else
                    {
                        ArchiveSelection.ValidateSharedFolder(folder);
                        sources = ReadSourceArchives(value);
                    }
                    // Keep the real player profile. Aliases change where artwork lives,
                    // not the item's addresses; inactive folders still need no file IO.
                    var selected = new List<int>();
                    foreach (int source in sources) if (includeArchive(source)) selected.Add(source);
                    if (selected.Count == 0)
                    {
                        FilteredArchives++;
                        diagnostic("Archive filtered: " + folder + "; source archives=" + JoinArchives(sources));
                        continue;
                    }
                    string mode;
                    IconProcessing policy;
                    {
                        if (value.AsDictionary.ContainsKey("mode")) throw new InvalidDataException("Schemas 3 and 4 use auto-indexing enabled and palette-processing type; remove mode.");
                        mode = Boolean(value, "auto-indexing enabled") ? "auto" : "preserve";
                        string target = Text(value, "palette-processing type");
                        if (string.Equals(target, "clothing", StringComparison.OrdinalIgnoreCase)) policy = IconProcessing.Clothing;
                        else if (string.Equals(target, "equipment", StringComparison.OrdinalIgnoreCase)) policy = IconProcessing.WeaponsAndArmor;
                        else throw new InvalidDataException("palette-processing type must be clothing or equipment.");
                    }
                    string path = Path.Combine(directory, folder);
                    validationTime.Start();
                    CheckNoLinks(path, checkedParents);
                    validationTime.Stop();
                    if (!Directory.Exists(path)) throw new DirectoryNotFoundException("Archive folder missing: " + path);
                    // Explicit folders only; direct PNG children only. Sort files so duplicate
                    // aliases/extension case have deterministic first-wins behaviour too.
                    string[] files = Directory.GetFiles(path);
                    Array.Sort(files, StringComparer.Ordinal);
                    int added = 0, addedAssets = 0;
                    foreach (string file in files)
                    {
                        if (!string.Equals(Path.GetExtension(file), ".png", StringComparison.OrdinalIgnoreCase)) continue;
                        try
                        {
                            validationTime.Start();
                            try { CheckNoLinks(file, checkedParents); }
                            finally { validationTime.Stop(); }
                            string[] parts = Path.GetFileNameWithoutExtension(file).Split('-');
                            if (parts.Length != 2) throw new InvalidDataException("Use record-0.png filenames.");
                            int record = ParseIndex(parts[0], 65535), frame = ParseIndex(parts[1], 65535);
                            if (frame != 0) throw new InvalidDataException("Only static frame 0 is supported; nonzero frames are not alternate styles.");
                            // A load-local ID cannot collide across packs, declarations or
                            // policies. Reload clears both caches before IDs are reused.
                            var entry = new IconDefinition {
                                AssetKey = "asset-" + (++nextAssetId).ToString(CultureInfo.InvariantCulture),
                                PackDirectory = Path.GetFullPath(directory), Declaration = row, Schema = schema,
                                Shared = sources.Length > 1, File = file, Mode = mode, Processing = policy
                            };
                            bool limitReached = false;
                            foreach (int source in selected)
                            {
                                string request = source + ":" + record;
                                IconDefinition previous;
                                if (entries.TryGetValue(request, out previous))
                                {
                                    log("Duplicate mapping " + request + "; first definition retained: " + previous.File + "; skipped: " + file);
                                    continue;
                                }
                                if (entries.Count >= MaxIcons) { limitReached = true; break; }
                                entries.Add(request, entry);
                                archiveCounts[source] = CountForArchive(source) + 1;
                                if (assets.Add(entry)) addedAssets++;
                                added++;
                            }
                            if (limitReached)
                            {
                                log("Global icon limit reached (512 active mappings); remaining mappings in " + path + " skipped.");
                                break;
                            }
                        }
                        catch (Exception ex) { log("PNG skipped: " + file + ": " + ex.Message); }
                    }
                    diagnostic("Archive discovered: " + path + "; schema=" + schema + "; source archives=" + JoinArchives(sources) +
                        "; selected=" + JoinArchives(selected.ToArray()) + "; shared=" + (sources.Length > 1).ToString().ToLowerInvariant() +
                        "; " + SettingsDescription(mode, policy) + "; added=" + added + "; unique-assets=" + addedAssets);
                    diagnostic("Timing: archive=" + JoinArchives(selected.ToArray()) + "; total-ms=" + Milliseconds(archiveTime) +
                        "; validation-ms=" + Milliseconds(validationTime) + "; remembered-paths=" + checkedParents.Count);
                    if (added == 0) log("Archive registered no new icons: " + path);
                }
                catch (Exception ex) { log("Archive skipped: " + directory + "/pack.json #" + row + ": " + ex.Message); }
            }
        }

        static string JoinArchives(int[] values)
        { return string.Join(",", Array.ConvertAll(values, n => n.ToString(CultureInfo.InvariantCulture))); }

        static int[] ReadSourceArchives(fsData declaration)
        {
            var value = Field(declaration, "source archives");
            if (!value.IsList || value.AsList.Count < 1 || value.AsList.Count > 4)
                throw new InvalidDataException("source archives must contain 1..4 distinct vanilla archives from one body/gender family.");
            var result = new List<int>();
            int family = -1;
            foreach (fsData source in value.AsList)
            {
                if (!source.IsInt64 || source.AsInt64 < 0 || source.AsInt64 > 999)
                    throw new InvalidDataException("source archives must contain vanilla archive integers.");
                int archive = (int)source.AsInt64;
                int nextFamily = ArchiveSelection.SharedFamily(archive);
                if (result.Contains(archive)) throw new InvalidDataException("Duplicate source archive: " + archive);
                if (family != -1 && nextFamily != family)
                    throw new InvalidDataException("Shared records must stay within one clothing/armor gender family; weapons and artifacts use individual entries.");
                family = nextFamily;
                result.Add(archive);
            }
            return result.ToArray();
        }

        public static int ParseIndex(string text, int maximum)
        {
            // Strict ASCII decimal rejects traversal, signs, spaces and aliases with
            // leading zeros. Canonical names remain portable across filesystems.
            if (string.IsNullOrEmpty(text) || text.Length > 5 || (text.Length > 1 && text[0] == '0'))
                throw new InvalidDataException("Use a canonical decimal index: " + text);
            foreach (char c in text) if (c < '0' || c > '9') throw new InvalidDataException("Invalid numeric index: " + text);
            int number;
            if (!int.TryParse(text, out number) || number > maximum) throw new InvalidDataException("Index outside supported range: " + text);
            return number;
        }

        public bool TryGet(int archive, int record, DyeColors dye, out T image, bool artifact = false)
        {
            image = default(T);
            IconDefinition entry;
            string request = archive + ":" + record;
            if (!entries.TryGetValue(request, out entry) || entry.Failed) return false;
            // Invalid dye values must not grow the cache or poison a valid icon entry.
            if (!Enum.IsDefined(typeof(DyeColors), dye)) return false;
            // Artifacts preserve their authored palette after mask removal, like DFU.
            // Include policy in the key so an artifact cannot reuse a metal-tinted render.
            IconProcessing processing = entry.Processing;
            bool isArtifact = artifact && processing == IconProcessing.WeaponsAndArmor;
            if (isArtifact) processing = IconProcessing.Artifact;
            string key = entry.Key + ":" + ((entry.Decoded != null && entry.Decoded.Indexed == null) || isArtifact ? 0 : (int)dye) + (isArtifact ? ":artifact" : "");
            if (cache.TryGetValue(key, out image)) return true;
            diagnostic("Artwork selected: request=" + request + "; pack=" + entry.PackDirectory +
                "; declaration=" + entry.Declaration + "; schema=" + entry.Schema + "; asset=" + entry.Key +
                "; shared=" + entry.Shared.ToString().ToLowerInvariant() + "; file=" + entry.File);
            try
            {
                if (entry.Decoded == null)
                {
                    var stageTime = Stopwatch.StartNew();
                    byte[] bytes = ReadBounded(entry.File, PngIcon.MaxBytes);
                    diagnostic("Timing: " + entry.Key + "; read-and-validation-ms=" + Milliseconds(stageTime));
                    stageTime.Restart();
                    entry.Decoded = PngIcon.Decode(bytes, false, palette, entry.Mode == "preserve");
                    diagnostic("Timing: " + entry.Key + "; decode-ms=" + Milliseconds(stageTime));
                    // Convert once so additional dye colours reuse the same indexed source.
                    if (entry.Mode == "auto")
                    {
                        diagnostic("Auto-index start: " + entry.Key + "; source=" + entry.File);
                        stageTime.Restart();
                        entry.Decoded = AutoIndexer.Convert(entry.Decoded, palette, message => diagnostic(entry.Key + ": " + message));
                        diagnostic("Timing: " + entry.Key + "; auto-index-ms=" + Milliseconds(stageTime));
                    }
                    diagnostic("PNG decoded: " + entry.File + "; " + entry.Decoded.Width + "x" + entry.Decoded.Height + "; " + SettingsDescription(entry.Mode, entry.Processing) + "; source=" + SourceDescription(entry));
                }
                // A no-conversion RGB image has no dye slots. Collapse its cache key
                // after decoding so later dye requests share one unchanged render.
                if (entry.Decoded.Indexed == null) key = entry.Key + ":0" + (isArtifact ? ":artifact" : "");
                if (cache.TryGetValue(key, out image)) return true;
                diagnostic("Processing selected: " + request + "; asset=" + entry.Key + "; target=" + processing +
                    "; source=" + SourceDescription(entry));
                diagnostic("Render start: " + key + "; " + SettingsDescription(entry.Mode, entry.Processing) + "; source=" + SourceDescription(entry));
                var renderTime = Stopwatch.StartNew();
                // Wrap shared source data rather than changing its policy or pixels.
                // Each material starts from the same base, never a previously dyed image.
                image = render(new PngIcon { Width=entry.Decoded.Width, Height=entry.Decoded.Height,
                    Indexed=entry.Decoded.Indexed, FixedPixels=entry.Decoded.FixedPixels, Processing=processing }, dye);
                diagnostic("Timing: " + key + "; render-ms=" + Milliseconds(renderTime));
                cache.Add(key, image);
                diagnostic("Render cached: " + key + "; " + SettingsDescription(entry.Mode, entry.Processing));
                return true;
            }
            catch (Exception ex)
            {
                // Aliases share failures as well as pixels: retry once on reload instead
                // of reading a broken asset for every race. Other assets still work.
                entry.Failed = true;
                log("Could not load icon " + request + "; asset=" + entry.Key + ": " + ex.Message + ". Using vanilla icon for this asset and its aliases until reload.");
                diagnostic("Icon failure: source=" + entry.File + "; exception=" + ex);
                return false;
            }
        }
        public void Clear()
        {
            // Name exactly what is discarded: character selection belongs to Icons.
            summary(entries.Count == 0 && cache.Count == 0 ? "Icon cache already empty." :
                "Cleared previous icons: " + entries.Count + " mappings, " + assets.Count + " unique artwork assets, " + cache.Count + " rendered variants; character selection is separate.");
            FilteredArchives = 0;
            diagnostic("Cache clear: registered mappings=" + entries.Count + "; unique-assets=" + assets.Count + "; rendered entries=" + cache.Count);
            foreach (T image in cache.Values) release(image);
            // Release the render cache, never each alias, so a shared texture dies once.
            cache.Clear(); entries.Clear(); assets.Clear(); archiveCounts.Clear(); nextAssetId = 0;
        }
    }
}
