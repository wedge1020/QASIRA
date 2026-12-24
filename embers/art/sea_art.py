#!/usr/bin/env python3
"""sea_art.py -- the pictures of the oil chapter: the Shade as a hero, Number One, the people of Marsa, and what lives under the Salt.

It draws only into free places of the author's sheets and touches nothing else in them:
    gfx/tiles.png    two single tiles, 510 (a bridge of dark) and 511 (Noor's small lamp)
    gfx/actors.png   the Shade and Number One, 20 cells each, from (0, 896); three people with 12 cells each from (640, 576);
                     the lampfish, the goad and the salt crab, 6 cells each, from (640, 720)
    gfx/actors2.png  the Weeper, 2 by 2 cells of 192 x 112, at (640, 608); two tool pictures at (768, 576)
    gfx/ui.png       Number One's portrait at (400, 288)
Everything is a stand-in until the author draws his own; run it again only to put these back.
    python3 art/sea_art.py
"""
import handmade
import math, os, random
from PIL import Image, ImageDraw
from wick_art import OUT, outline, put, dyed, stamp, art

CLEAR = (0, 0, 0, 0)
W, H = 32, 48
DARK = [(16, 12, 24), (34, 26, 48), (56, 44, 76), (84, 68, 108), (122, 104, 146)]
EMBER, EMBER2 = (255, 190, 90), (255, 240, 190)


def lum(c):
    return (c[0] * 3 + c[1] * 5 + c[2] * 2) // 10


