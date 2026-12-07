"""Audit external packs before installation. Requires Pillow and the game's ART_PAL.COL.

This is an independent artwork/manifest check, not a substitute for the C# decoder
tests. It deliberately reports all invalid authoring entries as failures, whereas
the runtime skips bad entries so unrelated inventory icons remain usable.
"""
import argparse
import json
import re
from pathlib import Path
import struct
import zlib
from PIL import Image


def chunks(path):
    raw = path.read_bytes()
    assert 0 < len(raw) <= 4 * 1024 * 1024, "PNG exceeds 4 MiB"
    assert raw[:8] == b"\x89PNG\r\n\x1a\n", "Bad PNG signature"
    pos, result = 8, []
    while pos < len(raw):
        assert len(raw) - pos >= 12, "Truncated chunk"
        size = struct.unpack_from(">I", raw, pos)[0]
        name, data = raw[pos + 4:pos + 8], raw[pos + 8:pos + 8 + size]
        assert pos + size + 12 <= len(raw), "Truncated payload"
        crc = struct.unpack_from(">I", raw, pos + 8 + size)[0]
        assert zlib.crc32(name + data) == crc, "CRC mismatch"
        result.append((name, data))
        pos += size + 12
    assert result[0][0] == b"IHDR" and result[-1] == (b"IEND", b""), "Chunk order/end"
    return result


def shared_family(archive):
    for first in (235, 239, 245, 249):
        if first <= archive <= first + 3:
            return first
    assert archive in (233, 234, 432, 433), "Unsupported vanilla source archive"
    return archive


def declaration_sources(entry, schema):
    folder = entry["folder"]
    assert isinstance(folder, str), "Folder must be a string"
    controls = lambda text: any(ord(c) < 32 or 127 <= ord(c) <= 159 for c in text)
    if schema == 3:
        match = re.fullmatch(r'(0|[1-9][0-9]{0,2})(?:-\(([^()/\\:*?"<>|]+)\))?', folder)
        assert match, "Use archive or archive-(description) in schema 3"
        label = match[2]
        assert label is None or (label.strip() and label == label.strip() and not controls(label)), "Invalid description"
        return [int(match[1])]
    assert folder and len(folder) <= 255 and folder == folder.strip() and folder not in (".", "..") and not folder.endswith("."), "Invalid shared folder"
    assert not controls(folder) and not any(c in '/\\:*?"<>|' for c in folder), "Use one folder name, not a path"
    device = folder.split('.')[0].upper()
    assert device not in ("CON", "PRN", "AUX", "NUL") and not re.fullmatch(r'(COM|LPT)[1-9]', device), "Reserved Windows name"
    sources = entry["source archives"]
    assert isinstance(sources, list) and 1 <= len(sources) <= 4, "Expected 1..4 source archives"
    assert all(type(a) is int and 0 <= a <= 999 for a in sources), "Expected vanilla archive integers"
    assert len(set(sources)) == len(sources), "Duplicate source archive"
    assert len({shared_family(a) for a in sources}) == 1, "Do not share across body/gender families"
    return sources


def no_links(path):
    for component in (path, *path.parents):
        assert not component.is_symlink() and not (hasattr(component, "is_junction") and component.is_junction()), "Symlink/junction unsupported"


