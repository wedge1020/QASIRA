# Embers of Qasira

An action RPG for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with
v32cs, v32cc, v32opt and v32as. In the land of Qasira every village keeps one ember of the Great Lamp
of Nurabad, and tonight something made of smoke has stolen them all. Rafi, the lamp-mage Noor and Tik,
a clockwork tortoise, go to fetch them back: through the dunes, the Red Canyon and its star tower, the
Reed Sea and its shrine, and the buried palace of a king who sent the evening away.

Two towns, three open regions, five dungeons, five bosses. A test player that never stops to look at
anything needs about 50 minutes from the title to the ending. In English and Spanish, in three
difficulty levels; both can be changed at any time (Start, Options). A new game opens with the story of
the lamps of Qasira, told in five pictures ([one of them](docs/screenshots/vignette.png)): A turns the page,
Start skips it.

| | |
|---|---|
| ![The title screen](docs/screenshots/title.png) | ![Noor says what came in the night](docs/screenshots/town.png) |
| The walled town of Nurabad, its Great Lamp dark | The town square: people, portraits, a story |
| ![Tik carries the party over the Reed Sea](docs/screenshots/marsh.png) | ![The Orrery attacks](docs/screenshots/orrery.png) |
| With the right tool Tik is a boat | One of the three guardians |
| ![Choosing a tech against the bandits](docs/screenshots/battle.png) | ![Yusuf asks before he replaces a sabre](docs/screenshots/shop.png) |
| Battles start where you stand; time waits while you read a list | The shop says what gear changes, and asks first |

## How it plays

| | field | battle |
|---|---|---|
| D-pad | walk | choose |
| A | talk, open, cut with the sabre | confirm |
| B | run | back |
| X | a spark from the rod (also lights braziers) | |
| Start | the party, its gear, its bag (what each item does), its tools and what to do next, its techs, the options | |
| Right or R | | pass the turn to the next friend who is ready |

**By keyboard.** A v32kbd, the keyboard adapter of the v32io project, plugged into gamepad port 3 works as a
second pad: the pad on port 1 keeps working, and both can be used at once. The keys are also listed, in English or Spanish,
on the Options page (Start, Options), which says whether a keyboard was found.

| pad | keys | |
|---|---|---|
| D-pad | arrow keys, or W A S D | walk, choose |
| A | Z, J, Space, Enter | talk, open, sabre; confirm |
| B | X, K, Shift, Backspace | run; back |
| X | C, L | a spark from the rod |
| Start | Esc, P | the pause menu |
| R | E, Tab | pass the turn to the next friend |
| Y, L | V or I; Q | (not used yet) |

In v32sim: `v32sim --v32kbd=2 --kbd-input=stdin bin/QASIRA.v32` (v32sim counts the ports from 0), or `kbd attach 2` at its
prompt. The keyboard is read in `src/Keys.cs`, which turns its keys into the pad's buttons for `In` and `Pad`.

- **Lone beasts** are fought in real time, with sabre and rod.
- **Packs** start a battle on the spot, without another screen. Gauges fill in real time, but wait
  while you read a list or pick a target. Strike a pack first and the party's gauges start full.
- **Tools** open the land: the Ram's Head breaks cracked rock, the Cork Keel floats the party over water, the
  Sun Lens makes the rod's spark burn thorns and wake crystals. In the dungeons there are small keys, stones to
  push onto plates and fires to light in the right order. A stone stuck in a corner is back after one leaves the room.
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
- Save at the inn, or at the floating lanterns (these heal too). A memory card is needed.

What comes next, and how the code is laid out for it: [docs/HANDOFF.md](docs/HANDOFF.md).

## Building

`make` builds the cartridge, `bin/QASIRA.v32`. It needs v32cs, v32cc, v32opt (all three 20261219-dev or later), v32as
and python3, in `PATH` or in folders beside this one (`../v32cs/bin/v32cs`).

The build is optimized (`-O3`) unless you say otherwise, and says so:

```
v32opt -O3: /usr/local/bin/v32opt (20261219-dev), this takes some seconds...
v32opt -O3: 96235 instructions and 5375 calls before, 92348 and 4955 after
```

Do not look for it in the size of the cartridge: that is 92% pictures, and the program shrinks by about 1%. The gain is in
speed (see "What it costs"). `make OPT=` builds without v32opt, `make OPT=-O2` with less of it; a change of options or tools
builds again by itself. `make tools` lists the tools a build would use, with their versions.

| | |
|---|---|
| `make CHAPTERS=1` | the same cartridge with **Chapters** on the title: start later in the story (see below) |
| `make ACT2=1` | the same cartridge with the new act as far as it goes: after the Shade the Lamp will not take the ember (see below); with `CHAPTERS=1` too, two more chapters |
| `make packrom` | packs with the stock packrom and MEDIAtoVIRCON instead of `tools/pack.py` |
| `make check` | plays test scenes in v32sim; `SCENES="talk fall"` picks some, `SCENES="world bot"` proves that the game can be finished |
| `make wav` | renders the songs |
| `make assets` | draws the pictures and writes the music again |
| `make archive` | zips the project to `../QASIRA-project-YYYYMMDD.zip` |

### Starting later in the story

`make CHAPTERS=1` puts **Chapters** between Continue and the language on the title screen. Pick a chapter, then the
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
| The wilds (`ACT2=1`) | the road in from Nurabad, Samira in Noor's place | 16 |
| The Ironroot Mine (`ACT2=1`) | inside the mine, the smith met and his forge lit | 17 |

