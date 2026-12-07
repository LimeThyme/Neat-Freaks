# Troubleshooting by observed behaviour

No shared replacements: use schema 4 with source archives on every entry. Schema 3
still interprets the folder's number as the archive. Schema 2 is rejected. The folder
must exist exactly where pack.json points and contain direct record-0.png children.

Only one race alias appears in the log: expected. The current player selects one
body archive per category. The shared declaration still supplies that request from
one common folder. Console race/gender edits require HUD `neatfreaks reload`.

Mixed categories or genders rejected: an entry shares record meanings within one
supported family. Put other families in separate entries. This is not custom-item
support; merely listing a custom archive will not enable its item templates.

Wrong pack wins: first registered address wins, with no special priority for exact
entries over shared ones. Check ordinal pack-folder order and declaration order.
A corrupt winner does not fall through to a conflicting loser; fix/reorder and reload.

No dye changes: false + RGB/RGBA preserves colours. Use conversion or a compatible
indexed palette, with the correct selected processing range. Equipment artifacts
intentionally skip ordinary material dyes. Exact black disappears during conversion
because it is the native paperdoll mask colour; use unchanged RGBA to retain it.

An image appears too small: every nontransparent pixel contributes to bounds,
including stray pixels and authored markers. Cropping does not detect the garment.
Blank or unsupported images fall back to DFU. Enable verbose logging to distinguish
registration, alias resolution, decoding, actual processing and failure.
