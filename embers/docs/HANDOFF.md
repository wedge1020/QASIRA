# Embers of Qasira: hand-off

This note lets a new session pick up the project. It describes the game as of 2026-12-24, evening: **the story is complete**, from the opening to the lit
Lamp; the oil chapter (`src/Sea.cs`) was the last piece (archive `QASIRA-project-20261224.zip`, the latest one of that day: it has `src/Sea.cs`): how it is built and tested, what the author
wants next, and where each change goes in the code.

## Starting a new chat

- **Where this is**: since the evening of 2026-12-24 the game lives in `embers/` of a repository it shares with its prequel, `kindling/`. Paths
  in this file are from `embers/`. `../engine` and `../shared` belong to both games: after a change there, run both games'
  tests (`make check` at the top). How the shared classes are halved is in the repository's `README.md`, "Sharing the engine".
- **Attach** the newest archive of the game and of the tools: QASIRA, v32csharp (2026-12-30 or later), v32cc (2026-12-27 or later), v32as, v32opt, v32sim. Unpack
  them side by side (`v32csharp`, `v32cc` ... next to the `QASIRA` folder); `make` in each tool, then put their `bin` folders in `PATH`. v32as needs `flex` to build: without
  network, the source in the v32tools archive (`deps`) builds one.
- **v32csharp was called v32cs** until 2026-12-27, when the author renamed it. The Makefiles and test scripts look for `v32csharp` only (in `PATH`, or
  `../../v32csharp/bin/v32csharp`), and the variable that names another one is `V32CSHARP=`, no longer `V32CS=`. The credits say v32csharp too. Saves
  are not touched by it: both games have a `#saveid` of their own.
- **How the author works**: he plays each cartridge and sends notes, often several at once. He wants the finished cartridge (there is only one now: chapters
  are always on its title), the archives, a commit blurb for the game and one for each tool that changed, and this file brought up to date (it is also in
  the claude.ai project, as `qasira/HANDOFF.md`).
- **His standing wishes**: fix a bug found in a v32 tool in the tool; everything goes in the normal cartridge; no names out of Tolkien; dialog
  keeps clear of the A button and leaves no scrap for a second window; Samira's "sitting down" line stays; every text in English, Spanish and French;
  his pictures in `gfx/` are never drawn over.
- **State on 2026-12-24, evening**: the oil chapter and the ending were built and sent; the author has not played them yet, and his notes come next.
  He has played up to the heart of the wood; his notes on the wick are still to come too. Earlier that day he asked for French, the credits, the cast, permanent chapters and the art guard: all done, see "Third round" below; and for lines about the past
  that leave room for a prequel ("Fourth round"). His own
  save may have been spoiled by the save bug (see "Memory card"); the chapter "The Salt" starts where he stopped.
- **Before sending**: `OPT= SCENES="world stairs chapters texts" sh tests/play.sh`, the scenes of what changed, and `SCENES=bot_saves` in the background
  (it plays the whole game, and saves at every door; about 10 minutes). `make check` builds every scene with
  `-O3`, which takes well over a minute each: `OPT=` as above skips v32opt, and the scenes take seconds.

## Where things stand

The first act is whole: two towns, three open regions, five labyrinths, five bosses. The second act follows straight
on in the same cartridge: three errands (the kindling, the wick, the oil) and the ending: five more
open regions, two more towns, four labyrinths, four bosses. Three difficulty levels; English, Spanish and French. A test player (`src/Bot.cs`)
plays all of it on Normal with the pad: about 114 minutes in all, to level 21.

Done on 2026-12-21 (each with its tests, all in this archive):

