#!/usr/bin/env python3
"""act2_icons.py -- the new act's tool pictures (make ACT2=1): Star Iron and the Star-Iron Axe.

Unlike the other art scripts this one draws into the author's gfx/actors2.png and changes nothing else in it:
two 32 x 32 cells at (640, 576) and (672, 576), a free part of the atlas (Gfx.ToolsX2 / ToolsY2, region
Gfx.Tool2). Each picture is 16 x 16 art pixels, doubled, in the outline-and-shade style of the other tools.
They are stand-ins until the author draws his own; run it again only to put them back.
    python3 art/act2_icons.py
"""
import os
from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
X, Y = 640, 576

PAL = {
    ".": None,
    "k": (24, 18, 30, 255),      # outline
    "d": (58, 60, 78, 255),      # iron, dark
    "m": (96, 100, 124, 255),    # iron
    "l": (150, 158, 184, 255),   # iron, lit
    "w": (232, 238, 255, 255),   # glint
    "y": (255, 214, 92, 255),    # star
    "o": (232, 150, 60, 255),    # star, warm
    "b": (110, 64, 36, 255),     # haft, dark
    "h": (168, 104, 56, 255),    # haft
    "t": (206, 148, 84, 255),    # haft, lit
}

STAR_IRON = [
    "................",
    "................",
    "........y.......",
    ".......yoy......",
    "....kkkkykkk....",
    "...kllllmmmdk...",
    "..klwlmmmmmddk..",
    "..klmmmmmdmddk..",
    ".kllmmdmmmmmddk.",
    ".klmmmmmmdmmddk.",
    ".kmmdmmmmmmdddk.",
    "..kmmmmdmmdddk..",
    "..kddmmmmdddk...",
    "...kkddddddk....",
    ".....kkkkkk.....",
    "................",
]

AXE = [
    "................",
    ".......kkk......",
    ".....kklllk.....",
    "....klwlmmmk....",
    "...klllmmmdk....",
    "...klmmmmddkk...",
    "...kmmyddkkbk...",
    "....kmddk.kbk...",
    ".....kkk.kbhk...",
    ".........kbhk...",
    "........kbhtk...",
    "........kbhk....",
    ".......kbhtk....",
    ".......kbhk.....",
    ".......kkk......",
    "................",
]


def draw(atlas, rows, cx):
    for j, row in enumerate(rows):
        assert len(row) == 16, row
        for i, c in enumerate(row):
            col = PAL[c]
            if col is None:
                continue
            for dy in range(2):
                for dx in range(2):
                    atlas.putpixel((cx + i * 2 + dx, Y + j * 2 + dy), col)


def main():
    path = os.path.join(ROOT, "gfx", "actors2.png")
    atlas = Image.open(path).convert("RGBA")
    for cx in (X, X + 32):
        for j in range(32):
            for i in range(32):
                if atlas.getpixel((cx + i, Y + j))[3] != 0 and atlas.getpixel((cx + i, Y + j)) not in PAL.values():
                    raise SystemExit("act2_icons.py: the cells at (%d, %d) are not free" % (cx, Y))
        for j in range(32):
            for i in range(32):
                atlas.putpixel((cx + i, Y + j), (0, 0, 0, 0))
    draw(atlas, STAR_IRON, X)
    draw(atlas, AXE, X + 32)
    atlas.save(path)
    print("act2_icons.py: drew Star Iron and the Star-Iron Axe into gfx/actors2.png at (%d, %d)" % (X, Y))


if __name__ == "__main__":
    main()
