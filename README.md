# Qasira

Two action RPGs for the [Vircon32](https://www.vircon32.com/) console, written in C# and built with v32cs, v32cc, v32opt and v32as.
Each stands on its own.

| | |
|---|---|
| ![Embers of Qasira](embers/docs/screenshots/title.png) | ![Kindling of Qasira](kindling/docs/screenshots/title.png) |
| **[Embers of Qasira](embers/README.md)** (`embers/`). Something made of smoke has stolen the embers of every village; Rafi, Noor and Tik go to fetch them back. Finished. | **[Kindling of Qasira: Before the Lamp](kindling/README.md)** (`kindling/`). Nine hundred years earlier: Samira, Yunus and a clockwork tortoise, before there was a Great Lamp. Being written: two chapters so far. |

## Building

`make` builds both cartridges, `embers/bin/QASIRA.v32` and `kindling/bin/KINDLING.v32`; `make embers` or `make kindling` only one.
`make check` plays the test scenes of both, `make archive` zips the whole repository. The same commands work inside each folder, for
that game. The tools are found in `PATH`, or in folders beside this repository (`../v32cs/bin/v32cs`).

## Where things are

Each game has its own `src`, `gfx`, `music`, `art`, `docs`, `tests` and `tools`. Kindling's engine is a copy of Embers' of
2026-12-24, before the oil chapter, with that day's fix for battles on stairs put in by hand. **The plan** is one `engine/`, used by both,
filled a file at a time, with both games' tests after each. `Keys.cs`, `Lang.cs`, `SpriteIndex.cs` and `SpriteIndex2.cs` are still the
same in both and come first. Until then a fix in one game's engine has to be made in the other's too.

The story both games must agree on is in [embers/docs/PREQUEL.md](embers/docs/PREQUEL.md); Kindling's own is in
[kindling/docs/STORY.md](kindling/docs/STORY.md).

## License

BSD 3-Clause: see [LICENSE](LICENSE).
