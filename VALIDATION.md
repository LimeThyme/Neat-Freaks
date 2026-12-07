# Validation — 0.1.7

Completed on 2026-12-05 in the separate development copy. Production and test
code compile with warnings treated as errors against the installed DFU 1.1.1,
Unity 2019.4.41f2 and Harmony 2.4.2.0 assemblies. No substitute DFU implementation
was used. This kit is source, not an exported or installed .dfmod.

## Executed checks

- **51 C# scenarios, 8,282,030 assertions passed.** Most assertions compare individual
  pixels; this number is not a count of independent behaviours. The full output is
  in ValidationRecords/tests.txt, with compilation records beside it.
- Shared declarations: four addresses reference one asset, decode/auto-index once,
  reuse suitable renders, keep dyes/policies/artifact results separate, leave source
  pixels unchanged, and release each cached render once on clear/reload.
- Registration: schema 3 regression, schema 4 validation, all 16 vanilla race/gender
  profiles, inactive-folder filtering, first-definition-wins conflicts, distinct
  pack/declaration identities, the unchanged 512-address cap and partial final entries.
- Fallback: missing, corrupt, fully transparent and renderer-failing sources warn
  once per asset; aliases fall back until reload and independent assets still work.
- **792 requests through real vanilla item templates/getters**, including 64 cloak
  requests, check record-for-record meaning across body types and all listed clothing
  variants. Additional checks cover katana +1, stored artifact records and the custom
  template exclusion. Serialized item/save snapshots are unchanged by NF requests.
- Existing image regressions exercise **108 indexed clothing icons, 864 installed
  clothing PNGs and 406 equipment PNGs**, native mask/dye operations, artifact bypass,
  compatible palette preservation, raw colour/alpha preservation, cropping and sizing.
- Real Harmony attachment/ownership, registration helpers, buffered logging and
  malformed PNG/resource protections retain their existing tests.
- **Seven Python pack-auditor tests passed**, covering both schemas, unsafe/invalid
  declarations, explicit processing choices, duplicates, selection, corrupt PNGs and
  the mapping cap. The schema 4 full template is tested with fixture artwork.
- Example audits: schema 3 sample = 5 mappings/5 assets; shared sample = 20 mappings/
  5 assets without player filtering, or 5 mappings/5 assets for selected archive 237.
- Package validation checks all 11 Unity build inputs and the SHA256 file inventory.
  ZIP contents are compared byte-for-byte with the validated development directory.

## What remained unchanged

The complete loose 0.1.6 baseline is checked against the pre-edit SHA256 snapshot.
AutoIndexer.cs, PngIcon.cs, IconLayout.cs, InventoryPatch.cs and settings are
byte-identical. Icons.TryGet and the subsequent record/processing/render methods
are unchanged. These checks complement the functional tests rather than replacing
them. See [ValidationRecords/baseline-integrity.json](ValidationRecords/baseline-integrity.json) and [ValidationRecords/evidence.json](evidence.json).

The loose baseline lacked the five PNG fixtures referenced by its tests. They were
restored only into this kit from the existing, unchanged 0.1.6 source ZIP. The shared
sample reuses those exact bytes. No artwork was generated, recoloured or rewritten.
Installed artwork was read through separate test fixtures; the installed manifest,
mod, DFU source and working release were not modified.

## Reproduce the checks

[DeveloperTests/run_tests.py](DeveloperTests/run_tests.py) is the runner used for the recorded full run. Supply
local paths; it writes compiled checks and fixtures to the chosen results directory
outside the kit. It needs Python 3 and Unity Mono, with no Python package dependency.

```text
python DeveloperTests/run_tests.py --unity-editor "PATH/TO/Unity/Editor" --game-managed "PATH/TO/DaggerfallUnity_Data/Managed" --harmony "PATH/TO/0Harmony.dll" --palette "PATH/TO/ART_PAL.COL" --results "PATH/TO/WRITABLE/RESULTS" --item-templates "PATH/TO/Assets/Resources/ItemTemplates.txt" --art-pack "PATH/TO/INDEXED/235" --auto-pack "PATH/TO/NeatFreaks/Vanilla"
python DeveloperTests/test_auditor.py "PATH/TO/ART_PAL.COL"
python Tools/validate_package.py
```

The optional artwork/template arguments are required to reproduce the full totals;
without them the runner explicitly skips those external checks. The auditor needs
Pillow and a writable current directory. [DeveloperTests/Run-Tests.ps1](DeveloperTests/Run-Tests.ps1) remains an alternative. The
Python runner avoids a PowerShell/Mono pipe restriction encountered in this host;
the auditor uses inherited workspace permissions because private temp-directory
permissions also prevented its first runs here. Final recorded runs passed.

## In-game checks still required

Offline rendering callbacks replace GPU upload only. Actual Texture2D upload,
ItemListScroller display, Unity startup/event timing, settings UI, console dispatch,
Mod Builder export and gameplay were **not executed**. No frame-time improvement is
claimed. Export and test in a separate game setup before replacing a working build.

1. Load a save, open inventory for the first time, then reopen. Confirm registration
   happens without manual prompting and repeat requests stay quiet/cached.
2. Use a shared schema 4 clothing/armor pack; test each gender/body group. Change
   race/gender by console, close item windows and run `neatfreaks reload`. Verify the
   selected aliases update while paperdoll and world objects retain normal textures.
3. Exercise clothing variants, both cloaks, katana, ordinary equipment materials and
   artifacts. Compare coverage, trim, transparency, margins and slot fitting with
   0.1.6; test conversion on/off with indexed and RGBA sources.
4. Test trade/container lists, equip/unequip, save/load, new game, missing/broken art,
   repaired art followed by reload, duplicate mappings and both logging settings.
5. Confirm normal logs stay concise and verbose logs explain request-to-asset routing,
   counts and processing. Any performance comparison requires measured frame times.
