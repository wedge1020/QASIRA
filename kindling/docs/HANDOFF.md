# Kindling of Qasira: Before the Lamp: hand-off

For a new session. State of 2026-12-27: chapters one to three are playable (the author has played one and two, and has begun three); the story of the rest is a proposal (`STORY.md`). Attach the newest archives of QASIRA (both games), v32csharp (called v32cs until 2026-12-27),
v32cc, v32as, v32opt, v32sim. v32as needs flex: `scripts/v32t-flex.sh` in v32tools builds one without network.

**The author's standing wishes** are QASIRA's: fix a tool's bug in the tool; nothing from Tolkien; dialog keeps clear of the A button; every text in English, Spanish and French
(`Tr(en, es, fr)`); his pictures are never drawn over. Read `STORY.md` and `../../embers/docs/PREQUEL.md` before writing any line of story.

## The name and the place

The author named it on 2026-12-24: **Kindling of Qasira: Before the Lamp** ("Before the Lamp" was the working title). The cartridge is `bin/KINDLINGofQASIRA.v32` (compressed for v32emu: `.v32z`, see "The `.v32z` cartridges" in `../../embers/docs/HANDOFF.md`), and saves go by
`Kindling of Qasira`, so those of `BEFORELAMP.v32` are not seen. It lives in `kindling/` of the repository it shares with *Embers of Qasira* (`embers/`; "QASIRA" below
is that game). The engine is shared: see "Sharing the engine" in the repository's `README.md`.

## What is QASIRA's and what is new

