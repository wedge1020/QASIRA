# Qasira

Two action RPGs for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with v32csharp, v32cc, v32opt and v32as.
Each stands on its own.

**[Play them in your browser](https://wedge1020.github.io/QASIRA/)**, with nothing to install.

| | |
|---|---|
| [![Embers of Qasira](embers/docs/screenshots/title.png)](https://wedge1020.github.io/QASIRA/embers/) | [![Kindling of Qasira](kindling/docs/screenshots/title.png)](https://wedge1020.github.io/QASIRA/kindling/) |
| **[Embers of Qasira](embers/README.md)** (`embers/`). Something made of smoke has stolen the embers of every village; Rafi, Noor and Tik go to fetch them back. Finished. | **[Kindling of Qasira: Before the Lamp](kindling/README.md)** (`kindling/`). Nine hundred years earlier: Samira, Yunus and a clockwork tortoise, before there was a Great Lamp. Being written: three chapters so far. |
| ![The Orrery](embers/docs/screenshots/orrery.png) | ![Dinner with the King](kindling/docs/screenshots/king.png) |
| ![The Shade](embers/docs/screenshots/boss.png) | ![The heart of the Whisperwood](kindling/docs/screenshots/wood.png) |

## Building

`make` builds both cartridges, `embers/bin/EMBERSofQASIRA.v32` and `kindling/bin/KINDLINGofQASIRA.v32`; `make embers` or `make kindling` only one.
`make check` plays the test scenes of both, `make archive` zips the whole repository. The same commands work inside each folder, for
that game. Where `v32pack` (it comes with v32sim) is found too, each cartridge is also made compressed, as `.v32z`, for v32emu and
v32sim; the stock emulator does not take those. The tools are found in `PATH`, or in folders beside this repository (`../v32csharp/bin/v32csharp`).

The web page is `web/`. A push to `main` that changes it, a `.v32z` or its pictures publishes it again (`.github/workflows/pages.yml`).
It plays the two `.v32z` files as they are committed, so after a change to a game: `make`, then commit its `.v32z` too.

## Where things are

| | |
|---|---|
| `VERSION` | the version of the whole repository, `YYYYMMDD-release`, as the v32 tools write theirs. (Each cartridge's own number is `#version` in its `src/Main.cs`) |
| `engine/` | the C# both games share: the frame loop, dialog, drawing, keyboard, languages, the four save slots, walking, battles, menus, maps, the save file, where things are in the pictures |
| `shared/` | the tools both share: the cartridge packer, the script that runs v32opt, the song previewer |
| `embers/`, `kindling/` | each game's own `src`, `gfx`, `music`, `art`, `docs`, `tests` |

**A change in `engine/` or `shared/` is a change to both games**: `make check` at the top tests both. What only one game has goes into
that game: its cartridge lines are in `src/Main.cs`, the pictures only it has in `src/Pictures.cs`, the other half of `engine/Gfx.cs`.

## Sharing the engine

| step | what | state |
|---|---|---|
| 1 | one repository, a folder for each game | done, 2026-12-24 |
| 2 | what was the same in both: `Keys`, `Lang`, `SpriteIndex`, `SpriteIndex2`, the three tools | done, 2026-12-24 |
| 3 | what differed by a line or a few: `Dialog`, `TileIndex`, `Gfx`, the frame loop (`Game.cs`, out of `Main.cs`) | done, 2026-12-24 |
| 4 | what has grown apart: `Scenes`, `Floors`, `Field`, `Area`, `Battle`, `People`, `Vignette`, `Party`. What belongs to one game (its heroes, foes and techs) is parted from the engine first | done, 2026-12-31 |

So **a fix in `engine/` is a fix in both games**: run both games' tests after one (`make check` here). Always each game's own: `Story`, `Maps`,
`Quest`, `Chapters`, `Credits`, `Debug`, `Bot`, the pictures and the songs.

A class that both games have but fill differently is a `partial class` in two halves. What it does is in `engine/`; who, what and where is
in the game's `src/`, and the engine calls it from there. Both games need every member that the engine asks for, if only to say "nothing":

| `engine/` | the game's own half, `src/` | what is in that half |
|---|---|---|
| `Party.cs` | `Heroes.cs` | the heroes and their stats, techs, gear, the flags of the story (`Flag`), how the saves are laid out (`LayoutOf`) |
| `Battle.cs` | `Fights.cs` | the battle songs, which foe has an end of its own, how a guardian fights |
| `Field.cs` | `Walks.cs` | where home is, the first swim, what is ridden on water |
| `People.cs` | `Folk.cs` | the townspeople's rows, the foes (`FoeKind`, `FoeInfo.Of`) |
| `Area.cs`, `Floors.cs` | `Lands.cs` | the list of maps, their names, which ones have floors on the map page |
| `Vignette.cs` | `Opening.cs` | the opening's texts, and the lights in its pictures |
| `Gfx.cs` | `Pictures.cs` | the pictures only this game has |
| `Scenes.cs` | (none) | asks `Chapters`, `Credits`, `Quest` and `Hero` |

The story both games must agree on is in [embers/docs/PREQUEL.md](embers/docs/PREQUEL.md); Kindling's own is in
[kindling/docs/STORY.md](kindling/docs/STORY.md).

## License

BSD 3-Clause: see [LICENSE](LICENSE).