- **Keyboard play**: a v32kbd on the third gamepad port acts as a second pad (`../engine/Keys.cs`, `Keys.Port = 2`).
  Since 2026-12-26 the Options page lists its keys only while something is plugged into that port (the author's wish); a v32kbd does not say what it is, so a plain gamepad there counts too.
  The author counts ports from 1, as DesktopEmulator labels them: "port 3 (of 4)" is v32sim's port 2.
- **Opening vignette**: five illustrated pages after New Game, English and Spanish, 16 s a page once the text is
  typed; START skips (`src/Opening.cs`, shown by `../engine/Vignette.cs`). The story text was a first draft for the author to shape.
- **Chapters**: a list on the title with twenty-one start points (in every cartridge since 2026-12-24; `CHAPTERS=1` is gone)
  (`src/Chapters.cs`, `src/ChapterWalks.cs`). Chapter gear goes up one step every three levels, and the party gets all the gold; the author
  chose to keep it that way.
- **End credits** in their own file, `src/Credits.cs`.
- **Level-ups** refill HP and MP on Easy only; fallen heroes stay down on Normal and Hard (table below).

New on 2026-12-22/23: **all seven pictures are now the author's own art** (see "Pictures" below).

New on 2026-12-23, after the author's playtest (all in the normal cartridge; there is no `ACT2` option any more):

- **Samira** is no longer dropped into the square: she leaves the palace, sleeps in a graveyard, and is woken there.
- **The land** was laid out again, with the smith, the mine and the Whisperwood in three corners of it, and signposts.
- **The mine** has a third floor; **the Whisperwood** is a labyrinth of its own; the **Iron Warden** is gentler.
- **The map page** (Start, Map; or Y in the field), in both acts.
- **Dialog**: text keeps clear of the A button and never leaves a scrap for the next window.
See "The second act so far" and "The map page" below.

Difficulty (chosen after New Game; can be changed under Start, Options):

| | Easy | Normal | Hard |
|---|---|---|---|
| foes' strength and health | as designed | +25 to 30% | +50 to 60% (bosses less) |
| a new level | heals HP and MP | adds the new maximum only: damage and spent MP stay | as Normal |
| a friend who fell, after a battle won | gets up with 1/3 HP | stays down until Phoenix Ash (battle or bag) or a rest; Rafi gets up with 1 HP | as Normal |
| gold lost when the party falls | 1/4 | 1/3 | 1/2 |
| the rod's orbs (X) | 1 MP per 100 shots | 1 MP per 10 | 1 MP per shot |
| a spark from the rod at a pack (never at a boss) | begins the battle, with the first move | as Easy | as Easy |
| save lanterns | everywhere they were placed | one at the start of each labyrinth (and of each floor of the House of Looms), on the Salt, and before the Iron Warden and the Old Root | none: inns only |

Battles never pause for menus on Hard. Saves from older versions load as Easy.

## Building and testing

You need the author's v32 tools: v32csharp (`20261231-dev` or newer; see "Micro freezes in battles" and "Missed WAITs, once more"), v32cc (`20261227-dev` or newer; `20261224-dev` works, but saving may miss a WAIT), v32as, v32opt, v32sim, plus python3 with Pillow and numpy for the art.

```
make                 # C# -> v32csharp -> C -> v32cc -> asm -> v32opt -O3 -> v32as -> ../shared/pack.py -> bin/EMBERSofQASIRA.v32
                     # and that one compressed with v32pack: bin/EMBERSofQASIRA.v32z (see below)
make check           # tests/play.sh: test scenes in v32sim; SCENES="world bot" picks some
make map             # draws gfx/map.png again from the maps (tools/makemap.sh): after changing an open map
make music           # writes music/qasira.tone again (make assets only says that the pictures are drawn by hand)
make archive         # both games, the whole repository: ../../QASIRA-project-YYYYMMDD.zip
```

**The `.v32z` cartridges** (2026-12-28, both games, the author's wish, as in his RAIDERS): the optimized cartridge, compressed by `v32pack --lossy=vorbis`, for
his web emulator, v32emu; the stock emulator refuses them. `v32pack` comes with v32sim (`20261226-dev` or newer); without it, or with `OPT=`, none is made. Only
sounds of 5 seconds or more would become Vorbis, and the games have none (V32SYNTH plays the music from short waves), so `v32pack unpack` gives the very same `.v32`.

**The web page** (2026-12-28, the author's wish, as in his HULLABAHUE): https://wedge1020.github.io/QASIRA/, from `web/` at the top, published by
`.github/workflows/pages.yml` on a push to `main`. It plays the two `.v32z` files, which the author commits (`.gitignore` lets those two through, and
`make archive` leaves them out). A build with `OPT=` removes the `.v32z`: do not commit that. The pictures are from each game's `docs/screenshots`: behind Play a scene (`town.png`, `tower.png`; the author's wish, as v32emu's logo
covered the title in `backdrop.png`), `backdrop.png` on the page to choose from, `title.png` for links.
The Download button makes the `.v32` out of the `.v32z` in the browser. The keys on the page are v32emu's (X = A, Z = B, S = X, A = Y, W = R), not the game's own v32kbd keys.

`make check` plays about 115 scenes: crash, talk, keys, levelup, getup, places, fall, world, chapters, menu, vignette,
vignette_es, vignette_skip, bot, boss (the Shade to Homecoming), monkey_TOWN ... monkey_THRONE (11), monkey_ch1 ...
monkey_ch20, vignette_fr, cast, act2_save_fr, french_TOWN/DUNES/SHOP/VILLAGE/GRAVES/WILDS/WOOD/QAMAR/LOOM2, nocard, seer, branch, rootgate, floors, spin, wickhome, spanish_TOWN/DUNES/SHOP/VILLAGE, spanish_boss, and the second act's: texts (`tests/textcheck.py`), act2_home,
act2_wake, act2_save, act2_plate, act2_kindling, monkey_GRAVES, WILDS, HILLS, MINEDOOR, MINE, MINE3, MINE2, WOOD, HEART, ROOT, SALT, QAMAR, LOOM, LOOM2, VEIL, and
spanish_GRAVES, WILDS, WOOD, QAMAR, LOOM2, and the oil's: sea_lamp, sea_tik, sea_calm, sea_save, sea_end_ENGLISH/SPANISH/FRENCH, monkey_WHITE, SIEGE, MARSA, STAIR, BLACK, SEABED. By name only: bot_ch1 to bot_ch20, and `bot_saves`.

When a bug turns up in one of the v32 tools, fix it in the tool, with a test and a line in its change log, bump its version
(`YYYYMMDD-dev`), and give the author a commit blurb for it (the author's wish, 2026-12-23). Two were fixed that way in
v32csharp `20261223-dev` (then called v32cs): `x is Type ? a : b`, and nested classes that use the static members of the class round them.
`20261224-dev` added `MemoryCard.Error()`, because the author asked for messages that tell the card's troubles apart, and
fixed `fwrite` in v32cc. **The game needs both.** For something new that v32csharp can't do yet,
ask first.

- `world` (Debug.cs, `-DT_WORLD`; the solver is in Chapters.cs) is a solver: it walks every map with the tools given in story order and reports
  anything unreachable, and any barrel, cart or stone that hangs on a wall or a cliff. Keep it passing: when you add a tool or a map, teach the solver.
- `bot` plays the whole game through the pad (`-DT_BOT -DT_AUTO`). It knows the route, so a new region means new
  steps in `Bot.cs` (in the second act: `Story` and `links`). This test is the slowest (several minutes in `v32sim --fast`), but it is the one that found the
  real bugs.
- **Chapters** (`src/Chapters.cs`): **Chapters** is on the title, between Continue and the language, once the Konami code has been entered there (both
  games, the author's wish, 2027-01-01: up up down down left right left right B A; `TitleScene.CodeDone`). The `tool` fanfare plays; it lasts until power-off and is not saved. Pick one
  of twenty-one points in the story (the dunes, the cistern, the Red Canyon, the Reed Sea, the buried palace, the great
  door, the deep, the Shade, Homecoming, the Lampwrights' Rest, the wilds, the mine, the Whisperwood, its heart, the Salt, the House of Looms, Halim's room, an old acquaintance, over the white, the Drowned Stair, the bed of the sea), then the difficulty, and play from there with the party, levels, gear,
  tools and flags the story gives by then, and the maps before it played through (chests opened, locks and gates
  open, worked out by the world solver, which moved from Debug.cs to Chapters.cs). Tests: `chapters` (from every chapter the rest is reachable and the field runs), `menu` (the title list
  with the pad), `monkey_ch1` to `monkey_ch20`; `SCENES="bot_ch5"` has the test player finish from chapter 5.
- Debug scenes: `v32csharp ... -DDEBUGSTART -DT_TOWER` etc. (list in `src/Debug.cs`) start in the middle of the game.
  `-DDEBUGSTART -DT_CHAPTER -DT_CH5` starts at chapter 5.
  `-DT_MAPS` shows every map small, one after the other.
- Screenshots: `v32sim --screenshot-at=N --screenshot-file=... --input="A@100-102,..."`.
  Those in both READMEs (all but `french`, and Kindling's `tik` and `workshop`) were taken on 2026-12-28, with the author's new title and story pictures: 640x360, straight from v32sim, from the debug scenes (battles with `-DT_AUTO`).
  `docs/screenshots/backdrop.png`, in each game, is the title without its menu, for the start screen of the author's web emulator: taken from a build whose `TitleScene.Draw` returns right after the logo.

Limits to keep in mind: 250,000 cycles a frame (the busiest region uses about 15%); textures at most 1024x1024
(eight are used, `map.png` the newest; `gfx/actors2.png` still has free space in its lower right); the BIOS font has the letters of Latin-1 only: no em dash, no
curly quotes, and no `oe` in one letter (it prints as nothing: French writes "coeur"). `texts` looks for them.

## Map of the code

| file | what it holds |
|---|---|
| `src/Main.cs` | the cartridge lines: title, save id, pictures, songs |
| `src/Pictures.cs` | the pictures only this game has: the other half of `../engine/Gfx.cs` (`OwnRegions`, `OwnFace`, `OwnTool`) |
| `../engine/Game.cs` | the game loop, fades (`Game.Blink`, then `yield return Wait.Fade` in scripts) |
| `../engine/Checkpoint.cs` | where the party goes on after Continue, a defeat or the bell |
| `../engine/Stage.cs` | where a battle is fought: the ground, everybody's place, the camera; `../engine/Places.cs` is its test |
| `../engine/Slots.cs` | the four save slots, and the page that picks one (`SlotMenu`) |
| `../engine/Field.cs`, `src/Walks.cs` | walking, followers' trail, the sabre (A) and rod (X), riding Tik on water, pushing, warps, field drawing |
| `../engine/Area.cs`, `src/Lands.cs` | the list of maps, their titles; the map base: ground kinds, props (rocks, thorns, blocks, plates, locks, gates, tablets, posts), save lanterns (`SaveLamp`), visible map edges (`Edge`), the letter maps of labyrinths (`Letters`) |
| `src/Maps.cs` | town, rooms (inn/shop/guild, shared by Reedhaven), dunes, cistern, deep |
| `src/World.cs` | canyon, tower, orrery, marsh, shrine, pool, palace, sun throne |
| `src/Story.cs`, `src/Quest.cs` | scripts (C# iterators: `yield return` a frame count, `Wait.Talk`, `Wait.Walk`, `Wait.Fade`); `Quest.Hint()` is the Tools page's "what next" |
| `../engine/Battle.cs`, `src/Fights.cs` | battles on the field map, techs, guardians' tricks, victory and defeat |
| `../engine/People.cs`, `src/Folk.cs` | actors, NPCs; foes and their data (`FoeInfo`, `Sheet`, `Row`, `Tint`, `Trick`) |
| `../engine/Party.cs`, `src/Heroes.cs` | heroes (Rafi 0, Noor 1, Tik 2, Samira 3, the Shade 4), items, gear, techs, flags, difficulty, saving (`Version = 0x5147`; `LayoutOf` says what each older version holds) |
| `../engine/Scenes.cs` | title, difficulty choice, pause pages, shops, ending |
| `../engine/Dialog.cs` | text boxes with portraits, paged by whole sentences (`Wrap`); `Tr(en, es, fr)` everywhere for the three languages (`../engine/Lang.cs`) |
| `src/Credits.cs` | the end credits (`EndScene` in Scenes.cs rolls them): a line each, in three languages; a line that begins with `*` is a gold heading; no count to keep in step |
| `src/Cast.cs` | the cast, between the ending and the credits: heroes, friends, foes, guardians, each with a name and a word |
| `../engine/Keys.cs` | the v32kbd keyboard on the third gamepad port (`Keys.Port = 2`): its keys become the pad's buttons for `In` (Bot.cs) and `Pad` (Main.cs); the key list on the Options page |
| `../engine/Vignette.cs`, `src/Opening.cs` | the opening vignette before New Game; its pictures are `art/vignette.py` (gfx/story.png) |
| `src/Chapters.cs` | the chapters, and the solver that walks the maps (world test, chapters) |
| `src/Act2.cs` | the second act: Samira's rest, Homecoming, the graveyard, the wilds, the Ironroot Hills and Mine (three floors), the Whisperwood; its scripts first, then its maps |
| `src/Qamar.cs` | the wick: the Salt, Qamar, the House of Looms; its scripts first, then its maps |
| `src/Sea.cs` | the oil and the ending: the Shade's lamp, the far shore, Marsa, the Drowned Stair, the Black Water, the bed of the sea; its scripts first, then its maps |
| `../engine/Floors.cs` | the map page inside a labyrinth |
| `src/Atlas.cs` | the map page: where each open map lies in the land, what has been seen, the marks |
| `src/ChapterWalks.cs` | made by `tools/chapterwalks.sh`: what the maps before each chapter have opened, so a chapter starts at once; the `chapters` test says when to run it again |
| `art/*.py` | the code that drew the first pictures; it writes to `obj/art/` only (`art/handmade.py`): `make_tiles.py` (tiles.png, title.png, `../engine/TileIndex.cs`), `make_sprites.py` (actors.png, ui.png, `../engine/SpriteIndex.cs`), `make_sprites2.py` (actors2.png, `../engine/SpriteIndex2.cs`), `make_glow.py`, `vignette.py` (story.png). The pictures in `gfx/` are now the author's, not these scripts' |
| `music/` | songs written in code (see `music/README.md`) |

Rules that matter when you add content:

- **Flags** (`enum Flag` in Heroes.cs) are saved by number: only ever append, never reorder. `Spanish` stays 95, `French` is 124
  (neither: English; `Party.IsLanguage` knows both);
  the second act's flags start at 96 (`LampFailed` ... `WickHome`, 123), the oil's at 128 (`ShadeLamp` ... `OneRests`, 144), then `YusufTold`, 145, and `Party.FlagCount = 160` leaves room
  for 125 to 127 and 145 to 159 (then: a new save version). Loops over the flags go to `FlagCount` and skip the language (Bot.Progress, Chapters.Record).
- **Per-map state** (chests, broken rocks, opened locks) uses ids `map number * Party.PerMap + n`; `Party.Maps = 40`.
  Numbers 0 to 7 are the first act's regions, 8 the cistern, 9 the dunes, 10 the wilds, 11, 15 and 12 the mine's
  floors, 13 the graveyard, 14 the Ironroot Hills, 16 and 17 the Whisperwood, 18 the Salt, 19 Qamar, 20 to 22 the House of Looms, 23 the far shore, 24 Marsa, 25 to 27 under the Salt; 28 to 39 are free. More than that changes the save size: bump `Version` and keep loading the older ones.
- **Saves**: 0x5147 adds the tile the party rested on (`Party.RestSpot`, before the flags). 0x5146 has five heroes, 40 maps, 160 flags and a fifth place for small keys. 0x5145 adds what was seen of the labyrinths. 0x5144 has 24 maps and what the map page shows. 0x5143 (still loads; its wilds and mine are shut again,
  because they were laid out anew) had four heroes, the members in their walking order, 128 flags (last, so that
  `PeekLanguage` can count back to `Spanish`) and 16 maps. 0x5142 (three heroes, 96 flags, 12 maps) and 0x5141 still
  load.
- **Heroes who leave**: `Party.Leave(id)`, then `Field.Regroup(x, y)`, which now also drops walkers and keeps
  `Field.Walkers` in the order of `Party.Members` (a battle pairs them by index). `Hero.Row` and `Hero.Portrait`
  say where a hero's pictures are (Samira's are in `actors2.png`: row `Actor.NewRows + 2`, portrait 22).
- **A new area**: add its name to `Area.Names`, (at the end: saves keep its place) what it is called to `Area.TitleOf`, a case in `Area.Make`, and warps both ways. An
  open map also needs its place in `Atlas.cs` (`Maps`, `X`, `Y`, `MW`, `MH`) and `make map`; one under a roof its door
  (`inside`, `doorOn`, ...).
- **A text**: `Tr(en, es, fr)`, all three, side by side; it does not compile with one missing. The tables of names have a row (or a
  block of rows) for each language, picked with `Lang.Now`. French is typed with ordinary spaces before `! ? : ;` and in `« »`; `Lang.Gap`
  keeps lines from breaking there. The language is `Lang.Now` (0, 1, 2); a fourth: `Lang.Count`, `Tr`, the tables, a flag.
- **Somebody new** (a person, a foe): a line in `src/Cast.cs`, and the total in the `cast` test.
- **A tool**: a `Flag`, an entry in `Quest.Tools`/names/help (all languages), a picture, its use in `Field.cs` or
  `Quest.Touch`, a line in `Quest.Hint()`, and the solver. Tools 0 to 8 have their pictures in the first twelve
  cells of `Gfx.Tool` (9 to 11 are the small key, the date and the fig); from the tenth tool on (Star Iron, the
  axe, the heartwood, the wick) they are `Gfx.Tool2`, four cells at (640, 576) in `actors2.png`. The fourteenth and fifteenth (the small lamp, the tear) are `Gfx.Tool3`, four cells at (768, 576), two of them free. `Quest.Icon(i)` maps one to the other, and
  `Gfx.ToolIcon` draws either.

## Portraits

Each portrait is drawn as 48x48 art pixels and stored doubled, so it takes 96x96 in the texture. Indices 0 to 7 are
in the UI texture (Rafi, Noor, Tik, Elder, innkeeper, Yusuf, Safa, the Shade). Indices 20 to 23 are in
`actors2.png` (Ibis, Idris, Samira, Zahir).

- In dialog they are drawn at 1:1, which is 96x96 on screen, so each art pixel is 2x2.
- On the Party and Gear pages (`Scenes.cs`) the heroes have small portraits of their own since 2026-12-25: 39x39 art pixels, drawn at exactly 2 (`Gfx.MenuPortrait`; see "Pictures").

To replace the portraits with new art:
- **Same 48x48 resolution:** draw them doubled into the same places.
- **Full 96x96 detail:** put them in the same 96x96 slots and they show crisply in dialog. The menus have their own.

The portraits in `ui.png` are still the 2026-12-21 ones; the author's new art so far left them as they were.

## Pictures

All textures in `gfx/` but `map.png` are the author's own art, made outside the art scripts (archive of 2026-12-23,
files dated 2026-12-21 to 2026-12-22):

| file | what changed |
|---|---|
| `tiles.png` (1024x512) | the whole tile set: ground, water, walls, props, town and labyrinth pieces |
| `title.png` (640x360) | the title backdrop: Nurabad's palace in the dunes at dusk (also the ending's backdrop) |
| `story.png` (960x360) | all five vignette pages, redrawn in the same 3x2 grid |
| `actors.png` | the heroes' walking and action frames (Rafi, Noor, Tik) |
| `actors2.png` | the tool and key item icons, large and small, and the A-button marks |
| `ui.png` | the logo, item and talk icons, battle effects (slashes, fire, ice, sparks, rings, smoke) |
| `glow.png` | a smoother light |

Claude's additions are in the free parts of two of them: 27 tiles in the last row of `tiles.png` (woods, heartwood, a
stump, mushrooms, an anvil: `art/act2_tiles.py`) and three tool pictures in `actors2.png` (`art/act2_icons.py`).
`map.png` is made by `tools/makemap.py`, its ten marks too. All are stand-ins the author may redraw in place.

Every texture kept its size and every picture its slot, so `../engine/TileIndex.cs` and `../engine/SpriteIndex*.cs` still
match. The lights the code draws over the pictures still sit where they should: on the vignette pages the
campfire, the tower's lamp, the Lamp over Nurabad, the oil lamp's flame and the palace tower; on the ending, the
tower over the gate (`EndScene`, x 320, y 148).

**Nothing draws over them any more** (the author's wish, 2026-12-24). `make assets` only says so. The scripts in `art/` can still be run
by hand, but `art/handmade.py` sends whatever they write, pictures and index files, to `obj/art/`; to use a picture from there, copy it over.
`make map` draws the land in `map.png` again, and keeps the marks that are in it, in case the author has drawn his own. New pictures for the
oil go into the free space of the author's files by hand, with their numbers in the index files; `actors2.png` still has room along its
bottom and lower right.

**The author's round of 2026-12-25** (pictures and code are his): five menu portraits of 39x39 at (640, 480) in `actors2.png`, in the order of the hero ids (`Gfx.MenuPort`); a wider
pose for the fallen (48x36, in the place of the last two cells of a row) and, moved out of its way, the cheer, in a column at x 960 (`PronePoses` in `Pictures.cs`, for `actors.png` and
`actors2.png`); Number One's portrait in `ui.png`; the cistern's raised gate, drawn among the walkers (`Cistern.GatePicture`). Kindling still has the older pictures, and the older poses.

## The second act so far

- **The palace** (`Act2.SamiraRests`, after the Sun King falls): her watch is over; she goes to lie down in the
  lampwrights' graveyard, "if that Lamp ever gives you trouble, come and wake me".
- **Homecoming**: the ember sinks to a red glow, the stores are bare, the keepers' book has one page (KEEP IT LIT). Tik
  remembers who built the Lamp. Noor stays and sends Samira's rod back with Rafi. Flags `LampFailed`, `NoorStays`.
- **The Lampwrights' Rest** (`Graves`, off the south-east of the dunes, shut until then; no foes): four graves with a lamp
  each, lit in the order their stones tell. Samira wakes, says what a Great Lamp needs, takes her rod, and joins Rafi
  and Tik (`SamiraJoined`).
- **The wilds** (`Wilds`): out of the Red Canyon's far south-east, past the Bone Yard, behind a hedge of thorn
  (`PropKind.Fence`) that only Samira burns. Signposts lead over a bridge to Bashir's forge in the far east.
- **The Ironroot Hills** (`Hills`, north of the wilds; the author asked for a name that is not Tolkien's Iron Hills): a climb to
  the mine's door, which Samira sealed and only she opens (`MineOpen`).
- **The Ironroot Mine**: `mine`, `mine3` (the Flooded Galleries, new: two keys and two locks in a row, a hall to swim, a
  store behind two stones), `mine2` with the Iron Warden, now with a save lantern before him on Normal.
- **The axe**: "...and then the oil, which I'll tell you about when you're both sitting down." **The author likes this
  line: it stays**, and the kindling scene answers it.
- **The Whisperwood** (`Wood`, south of the Reed Sea's south-west island): eight by five glades of trees, whispers at the
  forks that always lie (`Wood.lies`), heartwood across the way (`PropKind.Tree`, cut with A). In its heart (`Heart`) the
  Old Root fights, then gives one branch (`Heartwood`).
- **Home**: Noor lays the kindling (`KindlingHome`), and Samira sends everyone on to Qamar. A save made at the old "to be continued" (the end of the wick) goes on with the oil.
- **Balance** (`-DT_BALANCE -DT_ACT2 -DT_AUTO`, and `-DT_HUMAN`, a player who takes over a second to choose). The Warden
  was so hard partly by mistake: with a Big foe's picture he got a common foe's bonus on Normal (+25/30%) and not a
  boss's (+10/12%); see `Foe.IsGuardian`. He also has less health and slams every third turn, not every second. On
  Normal, slow player, levels 15 to 17: before 44 to 57% HP left after 125 s and three vials; now about 70% after 85 s
  and none.
- **Stand-ins**: the Old Root is the Moon Serpent tinted green, the other new foes are tinted too, Bashir wears the
  guard's picture; the wood has the marsh's song, the graveyard the inn's, the hills the canyon's.

## Changed on 2026-12-24, after the author played it

- **Plates**: standing on one holds the gate up, and it falls again behind you (`Area.HoldGates`); only stones on every plate
  open it for good. Both acts. Before, one step opened it for ever.
- **The Lamp's flame** is at the tip of the spout (`Town.FlameX`, `FlameY`; the author's Lamp is a spouted oil lamp), and
  the camera goes up to show the whole Lamp while it matters (`Field.LookUp`, a scene's to set and to put back to 0). The
  ember stays there as a glow, and as a small flame once the kindling is home.
- **Things that overlap** (a palm and a lantern) no longer cut each other out: a second tile in a cell goes to `Area.Tops`
  (drawn after `Over`) or `Area.Under` (before `Deco`).
- **Samira is a ghost** (`Hero.Ghost`): high defense, weak blows, strong magic, much MP. Her defense counts only half against
  magic (`Hero.Ward`). At level 16: MP 109 (was 64), attack about 14 (was 53), defense 72 (was 40), a little less HP. Saves made
  before get the new stats when they load (`Hero.Restat`).
- **Battles** place everyone only on ground that joins on to where the party stands (`Stage.Survey` since 2026-12-30). Before, a hero could
  end up in a walled-off pocket, or past a shut gate. The test player found it in the Whisperwood.

- **Second round, the same day.** Bashir heats the star iron in the hearth, then walks round and hammers it on the **anvil**.
  The **seer** has 27 fortunes (`Story.Fortune`), one for each step of both acts, with a true hint about the next guardian;
  add one with each new part of the story (the `seer` test counts them). **Master Safa** shows what a change of class does
  to attack, magic and defense, and says that a road's own techs work only on that road.
- **Memory card**: the author could not save any more ("the card is full"). The cause was in v32cc: `fwrite` took a word of -1 for
  `EOF`, and the map page keeps 32 cells in a word, so that once 32 cells in a row were seen every save failed, and cut the save before it
  short. Fixed in v32cc `20261224-dev` (`fread` too). The `bot_saves` test saves at every door of the whole game. Besides,
  `MemoryCard.Error()` (v32csharp `20261224-dev`) tells the reasons apart, `Save` reads back what it wrote, and `Party.CardTrouble` has words for each.
- **The heartwood is cut, not given**: when the Old Root yields it lowers a bough (`Heart.Bough`, flag `RootYielded`), and the
  player swings the axe at it (`Act2.CutBranch`). Asking the tree where to cut earns some honey.
- **The Whisperwood's chests** could all be reached, but three of them are seen long before the way round to them is found. Each has a
  short cut now, through one piece of heartwood.
- **Labyrinth maps** (`../engine/Floors.cs`): in a labyrinth the map page shows that floor, as far as it was seen, with the ways out and
  on, shut doors, chests and lanterns; A goes to the whole land and back. Kept in the save (0x5145). A new labyrinth: append its
  floors to `Floors.All` and name them in `PlaceName`.

- **Third round, the same day**, while he plays the wick:
  - **French**: every text, table and name; in the title and Options the language goes round (Left goes back). The Lampwrights are
    *lampistes*, the Whisperwood is *le Bois aux Murmures*, Ironroot *Racine-de-Fer*, the House of Looms *la Maison des Métiers*, Reedhaven
    *Roselière*, a Fighter a *Guerrier*. Older saves load, in English or Spanish as they were.
  - **The cast** (`src/Cast.cs`), as at the end of Super Mario Bros. 2 (the author's idea): all of them (87 with the oil) walk on, stand with a name and a word,
    and walk off. A goes to the next, START to the credits. How long they stand depends on their words (2026-12-31, below).
  - **Credits**, as the author gave them: Matthew Haas, Creative Director, Story Editor, Play Tester; Carra, Graphics Enhancement, Gameplay
    Consultant, Play Tester, Creator of the Vircon32; and "Written in C# for v32csharp".
  - **Chapters** in every cartridge, and **the pictures are safe** (see "Pictures").
  - `tests/textcheck.py` also measures what has a place of a fixed width. It found a few English and Spanish lines that ran out of their
    window (the names and words of three of Samira's techs, one of the magician's, a hint): shortened.

- **Fourth round, the same day**: the lines about the past agree now, and carry three hints for what is to come (all decided with the author; see
  `docs/PREQUEL.md`): the lampwrights fetched the oil themselves "once" and Yunus's is the oldest stone; the jars were nearly empty before the
  Shade came; Tik's six fellows are still at their posts (`Act2.WardenFalls`).

- **Fifth round, the same day**: the author got the heartwood without a fight. The heartwood across the way before the clearing (`H` in `Heart`'s letters)
  played the branch's scene; now only the bough does (`Heart.IsBough`). The test player had walked past the Old Root the same way and said nothing:
  `bot` and `bot_saves` now fail if a guardian was never fought, and the `rootgate` scene plays the whole way in.

## The wick (`src/Qamar.cs`, 2026-12-24)

The author asked for the wick next, with a need to become a Magician, and more power-ups (the shops ran out at Homecoming).

- **The way**: the Salt (`Salt`), south of Bashir's yard, shut until `KindlingHome`; west of it **Qamar** (`QamarTown`), where it has never
  been day. Inn, shop (`Nizar`, the best gear), and Safa's sister Layl at the Other Guild. The road's whistle goes there too.
- **The story**: Halim wove the first wick, and waited for Samira, who said that she would be back in the spring. His loom never stopped. Zaynab has
  the key of the House of Looms (`MetZaynab`). The Long Veil is his waiting, not him. Samira ends it; Rafi has to spin the
  wick himself, for the dead cannot make new things. At home the ember stands up as a small flame. Then Samira asks them to
  **sit down** (the author's line is answered), and says who used to fetch the oil: the Shade. Nothing about where the oil comes from is
  settled there but that light cannot go; the next part (`src/Sea.cs`) shows it.
- **Three roads**: the House of Looms (`Loom`, `Loom2`, `VeilHall`) asks for all of Rafi's classes. A Magician's spark turns a **spool**
  (`AddSpool`), which weaves a bridge of light over a drop, for good; a Fighter cuts **knots** (`PropKind.Knot`); a Saint mends the hurt
  moth (optional, +10 HP and +4 MP for all). **Road stones** (`PropKind.Stone`) change the class. A blank in a labyrinth's letters is a drop.
- **Woven foes** (`FoeInfo.Woven`): blows do a quarter of their damage, magic all of it (`Battle.Phys`).
- **Classes** differ more, everywhere: a Fighter finds the weak spot twice as often; a Magician's Attack is a spark from afar, and he gets
  2 MP and more back after each turn; a Saint heals a quarter more. Each has a new tech at level 19.
- **Power-ups**: a sixth tier of gear (1900 rupees a piece at Nizar's; Tik's shell and Samira's shuttle lie in chests, `Loot.Gear`),
  techs at levels 19 and 20 for everybody, a Golden Date or Star Fig in each part, and what the moth gives.
- **Pictures** (`art/wick_art.py`, all stand-ins): the Veil, the moth and the loom in `actors2.png`; the people of Qamar, older ones in other
  clothes, in `actors.png` from y 704; ten tiles in `tiles.png`. Drawn only into free places. **Music**: `qamar` and `loom`, in `compose.py`.
- **Balance** (Normal, the test player): the Veil takes about two minutes and leaves 55 to 70% HP at levels 20 to 22.

## The map page

`src/Atlas.cs`. The land is one plane of 240 by 110 tiles, in which the open maps join where their ways out do. What the party
has seen is kept in cells of 2 by 2 tiles and saved; the rest is bare parchment. A star marks where the story goes
next (`Goals`, beside `Quest.Hint`) once that spot has been seen; until then a question mark stands just past the last
known ground in its direction. Small coins are errands. Up and down pick the known places and name them. Labyrinths
are not drawn there, only their ways in (the Whisperwood, being open, is); each floor has a map of its own, see `../engine/Floors.cs`.

## The oil and the ending (`src/Sea.cs`, 2026-12-24)

The author chose, from a card of questions: the oil is **wept by a sea-beast** that is calmed, not killed; the **Shade joins the party** in Tik's place;
Tik stays in **a new town**; and **the Lamp is lit**, with a new finale.

- **The Shade** sleeps by Noor's small lamp in the Deep (`Deep`, npc "shade"). With the wick at home he wakes, Samira says she is sorry, and he will not tell
  what the oil is, only show it. He travels in the lamp (`ShadeLamp`, a tool) so that the party stays three.
- **Over the white**: the Salt's east end (shut without the lamp) leads to the far shore (`Shore`) and **Marsa** (`Marsa`), a harbour whose sea left: walled,
  barricaded, inn, shop (`Daoud`, tier 7), a road stone, and the camel comes there. Three brine hounds hold its gate (pack 5, `SiegeLifted`). On the map page both
  are an inset at the top, east of nothing: the sheet has no more room in the east.
- **Number One** holds the lampwrights' stair (`Sea.TikDecides`). If it opens for the party it opens for what is below, so Tik takes the left side. `TikStays`,
  and at once the Shade steps out of his lamp and into the line (`ShadeJoined`). Later lines of Tik's elsewhere are skipped once he has stayed (the `Tik` helpers).
- **What Tik did, the Shade does**: he spreads out on the water (`Field.DrawRaft`) and goes into a cracked rock. So every old road stays open.
- **The Drowned Stair** (`DrownedStair`): **lamps to put out** (letter `D`, `Area.AddShadow`): face one, press A, and a bridge of dark holds where its light
  was, for good. A stone and plate, a key, chests. **The Black Water** (`BlackWater`): `NoLight`, the rod does nothing; islands, and the Shade as the raft.
- **The Weeper** (`Seabed`): nobody can hurt it (`FoeInfo.Calm`, `Unit.Safe`); the fight is against four **goads**, the lamps in its side. The fewer are left,
  the quieter it lies (`Battle.Goads`). It weeps one more tear by itself: `Oil`.
- **The ending** (`Sea.Home`, `Sea.Finale`; the old `Story.Finale` is gone): the Shade pours; the Lamp burns "like a lamp"; his place is right under it, where it is
  always darkest; Marsa sees a morning and Number One stops; it rains on the Salt; Samira is back in Qamar "in the spring. I didn't say which", and **sits down**;
  Tik comes home with his brother, and there is soup. Then the cast (87 now) and the credits.
- **The Shade as a hero** (id 4, row `Actor.ShadeRow`, portrait 7): quick, strong and thin. A new element, Dark. Seven techs, the last at level 24, and one each
  with Rafi (Eclipse) and Samira (Chiaroscuro). New ways: `Anim.Dark`, `Drain`, `Hush`.
- **Gear, tier 7** for everybody (2600 rupees at Daoud's; three pieces in chests). Chests before the Salt's far side still give tier 6.
- **Balance** (`-DT_BALANCE -DT_OIL -DT_AUTO`, Normal): packs leave 75 to 90% HP. The Weeper was far too hard for a person and is much gentler since 2026-12-25: see
  "The Weeper, gentler" below. **Measure a guardian with `-DT_HUMAN` (and `-DT_SLOW`), never only with the player who chooses at once.**
- **Pictures** (`art/sea_art.py`, all stand-ins, only in places that were empty; every other pixel of the author's files is as it was): the Shade's and Number One's
  rows at (0, 896) in `actors.png`; three people of Marsa with 12 cells at (640, 576); lampfish, goad and crab at (640, 720); the Weeper, 2 by 2 cells of
  192x112, at (640, 608) in `actors2.png`; two tool pictures at (768, 576); tiles 510 and 511 (**`tiles.png` is full now**); Number One's portrait at (400, 288) in `ui.png`.
- **Songs**: `marsa` and `deep` (`music/compose.py`).

## After the oil: the stairs (2026-12-24, 15:30)

- **The author was caught on the stairs** between Halim's room and the Loose Ends: a pack stood within its own reach of the arrival (78 pixels, `Field.StepFoes`), the
  battle put the party on the stairs, winning took them up again, and on the way down the pack was back. Six floors had a pack too near a door (three in the mine,
  the Loose Ends, the Whisperwood's way out to the marsh, the Black Water): all moved. Besides, a battle puts nobody on a way out (`Stage.Survey`), a way out that a
  battle ended on waits until the player has stepped off it (`Field.stay`), and nobody attacks in the first second after a door (`safe` in `Enter`).
  The `world` test now fails on a pack that is too near an arrival, and `stairs` plays his case.
- **Tik and Yunus** (the author): nobody ever told Tik. See `docs/PREQUEL.md`, "Decided". One sentence for it in Marsa.
- The prequel (`../kindling`) has its own copy of `Area`, `Battle` and `Field`, from before the oil chapter; this fix has been carried across to it.

## Battles: the fallen, and the arrows (2026-12-25)

From his tester, in both games (`Battle.cs`):

- Who was down when one battle ended (one that was fled) stood upright in the next. Everybody still walks to a place, but the fallen lie down there (`Battle.Update`); the `ko` test plays it.
- **Arrows**, all at their own size: green, whose turn it is; yellow, whom one aims at and can change; red, everybody else it reaches (all of them, if there is nothing to choose). The colors
  are the one yellow arrow of `ui.png` multiplied (`Gfx.UiTinted`, `AlsoInk`, `TurnInk`). If a hero aims at himself, only the yellow one shows. `-DDEBUGSTART -DT_ARROWS` starts a battle to see them in.

## The Weeper, gentler (2026-12-25)

The author, on Normal: "Absolutely destroyed me ... I couldn't even give phoenix ash and HP replenishers fast enough." It had been tuned with a test player who chooses at once;
with one who takes over a second (`-DT_HUMAN`), the party won one fight in four to one in two. Now all of them on Normal, and mostly 85 to 100% (65% at worst) with 2.5 seconds for each choice (`-DT_SLOW`, new);
on Hard, with `-DT_HUMAN`, 85 to 100% from level 21, about half when the party comes at level 19 in old gear. `-DT_BALANCE -DT_WEEPER -DT_AUTO -DT_NORMAL` measures it.

- **Help goes first** (`Battle.Line`, both games, every battle, Easy and Normal): an item, a healing or a guard goes before the blows that the foes have waiting. Before, orders were taken strictly
  in turn, so with five foes an ash came up to five blows late. On Hard they still wait their turn. The `line` test (Embers) checks it.
- **The goads** had a common foe's bonus on Normal and Hard, not a guardian's (`Foe.IsGuardian`; the Iron Warden's old mistake). They are also slower (speed 10 to 5), weaker (magic 58 to 44) and
  have less health (850 to 650).
- **The Weeper** acts less often (`FillGauges`), and hurts less (attack 92 to 84, magic 53 to 44).
- With the slow player, who never guards, some earlier guardians on Normal (the Moon Serpent, the Sun King, the Shade, the Long Veil) win most fights. The author got past them all on Normal, so they were left alone: ask him.

## Time played, and the archive (2026-12-25, evening)

- **Time played** (Start, Options; also at the credits): the real time, dropped frames too, on every screen of the adventure: the opening, walking, talk, battles, Start pages,
  shops, fades. `Game.Clock` counts it for a scene that is `Played`; the title, the cast and the credits are not. It goes into the save as before (`Game.PlayFrames`, no new save version).
  Before, it stood still in the pages, the shops, the opening and the fades. Time since the last save is lost with it if the console is switched off. A **chapter from the title starts at 0:00:00** (before: at the
  minutes the test player had needed), so only a New Game gives the length of the whole. Both games; the `clock` test.
- **`make archive`** keeps one archive: once the new one is written, other `../QASIRA-project-<eight digits>.zip` are removed, and nothing else.
- **The author's pictures, second round of 2026-12-25** (Embers): the Weeper, the Long Veil, the moth and the loom (`actors2.png`), lampfish, goad and crab (`actors.png`), and the wick's and the sea's
  tiles in the last rows of `tiles.png`. Not stand-ins any more; same places, same sizes.

## Where a saved game goes on (2026-12-26)

The author's tester saved, restarted, and went on somewhere else, once shut in. The save kept only the map's name, and a table in `Field.Wake` guessed the spot, by hand; the
lanterns had moved since. Wrong were: the cistern on Normal (past the bronze gate, without the key: stuck), the Serpent's Pool on Easy (inside the lantern: stuck), the Buried Palace on Normal
(ten tiles in), the Black Water on Easy (the other end of the floor). Both games, `../engine/Checkpoint.cs`:

- **The save keeps the tile somebody stood on** at the lantern or inn (`Party.Rest(area, spot)`; `Party.RestSpot`). There is no table any more. A new lantern needs nothing but `SaveLamp`.
  If something stands on that tile in a later version of a map, the nearest free one is taken.
- **Older saves** (and a chapter's start, spot -1) go to the map's own lantern: below it, or beside it. If the difficulty was changed and the map has none now: Normal's, then Easy's.
- **Nobody lies in wait** (`Checkpoint.Quiet`): foes within 130 pixels of the waking spot, with their pack, are away until the next visit. Never a guardian. (The Black Water's eels, the palace's scarabs.)
- The `rest` test, both games: at every lantern and inn, on every difficulty, at several points of the story, it rests, saves on a card, loads, and checks the spot, the room to walk, the foes, a changed difficulty and an old save.
- Older cartridges cannot read the new saves.

**Four save slots** (the author's wish, 2026-12-26; both games, `../engine/Slots.cs`):

- `SlotMenu` is one page for both uses: Continue on the title, and the inn or a lantern. In a script: `yield return SlotMenu.Save();`, then
  `if (SlotMenu.Picked < 0) yield break;`, then `Party.Save(area, SlotMenu.Picked)`. Without a card no page opens, and `Party.Save` says why.
- **Files on the card**: slot 1 is `game`, the only file until now, so an older card shows its story in slot 1; the others are `game2` to `game4`, and `last` holds
  the slot written last (the title's cursor and language). The layout of a save did not change: still 0x5147, and 0x4C02 in Kindling.
- `Slots.Now` is the slot of the story being played (-1: a new one or a chapter; its cursor starts at the first free slot). Saving in it again does not ask; any other full slot does, with No first.
- `Party.Info(slot)` reads what the page shows. It counts places from the start of the save, as `Party.Save` writes them: change both together.
- The tests `slots`, `slotpage` and `slottitle`, in both games. `bot_saves` (Kindling: `bot_es`, `bot_fr`) writes to the four in turn.

**The flicker** (2026-12-26; the author saw it on Kindling's King's Road, and found the cause; both games, `../engine/Floors.cs`): what the map page keeps of the
  floors was looked up all at once every 16 frames, which took up to 228000 of a frame's 250000 cycles in the open. The frame ended before it was drawn, and the
  treetops and the HUD were missing from it. Now `Floors.Watch`, called every frame, looks at 12 tiles a time (under 21000 cycles, on every floor of both games); `Floors.Look`, all at once,
  is only for coming into a map. The `look` test measures every floor. Average CPU hides such a thing: look at v32sim's `--frame-stats` for frames that end in `b`, or v32emu's "missed WAIT".

**No missed WAITs in saving and at doors** (the author's notes, 2026-12-27; both games): they came the moment Save was chosen, and a few when going in and out of town. Three causes:
- The page of the four slots made the whole map of every saved story, only to ask its name. The names are in `Area.TitleOf` now, and no longer in each map's `Build`.
- Saving and loading took up to five frames each. The list in `Party.Save` no longer grows as it is filled, v32cc `20261227-dev` reads and writes files in whole blocks
  (with an older one a WAIT may be missed when saving), and the rest is spread over frames.
- A new map takes 3 to 11 frames to make. It still does, in the dark between the fades, but spread over frames: `Game.Breathe()` ends the frame when little of it is left.
- **`Game.Breathe()`** belongs in every long loop that runs from `Update` (a map's `Build`, a save), never in `Draw`. What comes between two calls has to fit in 150000 cycles.
- Continue, the bell and a defeat make the map in the dark too (`Checkpoint.GoOn`), not before the fade as they did.
- The `waits` test goes through every door of the game, and saves, loads and goes on behind each; it names the place where a WAIT is missed. `slotpage` counts them on the page.

**The author's pictures of 2026-12-26** (Embers): four guardians redrawn, in `actors.png` (the Shade) and `actors2.png` (the Orrery, the Moon Serpent, the Sun King). Same places, same sizes.

## Where a battle is fought (2026-12-30)

The author's play tester, with a picture: a wall between the party, foes in a doorway, the boss's room cut off, damage numbers off the top. Before, each one took the first free spot
near a fixed place, and the camera looked at the middle, wherever that was. Measured over 11530 battles of Embers (every pack of every map, from every spot where it can begin), 2220
had a wall between two of them, 3528 had numbers under the banner, and 752 had somebody under the windows. Now 555, 0 and 0. Both games, `../engine/Stage.cs`:

- **`Stage.Set` looks for the ground first**: the nearest piece where both sides fit, with nothing between them. In a narrow place they stand closer; if need be the sides change over.
  Everybody has a tile of their own: never a way out, water, a tile past a wall, or one past a gate that a foot on a plate holds up; a doorway, or a tile under a treetop, only if there is no other.
  Big foes stand behind the small ones.
- **`Stage.Frame` places the camera** by where they stand: heads and numbers under the banner, feet over the windows. It goes past the edge of a map only if it has to.
- **The Weeper** stays where it lies. The party stood inside the wall below it; now it stands on the floor.
- It is all done in the frame that begins the battle: 150000 cycles at the most (before: over 500000 without v32opt, and a missed WAIT as some battles began, in the optimized cartridge too). Keep it cheap.
- The `places` test (`../engine/Places.cs`), both games, begins every one of those battles and fails if anybody is in a wall, off the screen or behind a window. After a change to a map, run it.
  In the woods and the narrowest corridors a corner may still stand between two of them.

## Micro freezes in battles (2026-12-30)

A play tester caught it on video in the Orrery's battle: the menus vanish for some frames, and the music stalls. It was the garbage collector, as the
author guessed. The game collects at each fade, but a long battle has none: with a list open some 120 words of text a frame become garbage, and after
about 7500 frames (two minutes) a quarter of the heap is full of it. The collector then swept all of it at once, some 17 frames, in the middle of drawing (at the
text of the HP: that is why half the window was there). Fixed in the tool, v32csharp `20261230-dev`: it marks at once (30% of a frame) and sweeps little by little.
The code of the games is the same; **build them with that version**. The `pause` scene of both games stays in a battle with the menu open until the collector
has come, and fails if a WAIT is missed (`Waits.Watch`); with the older v32csharp it fails.

## The ending, after the author played it to the end (2026-12-31)

- **The crash after the cast** (DivideByZeroException): when the last two guardians had walked off, `CastScene.Update` moved `first` past the end of the act, and `Draw`,
  which goes on while the screen gets dark, divided by the number of those left on stage: 0. Only START, which leaves in the middle, got past it. The `cast` test
  stopped one step before; now it goes on until the credits are on the screen.
- **The spark and packs**: X at an ordinary pack begins a battle, with the first move, on every difficulty (the author, 2027-01-01; for a day it did so on Easy only, which left
  packs impervious to sparks). Never with a guardian or his escort: there the spark goes out in a puff of smoke (`Field.StartFight`, `fromRod`). Zahir counts as a pack (a play
  tester's wish, the same day: he stands in the open, with no door and no talk before his battle). Lone beasts take
  its harm as before. Tests: `boss_gates`, `boss_rod`, `boss_rod_packs`; in Kindling, `rod_packs`.
- **Who wrote it** (both games, the author's wish, 2027-01-01): the lampwrights' tablets and notes ended in an initial inside the quotation marks (`... Y."`), which somebody who has not
  played Kindling can take for a word: Y and O are words in Spanish, and Y sounds like "why". The name now stands under the quotation, on a line of its own, `\n-Y.`, which
  `Dialog.Draw` shows in bold gold, as names are (`Dialog.Signature`: a line that begins with a dash and a capital). Write new ones so.
- **The ending's scenes** (`Sea.Finale`) were joined by a door's quick fade. Between two of them there is now a page (`Sea.Between`, `Interlude` in `Vignette.cs`; `Field.Curtain`): one of the
  opening's pictures, with what happened in the meantime, between slow fades (`Game.Slow`; every other fade is as fast as it was). One song goes on
  through all of it (`Field.OneSong`). The scene in the square begins at the Lamp, Samira comes into Qamar on foot, and the feast has a last line. The words are Claude's draft.
- **The cast** stands for as long as its words take to read (20 letters a second, and some time to look at each: `CastScene.Settle`, `Look`, `Letter`): 4 minutes 40 in English if nobody presses anything. The
  screen goes dark between two groups. A pool of light stands behind everybody: dark hair and dark cloaks were lost against the night.
- **The Crocodile's face**: the author's picture is clear where the green of the snout, arms and legs should be, which the marsh hides. The picture is as it was; the green is in four
  cells of its own, (320, 272) in `actors2.png`, drawn under him everywhere (`Gfx.CrocFill`, `art/croc_fill.py`). If the author paints the holes, those cells can go.
- **The Salt** is bright: no more blue tint, and light added to the ground before anybody is drawn on it (`Area.Glare`, `GlareEast`: more towards the east; `Field.Shine`), with grains that glint. On the way over the
  white there is no ground and no sky at all (`Field.White`) until Rafi sees the wall. `-DT_SEA -DT_SHORE` starts there.
- From the author, the same day: a portrait for Marsa's innkeeper (`Gfx.MarsaKeeperPortrait`, (400, 192) in `ui.png`).

## One engine (2026-12-31)

Step 4 of "Sharing the engine" (the repository's `README.md`, which has the table of the halves). `Scenes`, `Floors`, `Field`, `Area`, `Battle`, `People`, `Vignette`
and `Party` were in each game's `src/` and are now in `../engine/`, once; what belongs to a game is in `src/Heroes.cs`, `Fights.cs`, `Walks.cs`, `Folk.cs`, `Lands.cs` and
`Opening.cs`. Neither game was meant to play differently, and the saves are the same.

- **Differences that are choices** stayed, each in its game's half: the battle songs, who gets a class's gifts (`Hero.Sparks`, `Fierce`, `Kind`).
- **What Kindling got from Embers**, because it was only a newer version of the same thing: a cut at a guardian lets it speak first where the map has words for it; long whispers keep clear of the
  screen's edges; the list of chapters looks as Embers' does and remembers where it stood. Unused in Kindling so far: the foe that nobody can hurt (`FoeInfo.Calm`), the dark techs, `Lamp.Shadow`.
- **A new thing for one game only** goes in that game's half. If the engine has to ask for it, the other game needs the member too, if only to answer "no".
- `tests/textcheck.py` reads both halves (`source("Party.cs", "Heroes.cs")`).

- **Number One's scene in Marsa** (`Sea.TikDecides`; the author met it on 2026-12-31) also began on the harbour's floor, south of the walls round the stair: `Marsa.Step` asked how
  far south the party stood, and not whether it was past the walls. Fixed; test `sea_behind`.

## The expansion the author wanted (all done)

Story (the author's idea, to be shaped further with them):

1. **Opening vignette** (done 2026-12-21, `src/Opening.cs`), before the first scene: the story of the lamps of Qasira, told in a few illustrated screens.
2. Once the embers are recovered, the lamps still can't be lit. The embers were away from their lamps too long, and
   tending the Shade's needs used up the supplies, so new wick, kindling and oil are needed. The darkness goes on,
   creatures grow bolder, and villages put up defenses.
3. **Kindling** comes from a mystical wood. It can only be cut with an axe forged by a master blacksmith who lives in
   the wilds.
4. **Wick** is woven from a plant grown in a distant town.
5. **Party changes:** Noor stays in Nurabad to keep the embers alive with her training. Later, Tik stays to defend a
   town. New companions join, possibly Samira or someone like her.
6. **Three more labyrinths.** (Done: the mine, the Whisperwood, the House of Looms.)
7. **The oil** (the author's idea, 2026-12-23, still a way off): it takes the help of the Shade, the first act's last foe, who
   becomes an ally of sorts. It may be the oil of a plant guarded by some mythical creature, or of the creature
   itself; not a dragon. Decided on 2026-12-24: what the Shade fetched nine hundred years ago was running out anyway, so there is no time to
   lose; and **number one**, the oldest of Tik's six fellows, is still at
   its post in the town where Tik stays, alone for nine hundred years: his reason to stay.

8. **Room for a prequel** (the author's idea, 2026-12-24; he may or may not make it): Samira and Tik, nine hundred years ago, as the Lampwrights
   set all this up. Each game must stand on its own, and QASIRA must say nothing that a prequel would have to contradict. The rules, what is
   settled, what stays open, lines that disagree today and ideas are in `docs/PREQUEL.md` (in the claude.ai project: `qasira/PREQUEL.md`).
   **Read it before writing any line about the past.**

All of it is in the game now, items 1 to 7; item 8 is kept to in every line.

## The author's notes on the last chapter (2026-12-31, evening)

- **Missed WAITs, once more** (he counted 6 from the last chapter's start to the Weeper, 15 by the credits; random play, 9000 frames each from four chapters, missed over 80, and none
  now but the one of the start-up). Three causes: the collection behind every fade swept all the garbage at once, up to seven frames (`v32.GCIdle` in v32csharp `20261231-dev` stops when the
  frame is nearly over and is called again in the next: `Game.StepFade`); opening the map page (`Atlas.Open`, `Floors.Open`); beginning a chapter from the title (`Chapters.Apply`, `Atlas.Reveal`).
  The `waits` test opens the map page behind every door too, and begins every chapter. An older v32csharp still builds the games, and misses WAITs at doors.
- **The Salt** has a white haze (`Area.Haze`, `HazeEast`, `HazeClear`; `Field.DrawHaze`) that hides what is far from the party, denser to the east. With the Shade's lamp the clearing is
  wider: they know the way. A third as dense in battle. The far shore has it too, less with every step west.
- **Yusuf and Samira**: with her in the party she answers "Dead customers never buy anything", once (`Flag.YusufTold`; test `yusuf`). Her words are the author's, Yusuf's reply is Claude's.
- **Credits**: "Programming and Debugging", "Spanish Dialog Enhancement", and "the Vircon32 fantasy console" spelled out (that one in Kindling too).
- **The cast**: the Weeper is the last creature *of* the sea, not the last of the sea.

## Where to start next

1. Kindling could take his new pictures of 2026-12-25 over (the fallen pose, for Tik and the townspeople): ask him.
2. His own pictures for the stand-ins, if he wants them.
3. Perhaps darker maps as the second act goes on: only Marsa has barricades, and no map gets darker yet.
4. The unchecked items below.

## Not yet checked by a person

- The newest music has not been listened to.
- `make packrom` has not been tried.
- Everything has run only in v32sim, not the real emulator. Keyboard play has not been tried on a real v32kbd.
- The Spanish and the French have been read only by Claude, including the vignette's, the cast's and the credits'.
- The cast's words about everybody are Claude's draft, for the author to shape.
- On Hard, the rod costs 1 MP a shot. Nothing has played Hard to the end.
- The second act as it is now has been played only by the test player and in Claude's screenshots, in v32sim. Its English
  and Spanish are Claude's draft.
- Qamar, the House of Looms and the Long Veil have been played only by the test player. Whether the Veil lasts too long for a person is open.
- The oil chapter and the ending have been played only by the test player and seen in Claude's screenshots. Its texts, in all three languages, are Claude's draft.
- The songs `qamar`, `loom`, `marsa` and `deep` have not been listened to, only checked (lint, levels, lengths).
- The new tiles, tool pictures and map marks are stand-ins, and the new foes are tinted copies.
