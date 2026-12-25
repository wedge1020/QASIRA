#!/usr/bin/env python3
"""wick_art.py -- the pictures of the wick's part of the second act: the Salt, Qamar, and the House of Looms.

It draws only into free places of the author's sheets and touches nothing else in them:
    gfx/tiles.png    ten single tiles, 475 to 479 and 507 to 511 (../engine/TileIndex.cs)
    gfx/actors.png   four rows of people from (0, 704): older rows in other clothes (Actor.QamarRows)
    gfx/actors2.png  the Long Veil at (0, 832), the cloth moth at (640, 832), the great loom at (640, 896),
                     the wick's tool picture at (736, 576)
Everything is a stand-in until the author draws his own; run it again only to put these back.
    python3 art/wick_art.py
"""
import handmade
import colorsys, math, os
from PIL import Image, ImageDraw

ROOT = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "gfx")
OUT = (24, 18, 30)
CLOTH = [(74, 72, 122), (118, 120, 176), (164, 168, 212), (206, 208, 236), (240, 240, 252)]
GOLD, GOLD2, EYE, EYE2 = (240, 196, 96), (178, 118, 58), (110, 236, 240), (220, 255, 255)
CLEAR = (0, 0, 0, 0)

P = {".": None, "k": OUT, "0": CLOTH[0], "1": CLOTH[1], "2": CLOTH[2], "3": CLOTH[3], "4": CLOTH[4], "g": GOLD, "G": GOLD2, "e": EYE, "E": EYE2,
     "b": (84, 54, 42), "h": (128, 84, 54), "t": (178, 126, 78), "s": (104, 98, 116), "m": (146, 140, 156), "l": (190, 186, 198),
     "r": (190, 60, 62), "u": (72, 120, 210), "n": (74, 148, 84), "N": (42, 112, 74)}


def art(rows, w=16):
    return [[P[c] for c in row.ljust(w, ".")] for row in rows]


def salt(seed):
    """Dried salt: pale plates with darker seams."""
    base, lit, seam, seam2 = (222, 218, 226), (240, 238, 244), (188, 182, 200), (168, 160, 186)
    pts = [((i * 7 + seed * 5) % 16, (i * 11 + seed * 3) % 16) for i in range(3 if seed else 2)]
    t = []
    for y in range(16):
        row = []
        for x in range(16):
            d = sorted(((min(abs(x - px), 16 - abs(x - px))) ** 2 + (min(abs(y - py), 16 - abs(y - py))) ** 2, k) for k, (px, py) in enumerate(pts))
            edge = len(d) > 1 and d[1][0] - d[0][0] < 9
            row.append((seam2 if (x + y) % 5 == 0 else seam) if edge else lit if (x * 5 + y * 3 + seed) % 23 == 0 else base)
        t.append(row)
    return t


SPOOL = [
    "................", "....kkkkkkkk....", "...kttttttthk...", "...khhhhhhhbk...", "....kkkkkkkk....", ".....k3221k.....", ".....k2110k.....", ".....k3221k.....",
    ".....k2110k.....", ".....k3221k.....", ".....k2110k.....", "....kkkkkkkk....", "...kttttttthk...", "...khhhhhhhbk...", "..kkbbbbbbbbkk..", "...kkkkkkkkkk...", ]
KNOT = [
    "..kk...kkk..kk..", ".k23k.k332kk21k.", "k3211k32110k121k", "k21kk321kk21kk1k", ".kk.k32k..k21kk.", "..kk321kkkk321k.", ".k332kk2332kk21k", "k321k.k3211k.k1k",
    "k21kkkk21kkkkk1k", ".k321k21k3321kk.", "..k3321kk32211k.", ".kk321kk.kk321kk", "k321kkk21k.k3211", "k21k.k3210kkk21k", ".kk211kkk1221kk.", "...kkk...kkkk...", ]
FLAX = [
    "................", ".......kk.......", "......keek......", "..kk.keEEek.....", ".keek.keek..kk..", "keEEek.kk..keek.", ".keek..kn.keEEek", "..kk...kn..keek.",
    "..kn..kNnk..kk..", "..kNk.kNk..knk..", "...kNkkNk.kNk...", "....kNNNkkNk....", "....kkNNNNk.....", ".....kkNNk......", "......kkk.......", "................", ]