def shade_row(src):
    """A person of smoke in the shape of somebody else: the same walk, no face but two embers, and no feet."""
    out = Image.new("RGBA", src.size, CLEAR)
    p, q = src.load(), out.load()
    rnd = random.Random(7)
    for cell in range(20):
        x0 = cell * W
        ys = [y for y in range(0, H, 2) for x in range(0, W, 2) if p[x0 + x, y][3]]
        if not ys:
            continue
        top, foot = min(ys), max(ys)
        for y in range(0, H, 2):
            for x in range(0, W, 2):
                c = p[x0 + x, y]
                if not c[3]:
                    continue
                low = (y - top) / max(1, foot - top)
                # the hem frays into smoke
                if low > 0.78 and (x // 2 * 7 + y // 2 * 5 + cell * 3) % 5 < (low - 0.78) * 22:
                    continue
                k = min(4, lum(c) * 5 // 256)
                k = max(0, k - (1 if low > 0.6 else 0))
                d = DARK[k]
                for a in range(2):
                    for b in range(2):
                        q[x0 + x + a, y + b] = d + (255,)
        # the eyes, by the way it looks (cells 0-2 down, 3-5 up, 6-8 left, 9-11 right, then the poses)
        look = {0: "d", 1: "u", 2: "l", 3: "r"}[cell // 3] if cell < 12 else {12: "d", 13: "u", 14: "l", 15: "r"}.get(cell, "d")
        if cell == 18 or look == "u":
            continue
        ey = top + 12
        xs = [x for x in range(0, W, 2) if p[x0 + x, ey][3]]
        if not xs:
            continue
        mid = (min(xs) + max(xs)) // 4 * 2
        for ex in {"d": (mid - 4, mid + 4), "l": (mid - 6, mid), "r": (mid, mid + 6)}[look]:
            for a in range(2):
                for b in range(4 if cell not in (17,) else 2):
                    q[x0 + ex + a, ey + b] = (EMBER2 if b < 2 else EMBER) + (255,)
    return out


def one_row(src):
    """Number One: Tik's eldest brother, in green old bronze, mended often."""
    out = one_row_colours(src.copy())
    p = out.load()
    # an iron patch across the chest, in every cell that shows it
    for cell in range(20):
        x0 = cell * W
        if cell in (3, 4, 5, 13):
            continue
        for i in range(3):
            for a in range(2):
                for b in range(2):
                    x, y = x0 + 12 + i * 2 + a, 30 + (i % 2) * 2 + b
                    if p[x, y][3]:
                        p[x, y] = (150, 154, 168, 255)
    return out


def lampfish(pose, right=False):
    im = Image.new("RGBA", (24, 24), CLEAR)
    d = ImageDraw.Draw(im)
    b = [(24, 40, 62, 255), (40, 66, 96, 255), (66, 104, 134, 255)]
    open_ = pose == 2
    d.ellipse((5, 8, 20, 20), fill=b[1])
    d.ellipse((7, 9, 18, 15), fill=b[2])
    d.polygon([(19, 14), (23, 9 + pose % 2), (23, 19 - pose % 2)], fill=b[0])
    d.polygon([(11, 8), (15, 4), (16, 9)], fill=b[0])
    d.polygon([(4, 14), (12, 14), (12, 20 if open_ else 17), (5, 19 if open_ else 16)], fill=(12, 10, 20, 255))
    for x in (5, 7, 9, 11):
        d.point((x, 14), fill=(236, 236, 226, 255))
        d.point((x, 18 if open_ else 16), fill=(236, 236, 226, 255))
    d.rectangle((8, 10, 9, 11), fill=(240, 240, 220, 255)); d.point((8, 11), fill=(10, 10, 16, 255))
    lx, ly = (2, 5) if pose != 1 else (2, 6)
    d.line([(12, 8), (8, 4), (4, 3), (lx, ly)], fill=b[2])
    d.rectangle((lx - 1, ly, lx + 1, ly + 2), fill=(255, 206, 110, 255)); d.point((lx, ly + 1), fill=(255, 250, 220, 255))
    im = outline(im)
    return im.transpose(Image.FLIP_LEFT_RIGHT) if right else im


def goad(pose):
    """A lamp of the lampwrights on a barbed iron hook, driven in."""
    im = Image.new("RGBA", (24, 24), CLEAR)
    d = ImageDraw.Draw(im)
    iron = [(58, 56, 72, 255), (104, 102, 122, 255), (164, 162, 180, 255)]
    d.line([(12, 11), (12, 23)], fill=iron[1], width=2)
    d.line([(12, 11), (12, 23)], fill=iron[2])
    d.polygon([(12, 17), (7, 14), (9, 18)], fill=iron[1]); d.polygon([(13, 20), (18, 17), (16, 21)], fill=iron[1])
    d.rectangle((7, 1, 17, 11), fill=iron[0]); d.rectangle((9, 0, 15, 1), fill=iron[1])
    glow = [(255, 190, 80, 255), (255, 226, 140, 255), (255, 252, 226, 255)] if pose != 3 else [(150, 80, 60, 255), (190, 110, 80, 255), (230, 170, 120, 255)]
    d.rectangle((8, 2, 16, 10), fill=glow[0]); d.rectangle((9, 3, 15, 9), fill=glow[1])
    r = 2 if pose == 2 else 1
    d.rectangle((12 - r, 6 - r - pose % 2, 12 + r, 6 + r), fill=glow[2])
    d.line([(12, 1), (12, 11)], fill=iron[0]); d.line([(7, 6), (17, 6)], fill=iron[0])
    if pose == 2:
        for a, b in ((4, 3), (20, 3), (3, 8), (21, 8), (5, 13), (19, 13)):
            d.point((a, b), fill=glow[2])
    return outline(im)


def crab(pose, right=False):
    im = Image.new("RGBA", (24, 24), CLEAR)
    d = ImageDraw.Draw(im)
    s = [(150, 140, 168, 255), (204, 196, 214, 255), (240, 236, 246, 255)]
    k = pose % 2
    for i, x in enumerate((5, 8, 15, 18)):
        d.line([(x + (2 if x < 12 else -2), 15), (x, 18), (x + (-1 if x < 12 else 1), 21 - (i + k) % 2)], fill=s[0])
    d.polygon([(5, 14), (8, 9), (16, 9), (19, 14), (16, 18), (8, 18)], fill=s[1])
    d.polygon([(8, 10), (15, 10), (17, 13), (8, 13)], fill=s[2])
    for a, b in ((9, 11), (13, 10), (15, 13), (11, 14)):
        d.point((a, b), fill=s[0])
    up = 5 if pose == 2 else 9 - k
    for sgn in (-1, 1):
        cx = 12 + sgn * 9
        d.line([(12 + sgn * 6, 13), (cx, up + 3)], fill=s[0])
        d.rectangle((cx - 1, up, cx + 1, up + 3), fill=s[1])
        d.point((cx, up), fill=OUT + (255,))
    for x in (10, 14):
        d.line([(x, 8), (x, 6)], fill=s[0]); d.point((x, 6), fill=(230, 90, 80, 255) if pose != 3 else OUT + (255,))
    im = outline(im)
    return im


def weeper(pose):
    """The Weeper's head and back out of the black water, 96 x 56. pose: 0, 1 it weeps; 2 it thrashes; 3 its eyes are shut."""
    im = Image.new("RGBA", (96, 56), CLEAR)
    d = ImageDraw.Draw(im)
    skin = [(22, 28, 46), (36, 48, 72), (54, 74, 102), (82, 108, 134), (124, 150, 168)]
    s = [c + (255,) for c in skin]
    up = {0: 0, 1: 1, 2: -3, 3: 2}[pose]
    # the back, far behind, and a fluke
    d.ellipse((50, 14 + up // 2, 100, 74), fill=s[0]); d.ellipse((54, 17 + up // 2, 96, 74), fill=s[1])
    d.polygon([(82, 18), (90, 4 - up), (95, 2 - up), (94, 14), (90, 24)], fill=s[1])
    # the head
    d.ellipse((4, 8 + up, 74, 76), fill=s[1])
    d.ellipse((8, 10 + up, 68, 66), fill=s[2])
    d.ellipse((14, 12 + up, 54, 40), fill=s[3])
    d.ellipse((20, 13 + up, 42, 24), fill=s[4])
    # pleats of the throat
    for i in range(5):
        d.arc((2 + i * 5, 34 + up + i * 2, 72 - i * 3, 70 + i * 3), 20, 110, fill=s[1])
    # old scars, and barnacles
    for a, b, c, e in ((46, 16, 53, 21), (48, 14, 55, 19), (18, 28, 23, 33)):
        d.line([(a, b + up), (c, e + up)], fill=s[4])
    for a, b in ((60, 24), (63, 27), (59, 29), (66, 23), (70, 30), (10, 30), (12, 34)):
        d.rectangle((a, b + up, a + 1, b + 1 + up), fill=(196, 190, 186, 255)); d.point((a, b + up), fill=s[0])
    # the eyes: large, and kind
    for ex in (20, 48):
        ey = 27 + up
        if pose == 3:
            d.arc((ex - 6, ey - 6, ex + 6, ey + 5), 10, 170, fill=OUT + (255,), width=2)
            continue
        d.ellipse((ex - 7, ey - 6, ex + 7, ey + 6), fill=OUT + (255,))
        d.ellipse((ex - 5, ey - 4, ex + 5, ey + 5), fill=(40, 70, 108, 255))
        d.ellipse((ex - 3, ey - 2, ex + 3, ey + 4), fill=(8, 10, 20, 255))
        d.rectangle((ex - 3, ey - 3, ex - 1, ey - 1), fill=(236, 246, 255, 255)); d.point((ex + 2, ey + 3), fill=(150, 190, 220, 255))
        d.arc((ex - 8, ey - 9, ex + 8, ey + 4), 200, 340, fill=s[0])
        # what it weeps: it shines like oil
        for i in range(3):
            ty = ey + 8 + (i * 7 + pose * 4) % 20
            d.rectangle((ex - 5, ty, ex - 4, ty + 3), fill=(255, 214, 120, 255)); d.point((ex - 5, ty), fill=(255, 250, 220, 255))
    # the mouth
    d.arc((22, 34 + up, 46, 46 + up), 20 if pose == 3 else 200, 160 if pose == 3 else 340, fill=OUT + (255,))
    im = outline(im)
    # the black sea it lies in: a ragged, shining line, and nothing below it
    p = im.load()
    for x in range(96):
        y0 = 50 + int(1.6 * math.sin(x * 0.5 + pose * 1.6))
        for y in range(y0, 56):
            p[x, y] = CLEAR
        if p[x, y0 - 1][3]:
            p[x, y0 - 1] = (214, 180, 120, 255) if (x + pose * 3) % 7 < 3 else (70, 66, 92, 255)
            p[x, y0] = (18, 16, 30, 255)
    return im


SMALLLAMP = [
    "................", "................", "................", "......kkkk......", ".....kg..gk.....", ".....k....k.....", "....kkkkkkkk....", "....kgggggGk....",
    "....ktwEEwtk....", "....ktEwwEtk....", "....ktEwwEtk....", "....ktwEEwtk....", "....kgggggGk....", "...kGGGGGGGGk...", "....kkkkkkkk....", "................", ]
TEAR = [
    "................", ".......kk.......", ".......kyk......", "......kyyk......", "......kwyok.....", ".....kwwyok.....", ".....kwyyok.....", "....kwwyyyok....",
    "....kwyyyyok....", "...kwwyyyyook...", "...kwyyyyyyok...", "...kwyyyyyook...", "...kyyyyyyook...", "....kyyyyook....", ".....kkkkkk.....", "................", ]


def grid(rows, extra):
    import wick_art
    old = dict(wick_art.P)
    wick_art.P.update(extra)
    t = art(rows)
    wick_art.P.clear(); wick_art.P.update(old)
    return t


def shade_bridge():
    """Solid dark: a little lighter at the seams, so that one sees where to step."""
    t = []
    for y in range(16):
        row = []
        for x in range(16):
            v = (x * 5 + y * 3) % 16
            row.append(DARK[2] if y % 8 == 0 or (x + y // 8 * 4) % 8 == 0 else DARK[1] if v else DARK[3])
        t.append(row)
    return t


def portrait(src):
    im = src.copy()
    im = one_row_colours(im)
    d = ImageDraw.Draw(im)
    # a patch, and a crack that somebody soldered
    d.rectangle((58, 26, 71, 39), fill=(150, 154, 168, 255), outline=OUT + (255,))
    for x, y in ((60, 28), (68, 28), (60, 36), (68, 36)):
        d.rectangle((x, y, x + 1, y + 1), fill=(70, 72, 88, 255))
    d.line([(26, 22), (32, 30), (28, 36), (34, 44)], fill=OUT + (255,), width=2)
    return im


def one_row_colours(im):
    p = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = p[x, y]
            v = lum((r, g, b))
            if not a or v < 30:
                continue
            # patina in the hollows, bronze where he was touched
            k = min(1.0, max(0.0, (v - 96) / 50))
            n = tuple(int(g * (1 - k) + c * k) for g, c in zip((v * 0.50, v * 0.92, v * 0.80), (min(255, v * 1.04), v * 0.80, v * 0.50)))
            p[x, y] = n + (a,)
    return im


def main():
    actors = Image.open(handmade.base("actors.png")).convert("RGBA")
    row = lambda n, w=640: actors.crop((0, n * H, w, n * H + H))
    def lay(im, x, y):
        actors.paste(im, (x, y))
    lay(shade_row(row(3)), 0, 896)                      # out of the Elder's robe
    lay(one_row(row(2)), 0, 944)                        # and out of Tik
    lay(dyed(row(9, 384), [(0, 50, 16, 1.0, 0.86), (180, 300, 8, 1.1, 0.9), (300, 360, 200, 0.9, 0.9)]), 640, 576)     # Hafsa
    lay(dyed(row(5, 384), [(60, 200, 196, 0.8, 1.0), (200, 300, 34, 0.7, 0.9), (300, 360, 204, 0.9, 0.8)]), 640, 624)     # the fisherman
    lay(dyed(row(10, 384), [(200, 330, 168, 0.8, 1.05), (330, 360, 40, 0.9, 1.0)]), 640, 672)                         # the well-keeper
    for i, im in enumerate([lampfish(0), lampfish(1), lampfish(2), lampfish(3), lampfish(0, True), lampfish(1, True)]):
        put(actors, im, 640 + i * 48, 720)
    for i, p in enumerate((0, 1, 2, 3, 0, 1)):
        put(actors, goad(p), 640 + i * 48, 768)
        put(actors, crab(p), 640 + i * 48, 816)
    actors.save(handmade.out("actors.png"))

    two = Image.open(handmade.base("actors2.png")).convert("RGBA")
    for p in range(4):
        put(two, weeper(p), 640 + p % 2 * 192, 608 + p // 2 * 112)
    lamp = grid(SMALLLAMP, {"w": (255, 244, 200)})
    stamp(two, lamp, 768, 576)
    stamp(two, grid(TEAR, {"y": (246, 200, 96), "w": (255, 248, 214), "o": (206, 142, 58)}), 800, 576)
    two.save(handmade.out("actors2.png"))

    tiles = Image.open(handmade.base("tiles.png")).convert("RGBA")
    stamp(tiles, shade_bridge(), 510 % 32 * 32, 510 // 32 * 32)
    stamp(tiles, lamp, 511 % 32 * 32, 511 // 32 * 32)
    tiles.save(handmade.out("tiles.png"))

    ui = Image.open(handmade.base("ui.png")).convert("RGBA")
    ui.paste(portrait(ui.crop((192, 0, 288, 96))), (400, 288))
    ui.save(handmade.out("ui.png"))


if __name__ == "__main__":
    main()
