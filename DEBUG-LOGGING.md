# Explain requests and artwork separately

Enable Mod Logging for concise event summaries; enable Verbose Logging as well for
per-declaration and per-image details. Both default off. Toggling either setting does
not rescan packs or clear image caches. Warnings/errors still reach Unity's normal
log with dedicated logging off.

Normal registration reports selected archives, ACTIVE MAPPINGS and UNIQUE ARTWORK
ASSETS. The first count is the 512-limited number of request addresses; the second
is the number of registered image definitions. Neither implies all PNGs were loaded.

Verbose cache-miss routing includes request=archive:record, pack path, declaration,
schema, asset ID, shared=true/false and source file. Shared means that the declaration
lists more than one source archive, even when this player selects just one of them.
Asset IDs are stable during the load only. Decode/native/crop/cache diagnostics keep
the schema control names and show actual source outcomes:

- auto-indexed DFU palette
- existing DFU palette indexes preserved
- PNG colours unchanged; native palette processing bypassed

Repeated cache hits remain quiet, including hits through another alias. Duplicate
warnings identify the retained and skipped files. Asset failures report the request
and asset and use normal icons for its aliases until reload. An unmapped item simply
uses DFU's usual image, without a warning for every request.

Logs live beside the loaded mod in Logs/NeatFreaks/NF.log and NF-prev.log. Rotation
occurs once per session; toggles resume the same log. Routine lines batch up to 32,
with completion/warning/error/shutdown flushes. A crash can lose an unfinished tail.
