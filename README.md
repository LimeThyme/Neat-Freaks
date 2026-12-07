# Neat Freaks 0.1.7

Shared vanilla inventory artwork, based on 0.1.6. Schema 4 lets several race-specific
archive requests use one folder of PNGs. Schema 3 keeps working; schema 2 does not.
See [PNG-PACKS.md](PNG-PACKS.md) for the exact format and [StreamingAssets\Textures\NeatFreaks\Vanilla\pack.json](StreamingAssets\Textures\NeatFreaks\Vanilla\pack.json) for placement in a pack.

The inventory-image hook, vanilla-item restriction, player-selection lifecycle,
auto-indexing, native mask/dye processing, artifact handling, transparency, cropping,
slot fitting, lazy loading, logging settings and HUD reload remain. Item texture
fields, saves, paperdolls and world rendering are not changed.

Sharing is explicit and record-for-record within a supported body/gender family.
The 512 limit still counts active request addresses, not unique pictures. Shared
addresses reuse decoded pixels and rendered results. No custom-item/race support,
pack-mod providers, background work or generated artwork is included.

This is a separate source kit, with an exported .dfmod included in 
[Unity\Assets\Game\Mods\Neat Freaks - 0.1.7\Builds\](Unity\Assets\Game\Mods\Neat Freaks - 0.1.7\Builds\).
The existing Unity build metadata is advanced to 0.1.7; the working 0.1.6 release and installed game files
were not overwritten. Read [BUILD.md](BUILD.md) before importing, and [VALIDATION.md](VALIDATION.md) for the
automated results and remaining in-game checks. [REVIEW.patch](REVIEW.patch) shows the changes.
A readable changelog can be found [here](CHANGELOG.md).
