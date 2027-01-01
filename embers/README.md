# Embers of Qasira

**[Play it in your browser](https://wedge1020.github.io/QASIRA/embers/)**, with nothing to install.

An action RPG for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with
v32csharp, v32cc, v32opt and v32as. In the land of Qasira every village keeps one ember of the Great Lamp
of Nurabad, and tonight something made of smoke has stolen them all. Rafi, the lamp-mage Noor and Tik,
a clockwork tortoise, go to fetch them back: through the dunes, the Red Canyon and its star tower, the
Reed Sea and its shrine, and the buried palace of a king who sent the evening away.

And when the ember is home, the Lamp will not take it: the second act looks for what a Great Lamp
burns, with a ghost who built it, and in the end with the smoke itself.

Four towns, eight open regions, nine dungeons, nine bosses. A test player that never stops to look at
anything needs about 114 minutes from the title to the ending. In English, Spanish and French, in three
difficulty levels; both can be changed at any time (Start, Options). A new game opens with the story of
the lamps of Qasira, told in five pictures ([one of them](docs/screenshots/vignette.png)): A turns the page,
Start skips it. After the ending everybody in the game, foes and all, comes on to take a bow, each with a name and a word
about them; then the credits.

| | |
|---|---|
| ![The title screen](docs/screenshots/title.png) | ![The Elder asks for that sabre](docs/screenshots/town.png) |
| The walled town of Nurabad, its Great Lamp dark | The town square, that evening: people, portraits, a story |
| ![Tik carries the party over the Reed Sea](docs/screenshots/marsh.png) | ![Noor casts Frost Ring on the bandit chief](docs/screenshots/battle.png) |
| With the right tool Tik is a boat | Battles start where you stand; time waits while you read a list |
| ![The Orrery turns its Great Wheel](docs/screenshots/orrery.png) | ![Rafi strikes the Moon Serpent](docs/screenshots/serpent.png) |
| The Orrery, at the top of the star tower: one of the three guardians | The Moon Serpent, in its pool under the Reed Sea's shrine |
| ![The Sun King raises the Staff of Noon](docs/screenshots/sunking.png) | ![The Shade, in the fire of Noor's Phoenix](docs/screenshots/boss.png) |
| The king who sent the evening away | And the thing made of smoke |
| ![Rafi, Tik and Samira in the Whisperwood](docs/screenshots/wood.png) | ![The moon plaza of Qamar](docs/screenshots/qamar.png) |
| The second act: the Whisperwood, where the whispers always lie | Qamar, the town of weavers, where it has always been night |
| ![Samira burns the Long Veil](docs/screenshots/veil.png) | ![Yusuf asks before he replaces a sabre](docs/screenshots/shop.png) |
| The Long Veil, in the House of Looms | The shop says what gear changes, and asks first |
| ![Rafi takes his bow](docs/screenshots/cast.png) | ![Yusuf, in French](docs/screenshots/french.png) |
| The cast, after the ending | In French |

## How it plays

| | field | battle |
|---|---|---|
| D-pad | walk | choose |
| A | talk, open, cut with the sabre | confirm |
| B | run | back |
| X | a spark from the rod (also lights braziers) | |
| Y | the map | |
| Start | the party, its gear, its bag (what each item does), its tools and what to do next, its techs, the map, the options | |
| Right or R | | pass the turn to the next friend who is ready |

**By keyboard.** A v32kbd, the keyboard adapter of the v32io project, plugged into gamepad port 3 works as a
second pad: the pad on port 1 keeps working, and both can be used at once. The keys are also listed, in the language being played,
on the Options page (Start, Options), as long as the keyboard is plugged in; without one the page does not mention it.

| pad | keys | |
|---|---|---|
| D-pad | arrow keys, or W A S D | walk, choose |
| A | Z, J, Space, Enter | talk, open, sabre; confirm |
| B | X, K, Shift, Backspace | run; back |
| X | C, L | a spark from the rod |
| Start | Esc, P | the pause menu |
| R | E, Tab | pass the turn to the next friend |
| Y | V, I | the map |
| L | Q | (not used yet) |

In v32sim: `v32sim --v32kbd=2 --kbd-input=stdin bin/EMBERSofQASIRA.v32` (v32sim counts the ports from 0), or `kbd attach 2` at its
prompt. The keyboard is read in `../engine/Keys.cs`, which turns its keys into the pad's buttons for `In` and `Pad`.

- **Lone beasts** are fought in real time, with sabre and rod.
- **Packs** start a battle on the spot, without another screen. Gauges fill in real time, but wait
  while you read a list or pick a target. Strike a pack first and the party's gauges start full.
- **Tools** open the land: the Ram's Head breaks cracked rock, the Cork Keel floats the party over water, the
  Sun Lens makes the rod's spark burn thorns and wake crystals. In the dungeons there are small keys, stones to
  push onto plates and fires to light in the right order. A foot on a plate holds its gate up only while it stays
  there; a stone keeps it open. A stone stuck in a corner is back after one leaves the room.
- **The map** shows only the land the party has seen. A star marks where the story goes next; a question mark, just past
  the last known ground, says which way to look for it.
- **Defeat** costs some rupees (a quarter in Easy, a third in Normal, half in Hard): the party wakes at the inn, or at
  the lantern where it last rested. In the field, a Dew Vial in the bag saves Rafi by itself.
- **Difficulty**: Easy is for the story: a new level heals the one who gains it, and a friend who fell gets up after a
  battle won. In Normal and Hard a new level only adds to the maximum, the damage stays, and a friend who fell stays
  down until Phoenix Ash (in battle or from the bag) or a rest; Rafi, who walks in front, gets up with 1 HP. In Normal foes hit harder and last longer, the rod's sparks cost a point of
  MP every ten shots (every hundred in Easy), and there is one lantern at the start of each dungeon. In Hard foes are
  stronger still, time does not wait, every spark costs a point, and only the inns save.
- **Techs** reach by position: one foe, a circle, a line, or all. **Dual techs** (green in the list) need
  both friends ready.
- The **guild** lets Rafi change class as often as he likes: Fighter, Magician or Saint.
  A Fighter hits hardest and finds the weak spot most often, a Magician throws sparks and gets MP back each turn, a Saint heals
  best and takes the least harm. Each road has techs of its own. You will need all three.
- Y shows the map: of the whole land or, in a labyrinth, of the floor you are on (A switches between them).
- Save at the inn, or at the floating lanterns (these heal too). A memory card is needed; when a save fails, the game says why.
  There are four slots; writing over another story asks first. Continue, on the title, shows all four.

What comes next, and how the code is laid out for it: [docs/HANDOFF.md](docs/HANDOFF.md).

## Building

`make` builds the cartridge, `bin/EMBERSofQASIRA.v32`. It needs v32csharp (20261231-dev or later: an older one misses WAITs at doors, and one from before 20261230-dev freezes battles for a quarter of a second now and then), v32cc (20261227-dev or later), v32opt (20261219-dev or later), v32as
and python3, in `PATH` or in folders beside the repository (`../../v32csharp/bin/v32csharp` from here).

The build is optimized (`-O3`) unless you say otherwise, and says so:

```
v32opt -O3: /usr/local/bin/v32opt (20261219-dev), this takes some seconds...
v32opt -O3: 96235 instructions and 5375 calls before, 92348 and 4955 after
```

Do not look for it in the size of the cartridge: that is 88% pictures, and the program shrinks by about 1%. The gain is in
speed (see "What it costs"). `make OPT=` builds without v32opt, `make OPT=-O2` with less of it; a change of options or tools
builds again by itself. `make tools` lists the tools a build would use, with their versions.

| | |
|---|---|
| `make map` | draws the map page's picture again, after an open map was changed |
| `make packrom` | packs with the stock packrom and MEDIAtoVIRCON instead of `../shared/pack.py` |
| `make check` | plays test scenes in v32sim; `SCENES="talk fall"` picks some, `SCENES="world bot"` proves that the game can be finished |
| `make wav` | renders the songs |
| `make music` | writes the music again. (The pictures in `gfx/` are drawn by hand: no rule draws them.) |
| `make archive` | zips the whole repository, both games |

### Starting later in the story

**Chapters**, between Continue and the language on the title screen, is for whoever only wants to sample the game. It is hidden until a certain
old code, the one that thirty lives made famous, is entered there on the pad; a fanfare says that it worked, and it stays until the console is turned off. Pick a chapter, then the
difficulty, and the game starts there with what the story would have given the party by then: who has joined, their
levels and gear, gold and items, the tools, the story so far (who was met, which seals are set), and the maps already
played through, with their chests opened and their locks and gates open. The last chapters take a few seconds to set
up, with the screen dark.

| chapter | where it starts | level |
|---|---|---|
| The dunes | the road out of Nurabad, the opening seen | 1 |
| The cistern | inside the cistern's gate, Zahir beaten | 5 |
| The Red Canyon | the canyon's west edge, with Tik and the Ram's Head | 8 |
| The Reed Sea | its east shore, the Star Seal won | 11 |
| The buried palace | the west of the dunes, the Moon Seal won | 13 |
| The great door | before it, the Sun Seal won | 14 |
| The deep | past the open door | 14 |
| The Shade | before the last battle | 15 |
| Homecoming | Nurabad, the Shade beaten: where the story goes on | 15 |
| The Lampwrights' Rest | the road out of Nurabad, Rafi and Tik alone | 15 |
| The wilds | the road in from the Red Canyon, Samira awake | 16 |
| The Ironroot Mine | inside the mine, the smith met and the door open | 17 |
| The Whisperwood | the Reed Sea's south-west island, the axe in hand | 18 |
| The heart of the wood | the last stretch before the oldest tree | 19 |
| The Salt | the way to Qamar, the kindling at home | 19 |
| The House of Looms | inside, with the key | 20 |
| Halim's room | before the Long Veil | 22 |
| An old acquaintance | the Shade's room, the wick at home | 22 |
| Over the white | the east end of the Salt, the Shade in his lamp | 22 |
| The Drowned Stair | under Marsa, the Shade in Tik's place | 23 |
| The bed of the sea | before the Weeper | 25 |

The chapters are a table in `src/Chapters.cs`: each one lists only what is
new since the one before it, so a new part of the story is a new line. `make check` tries every chapter (scenes
`chapters`, `menu` and `monkey_ch1` to `monkey_ch20`); `SCENES="bot_ch5"` has the test player finish the game from
chapter 5, and so on for 1 to 20.

### The second act

It follows straight on from the first (`src/Act2.cs`, `src/Qamar.cs`, `src/Sea.cs`), and goes on to the ending of the game; a
save made at the old "to be continued" goes on from there. What happens in it, and where, is in [docs/HANDOFF.md](docs/HANDOFF.md).

Saves are version `0x5146` from this version on: five heroes, 40 maps, 160 flags. Older ones (`0x5145`, `0x5144`, `0x5143`, `0x5142`,
`0x5141`) still load. A card from before the four slots (2026-12-26) shows its story in slot 1.

What the maps before a chapter have opened (chests, locks, gates) is worked out ahead of time by
`tools/chapterwalks.sh` into `src/ChapterWalks.cs`, so a chapter starts at once. Run it again after changing a map,
a chest, a lock or a chapter: the `chapters` test says when it is needed.

## The files

What is in `../engine` and `../shared` belongs to both games of this repository: a change there is a change to both. Where two files stand
together below, they are two halves of the same classes: see "Sharing the engine" in [the README above](../README.md).

| | |
|---|---|
| `src/Main.cs`, `../engine/Game.cs` | the cartridge lines; the frame loop, fades |
| `src/Pictures.cs` | the pictures only this game has, for `../engine/Gfx.cs` |
| `../engine/Area.cs`, `src/Lands.cs` | maps: ground, things on it, what can be pushed, broken, burnt and opened; maps drawn with letters; the list of this game's maps |
| `src/Maps.cs`, `src/World.cs` | the places: the town, the dunes and the cistern; the regions past them |
| `../engine/Field.cs`, `src/Walks.cs` | walking, action fights, drawing |
| `../engine/People.cs`, `src/Folk.cs` | heroes, townspeople, foes |
| `../engine/Battle.cs`, `src/Fights.cs` | gauges, commands, techs, the foes' ways |
| `src/Story.cs`, `src/Quest.cs` | every scene and conversation; the seals, the tools |
| `../engine/Party.cs`, `src/Heroes.cs` | levels, items, the save file; this game's heroes, techs, gear and flags |
| `../engine/Lang.cs` | the three languages: `Tr("The gate", "La puerta", "La porte")`, each text beside its translations |
| `../engine/Dialog.cs`, `../engine/Scenes.cs`, `../engine/Gfx.cs` | windows; title, menus, shop, ending; drawing |
| `../engine/Vignette.cs`, `src/Opening.cs` | the opening vignette, its text in every language; its pictures are `art/vignette.py` |
| `src/Cast.cs` | the cast, which takes its bow after the ending: who comes on, and a word about each |
| `src/Credits.cs` | the end credits, a line each in every language |
| `../engine/Keys.cs` | the v32kbd keyboard on gamepad port 3: its keys as the pad's buttons, and the list of keys for Options |
| `src/Debug.cs`, `src/Bot.cs` | test scenes, and a player that finishes the game with the pad; not in the normal cartridge |
| `src/Chapters.cs` | the chapters on the title, and the solver that walks the maps (the world test uses it too) |
| `src/Atlas.cs`, `../engine/Floors.cs` | the map page: the land, and the floors of the labyrinths |
| `src/Sea.cs` | the oil: the far side of the Salt, Marsa, what is under it, and the ending |
| `src/Qamar.cs` | the wick: the Salt, Qamar and the House of Looms |
| `src/Act2.cs` | the second act: the graveyard, the wilds and Bashir, the Ironroot Hills and Mine, the Whisperwood |
| `art/`, `music/` | the programs that drew the first `gfx/`, and the one that writes `music/qasira.tone` (see [music/README.md](music/README.md)). The pictures in `gfx/` are the author's own now: whoever runs a script of `art/` finds its pictures in `obj/art/`, and `gfx/` stays as it is (`art/handmade.py`) |
| `tools/`, `tests/` | the cartridge packer, the song previewer, the script that runs v32opt and reports; the test player |
| `docs/ASSETS.md` | what the pictures had to be |

**Scripts are iterators.** A conversation, a cutscene and each battle action is an `IEnumerator<int>`
method that yields how many frames to wait, or `Wait.Talk`, `Wait.Walk`, `Wait.Fade`:

```csharp
elder.Show(0);
yield return 40;
yield return Elder("You did it!", "¡Lo habéis logrado!", "Vous avez réussi !");
```

## What it costs

Measured in v32sim, built with `-O3` (the default). A frame has 250000 cycles; these are averages over a scene,
entering it included.

| | |
|---|---|
| town, dunes | 7 to 8% of a frame |
| the canyon, the reed village | 12 to 15% |
| a battle with a guardian | 10% |
| a garbage collection at a fade, by map | 87000 to 104000 cycles (35 to 42% of a frame) |
| one that comes by itself, in a battle | 60% of one frame at most, the battle included |
| program | 1963 KB |
| music and effects | 25 KB of waves; the notes are in the program |
| textures | 12.2 MB |

v32opt saves about a sixth of the cycles in town and more than a fifth in the last battle.

- **Long work** (making a map, saving) is spread over frames with `Game.Breathe`, so that no WAIT is missed; the `waits` test checks it.
- **Garbage collection**: the game allocates freely and collects at each fade (`v32.GCIdle` in `../engine/Game.cs`). In a long battle one comes by itself; v32csharp
  20261230-dev spreads it over the frames, and the `pause` test checks that no WAIT is missed.
- **Exceptions** are for saved games (`SaveException`: no card, a full or damaged one), which become a message. Any
  other exception stops the game and names itself.

## Credits

| | |
|---|---|
| Creative Director | Matthew Haas |
| Story Editor | Matthew Haas |
| Graphics Enhancement | Carra |
| Gameplay Consultant | Carra |
| Play Testers | Matthew Haas, Carra |
| Creator of the Vircon32 | Carra |

Written in C# for v32csharp. The town's music is "dream" from Hullabahue, unchanged. Everything else was made for this game.

## License

BSD 3-Clause: see [LICENSE](../LICENSE).
