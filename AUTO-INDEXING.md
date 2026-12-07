# Palette conversion stays downstream of artwork selection

Shared routing chooses a source; it does not change colour processing. True converts
decoded colours using ART_PAL.COL: exact match first, squared RGB distance otherwise,
lowest eligible slot on ties. Alpha below 128 is transparent, and exact opaque
mask-black maps to 255. Near-black is not nearest-matched to that mask entry.

False preserves a compatible indexed DFU palette and its slots. RGB/RGBA and
incompatible indexed palettes retain colours/alpha and bypass native processing.
Identical RGB values cannot recover original slot intent; use a compatible indexed
PNG when exact dye-slot identity matters. Auto-indexing does not identify fabric or
metal semantically, remove arbitrary backgrounds, or repair missing artwork.

Each declared asset is converted on first use, once per load. Its aliases share
that source. Every dye render starts from the immutable source, then calls native
ChangeMask and ChangeDye as appropriate. Clothing uses 96..111; equipment uses
112..127; equipment artifacts bypass dye after mask removal. Cropping happens after
native processing, then the existing point-filtered texture and slot fitting apply.
No disk PNG is rewritten. See [PNG-PACKS.md](PNG-PACKS.md) for both supported schemas.
