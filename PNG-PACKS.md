# Neat Freaks pack format: schemas 3 and 4

Schema 4 separates the folder containing artwork from the vanilla archive IDs
that request it. This lets one female or male clothing/armor folder serve all
four body types. It does not change item records, paperdolls or save data.

```json
{
  "schemaVersion": 4,
  "archives": [
    {
      "folder": "Female Clothing",
      "source archives": [235, 236, 237, 238],
      "auto-indexing enabled": true,
      "palette-processing type": "clothing"
    }
  ]
}
```

Put `record-0.png` files directly inside that folder. For example, a request for
237:3 uses Female Clothing/3-0.png. There is no record renumbering. All source
archives in an entry share its file set and processing settings.

## Supported declarations

| Artwork | Allowed source archives in one entry |
|---|---|
| Female clothing | Any nonempty subset of 235, 236, 237, 238 |
| Male clothing | Any nonempty subset of 239, 240, 241, 242 |
| Female armor | Any nonempty subset of 245, 246, 247, 248 |
| Male armor | Any nonempty subset of 249, 250, 251, 252 |
| Female weapons | 233 alone |
| Male weapons | 234 alone |
| Female artifacts | 433 alone |
| Male artifacts | 432 alone |

Use integer IDs, with no duplicates. Do not mix families: equal record numbers
across unrelated categories/genders do not establish equivalent items. This
restriction defines vanilla record sharing, not the palette-processing policy.
The author still chooses clothing/equipment independently.

The player profile still selects four relevant archives. A shared entry is scanned
once when it includes a selected archive, and only selected request addresses are
registered. A female Human therefore registers 237 requests from Female Clothing;
the other three aliases do not spend her active mapping budget. Reload after
changing race/gender by console. Female-only packs do not replace male items.

## Folder and file rules

Schema 4 folder names are safe single directory components relative to pack.json.
Spaces and labels such as Female Clothing or 235-(Shared Clothing) are fine.
Absolute paths, separators, traversal, control characters, reserved Windows names,
outer whitespace and trailing dots are rejected. Symbolic links and junctions are
unsupported, including parent directories. Numeric folder labels have no routing
meaning in schema 4: source archives is authoritative.

File numbers are canonical decimal without leading zeros; extension case is
ignored. Only frame 0 is supported. No nested PNG search or animation is added.
PNG inputs remain non-interlaced 8-bit indexed/RGB/RGBA, 1..256 pixels per side,
at most 4 MiB. Manifests are at most 256 KiB with 1..128 entries; discovery considers
at most 128 packs. No limits were increased for this feature.

There are at most 512 ACTIVE REQUEST MAPPINGS across all packs. This is not a
unique-image or rendered-variant cap. If several active aliases point to one image,
each address counts. At the cap, existing routes remain; later routes are skipped.
Registration can retain only part of an entry when the remaining budget is small.

Packs/files use ordinal name sorting, declarations use JSON order, and aliases use
their listed order. The first definition for an archive:record wins. Later conflicts
are logged; nonconflicting aliases still register. There is no automatic preference
for an exact/race-specific entry over a shared entry, and no fallback to a losing
definition if the winning file fails. Arrange packs/declarations deliberately.

## Colour controls (unchanged)

- auto-indexing enabled=true converts colours once per loaded asset using ART_PAL.COL:
  exact RGB match, otherwise closest squared RGB distance; lowest eligible slot wins
  ties. Alpha below 128 becomes slot 0. Exact opaque mask-black becomes slot 255.
- false preserves existing indexes only when all 256 DFU palette colours are in the
  correct order, index 0 is transparent and all other indexes are opaque. Other
  PNGs retain their colours/alpha and skip native mask/dye processing.
- palette-processing type=clothing uses ChangeMask followed by Clothing dye slots
  96..111. equipment uses ChangeMask followed by WeaponsAndArmor slots 112..127.
  Actual artifacts using equipment skip ordinary material dyeing after mask removal.
  Explicit clothing processing still selects clothing behaviour.

Real JSON booleans true/false are preferred; quoted mixed-case values such as
"TRUE" and "False" also work. Processing values are case-insensitive; field names
must match exactly. Do not use mode, yes/no, numeric booleans, null, comments or
trailing commas. Instructions live in this README so the manifest stays valid JSON.

## Existing packs and reload

Schema 3 remains supported unchanged: folder is numeric or archive-(description),
and that number supplies its one source archive. Its two colour controls are the
same. Schema 2 remains rejected. No automatic migration or installed-file rewriting
occurs. To opt in, set schemaVersion to 4, add source archives to every entry, and
point folder at the artwork you actually want to share. Schema 4-only declarations
must not be placed in a schema 3 manifest.

Close inventory/trade windows and run `neatfreaks reload` from the HUD after edits.
Registration and source/render caches are cleared. PNGs load again on first use.
Repeated inventory openings keep caches. A broken asset falls back to DFU for all
its aliases until reload; unrelated assets continue. Source PNGs stay untouched.

[StreamingAssets\Textures\NeatFreaks\Vanilla\pack.json](StreamingAssets\Textures\NeatFreaks\Vanilla\pack.json) covers all 20 archives in eight declarations;
it is a manifest template, not a complete art collection. SharedSample is a small
working demonstration using the five existing clothing fixtures. Keep the sample
out of a production pack root unless its deliberate replacements are wanted.