def audit(root, palette_file, archive_filter=None):
    palette = palette_file.read_bytes()
    assert len(palette) in (768, 776), "Expected a 768/776-byte DFU palette"
    palette = palette[-768:]
    manifests = sorted(root.glob("*/pack.json"), key=lambda p: str(p.parent))
    assert 0 < len(manifests) <= 128, "Expected 1..128 packs"
    keys, results, errors = set(), [], []
    for manifest in manifests:
        try:
            no_links(manifest)
            assert 0 < manifest.stat().st_size <= 256 * 1024, "Manifest size outside range"
            pack = json.loads(manifest.read_text(encoding="utf-8-sig"))
            schema = pack.get("schemaVersion")
            assert type(schema) is int and schema in (3, 4), "schemaVersion must be integer 3 or 4; schema 2 is unsupported"
            archives = pack["archives"]
            assert isinstance(archives, list) and 1 <= len(archives) <= 128, "archives must have 1..128 entries"
        except Exception as exc:
            errors.append(f"{manifest}: {exc}")
            continue
        for row, entry in enumerate(archives, 1):
            try:
                sources = declaration_sources(entry, schema)
                assert "mode" not in entry, "Remove the old mode property"
                enabled = entry["auto-indexing enabled"]
                assert type(enabled) is bool or (isinstance(enabled, str) and enabled.lower() in ("true", "false")), "Expected true or false"
                convert = enabled is True or (isinstance(enabled, str) and enabled.lower() == "true")
                target = entry["palette-processing type"]
                assert isinstance(target, str) and target.lower() in ("clothing", "equipment"), "Invalid palette-processing type"
                selected = [a for a in sources if archive_filter is None or a == archive_filter]
                if not selected:
                    continue
                directory = manifest.parent / entry["folder"]
                no_links(directory)
                assert directory.is_dir(), "Missing archive directory"
                files = sorted((p for p in directory.iterdir() if p.suffix.lower() == '.png'), key=lambda p: p.name)
                assert files, "Archive contains no PNGs"
                for path in files:
                    try:
                        no_links(path)
                        path.resolve().relative_to(manifest.parent.resolve())
                        match = re.fullmatch(r"(0|[1-9][0-9]{0,4})-0", path.stem)
                        assert match and int(match[1]) <= 65535, "Use canonical record-0.png; nonzero frames unsupported"
                        record = int(match[1])
                        routes = []
                        for archive in selected:
                            key = (archive, record)
                            if key in keys:
                                errors.append(f"{path}: Duplicate mapping {key} (runtime keeps first)")
                            elif len(keys) >= 512:
                                errors.append(f"{path}: Global 512 active-mapping limit exceeded")
                            else:
                                keys.add(key)
                                routes.append(list(key))
                        if not routes:
                            continue
                        parts = chunks(path)
                        width, height, depth, colour, compression, filtering, interlace = struct.unpack(">IIBBBBB", parts[0][1])
                        assert 1 <= width <= 256 and 1 <= height <= 256, "Dimensions outside 1..256"
                        assert depth == 8 and colour in (2, 3, 6) and compression == filtering == interlace == 0, "Unsupported PNG encoding"
                        assert not any(name == b"acTL" for name, _ in parts), "Animated PNG unsupported"
                        plte = next((data for name, data in parts if name == b"PLTE"), None)
                        alpha = next((data for name, data in parts if name == b"tRNS"), None)
                        if alpha is not None:
                            assert colour == 3, "Export truecolour transparency as RGBA"
                        with Image.open(path) as image:
                            image.load()
                            rgba = image.convert("RGBA")
                            visible = sum(a != 0 for a in rgba.tobytes()[3::4])
                            compatible = bool(colour == 3 and plte == palette and alpha and alpha[0] == 0 and all(a == 255 for a in alpha[1:]))
                            outcome = "auto-indexed DFU palette" if convert else "existing DFU palette indexes preserved" if compatible else "PNG colours unchanged; native palette processing bypassed"
                        results.append(dict(pack=manifest.parent.name, declaration=row, schema=schema, mappings=routes,
                            file=f"{entry['folder']}/{path.name}", shared=len(sources)>1, auto_indexing_enabled=convert,
                            palette_processing_type=target.lower(), source=outcome, width=width, height=height, visible_pixels=visible))
                    except Exception as exc:
                        errors.append(f"{path}: {exc}")
            except Exception as exc:
                errors.append(f"{manifest} declaration #{row}: {exc}")
    return dict(ok=not errors, mapping_count=len(keys), inspected_assets=len(results), icons=results, errors=errors)


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--root", type=Path, default=Path(__file__).resolve().parents[1] / "StreamingAssets/Textures/NeatFreaks")
    parser.add_argument("--palette", type=Path, required=True)
    parser.add_argument("--report", type=Path)
    parser.add_argument("--archive", type=int, help="Audit only the archive selected for one player")
    args = parser.parse_args()
    report = audit(args.root, args.palette, args.archive)
    output = json.dumps(report, indent=2)
    print(output)
    if args.report:
        args.report.parent.mkdir(parents=True, exist_ok=True)
        args.report.write_text(output + "\n", encoding="utf-8")
    raise SystemExit(0 if report["ok"] else 1)
