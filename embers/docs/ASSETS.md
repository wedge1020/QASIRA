# Embers of Qasira: asset specification

Note (2026-12-24): this is what the pictures had to be when the scripts in `art/` drew them. The pictures in `gfx/` are the author's
own now, and the scripts write to `obj/art/` only.

A Vircon32 action RPG (640x360, 60 fps) in the manner of 16-bit console RPGs (seamless in-place
ATB battles) and 8-bit Arabian-Nights adventures (real-time sword and rod in the field, classes,
recruited allies). Everything is ORIGINAL: do not imitate any existing game's characters,
sprites, logos or melodies. Setting: Qasira, a desert lamp-town at dusk; its Great Lamp has gone
out and night-creatures creep out of the dunes.

## Pixel art, common rules
* Python 3 + Pillow (+ numpy). Deterministic: no unseeded randomness. No network.
* Draw at 1x pixel size, then save the PNG scaled 2x nearest-neighbour. RGBA, alpha only 0 or
  255 (effects may use partial alpha). Every size below is in 1x pixels unless it says "screen".
* Colors from art/palette.py only (`from palette import *`). Light comes from the top left.
* 16-bit RPG look: 1-pixel dark OUTLINE round characters and objects, 3-4 tone shading, hue-shifted
  shadows, readable silhouettes. No noise-speckle "texture": place a few deliberate clusters.
* Each script also writes C# constants (class names below; `public const int NAME = value;`),
  UTF-8, LF, with a comment line saying that it is generated and by which script.
* Each script also writes a contact sheet to /tmp/qasira-art/ for your own review. LOOK at it at 3x-4x
  zoom, and fix what is ugly or hard to read. Iterate at least 3 times. Look at tiles in a mock-up
  scene (tiles next to each other), not only alone.
* Keep the programs tidy: small helpers, pixel maps as strings where that is the clearest way.
