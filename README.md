# Embers of Qasira

An action RPG for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with
v32cs, v32cc, v32opt and v32as. The Great Lamp of a desert town has gone out; Rafi, the lamp-mage Noor
and Tik, a clockwork tortoise, go to fetch its ember back. One town, the dunes, a cistern of two
floors, a beginning and an end: about half an hour. In English and Spanish: the title screen has the choice, and a
saved game remembers it.

| | |
|---|---|
| ![The title screen](docs/screenshots/title.png) | ![The Elder asks Rafi for help](docs/screenshots/town.png) |
| The walled town of Qasira, its Great Lamp dark | The town square: people, portraits, a story |
| ![Choosing a tech against the bandits](docs/screenshots/battle.png) | ![Frost Ring strikes the Shade](docs/screenshots/boss.png) |
| Battles start where you stand; time waits while you read a list | The Shade, with the stolen ember in its chest |
| ![Yusuf asks before he replaces a sabre](docs/screenshots/shop.png) | ![The same battle in Spanish](docs/screenshots/spanish.png) |
| The shop says what gear changes, and asks first | The whole game is in English and in Spanish |

## How it plays

| | field | battle |
|---|---|---|
| D-pad | walk | choose |
| A | talk, open, cut with the sabre | confirm |
| B | run | back |
| X | a spark from the rod (also lights braziers) | |
| Start | the party, its gear, its bag (what each item does) and its techs | |
| Right or R | | pass the turn to the next friend who is ready |

- **Lone beasts** are fought in real time, with sabre and rod.
- **Packs** start a battle on the spot, without another screen. Gauges fill in real time, but wait
  while you read a list or pick a target. Strike a pack first and the party's gauges start full.
- **Defeat** costs a quarter of the rupees: the party wakes at the inn, or at the lantern where it last rested. In the
  field, a Dew Vial in the bag saves Rafi by itself.
- **Before Zahir**: level 3, and Yusuf's first sabre (the Elder pays for it).
- **Techs** reach by position: one foe, a circle, a line, or all. **Dual techs** (green in the list) need
  both friends ready.
- The **guild** lets Rafi change class as often as he likes: Fighter, Magician or Saint.
- Save at the inn, or at the floating lanterns (these heal too). A memory card is needed.

## Building

`make` builds the cartridge, `bin/QASIRA.v32`. It needs v32cs, v32cc, v32opt (all three 20261219-dev or later), v32as
and python3, in `PATH` or in folders beside this one (`../v32cs/bin/v32cs`).

The build is optimized (`-O3`) unless you say otherwise, and says so:

```
v32opt -O3: /usr/local/bin/v32opt (20261219-dev), this takes some seconds...
v32opt -O3: 66147 instructions and 3886 calls before, 63388 and 3549 after
```

Do not look for it in the size of the cartridge: that is 93% pictures, and the program shrinks by about 1%. The gain is in
speed (see "What it costs"). `make OPT=` builds without v32opt, `make OPT=-O2` with less of it; a change of options or tools
builds again by itself. `make tools` lists the tools a build would use, with their versions.

| | |
|---|---|
| `make packrom` | packs with the stock packrom and MEDIAtoVIRCON instead of `tools/pack.py` |
| `make check` | plays test scenes in v32sim; `SCENES="talk fall"` picks some |
| `make wav` | renders the songs |
| `make assets` | draws the pictures and writes the music again |
| `make archive` | zips the project to `../QASIRA-project-YYYYMMDD.zip` |

## The files

| | |
|---|---|
| `src/Main.cs` | cartridge lines, the frame loop, fades |
| `src/Area.cs`, `src/Maps.cs` | maps: built in code from rooms, patches and stamps of tiles |
| `src/Field.cs`, `src/People.cs` | walking, action fights, drawing; heroes, townspeople, foes |
| `src/Battle.cs` | gauges, commands, techs, the foes' ways |
| `src/Story.cs` | every scene and conversation |
| `src/Party.cs` | heroes, techs, items, the save file |
| `src/Lang.cs` | the two languages: `Tr("The gate", "La puerta")`, each text beside its translation |
| `src/Dialog.cs`, `src/Scenes.cs`, `src/Gfx.cs` | windows; title, menus, shop, ending; drawing |
| `src/Debug.cs` | test scenes (`-DDEBUGSTART`), not in the normal cartridge |
| `art/`, `music/` | the programs that draw `gfx/` and write `music/qasira.tone` (see [music/README.md](music/README.md)) |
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

Measured in v32sim. A frame has 250000 cycles; these are averages over a scene.

| | `OPT=` (no v32opt) | `OPT=-O3` (default) |
|---|---|---|
| town | 8% of a frame | 7% |
| dunes | 18% | 13% |
| last battle | 16% | 13% |

| | |
|---|---|
| entering a map | about 10 frames, behind a fade |
| a garbage collection, dunes loaded | 27600 cycles (11% of a frame, under 2 ms) |
| program | about 590 KB |
| music and effects | 25 KB of waves; the notes are in the program |
| textures | 8.1 MB |

- **Garbage collection**: the game allocates freely and collects at each fade (`v32.GCIdle` in `Main.cs`).
- **Exceptions** are for saved games (`SaveException`: no card, a full or damaged one), which become a message. Any
  other exception stops the game and names itself.

## Credits

The town's music is "dream" from Hullabahue, unchanged. Everything else was made for this game.

## License

BSD 3-Clause: see [LICENSE](LICENSE).
