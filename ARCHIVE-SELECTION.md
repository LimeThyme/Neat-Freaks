# Keep character selection separate from shared artwork

DFU still supplies the player's body/gender and each item's resolved archive/record.
NF selects clothing female 235..238/male 239..242, armor female 245..248/male
249..252, weapons female 233/male 234, artifacts female 433/male 432. Body offsets
are Argonian 0, elves 1, humans 2, Khajiit 3. Unsupported profiles use normal icons.

Schema 3 derives one source archive from its folder. Schema 4 reads source archives
separately and matches them to that same active profile. An eligible declaration's
folder is enumerated once; only matching aliases register. Irrelevant folders are
skipped before file enumeration, validation or image decoding. Folder labels never
change character selection or determine palette processing.

The first inventory opening registers pending selection even with an empty list.
Image requests remain a fallback. Save/new-game events clear previous data before
the next lazy selection. Reopening keeps caches; HUD `neatfreaks reload` rereads the
character and files. Console race/gender changes require that manual reload.

Native GetInventoryTextureRecord keeps variants, cloak offsets and
artifact records; NF keeps the separate inventory katana correction. The native
template tests exercise these rules and compare save data before/after requests.
Race changes in ItemBuilder alter the body archive, not the variant record layout.