The engine is QASIRA's, in the same namespace. Since 2026-12-31 all of it is **shared**, in `../engine` (a change there is a change to both games: run both games' tests). Eight classes have a half here, in `src/`,
with what is this game's own: see the table in "Sharing the engine" in the repository's `README.md`. There is no copy to carry fixes across to any more.
Gone: classes, the painted map of the land (the map page draws the open places from the map itself), the cast. Kept for later but unused: knots,
spools, and Tik's keel (`Flag.Keel`). In use since chapter two: rocks and the good head (`Ram`), thorns, crystals and the lens (`Lens`). Since chapter three: heartwood and the axe.
**Carried over from QASIRA**: the stairs fix (`Area.WayOut`, `Field.stay`, a second's peace after a door). `world` fails on a pack too near an arrival; `stairs` plays the case.
The fallen lie down in the next battle too (`ko`), and the arrows are green (whose turn), yellow (the target), red (whom else it reaches): 2026-12-25, both games.
Time played (Start, Options) is the real time on every screen of the adventure since the same evening (`Game.Clock`, `Scene.Played`; the `clock` test).
Saves keep the very tile the party rested on (`../engine/Checkpoint.cs`, `Party.Rest`; 2026-12-26; the `rest` test); whoever rested in the mine wakes in the hills once its door is shut (`Story3.ShutMine`).
Four save slots (`../engine/Slots.cs`; 2026-12-26, both games): see "Four save slots" in `../../embers/docs/HANDOFF.md`. A chapter's end asks for the slot too (`Story.ChapterEnds`).
The flicker on the King's Road is gone (`Floors.Watch`; 2026-12-26, both games; the `look` test): see "The flicker" in `../../embers/docs/HANDOFF.md`.
No WAIT is missed in saving or at doors (`Game.Breathe`, `Area.TitleOf`; 2026-12-27, both games; the `waits` test): see "No missed WAITs" in `../../embers/docs/HANDOFF.md`.
Where a battle is fought, and the camera (`../engine/Stage.cs`; 2026-12-30, both games; the `places` test): see "Where a battle is fought" in `../../embers/docs/HANDOFF.md`.
Help goes first (`Battle.Line`): on Easy and Normal an item, a healing or a guard goes before the blows the foes have waiting; 2026-12-25, both games.

| file | what it holds |
|---|---|
| `src/Heroes.cs` | Samira, Yunus and Tik, their techs and gear, the flags (`Flag`), the layout of the saves (the other half of `../engine/Party.cs`) |
| `src/Fights.cs`, `src/Walks.cs` | what is this game's own in a battle, and while one walks about (`Battle`, `Field`) |
| `src/Folk.cs`, `src/Lands.cs` | the townspeople and foes; the list of maps and their titles (`People`, `Area`, `Floors`) |
| `src/Opening.cs`, `src/Atlas.cs` | the opening's texts; the painted map this game has not got, saying so |
| `src/Story.cs` | chapter one's scenes in the order they are played, the townspeople, chests, beds, defeat |
| `src/Maps.cs` | the workshop, Nurabad, Hadi's shop, the near dunes, two cellar floors |
| `src/Story2.cs`, `src/Road.cs` | chapter two: its scenes; the road, the court, the hall, the three floors of the tower |
| `src/Story3.cs`, `src/Iron.cs`, `src/Wood.cs` | chapter three: its scenes; the Ironroot Hills and the mine (laid out as in QASIRA: it is the same mine); the Whisperwood and the clearing |
| `src/Chapters.cs` | the chapter list on the title (hidden until the Konami code is entered there, as in Embers: `TitleScene.CodeDone`): one entry, one state of the party, for each new chapter |
| `src/Pictures.cs` | the pictures only this game has (`gfx/cast.png`): the other half of `../engine/Gfx.cs` |
| `src/Quest.cs` | things carried, "what next", what one touches |
| `src/Debug.cs` | scenes to start in the middle (`-DDEBUGSTART -DT_AT_TIK` ...), and the test that walks every map |
| `src/Bot.cs` | the test player: `-DT_BOT -DT_AUTO` |
| `music/compose.py` | the new songs; `band.py` is QASIRA's composer, copied |
| `art/stand_ins.py` | made the stand-in pictures from QASIRA's, by hand only; never writes over `gfx/` |

- **Hours**: `Story.Hour` (0 before breakfast, 1 noon, 2 evening, 3 night) follows the flags, and tints every map.
- **Looking at things**: `PropKind.Note` is an unseen prop on something that has its picture; `Area.Look` answers for one with an `Id`.
- **Who wrote a note or a sign**: on a line of its own after the quotation, `\n-S.`; the dialog window shows it in bold gold (`Dialog.Signature`, both games).
- **Saves**: version 0x4C02 (the resting spot); 0x4C01 still loads. Flags are kept by number: append only. A new map: append to `Area.Names`, name it in `Area.TitleOf` and build it in `Area.Of` (all in `src/Lands.cs`), give it a `Number` (18 is the next; small keys: 0 the cellar, 1 the tower, 2 the mine). `Flag.Never` is for a way that is shut for good. Saves from the end of chapter two go on with chapter three (tried).
- **People** are `gfx/cast.png`: rows Samira, Yunus, Dalila, Omar, the King's man, Number One, Zara, the King, Sahar (one more is free), faces at (640, 0), numbers 40 and up (one free).
  Things that stand still (`Npc.Pic`): Samira asleep in her bed, the glass on Dalila's bench. `Npc.Statue` is a guardian's picture in stone.
- **The end of a chapter**: `Story.ChapterEnds` offers to save; then `Enter("workshop")`, whose `Arrive` begins the next one. So a save made there goes on with it.
- **Omar's cart** (`Story3.Cart`) goes between town, the hills and the wood: they are not joined by warps. The first answer is always where the story goes, for the test player.
- **The pump** (`Flag.Pumped`): `Galleries` builds its hall as water or as floor; the scene enters the same map again.
- **The wood** builds itself before or after the cutting (`Flag.FortyCut`): 'i' and 'j' in its letters are ways open only before or only after; `truth` and `lies` are what it says, and where.
- **The clearing** (`Heart`): forty trees by a list, in the order that Omar's men take them; the player cuts at 1, 2, 3, 8, 16, 24, 32 and 40 (`Story3.Cut`). The count is not saved, and nobody can leave before it is done. After a lost fight it starts again at 31 (`Flag.WoodStirs`).
- Scenes of chapter three: `-DDEBUGSTART -DT_THREE` with `-DT_HILLS`, `T_FORGE`, `T_SHUT`, `T_MINE`, `T_VEIN`, `T_HEART`, `T_BACK`, `T_NIGHT`; with `-DT_BALANCE -DT_AUTO` its battles.
- **A battle in a scene** should end with the foe out of any doorway (`Cellar2.PostX`).

## Music (new)

title (the Great Lamp's theme, half of it, by one flute), workshop, hearths (the town; every round another instrument), naming (the town's tune over Tik's ticking), cellar, zero,
kingsman (the buried palace's hymn, nine hundred years younger). For chapter two: skirmish (fights under the sky) and scuffle (fights indoors), instead of QASIRA's battle song, which the author wanted changed; road; nonight (the Orrery: the tower's
tune with no rests in it). For chapter three: ironroot and gallery (the miners' song, above ground and below: one calls, three answer), whisper (the wood while it is honest), stumps (the same tune with every other bar cut out). dunes, tower, inn and the jingles are QASIRA's.

## Not yet checked by a person

Chapter three, all songs since chapter two, and the longer talk after the Orrery (`Story2.NightBack`, 2026-12-27: Samira says why she isn't worried about the night). The test player finishes the three chapters in the three languages in 44 minutes, without reading, at level 13. Battles on Normal: packs leave 73 to 95% health, the Orrery 60 to 70% (on Hard, at level 9 with the first gear, the party loses one time in four),
the warden about 60 to 70% (on Hard 47 to 60%, with many vials). It has run in v32sim only. The Spanish and French are Claude's.
All pictures are stand-ins cut or recoloured from QASIRA's: Yunus's face is Rafi's with other colours, and most wants redrawing. Hamid, the miners and Bashir are townspeople of QASIRA's; the old tree is one of the marsh's.