ROADST = [
    "................", ".....kkkkkk.....", "....kllllmmk....", "...klmrrmmmsk...", "...klmrrmmmsk...", "...kmmmmmmssk...", "...kmuummggsk...", "...kmuummggsk...",
    "...kmmmmmmssk...", "...kmsmsmsmsk...", "...kmmmmmmssk...", "..kkmmmmmmsskk..", ".kllmmmmmmmssk..", ".kmmmmmmmmsssk..", ".kkkkkkkkkkkkkk.", "................", ]
WICK = [
    "................", ".........kk.....", "........keek....", ".......keEEek...", "........keek....", ".......kk4k.....", "......k443k.....", ".....k43kk......",
    ".....k4gk.......", "......kg4kk.....", ".......k443k....", "........kk43k...", "....kkkk.k43k...", "...k4433kk3k....", "....k33333k.....", ".....kkkkk......", ]


def lit_spool():
    t = art(SPOOL)
    swap = {CLOTH[3]: EYE2, CLOTH[2]: EYE, CLOTH[1]: (70, 190, 214), CLOTH[0]: (48, 132, 180)}
    return [[swap.get(c, c) for c in row] for row in t]


def light_bridge():
    """Woven light: it joins itself on every side."""
    t = []
    for y in range(16):
        row = []
        for x in range(16):
            over = (x // 4 + y // 4) % 2 == 0
            k = (x if over else y) % 4
            row.append([(48, 132, 180), EYE, EYE2, (70, 190, 214)][k])
        t.append(row)
    return t


def stamp(im, t, x0, y0):
    for y, row in enumerate(t):
        for x, c in enumerate(row):
            im.paste(CLEAR if c is None else c + (255,), (x0 + x * 2, y0 + y * 2, x0 + x * 2 + 2, y0 + y * 2 + 2))


def outline(im):
    """A dark line round everything that is drawn."""
    w, h = im.size
    p, q = im.load(), im.copy()
    r = q.load()
    for y in range(h):
        for x in range(w):
            if r[x, y][3]:
                continue
            if any(0 <= x + a < w and 0 <= y + b < h and r[x + a, y + b][3] for a, b in ((1, 0), (-1, 0), (0, 1), (0, -1))):
                p[x, y] = OUT + (255,)
    return im


def mirrored(draw, w):
    """What draw(d) paints on the left half, on both halves."""
    im = Image.new("RGBA", (w, w), CLEAR)
    draw(ImageDraw.Draw(im))
    half = im.crop((0, 0, w // 2, w))
    im.paste(half.transpose(Image.FLIP_LEFT_RIGHT), (w // 2, 0))
    return im


def grey(im):
    p = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = p[x, y]
            if a and (r, g, b) != OUT:
                v = (r * 3 + g * 5 + b * 2) // 10
                p[x, y] = (min(255, v + 40), min(255, v + 30), min(255, v + 34), a)
    return im


def veil(pose):
    """The Long Veil, 80 x 80: a hood with nobody in it, and four wings of cloth. pose: 0, 1 it breathes; 2 it strikes."""
    lift = {0: 0, 1: 5, 2: -6}[pose]
    c = [x + (255,) for x in CLOTH]

    def left(d):
        # the lower wing
        low = [(38, 40), (20, 46 + lift // 3), (8, 58 + lift // 3), (6, 70), (13, 67), (17, 74), (23, 67), (28, 72), (33, 62), (38, 58)]
        d.polygon(low, fill=c[1])
        d.polygon([(37, 44), (22, 50 + lift // 3), (13, 60 + lift // 3), (22, 62), (31, 58), (37, 54)], fill=c[2])
        # the upper wing
        up = [(38, 26), (28, 14 + lift), (12, 6 + lift), (2, 10 + lift), (1, 22 + lift), (6, 34 + lift // 2), (14, 42 + lift // 3), (24, 46), (38, 42)]
        d.polygon(up, fill=c[2])
        d.polygon([(37, 28), (27, 18 + lift), (13, 10 + lift), (6, 14 + lift), (6, 22 + lift), (12, 33 + lift // 2), (24, 40), (37, 38)], fill=c[3])
        d.polygon([(36, 30), (27, 22 + lift), (18, 17 + lift), (22, 30 + lift // 2), (36, 36)], fill=c[4])
        # a crescent on it, and gold in the hem
        mx, my = 13, 22 + lift
        d.ellipse((mx - 6, my - 6, mx + 6, my + 6), fill=GOLD + (255,))
        d.ellipse((mx - 3, my - 7, mx + 7, my + 3), fill=c[3])
        for i in range(0, len(up) - 5):
            d.line([up[i + 1], up[i + 2]], fill=GOLD2 + (255,))
        d.ellipse((17, 54 + lift // 3, 23, 60 + lift // 3), fill=GOLD2 + (255,))
        d.ellipse((18, 55 + lift // 3, 22, 59 + lift // 3), fill=c[4])
        # loose threads
        for k, x in enumerate((10, 18, 26, 34)):
            d.line([(x, 66 + k % 2 * 3), (x - 1 + (pose + k) % 3, 76 + k % 2 * 2)], fill=c[3])
        # the shroud between them
        d.polygon([(40, 14), (34, 16), (30, 24), (30, 40), (28, 58), (31, 70), (35, 66), (38, 77), (40, 74)], fill=c[2])
        d.polygon([(40, 18), (36, 20), (34, 30), (35, 52), (38, 66), (40, 66)], fill=c[3])
        d.line([(34, 40), (40, 43)], fill=GOLD + (255,))
        d.line([(33, 50), (40, 54)], fill=GOLD2 + (255,))
        # the hood, empty but for two lights
        d.polygon([(40, 8), (34, 11), (30, 19), (31, 30), (36, 35), (40, 36)], fill=c[3])
        d.polygon([(40, 13), (36, 15), (33, 21), (34, 28), (38, 32), (40, 32)], fill=OUT + (255,))
        e = (35, 21, 38, 23) if pose < 2 else (34, 20, 38, 24)
        d.rectangle(e, fill=EYE + (255,))
        d.point([(36, 22), (37, 21)], fill=EYE2 + (255,))
        # feelers
        d.line([(37, 9), (33, 3), (28, 2)], fill=GOLD + (255,))
    return outline(mirrored(left, 80))


def moth(pose, right=False):
    """The cloth moth, 24 x 24."""
    up = pose in (1, 2)
    im = Image.new("RGBA", (24, 24), CLEAR)
    d = ImageDraw.Draw(im)
    c = [x + (255,) for x in CLOTH]
    if up:
        d.polygon([(11, 14), (4, 3), (1, 6), (4, 14)], fill=c[2]); d.polygon([(12, 14), (19, 3), (22, 6), (19, 14)], fill=c[2])
        d.polygon([(10, 13), (5, 6), (5, 11)], fill=c[4]); d.polygon([(13, 13), (18, 6), (18, 11)], fill=c[4])
    else:
        d.polygon([(11, 11), (2, 8), (1, 13), (5, 18), (10, 16)], fill=c[2]); d.polygon([(12, 11), (21, 8), (22, 13), (18, 18), (13, 16)], fill=c[2])
        d.polygon([(10, 12), (4, 10), (5, 14)], fill=c[4]); d.polygon([(13, 12), (19, 10), (18, 14)], fill=c[4])
        d.point([(5, 12), (18, 12)], fill=GOLD + (255,))
    d.rectangle((10, 9, 13, 18), fill=c[1])
    d.rectangle((11, 10, 12, 17), fill=c[3])
    d.rectangle((10, 8, 13, 11), fill=c[0])
    x = 1 if right else 0
    d.point([(10 + x, 9), (12 + x, 9)], fill=(EYE2 if pose == 2 else EYE) + (255,))
    d.line([(10, 7), (8, 4)], fill=GOLD + (255,)); d.line([(13, 7), (15, 4)], fill=GOLD + (255,))
    d.line([(11, 19), (10, 21)], fill=c[3]); d.line([(12, 19), (13, 22)], fill=c[2])
    return outline(im)


def loom():
    """The great loom, 48 x 48."""
    im = Image.new("RGBA", (48, 48), CLEAR)
    d = ImageDraw.Draw(im)
    w = [P[k] + (255,) for k in "bht"]
    c = [x + (255,) for x in CLOTH]
    for x in (3, 40):                       # posts
        d.rectangle((x, 3, x + 4, 45), fill=w[1]); d.line([(x + 1, 4), (x + 1, 44)], fill=w[2]); d.line([(x + 4, 4), (x + 4, 45)], fill=w[0])
        d.rectangle((x - 1, 43, x + 5, 46), fill=w[0])
    for y in (5, 38):                       # beams
        d.rectangle((1, y, 46, y + 4), fill=w[1]); d.line([(1, y), (46, y)], fill=w[2]); d.line([(1, y + 4), (46, y + 4)], fill=w[0])
    for x in range(9, 39):                  # the warp, and the cloth so far
        d.line([(x, 10), (x, 37)], fill=c[3] if x % 2 else c[0])
    d.rectangle((9, 24, 38, 37), fill=c[1])
    for y in range(24, 38):
        for x in range(9, 39):
            if (x + y) % 4 == 0:
                im.putpixel((x, y), c[2])
    d.ellipse((19, 26, 28, 35), fill=GOLD + (255,)); d.ellipse((22, 25, 31, 33), fill=c[1])
    d.rectangle((7, 21, 40, 23), fill=w[2]); d.line([(7, 23), (40, 23)], fill=w[0])       # the reed
    d.rectangle((14, 18, 20, 20), fill=GOLD + (255,)); d.line([(14, 20), (20, 20)], fill=GOLD2 + (255,))         # the shuttle
    return outline(im)


def put(sheet, im, x, y):
    big = im.resize((im.width * 2, im.height * 2), Image.NEAREST)
    sheet.paste(big, (x, y))


def dyed(im, dye):
    """A row of people in other colours. dye: (from hue, to hue, new hue, saturation *, value *) in degrees."""
    out = im.copy()
    p = out.load()
    for y in range(out.height):
        for x in range(out.width):
            r, g, b, a = p[x, y]
            if not a:
                continue
            h, s, v = colorsys.rgb_to_hsv(r / 255, g / 255, b / 255)
            for lo, hi, nh, ks, kv in dye:
                if lo <= h * 360 < hi and s > 0.22 and v > 0.16:
                    r, g, b = (int(255 * k) for k in colorsys.hsv_to_rgb(nh / 360, min(1, s * ks), min(1, v * kv)))
                    p[x, y] = (r, g, b, a)
                    break
    return out


def main():
    name = "tiles.png"
    im = Image.open(handmade.base(name)).convert("RGBA")
    for n, t in ((475, salt(0)), (476, salt(1)), (477, art(SPOOL)), (478, lit_spool()), (479, art(KNOT)), (507, light_bridge()), (508, art(FLAX)), (509, art(ROADST))):
        stamp(im, t, n % 32 * 32, n // 32 * 32)
    im.save(handmade.out(name))

    name = "actors.png"
    im = Image.open(handmade.base(name)).convert("RGBA")
    row = lambda k: im.crop((0, k * 48, 640, k * 48 + 48))
    people = [dyed(row(9), [(150, 200, 232, 0.8, 1.05), (330, 361, 210, 0.45, 1.1), (0, 9, 210, 0.45, 1.1)]),           # a weaver, from the lady
              dyed(row(5), [(34, 60, 220, 0.35, 1.05), (330, 361, 236, 0.9, 0.9), (0, 12, 236, 0.9, 0.9)]),            # a merchant, from Yusuf
              dyed(row(6), [(250, 330, 350, 1.25, 1.0), (200, 250, 40, 0.5, 1.15)]),                                     # Master Layl, from Master Safa
              dyed(row(3), [(150, 210, 262, 0.9, 1.0)])]                                                              # Old Zaynab's brother, from the Elder
    for k, r in enumerate(people):
        im.paste(r, (0, 704 + k * 48))
    im.save(handmade.out(name))

    name = "actors2.png"
    im = Image.open(handmade.base(name)).convert("RGBA")
    for k in range(4):
        v = veil(min(k, 2) if k < 3 else 0)
        put(im, grey(v) if k == 3 else v, k * 160, 832)
        # cells: 0 1 the wings beat, 2 it strikes, 3 it is hurt; then 4 5 facing right
    for k in range(6):
        m = moth([0, 1, 2, 0, 0, 1][k], k > 3)
        put(im, grey(m) if k == 3 else m, 640 + k * 48, 832)
    put(im, loom(), 640, 896)
    stamp(im, art(WICK), 736, 576)
    im.save(handmade.out(name))
    print("wick_art.py: drew into tiles.png, actors.png and actors2.png")


if __name__ == "__main__":
    main()
