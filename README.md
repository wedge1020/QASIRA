# Embers of Qasira

An action RPG for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with
v32cs, v32cc, v32opt and v32as. In the land of Qasira every village keeps one ember of the Great Lamp
of Nurabad, and tonight something made of smoke has stolen them all. Rafi, the lamp-mage Noor and Tik,
a clockwork tortoise, go to fetch them back: through the dunes, the Red Canyon and its star tower, the
Reed Sea and its shrine, and the buried palace of a king who sent the evening away.

Two towns, three open regions, five dungeons, five bosses. A test player that never stops to look at
anything needs about 50 minutes from the title to the ending. In English and Spanish, in three
difficulty levels; both can be changed at any time (Start, Options).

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

- **Lone beasts** are fought in real time, with sabre and rod.
- **Packs** start a battle on the spot, without another screen. Gauges fill in real time, but wait
  while you read a list or pick a target. Strike a pack first and the party's gauges start full.
- **Tools** open the land: the Ram's Head breaks cracked rock, the Cork Keel floats the party over water, the
  Sun Lens makes the rod's spark burn thorns and wake crystals. In the dungeons there are small keys, stones to
  push onto plates and fires to light in the right order. A stone stuck in a corner is back after one leaves the room.
- **Defeat** costs some rupees (a quarter in Easy, a third in Normal, half in Hard): the party wakes at the inn, or at
  the lantern where it last rested. In the field, a Dew Vial in the bag saves Rafi by itself.
- **Difficulty**: Easy is for the story. In Normal foes hit harder and last longer, the rod's sparks cost a point of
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
| `make packrom` | packs with the stock packrom and MEDIAtoVIRCON instead of `tools/pack.py` |
| `make check` | plays test scenes in v32sim; `SCENES="talk fall"` picks some, `SCENES="world bot"` proves that the game can be finished |
| `make wav` | renders the songs |
| `make assets` | draws the pictures and writes the music again |
| `make archive` | zips the project to `../QASIRA-project-YYYYMMDD.zip` |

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
| `src/Debug.cs`, `src/Bot.cs` | test scenes, and a player that finishes the game with the pad; not in the normal cartridge |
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
