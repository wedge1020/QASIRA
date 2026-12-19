# Embers of Qasira: music (V32SYNTH)

`compose.py` (Python 3, standard library, deterministic) writes `qasira.tone`: instruments, 25 sound effects and
14 songs. Melodies, chords, bass and drum patterns are data in `compose.py`; the program voices and arranges them
and asserts the bar arithmetic, so all channels of a song have the same length. `town.mml` (the song `dream` of
hullabahue.tone, lines unchanged, renamed `town`) is included as it is. Do not edit `qasira.tone` by hand.

| song | key | bpm | secs | used for |
|---|---|---|---|---|
| town | A minor (hullabahue) | 82 | 176 | the square |
| title | D Phrygian dominant / minor | 84 | 63 | title screen; states THEME (8 bars, flute) |
| dunes | D minor, B in F major | 120 | 80 | overworld / travel |
| cistern | E Phrygian | 60 | 72 | the sunken cistern (dungeon) |
| battle | C minor, G Phrygian dominant | 150 | 64 | normal fights |
| boss | D Phrygian dominant | 160 | 66 | boss; THEME in augmentation from bar 21 |
| inn | F major | 60 | 40 | inns and shops |
| finale | D major | 100 | 58 | the Great Lamp burns again, ending |
| victory | D major | 132 | 5.5 | after a fight (no loop) |
| levelup | D major | 120 | 2 | level up (no loop) |
| rest | F major | 60 | 4 | sleeping at the inn (no loop) |
| gameover | D minor | 76 | 6.3 | defeat (no loop) |
| join | D major | 120 | 3 | an ally joins (no loop) |
| treasure | D major | 120 | 1.75 | chest opened (no loop) |

Sound effects (`Synth.Sfx`): cursor confirm cancel buzz text slash hit crit hurt bolt fire ice spark heal guard
poof coin chest door switchon light step ready save roar run. `text` is 3 frames; `ready` is very soft.

Waves (10, one sound each): sine noise triangle marimba epiano flute reed brass strings choir. Music peaks stay
below 0.45, effects below 0.25, so a song and effects together do not wrap.

Use: `#tone Music "../music/qasira.tone"` (in `src/Main.cs`), then `Synth.Play(Music.dunes)`, `Synth.Sfx(Music.hit)`.
From C it would be `synth_play( Music_dunes )`.

Preview and checks (`make wav` builds `obj/tonewav` and renders the songs):

    python3 compose.py              # rewrite qasira.tone
    python3 compose.py --lint       # strong-beat melody notes against the chords
    tonewav qasira.tone             # length, peak, frames per channel (must be equal), WRAPS warnings
    tonewav qasira.tone dunes out.wav