The normal cartridge has none of this. The chapters are a table in `src/Chapters.cs`: each one lists only what is
new since the one before it, so a new part of the story is a new line. `make check` tries every chapter (scenes
`chapters`, `menu` and `monkey_ch1` to `monkey_ch8`); `SCENES="bot_ch5"` has the test player finish the game from
chapter 5, and so on for 1 to 8.

### The new act

`make ACT2=1` builds the game with the new act as far as it goes (`src/Act2.cs`). At Homecoming the ember will not
take: it was away from its lamp too long, the old wick has gone to ash, and Nurabad's stores of wick and oil are
used up. Samira, the lampwright from the buried palace, comes to the square and says what a Great Lamp needs: wick
of lampflax from Qamar, kindling of heartwood from the Whisperwood, and oil. Noor stays to keep the ember alive in
the bowl and gives Samira her rod back; Samira joins in her place. The east road out of Nurabad leads to the wilds,
where Bashir the smith can forge an axe of star iron for the heartwood, once the party brings the iron up from the
two floors of the Ironroot Mine and past the Iron Warden. With the axe the act stops, for now, at "to be
continued". The normal cartridge ends as before.

Saves are version `0x5143` from this version on, in both cartridges: four heroes (Samira is the fourth), 128 flags
(the new act's from 96), 16 maps. Saves of `0x5142` and `0x5141` still load. `make check` plays the new act too
(scenes `act2_world`, `act2_chapters`, `act2_home`, `act2_save`, `act2_forge`, `act2_bot`, `monkey_WILDS`, `monkey_MINE`,
`monkey_MINE2`, `spanish_WILDS`).

What the maps before a chapter have opened (chests, locks, gates) is worked out ahead of time by
`tools/chapterwalks.sh` into `src/ChapterWalks.cs`, so a chapter starts at once. Run it again after changing a map,
a chest, a lock or a chapter: the `chapters` test says when it is needed. It builds with `-DACT2`, so the table also
has the new act's chapters, which come last.

## The files

| | |
|---|---|
| `src/Main.cs` | cartridge lines, the frame loop, fades |
| `src/Area.cs` | maps: ground, things on it, what can be pushed, broken, burnt and opened; maps drawn with letters |
| `src/Maps.cs`, `src/World.cs` | the places: the town, the dunes and the cistern; the regions past them |
| `src/Field.cs`, `src/People.cs` | walking, action fights, drawing; heroes, townspeople, foes |
| `src/Battle.cs` | gauges, commands, techs, the foes' ways |
| `src/Story.cs`, `src/Quest.cs` | every scene and conversation; the seals, the tools |
| `src/Party.cs` | heroes, techs, items, the save file |
| `src/Lang.cs` | the two languages: `Tr("The gate", "La puerta")`, each text beside its translation |
| `src/Dialog.cs`, `src/Scenes.cs`, `src/Gfx.cs` | windows; title, menus, shop, ending; drawing |
| `src/Vignette.cs` | the opening vignette, its text in both languages; its pictures are `art/vignette.py` |
| `src/Credits.cs` | the end credits, a line each in English and in Spanish |
| `src/Keys.cs` | the v32kbd keyboard on gamepad port 3: its keys as the pad's buttons, and the list of keys for Options |
| `src/Debug.cs`, `src/Bot.cs` | test scenes, and a player that finishes the game with the pad; not in the normal cartridge |
| `src/Chapters.cs` | the chapters (`make CHAPTERS=1`), and the solver that walks the maps (the world test uses it too) |
| `src/Act2.cs` | the new act (`make ACT2=1`): Homecoming as it goes now, Nurabad meanwhile, the wilds and Bashir, the Ironroot Mine |
| `art/`, `music/` | the programs that drew `gfx/` and write `music/qasira.tone` (see [music/README.md](music/README.md)); the pictures in `gfx/` are now the author's own, and `make assets` would put the drawn ones back. `art/act2_icons.py` draws two stand-in tool pictures into the author's `gfx/actors2.png` |
| `tools/`, `tests/` | the cartridge packer, the song previewer, the script that runs v32opt and reports; the test player |
| `docs/ASSETS.md` | what the pictures had to be |

**Scripts are iterators.** A conversation, a cutscene and each battle action is an `IEnumerator<int>`
method that yields how many frames to wait, or `Wait.Talk`, `Wait.Walk`, `Wait.Fade`:

```csharp
elder.Show(0);
yield return 40;
yield return Elder("You did it!", "¡Lo habéis logrado!");
```

## What it costs

Measured in v32sim, built with `-O3` (the default). A frame has 250000 cycles; these are averages over a scene,
entering it included.

| | |
|---|---|
| town, dunes | 7 to 8% of a frame |
| the canyon, the reed village | 12 to 15% |
| a battle with a guardian | 10% |
| a garbage collection, dunes loaded | 39800 cycles (16% of a frame, under 3 ms) |
| program | 962 KB |
| music and effects | 25 KB of waves; the notes are in the program |
| textures | 12.2 MB |

v32opt saves about a sixth of the cycles in town and more than a fifth in the last battle.

- **Garbage collection**: the game allocates freely and collects at each fade (`v32.GCIdle` in `Main.cs`).
- **Exceptions** are for saved games (`SaveException`: no card, a full or damaged one), which become a message. Any
  other exception stops the game and names itself.

## Credits

The town's music is "dream" from Hullabahue, unchanged. Everything else was made for this game.

## License

BSD 3-Clause: see [LICENSE](LICENSE).
