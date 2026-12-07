# Why these tests exist

Run Run-Tests.ps1 with UnityEditorDirectory, GameManagedDirectory, HarmonyAssembly,
PaletteFile and a writable ResultsDirectory outside the source kit. Supply
ItemTemplatesFile (DFU Assets/Resources/ItemTemplates.txt) for native item record/save
checks. ArtPackDirectory optionally checks compatible indexed PNGs; AutoPackDirectory
optionally checks the existing vanilla collection with generated schema 3 fixtures.
No installed manifest or artwork is changed.

Alternatively, run `python DeveloperTests/run_tests.py` with `--unity-editor`,
`--game-managed`, `--harmony`, `--palette` and `--results`. Optional `--item-templates`,
`--art-pack` and `--auto-pack` enable the same extended checks. This runner uses
direct process output files for hosts that cannot pipe Mono output through
PowerShell. It requires Python 3 but no Python packages. Both runners use the real
Unity Mono compiler, with warnings treated as errors. Keep results outside this kit.

Checks.cs.txt retains the existing production regression suite. SharedChecks.cs.txt
adds alias/source/render identity, bounded registration, conflicts, validation,
selection and failure/reload scenarios. The native template checks construct real
DFU item objects without Unity startup and exercise original getters, SetRace,
Icons.TryGet and save serialization. They do not claim live event-timing coverage.

The renderer callback replaces only GPU upload. PNG decoding, palette conversion,
native mask/dye calls and crop/layout run real code. Harmony hook ownership and
logging use real installed assemblies. No test files are Unity build inputs.

One test expects the five archived sample PNGs in the supplied schema 3 Vanilla pack.
These were restored into this development kit from the unchanged 0.1.6 source ZIP,
because the loose baseline directory no longer contained them. VALIDATION.md records
what ran; live graphics, Mod Builder export and measured performance remain separate.

Run `python DeveloperTests/test_auditor.py "PATH/TO/ART_PAL.COL"` from a writable
directory for seven pack-authoring checks. These require Pillow and clean up only
their own temporary fixture directory. Tools/audit_packs.py intentionally reports
invalid authoring entries as errors; the runtime skips bad entries and continues.
