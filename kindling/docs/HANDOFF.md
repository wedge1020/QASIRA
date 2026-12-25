# Kindling of Qasira: Before the Lamp: hand-off

For a new session. State of 2026-12-24, evening: chapters one and two are playable (the author has played one); the story of the rest is a proposal (`STORY.md`). Attach the newest archives of QASIRA (both games), v32cs,
v32cc, v32as, v32opt, v32sim. v32as needs flex: `scripts/v32t-flex.sh` in v32tools builds one without network.

**The author's standing wishes** are QASIRA's: fix a tool's bug in the tool; nothing from Tolkien; dialog keeps clear of the A button; every text in English, Spanish and French
(`Tr(en, es, fr)`); his pictures are never drawn over. Read `STORY.md` and `../../embers/docs/PREQUEL.md` before writing any line of story.

## The name and the place

The author named it on 2026-12-24: **Kindling of Qasira: Before the Lamp** ("Before the Lamp" was the working title). The cartridge is `bin/KINDLINGofQASIRA.v32`, and saves go by
`Kindling of Qasira`, so those of `BEFORELAMP.v32` are not seen. It lives in `kindling/` of the repository it shares with *Embers of Qasira* (`embers/`; "QASIRA" below
is that game). The engine is being shared, in steps: see "Sharing the engine" in the repository's `README.md`.

## What is QASIRA's and what is new

The engine is QASIRA's, in the same namespace. **Shared**, in `../engine` (a change there is a change to both games: run both games' tests): Game (the loop), Dialog, Gfx, Keys, Lang, TileIndex, SpriteIndex, SpriteIndex2.
**Still a copy**, as of the morning of 2026-12-24, before QASIRA's oil chapter (a fix has to be carried across): Area, Field, Battle, Floors, People, Party, Scenes, Vignette.
Gone: classes, the painted map of the land (the map page draws the open places from the map itself), the cast. Kept for later but unused: knots,
spools, heartwood, and Tik's keel (`Flag.Keel`). In use since chapter two: rocks and the good head (`Ram`), thorns, crystals and the lens (`Lens`).
**Carried over from QASIRA**: the stairs fix (`Battle.Place` and `Area.WayOut`, `Field.stay`, a second's peace after a door). `world` fails on a pack too near an arrival; `stairs` plays the case.

| file | what it holds |
|---|---|
| `src/Story.cs` | chapter one's scenes in the order they are played, the townspeople, chests, beds, defeat |
| `src/Maps.cs` | the workshop, Nurabad, Hadi's shop, the near dunes, two cellar floors |
| `src/Story2.cs`, `src/Road.cs` | chapter two: its scenes; the road, the court, the hall, the three floors of the tower |
| `src/Chapters.cs` | the chapter list on the title: one entry, one state of the party, for each new chapter |
| `src/Pictures.cs` | the pictures only this game has (`gfx/cast.png`): the other half of `../engine/Gfx.cs` |
| `src/Quest.cs` | things carried, "what next", what one touches |
| `src/Debug.cs` | scenes to start in the middle (`-DDEBUGSTART -DT_AT_TIK` ...), and the test that walks every map |
| `src/Bot.cs` | the test player: `-DT_BOT -DT_AUTO` |
| `music/compose.py` | the new songs; `band.py` is QASIRA's composer, copied |
| `art/stand_ins.py` | made the stand-in pictures from QASIRA's, by hand only; never writes over `gfx/` |

- **Hours**: `Story.Hour` (0 before breakfast, 1 noon, 2 evening, 3 night) follows the flags, and tints every map.
- **Looking at things**: `PropKind.Note` is an unseen prop on something that has its picture; `Area.Look` answers for one with an `Id`.
- **Saves**: version 0x4C01, no older ones. Flags are kept by number: append only. A new map: append to `Area.Names`, give it a `Number` (12 is the next; small keys: 0 the cellar, 1 the tower).
- **People** are `gfx/cast.png`: rows Samira, Yunus, Dalila, Omar, the King's man, Number One, Zara, the King, Sahar (one more is free), faces at (640, 0), numbers 40 and up (one free).
  Things that stand still (`Npc.Pic`): Samira asleep in her bed, the glass on Dalila's bench. `Npc.Statue` is a guardian's picture in stone.
- **The end of a chapter**: `Story.ChapterEnds` offers to save; then `Enter("workshop")`, whose `Arrive` begins the next one. So a save made there goes on with it.
- **A battle in a scene** should end with the foe out of any doorway (`Cellar2.PostX`).

## Music (new)

title (the Great Lamp's theme, half of it, by one flute), workshop, hearths (the town; every round another instrument), naming (the town's tune over Tik's ticking), cellar, zero,
kingsman (the buried palace's hymn, nine hundred years younger). For chapter two: skirmish (fights under the sky) and scuffle (fights indoors), instead of QASIRA's battle song, which the author wanted changed; road; nonight (the Orrery: the tower's
tune with no rests in it). dunes, tower, inn and the jingles are QASIRA's.

## Not yet checked by a person

Chapter two, and the new battle songs. The test player finishes both chapters in the three languages in 27 minutes, without reading, at level 11. Battles of chapter two
on Normal: packs leave 75 to 95% health, the Orrery about 60 to 70% (on Hard, at level 9 with the first gear, the party loses one time in four). It has run in v32sim only. The Spanish and French are Claude's.
All pictures are stand-ins cut or recoloured from QASIRA's: Yunus's face is Rafi's with other colours, and most wants redrawing.
