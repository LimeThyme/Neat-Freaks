# Changelog

This file records notable changes to Neat Freaks.
The format follows [Keep a Changelog 1.1.0](https://keepachangelog.com/en/1.1.0/).
Historical validation notes describe preserved development checks rather than comprehensive in-game certification.

## [0.1.7] - 2026-12-05

### Added

- Support schema 4 declarations that map several vanilla archives to one artwork folder.
- Add shared-folder examples for clothing, armour, weapons and artifacts.
- Add tests for shared artwork, native item records and unchanged save data.
- Log the requested address, selected artwork, active mapping count and unique image count.

### Changed

- Separate inventory request addresses from the artwork and cached images used to answer them.
- Share decoded sources and suitable rendered images between addresses using the same artwork.
- Count each active request address toward the existing 512-mapping limit.
- Update pack documentation and comments to explain shared artwork ownership.

Schema 3 remains supported, while schema 2 remains unsupported.
Shared artwork leaves item fields, paperdolls, native colour processing, inventory sizing and existing reload triggers unchanged.

## [0.1.6] - 2026-11-14

### Added

- Add regression checks for the terminology used in processing logs.

### Changed

- Use schema 3 setting names in archive, decoding, rendering and cache logs.
- Distinguish pack settings from the source format and processing actually used.
- Update source comments and documentation to explain design decisions in plain English.

### Fixed

- Correct log summaries that implied native equipment processing always ran.

Image-processing behaviour is unchanged in this release.

## [0.1.5] - 2026-11-13

### Added

- Add schema 3 controls for boolean auto-indexing and author-selected clothing or equipment processing.
- Accept mixed-case quoted booleans and processing values.
- Add a pack README beside the manifest to explain the settings.
- Add migrated examples and schema regression tests.

### Changed

- Preserve compatible DFU palette indexes when auto-indexing is disabled.
- Preserve other PNG colours and transparency without native palette processing when auto-indexing is disabled.
- Choose clothing or equipment processing from the pack setting instead of an archive classifier.

### Removed

- Remove schema 2 compatibility.
- Remove the manifest's `fixed`, `indexed` and `auto` mode choices.
- Remove the equipment-archive classification helper from `ArchiveSelection`.

## [0.1.4] - 2026-11-12

### Added

- Log the number of pixels using equipment material slots.
- Add native equipment-processing regression checks.

### Changed

- Restore author-selected `fixed`, `indexed` and `auto` modes for equipment PNGs.
- Remove paperdoll mask pixels from indexed equipment with native `ChangeMask` processing.
- Apply DFU's `WeaponsAndArmor` dye processing to ordinary equipment.
- Preserve artifact colours after native mask removal.
- Keep artifact renders separate from ordinary material renders in the cache.
- Update documentation and comments to explain equipment processing.

Clothing processing, colour matching, lazy loading and inventory layout remain unchanged.

## [0.1.3] - 2026-11-12

### Added

- Display raw inventory PNGs for vanilla weapons, artifacts and armour on demand.
- Add equipment import tests and artwork audits.

### Changed

- Crop transparent borders and fit equipment icons through the existing inventory sizing path.
- Force equipment PNGs through fixed-colour rendering for this initial import test.
- Share unchanged equipment renders across dye and material values.
- Update documentation to explain the initial equipment-rendering scope.

### Fixed

- Match the katana's special inventory record when selecting its PNG.

Equipment PNGs retain their colours and alpha while native mask and dye processing remain disabled for this test.
Clothing rendering, archive selection, logging and fallback behaviour remain unchanged.

## [0.1.2] - 2026-11-12

### Added

- Add a default-off `Verbose Logging` checkbox that requires `Enable Mod Logging`.
- Add validation for logging settings and mode switches.

### Changed

- Separate concise event summaries from detailed archive and image diagnostics.
- Describe cache cleanup, character changes and registration outcomes more clearly.
- Include additional icon exception details when verbose logging is enabled.
- Update logging documentation and comments to explain the two modes.

Warnings remain visible in both logging modes.

## [0.1.1] - 2026-11-12

### Added

- Add monotonic timings for scans, path validation, file reads, decoding, indexing and rendering.
- Add regression checks for buffered logging, path reuse and lazy-loading timings.

### Changed

- Reuse successful parent-directory checks within each manifest scan while always checking individual files.
- Repeat full path validation when an image is actually read.
- Buffer routine diagnostics while promptly flushing warnings, errors and completed operations.
- Rewrite comments across all nine source files to explain design decisions.

Discovery remains synchronous, with existing schema 2 selection, caching and clothing processing retained.

## [0.1.0] - 2026-11-12

### Added

- Add an inventory-opening hook that registers pending archives even when the inventory is empty.
- Log whether inventory opening or an image request triggered registration.
- Add regression checks for registration triggers and ownership of both Harmony hooks.

### Changed

- Preserve selection and texture caches across repeated inventory openings.
- Verify both inventory hooks after installation.
- Remove both NF-owned hooks during teardown without removing other mods' patches.
- Update build metadata, documentation and comments for the additional hook.

The image-request fallback, manual reload and save/new-game invalidation remain available.
PNG decoding still waits until an item requests its image.

## [0.0.9] - 2026-11-10

### Added

- Register the selected weapon, artifact and armour archives alongside the player's clothing archive.
- Select weapon and artifact archives by gender.
- Select armour archives by race body type and gender.
- Report registration results separately for each item category.
- Add numeric and labelled examples covering all 20 vanilla archives.
- Add archive-selection tests for every vanilla race and gender combination.

Weapons, artifacts and armour still use DFU's normal inventory images in this registration-only release.
Existing clothing rendering, schema 2 packs, deferred discovery, the 512-mapping cap and `neatfreaks reload` remain unchanged.

## [0.0.8] - 2026-11-07

### Added

- Allow descriptive archive folders such as `235-(Argonian Female Clothing)` in schema 2 packs.
- Reject malformed descriptions and unsafe path characters in labelled folder names.
- Add the HUD-only `neatfreaks reload` command to reread the player and pack files.
- Add numeric and labelled pack examples for all eight vanilla clothing archives.
- Add an `--archive` filter to the independent pack auditor.
- Add tests for folder labels, duplicate mappings, player selection and cache cleanup.

### Changed

- Use the full folder name for disk access and its numeric prefix for archive matching.
- Treat numeric and labelled definitions of the same archive record as duplicates under the existing first-definition-wins rule.
- Register only the clothing archive matching the player's current race and gender.
- Use DFU's body-type mapping to select the correct vanilla clothing archive.
- Defer initial pack scanning until the first eligible clothing-image request or manual reload.
- Skip inactive archive folders before directory checks, PNG enumeration and the unchanged 512-mapping allowance.
- Clear cached artwork and mark player selection pending after loading a save or starting a new game.
- Reread race and gender on manual reload without changing saved item texture addresses.
- Avoid repeated scans after an empty result or unsupported player selection until a lifecycle event or reload retries it.
- Log selected player archives, filtered folders and selection invalidation.
- Rewrite comments across all nine source files to explain reasons, constraints and expected behaviour.
- Update authoring, build and debugging documentation for labelled folders and player selection.

### Removed

- Remove the obsolete `neatfreaks_reload` command spelling.

### Fixed

- Label cache-clear counts as registered mappings rather than decoded images.
- Supply a corrected example for the malformed installed clothing manifest without changing installed files.

Numeric-only folders remain supported, and the pack schema remains version 2.
PNG decoding remains lazy, with no per-frame race polling or inventory-opening hook in this release.
Unsupported profiles and existing items pointing to a different body archive retain their normal DFU icons.
Caches still grow with used icons and dyes until cleared, without automatic eviction.
Historical validation recorded 29 passing offline scenarios covering 864 RGBA icons and 108 indexed icons.
Unity graphics, player lifecycle timing, console dispatch, Mod Builder export and gameplay remained unverified in those records.

## [0.0.7] - 2026-11-05

### Added

- Log assigned mask pixels during auto indexing and removed mask pixels during native cleanup.
- Add a regression for archive 237, record 32 that verifies 1,261 mask pixels.
- Extend mask and dye checks across 432 installed RGBA icons while retaining the 108-icon indexed checks.

### Changed

- Document alternatives for custom artwork whose exact black pixels must remain visible.
- Update authoring guidance, debugging instructions and source comments for mask-black handling.

### Fixed

- Map exact opaque mask-black to palette index 255 so native `ChangeMask` can remove paperdoll mask regions.
- Keep near-black garment shading in ordinary palette slots instead of matching it to the removable mask colour.

Transparent pixels still use index 0, and external dye masks remain removed.
Auto mode also removes exact black deliberately painted into custom artwork.
Historical validation recorded 26 passing offline scenarios without establishing Unity graphics or gameplay results.

## [0.0.6] - 2026-11-05

### Added

- Apply native `ImageProcessing.ChangeMask` before clothing dye processing for indexed sources.
- Trace native mask processing, dye processing, image dimensions, cropping and texture upload in the log.
- Add regression checks for removed dye masks, processing order and unchanged cached source pixels.

### Changed

- Match auto-indexed colours against ordinary palette slots 1-254 without per-pixel fabric restrictions.
- Pass the cached source bitmap through native clothing processing before cropping and texture creation.
- Start each dye render from the original indexed source instead of a previously dyed result.
- Ignore leftover external `masks` directories.
- Update authoring, build and debugging documentation for the native processing sequence.

### Removed

- Remove external dye-mask loading, validation, matching restrictions, logging fields and audit checks.

Fixed-colour PNGs retain their colours and alpha without native mask or dye processing.
Exact-first matching, transparency thresholds, lazy conversion and per-dye caching remain unchanged.
Historical validation recorded 25 passing offline scenarios without establishing in-game results.
Exact opaque mask-black was not preserved as index 255 until the separate 0.0.7 correction.

## [0.0.5] - 2026-11-02

### Added

- Add explicit `auto` mode to convert PNG colours into the loaded `ART_PAL.COL` palette.
- Prefer exact colour matches and otherwise choose the nearest colour by squared RGB distance.
- Resolve equal colour matches using the lowest eligible palette slot.
- Reuse matching results for repeated colours with the same dye-mask rule.
- Map alpha below 128 to transparent index 0 and alpha 128-255 to opaque pixels.
- Exclude palette slots 0 and 255 from visible-colour matching.
- Add optional `masks/<same filename>` images to control which pixels can use clothing dye slots.
- Limit white-mask pixels to clothing dye slots 96-111.
- Exclude clothing dye slots for black-mask pixels.
- Require dye masks to match the icon dimensions and contain only opaque black and white pixels.
- Accept dye masks only in supported RGB, RGBA or indexed PNG encodings.
- Disable only the affected icon until reload when its supplied dye mask is invalid.
- Cache the converted source after first use so different dyes reuse its palette indexes.
- Log conversion stages, exact and nearest matches, transparency, partial alpha, dye pixels and mask use.
- Log new render-cache entries and cache cleanup.
- Add converter, mask lifecycle and native-dye checks covering 432 installed RGBA icons.

### Changed

- Treat authored plus signs as ordinary image pixels when calculating cropped bounds.
- Clear converted sources and failure suppression along with rendered textures on reload.
- Update pack auditing, authoring documentation and comments for auto indexing.

### Removed

- Remove the special plus-sign detection, relocation and header introduced in 0.0.4.

Existing `indexed` and `fixed` modes remain available, and their declarations ignore external dye masks.
Auto mode matches ordinary colours without fabric restrictions when no dye mask is supplied.
Source PNGs remain untouched, and inventory cropping and slot fitting remain available.
Historical validation recorded 25 passing offline scenarios with in-game validation still outstanding.

## [0.0.4] - 2026-10-31

### Added

- Add in-memory cropping of transparent outer borders with a one-pixel transparent margin.
- Preserve palette slots, partial alpha and internal openings while handling indexed and RGBA pixel orientation correctly.
- Give inventory images proportional display dimensions so `ItemListScroller` can fit small and large sprites to its slots.
- Move the exact generated indexed plus marker into a right-aligned header above the garment.
- Fall back to the normal icon when artwork is fully transparent or contains only the recognized marker.
- Add layout regressions and optional dye-preservation checks for the complete artwork set.

### Changed

- Update layout documentation, build instructions and validation records for automatic sizing.

Cropping leaves source PNGs and visible colours unchanged.
Point filtering remains in use without additional window hooks or per-frame UI scanning.
Unrecognized markers remain ordinary artwork, and the recognized plus marker does not add an item Use action.
Existing schema 2 packs, clothing dyes, sample PNGs and paperdolls retain their previous behaviour.
Historical validation recorded 21 passing offline scenarios covering 108 icons across every distinct dye, while in-game layout remained unverified.

## [0.0.3] - 2026-10-27

### Added

- Add schema 2 declarations that discover `record-0.png` files directly inside numbered archive folders.
- Choose `indexed` or `fixed` mode once per archive instead of listing every image.
- Require plain decimal folder and record numbers without signs or leading zeros.
- Reject nonzero PNG frame numbers.
- Accept different PNG extension casing.
- Sort discovered files deterministically.
- Add the default-off `Enable Mod Logging` setting to DFU Mod Options.
- Write optional diagnostics to `Mods/Logs/NeatFreaks/NF.log`.
- Rotate the previous session's log to `NF-prev.log` when logging is first enabled.
- Append to the current session's log when logging is re-enabled.
- Close the log when logging is disabled or the mod shuts down.
- Preserve existing logs when rotation fails without disrupting inventory rendering.
- Trace startup, discovery, first decoding, reload and failures without repeated cache-hit messages.
- Add tests for settings, log rotation and locked files.

### Changed

- Move the pack root to `StreamingAssets/Textures/NeatFreaks`.
- Match and cache images by archive and record instead of template, archive and record.
- Apply logging-setting changes without clearing image caches or rebuilding the inventory hook.
- Update migration, build and pack-authoring documentation for archive-folder discovery.

### Removed

- Remove schema 1 per-image manifests from the runtime loading path.
- Remove the old Mods-relative pack location without automatic migration or a fallback search.

The 512-mapping cap, first-definition-wins handling, HUD-only `neatfreaks_reload` command and vanilla-clothing restriction remain.
Artifacts and custom templates remain excluded, while warnings and errors continue to reach Unity's normal log.
The corrected sample PNGs and decoder remain byte-identical to 0.0.2.
Historical validation recorded 17 passing offline scenarios without establishing in-game export or settings behaviour.

## [0.0.2] - 2026-10-26

### Added

- Add external `NeatFreaks/<pack>/pack.json` manifests and PNGs beside the loaded `.dfmod` so artwork can change without rebuilding the mod.
- Validate required schema 1 template, archive, record, file and mode fields explicitly.
- Decode indexed PNGs without losing the palette-slot identity needed for native clothing dyes.
- Require the full ordered DFU palette with transparent index 0 and opaque remaining slots in indexed mode.
- Reject paperdoll mask index 255 in strict indexed mode.
- Add `fixed` mode to preserve indexed, RGB and RGBA artwork colours and alpha without dye processing.
- Read and decode PNGs only when their icons are first requested.
- Cache indexed renders per mapping and dye while sharing fixed renders across dyes.
- Suppress repeat image failures until reload without disabling valid neighbouring icons.
- Add HUD-only `neatfreaks_reload` to clear owned textures, reread manifests and retry repaired images.
- Sort pack discovery and retain the first definition when mappings overlap.
- Limit external packs to 128 packs, 512 active mappings, 256 KiB manifests, 4 MiB PNGs and 256-pixel sides.
- Reject unsafe paths, links, junctions, unsupported encodings and corrupt PNG data.
- Add an NFIX-to-PNG migration tool.
- Add independent artwork and package audits.
- Add reproducible parser, decoder, cache, dye and Harmony-ownership tests.
- Add build, authoring, migration and troubleshooting guides with checksums and reference evidence.

### Changed

- Replace bundled `TextAsset` and Unity `JsonUtility` manifest loading with UTF-8 JSON parsed through DFU's FullSerializer.
- Convert the five NFIX test sprites to PNG without changing their dimensions or transparency.
- Split the combined implementation into bootstrap, rendering adapter, testable icon library and decoder.

### Fixed

- Move records 16-19 from brown slots 64-79 to dye slots 96-111 while preserving shade offsets and the LightBrown appearance.
- Correct the archive 235 documentation to female Argonian clothing on 2026-10-27.

Record 20, the Harmony patch and the mod identity remain unchanged.
Unsupported items retain DFU's normal rendering path.
Historical validation recorded 13 passing offline scenarios.
The later 0.0.3 records report successful corrected 0.0.2 inventory rendering without claiming comprehensive compatibility testing.

## [0.0.1]

The preserved records do not establish a release date for this version.

### Added

- Introduce an inventory-only Harmony prefix on `ItemHelper.GetInventoryImage` for supported vanilla clothing.
- Supply five folded Casual Pants icons for template 190, archive 235 and records 16-20.
- Bundle schema 1 JSON mappings and NFIX palette-index `.bytes` sprites.
- Match the item template, resolved archive and current record to select alternate clothing styles.
- Exclude artifacts and custom templates from inventory replacement.
- Load `ART_PAL.COL` and apply DFU's native clothing dye processing.
- Create point-filtered textures at the source dimensions while preserving fixed colours and transparent index 0.
- Decode bundled sources during initialization and cache rendered images on demand per mapping and dye.
- Reject invalid artwork, duplicate mapping keys and paperdoll mask index 255.
- Suppress repeated render failures while preserving normal inventory fallback.
- Release owned textures and Harmony patches on shutdown.
- Require a compatible Daggerfall.Harmony provider earlier in the load order.
- Wait for the Harmony provider to start before installing NF's inventory hook.
- Verify that NF's inventory hook remains installed after startup.
- Fall back cleanly when the provider, palette, pack or hook cannot initialize.
- Supply a compiled-payload build kit.
- Add palette conversion tools for the test sprites.
- Add previews for checking palette and dye results.
- Add offline pixel, dye and fallback checks.

### Changed

- Supply an alternative source-build kit using Mod Builder's checked `Precompiled (experimental)` option without changing the version or GUID.

Paperdolls and saved item texture fields remain unchanged, and automatic border cropping is not yet available.
Records 16-19 initially retain fixed brown colours, and early documentation misidentifies archive 235's gender.
A reported `Unsupported or empty icon pack` startup failure occurred before image decoding, but its exact cause remains unverified.
Successful 0.0.1 in-game rendering was not established by the preserved records.
