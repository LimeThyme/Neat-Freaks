# Build Neat Freaks 0.1.7

This separate source kit targets `DFU 1.1.1` and `Unity 2019.4.41f2`. This is a source kit, with exported mods under [Builds/](Builds/).
Choose the correct build for your operating system.

Import only `Unity/Assets/Game/Mods/Neat Freaks - 0.1.7` into the project's
`Assets/Game/Mods` directory. Before a later import, keep the prior source
backup OUTSIDE Assets; duplicate versions compile the same classes. Keep Tools,
DeveloperTests, ValidationRecords and documentation outside Assets as well.

Use one compatible managed Harmony 2.4.2.0+ compiler reference with Auto Reference
enabled.

1. Let Unity compile and resolve errors.
2. Open Daggerfall Tools -> Mod Builder.
3. Load the 0.1.7 neatfreaks.dfmod.json.
4. Confirm eleven inputs: nine production C# files, modsettings.json and the mod
   manifest. No test helpers, PNGs or pack manifests belong in that list.
5. Check `Precompiled (experimental)`, select platform/output, and export.

The GUID is unchanged, so 0.1.7 replaces the previous NF mod when you choose to
install it. Keep Daggerfall.Harmony enabled and earlier in load order. Restart after
installing code. This task supplies source and offline verification, plus a platform
Mod Builder export or live game verification.

Artwork remains external under the game's `DaggerfallUnity_Data/StreamingAssets/Textures/NeatFreaks/(Pack)/pack.json`. In Unity Play Mode, use the project's
`Assets/StreamingAssets/Textures/NeatFreaks` root instead. These are separate roots.
The old Mods/NeatFreaks test directory is not searched.

Existing schema 3 packs need no migration. For shared folders use schema 4 as
documented in [PNG-PACKS.md](PNG-PACKS.md). Schema 2 remains unsupported. [StreamingAssets/Textures/NeatFreaks/Vanilla](StreamingAssets/Textures/NeatFreaks/Vanilla) is
a full TEMPLATE PACK; supply your own art. 

After artwork edits, close item windows and run neatfreaks reload from the HUD.
This rereads the player and registrations while retaining lazy PNG loading.
Rollback consists of restoring your previous exported mod and corresponding pack;
no item/save data conversion is performed by this release.
