#!/usr/bin/env python3
"""make_glow.py -- gfx/glow.png: a soft round light, 128x128, drawn with additive blending."""
import os
from PIL import Image
im = Image.new("RGBA", (128, 128), (0, 0, 0, 255))
for y in range(128):
    for x in range(128):
        d = (((x - 63.5) ** 2 + (y - 63.5) ** 2) ** 0.5) / 63
        v = int(255 * max(0.0, 1 - d) ** 1.8)
        v = v // 12 * 12            # steps, like the rest of the art
        im.putpixel((x, y), (v, v, v, 255))
im.save(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "gfx", "glow.png"))
