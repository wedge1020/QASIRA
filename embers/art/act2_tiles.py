#!/usr/bin/env python3
"""act2_tiles.py -- the second act's tiles: woods, heartwood, a stump, glowing mushrooms, an anvil.

It draws into the last row of the author's gfx/tiles.png (tiles 480 to 506), which was empty, and touches
nothing else; the numbers are in ../engine/TileIndex.cs. Each tile is 16 x 16 art pixels, doubled, in colours taken
from the tree and the bushes of the same sheet. Stand-ins until the author draws his own.
    python3 art/act2_tiles.py
"""
import os, random
import handmade
from PIL import Image

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..")
FIRST = 480
OUT, DEEP, DARK, MID, LIT, TOP = (22, 30, 40), (24, 58, 56), (30, 82, 66), (42, 112, 74), (74, 148, 84), (124, 186, 104)
BARK0, BARK1, BARK2 = (44, 30, 36), (84, 54, 42), (128, 84, 54)


def blank():
    return [[None] * 16 for _ in range(16)]


def leaves(seed):
    """A field of leaves that joins itself on every side."""
    rnd = random.Random(seed)
    t = [[DARK] * 16 for _ in range(16)]
    spots = [(4, 2), (12, 4), (0, 8), (8, 9), (15, 12), (4, 14)]
    for x, y in sorted(((x + rnd.randint(-1, 1), y + rnd.randint(-1, 1)) for x, y in spots), key=lambda p: p[1]):
        for dy in range(-4, 5):
            for dx in range(-5, 6):
                d = dx * dx * 0.7 + dy * dy
                if d > 15.5:
                    continue
                ragged = (dx * 7 + dy * 5 + x) % 4 == 0
                shade = dy + abs(dx) * 0.35 - dx * 0.15 + (0.8 if ragged else 0)
                c = DEEP if d > 12 and dy > 0 else TOP if shade < -2.4 and ragged else LIT if shade < -1.5 else MID if shade < 1.2 else DARK
                t[(y + dy) % 16][(x + dx) % 16] = c
    return t


def crown(mask, base):
    """mask: 1 up, 2 right, 4 down, 8 left are trees too; the free sides are rounded off and outlined."""
    t = [row[:] for row in base]
    up, right, left = mask & 1, mask & 2, mask & 8
    bump = [1, 0, 0, 0, 1, 2, 1, 0, 0, 0, 1, 2, 1, 0, 0, 1]
    for i in range(16):
        if not up:
            e = bump[i] + (3 - i if i < 3 and not left else 0) + (i - 12 if i > 12 and not right else 0)
            for k in range(e):
                t[k][i] = None
            t[e][i] = OUT
            if t[e + 1][i] in (DARK, DEEP, MID):
                t[e + 1][i] = LIT
        if not left:
            e = bump[(i + 5) % 16]
            for k in range(e):
                t[i][k] = None
            if t[i][e]:
                t[i][e] = OUT
        if not right:
            e = bump[(i + 9) % 16]
            for k in range(e):
                t[i][15 - k] = None
            if t[i][15 - e]:
                t[i][15 - e] = OUT
    return t


def trunks(kind, base):
    t = blank()
    hang = [7, 8, 8, 7, 6, 7, 8, 9, 8, 7, 6, 6, 7, 8, 8, 7]
    for x in range(16):
        h = hang[(x + kind * 3) % 16] - (1 if kind == 2 else 0)
        for y in range(h):
            t[y][x] = base[y][x] if y < h - 2 else DEEP
        t[h][x] = OUT
    for x0, w in {0: [(4, 5)], 1: [(1, 3), (10, 4)], 2: [(6, 6)], 3: [(3, 3), (12, 3)]}[kind]:
        for y in range(7, 15):
            flare = 1 if y >= 13 else 0
            for x in range(x0 - flare, x0 + w + flare):
                if 0 <= x < 16 and (t[y][x] is None or y > 8):
                    t[y][x] = BARK0 if x in (x0 - flare, x0 + w + flare - 1) else BARK2 if x == x0 + 1 else BARK1
    return t


