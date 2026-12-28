# Kindling of Qasira: Before the Lamp

**[Play it in your browser](https://wedge1020.github.io/QASIRA/kindling/)**, with nothing to install.

An action RPG for the Vircon32, written in C# for v32csharp: nine hundred years before [*Embers of Qasira*](../embers/README.md). Three chapters, "Number Seven", "The King's Road" and "Just the One", can be played from start to end
in English, Spanish and French.

| | |
|---|---|
| ![The title screen](docs/screenshots/title.png) | ![Samira and Yunus in the market](docs/screenshots/town.png) |
| Nurabad, before there was a Great Lamp | Old Nurabad, a small town |
| ![The lampwrights' workshop](docs/screenshots/workshop.png) | ![Yunus makes Tik a knight](docs/screenshots/tik.png) |
| The lampwrights' workshop, where it begins | Number seven wakes up |
| ![The gardens of the King's House](docs/screenshots/court.png) | ![The King at his long table](docs/screenshots/king.png) |
| The gardens of the King's House | Dinner with a king who is afraid of the evening |
| ![Sahar's Landing, in the star tower](docs/screenshots/tower.png) | ![Yunus strikes the Orrery](docs/screenshots/orrery.png) |
| The star tower, and those who guard it | The Orrery, nine hundred years younger |
| ![Samira's Glass Rain falls on the warden](docs/screenshots/vein.png) | ![Samira asks for one tree](docs/screenshots/wood.png) |
| The warden of the Ironroot Mine | The heart of the Whisperwood: "One tree, please. Just the one." |

    make            the cartridge, bin/KINDLINGofQASIRA.v32 (v32csharp, v32cc, v32opt, v32as, python3)
    make OPT=       the same without v32opt: a second or two
    make check      the test scenes, in v32sim
    make music      writes music/kindling.tone again

A: talk, open, strike. X: a spark (lights lamps, too). B: run. Y: the map. Start: the menu. Four stories can be kept on a memory card.

`docs/STORY.md` is the story, all of it; `docs/HANDOFF.md` how the game is built; `../embers/docs/PREQUEL.md` what the first game has settled.
