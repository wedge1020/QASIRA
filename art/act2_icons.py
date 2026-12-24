#!/usr/bin/env python3
"""act2_icons.py -- the second act's tool pictures: Star Iron, the Star-Iron Axe and the Heartwood.

Unlike the other art scripts this one draws into the author's gfx/actors2.png and changes nothing else in it:
three 32 x 32 cells from (640, 576) on, a free part of the atlas (Gfx.ToolsX2 / ToolsY2, region
Gfx.Tool2). Each picture is 16 x 16 art pixels, doubled, in the outline-and-shade style of the other tools.
They are stand-ins until the author draws his own; run it again only to put them back.
    python3 art/act2_icons.py
"""
import handmade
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
    "r": (122, 50, 44, 255),     # heartwood, dark
    "e": (190, 78, 52, 255),     # heartwood
    "f": (240, 170, 92, 255),    # its warm core
    "g": (74, 148, 84, 255),     # leaves
    "G": (124, 186, 104, 255),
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

HEARTWOOD = [
    "................",
    "...........kkk..",
    "....kk....kGgk..",
    "...kGgk..kreekk.",
    "...kggk.kreefek.",
    "....kkrkreefek..",
    ".....kreeefek...",
    "......keefek....",
    ".....keefek.....",
    "....keefeekkk...",
    "...keefek.kggk..",
    "..keefek...kGgk.",
    ".kreeek.....kk..",
    ".krfek..........",
    "..kkk...........",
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
    name = "actors2.png"
    atlas = Image.open(handmade.base(name)).convert("RGBA")
    for cx in (X, X + 32, X + 64):
        for j in range(32):
            for i in range(32):
                if atlas.getpixel((cx + i, Y + j))[3] != 0 and atlas.getpixel((cx + i, Y + j)) not in PAL.values():
                    raise SystemExit("act2_icons.py: the cells at (%d, %d) are not free" % (cx, Y))
        for j in range(32):
            for i in range(32):
                atlas.putpixel((cx + i, Y + j), (0, 0, 0, 0))
    draw(atlas, STAR_IRON, X)
    draw(atlas, AXE, X + 32)
    draw(atlas, HEARTWOOD, X + 64)
    atlas.save(handmade.out(name))
    print("act2_icons.py: drew Star Iron, the axe and the heartwood into obj/art/actors2.png at (%d, %d)" % (X, Y))


if __name__ == "__main__":
    main()