def art(rows, pal):
    return [[pal[c] for c in row.ljust(16, ".")] for row in rows]


# red-gold heartwood grown across the way; its stump; mushrooms; an anvil
P = {".": None, "k": OUT, "a": (74, 30, 38), "b": (122, 50, 44), "c": (172, 84, 52), "d": (222, 140, 74), "e": (255, 206, 120),
     "g": MID, "G": LIT, "s": (60, 66, 84), "m": (104, 112, 136), "l": (168, 178, 200), "w": (232, 240, 250),
     "t": (70, 190, 176), "T": (150, 240, 214), "p": (214, 206, 190), "q": (150, 140, 140)}
HEARTW = art([
    "..kk...kkk..kk..",
    ".kGgk.kbck.kggk.",
    ".kggkkbcdkkkgk..",
    "..kkkbbcddckkk..",
    ".kkabbckcddcbkk.",
    "kabbbcckkcddcbbk",
    "kabkkbcdkkccdcbk",
    "kabkkbcddekkcdck",
    "kbbckkbcdeekkcck",
    ".kbcckkbcdeckkbk",
    "..kbcdkkbcdeckk.",
    ".kkkbcdckbcddck.",
    "kabbkbcddcbcdcbk",
    "kabcckbbcddcbccb",
    "kabbccckabbccbbk",
    ".kkkkkkkkkkkkkk.",
], P)
STUMP = art([
    "................", "................", "................", "................", "................",
    "................", "................", "................",
    "....kkkkkkkk....",
    "...kddeeeeddk...",
    "...kdecddcedk...",
    "...kcdeeeedck...",
    "..kabccccccbak..",
    "..kabbcbcbbbak..",
    ".kabkabbbbakbak.",
    "..k..kkkkkk.kk..",
], P)
MUSH = art([
    "................", "................", "................", "................",
    ".........kkk....",
    "........kTTtk...",
    ".......kTTttk...",
    ".......ktttttk..",
    "..kkk...kkpkk...",
    ".kTTtk...kpk....",
    "kTTtttk..kpk....",
    "kttttk...kpqkk..",
    ".kkpkk.kkkpqtTk.",
    "..kpk.kTTtkkttk.",
    "..kpqkktttkkpk..",
    "...kk..kkk..k...",
], P)
ANVIL = art([
    "................", "................", "................", "................", "................",
    "..kkkkkkkkkkkk..",
    ".kllwwwwwlllmmk.",
    "kmmmllllmmmmssk.",
    ".kkssmmmmsskkk..",
    "...kksmmsk......",
    "....ksmmsk......",
    "...kssmmmsk.....",
    "..kaabbccbaak...",
    "..kabccccbbak...",
    "..kabbbbbbbak...",
    "...kkkkkkkkk....",
], P)


def main():
    name = "tiles.png"
    im = Image.open(handmade.base(name)).convert("RGBA")
    base = leaves(4)
    tiles = [crown(m, base) for m in range(16)]
    tiles += [leaves(s) for s in (11, 23, 37)] + [trunks(k, base) for k in range(4)] + [HEARTW, STUMP, MUSH, ANVIL]
    for n, t in enumerate(tiles):
        cx, cy = (FIRST + n) % 32 * 32, (FIRST + n) // 32 * 32
        for y in range(16):
            for x in range(16):
                c = t[y][x]
                im.paste((0, 0, 0, 0) if c is None else c + (255,), (cx + x * 2, cy + y * 2, cx + x * 2 + 2, cy + y * 2 + 2))
    im.save(handmade.out(name))
    print("act2_tiles.py: drew %d tiles into obj/art/tiles.png, from tile %d" % (len(tiles), FIRST))


if __name__ == "__main__":
    main()
