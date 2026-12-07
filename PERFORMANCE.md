# Registration, loading and cache ownership

An eligible declaration enumerates its folder once, regardless of alias count.
Only selected source addresses consume the existing 512 active-mapping budget.
Validated parent paths are reused within a scan; actual file reads fully recheck
paths. No PNG is decoded while registering filenames.

One definition owns the decoded source for an entry/file; its registered aliases
share it. A load-local asset ID separates packs, declarations and processing rules.
Repeated declarations are separate assets, even if they happen to name one file.
Cache keys add dye and artifact distinctions. Unchanged RGB images reuse a render
across dyes, and equipment artifacts reuse a mask-only result as before.

Clear releases each render-cache entry once, not once per alias, then discards the
route and asset registries. Asset IDs can be reused only after caches are cleared.
Source failures are shared by aliases and retried after reload. No LRU eviction,
background worker, eager image loading or frame polling is introduced.

Normal timings cover registration, not an entire game frame. Verbose timings divide
scan/read/decode/conversion/render work. No measured frame-time improvement is
claimed. Sharing primarily removes artwork duplication; production player selection
usually registers only one body alias from a shared family.
