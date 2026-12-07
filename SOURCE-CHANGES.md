# Engineering rationale: 0.1.6 to 0.1.7

Pack makers should not duplicate folded artwork merely because worn textures have
different race bodies. Schema 4 separates disk folders from original request IDs.
Schema 3 remains valid to avoid forcing existing packs to change; schema 2 stays
unsupported. Shared vanilla families are validated explicitly because identical
record numbers across unrelated categories do not identify the same item.

IconLibrary now maps request keys to shared IconDefinition objects. Load-local asset
IDs key source/render ownership independently of request addresses. Separate counters
report active mappings and unique assets. The existing 512 limit still applies to
addresses; partial registration at that boundary is deterministic and logged.

The item-image prefix and opening trigger are unchanged. No Refresh patch, getter
patch, item-field assignment or save migration was introduced. This avoids using
WorldTexture fields which DFU persists and also reads for quest/artifact behaviour.
Icons still obtains native records, including variants and the katana correction.

The decoder, AutoIndexer, native processing and layout routines are retained. Shared
aliases reuse their source and per-dye results, and Clear releases render ownership
once. Failures belong to the asset and are retried on reload. The parser preserves
existing path/PNG/manifest limits and scan-local path validation.

This is stage one only: vanilla artwork sharing. Custom items/races, provider APIs,
.dfmod artwork packs, asynchronous work and artwork generation remain out of scope.
