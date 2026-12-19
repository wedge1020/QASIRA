"""Dungeon props (transparent backgrounds unless a whole tile is a floor feature)."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"]


def brazier(frame):
    c = Cv(16, 16)
    c.shadow(2, 13, 13, 15, 80)
    c.ln(5, 12, 3, 14, ST[1]); c.ln(10, 12, 12, 14, ST[1]); c.vl(8, 12, 14, ST[1]); c.hl(5, 10, 14, ST[1])
    c.poly([(2, 9), (13, 9), (11, 13), (4, 13)], ST[2]); c.hl(2, 13, 9, ST[4]); c.vl(3, 10, 12, ST[3]); c.hl(5, 10, 13, ST[1])
    c.hl(3, 12, 8, ST[3])
    if frame is None:                         # unlit: ash and cold coals
        c.r(3, 7, 12, 8, VD[1]); c.px(5, 7, ST[2]); c.px(9, 7, ST[1]); c.px(7, 8, ST[3]); c.px(11, 7, ST[2])
    else:
        c.r(3, 7, 12, 8, FI[1]); c.hl(4, 11, 8, FI[0]) if False else None
        c.px(5, 8, FI[3]); c.px(9, 8, FI[3]); c.px(11, 8, FI[2])
        fl = [(8, 8), (5, 5), (11, 6)] if frame == 0 else [(8, 7), (5, 6), (11, 5)]
        for i, (x, hh) in enumerate(fl):
            lean = 0 if frame == 0 else (1 if i != 1 else -1)
            c.poly([(x - 2, 8), (x + lean, 8 - hh - 1), (x + 2, 8)], FI[2])
            c.poly([(x - 1, 8), (x + lean, 8 - hh + 2), (x + 1, 8)], FI[4])
            c.px(x, 7, FI[5]); c.px(x, 6, FI[5])
        if frame == 1:
            c.px(3, 2, FI[4]); c.px(12, 1, FI[3])
        else:
            c.px(13, 2, FI[4]); c.px(2, 3, FI[3])
    c.outline()
    if frame is not None:
        c.glow(8, 5, 8, FI[3], 70)
    return c


@tile("BRAZ")
def b_braz():
    return brazier(None)


@tile("BRAZ_L", 2, 1)
def b_braz_l():
    return strip(brazier(0), brazier(1))


def torch(frame):
    c = Cv(16, 16)
    c.glow(8, 6, 8, FI[3], 60)
    c.r(7, 8, 8, 14, WD[3]); c.vl(7, 8, 14, WD[4]); c.vl(8, 8, 14, WD[1])
    c.r(5, 10, 10, 11, ST[2]); c.hl(5, 10, 10, ST[4]); c.hl(5, 10, 11, ST[1])   # sconce ring
    c.r(6, 7, 9, 8, ST[2]); c.hl(6, 9, 7, ST[3])
    c.px(6, 12, ST[1]); c.px(9, 12, ST[1])
    top = 2 if frame == 0 else 3
    c.poly([(5, 7), (8, top), (11, 7)], FI[2]) if False else None
    sway = 0 if frame == 0 else 1
    c.poly([(6, 7), (7 + sway, top + 1), (8 + sway, top), (9, 7)], FI[2])
    c.poly([(7, 7), (8, top + 3 - sway), (9, 7)], FI[4])
    c.px(8, 6, FI[5]); c.px(8, 5, FI[5]); c.px(8 + sway, top + 2, FI[3])
    c.px(10 - sway * 2, top + 1, FI[4]) if frame else c.px(5, top + 2, FI[3])
    c.outline()
    return c


@tile("TORCH", 2, 1)
def b_torch():
    return strip(torch(0), torch(1))


def gate(open_):
    c = Cv(16, 32, VD[0])
    # frame jambs and lintel (stone)
    c.r(0, 0, 15, 31, VD[0])
    c.r(0, 0, 1, 31, ST[3]); c.vl(0, 0, 31, ST[4]); c.vl(1, 0, 31, ST[2])
    c.r(14, 0, 15, 31, ST[2]); c.vl(14, 0, 31, ST[3]); c.vl(15, 0, 31, ST[1])
    c.r(0, 0, 15, 4, ST[3]); c.hl(0, 15, 0, ST[5]); c.hl(0, 15, 1, ST[4]); c.hl(0, 15, 4, ST[1])
    c.r(5, 2, 10, 3, GO[3]); c.hl(5, 10, 2, GO[5])
    for y in range(5, 32):
        c.px(2, y, ST[1]); c.px(13, y, ST[1])
    # lower threshold
    c.r(0, 29, 15, 31, ST[3]); c.hl(0, 15, 29, ST[5]); c.hl(0, 15, 31, ST[1])
    if not open_:
        for x in (3, 6, 9, 12):
            c.r(x - 0, 5, x + 1, 28, GO[2]); c.vl(x, 5, 28, GO[4]); c.vl(x + 1, 5, 28, GO[1])
            c.px(x, 5, GO[5])
        for y in (12, 22):
            c.hl(2, 13, y, GO[3]); c.hl(2, 13, y + 1, GO[1])
        for x in (3, 6, 9, 12):
            c.px(x, 12, GO[5]) if False else None
        c.r(7, 15, 8, 18, GO[4]); c.px(7, 15, GO[5]); c.hl(7, 8, 18, GO[1])
    else:
        for x in (3, 6, 9, 12):                   # raised bars: only the tips show
            c.r(x, 5, x + 1, 8, GO[2]); c.vl(x, 5, 8, GO[4]); c.vl(x + 1, 5, 8, GO[1])
            c.px(x, 9, GO[3]); c.px(x + 1, 9, GO[1])
        c.hl(2, 13, 6, GO[3]); c.hl(2, 13, 7, GO[1])
        c.r(2, 10, 13, 28, VD[0])
        c.hl(2, 13, 29, ST[2]) if False else None
        for x in range(2, 14):                   # faint glow of floor beyond
            c.px(x, 28, VD[2] if x % 2 else VD[1])
    return c


@tile("GATE", 1, 2)
def b_gate():
    return gate(False)


@tile("GATEO", 1, 2)
def b_gateo():
    return gate(True)


def plate(down):
    c = Cv(16, 16)
    if not down:
        c.r(2, 2, 13, 13, ST[3]); c.hl(2, 13, 2, ST[5]); c.vl(2, 2, 13, ST[4]); c.hl(2, 13, 13, ST[1]); c.vl(13, 2, 13, ST[2])
        c.r(4, 4, 11, 11, ST[2]); c.hl(4, 11, 4, ST[1]); c.vl(4, 4, 11, ST[1]); c.hl(4, 11, 11, ST[4]); c.vl(11, 4, 11, ST[3])
        c.px(7, 7, GO[4]); c.px(8, 7, GO[3]); c.px(7, 8, GO[3]); c.px(8, 8, GO[2])
        c.px(7, 6, GO[2]); c.px(8, 9, GO[1]) if False else None
        c.shadow(2, 13, 14, 15, 80)
    else:
        c.r(2, 2, 13, 13, VD[1]); c.hl(2, 13, 2, VD[0]); c.vl(2, 2, 13, VD[0]); c.hl(2, 13, 13, ST[2]); c.vl(13, 2, 13, ST[2])
        c.r(3, 3, 12, 12, ST[1]); c.hl(3, 12, 3, ST[0]); c.vl(3, 3, 12, ST[0])
        c.r(5, 5, 10, 10, ST[2]); c.hl(5, 10, 10, ST[3]); c.vl(10, 5, 10, ST[3])
        c.px(7, 7, GO[2]); c.px(8, 7, GO[1]); c.px(7, 8, GO[1]); c.px(8, 8, GO[1])
    c.outline()
    return c


@tile("PLATE")
def b_plate():
    return plate(False)


@tile("PLATED")
def b_plated():
    return plate(True)


def stairs(down):
    c = Cv(16, 16, ST[2])
    for i in range(4):
        y0 = i * 4
        if down:
            top = mix(ST[3], VD[1], i * 0.22)
            face = mix(ST[1], VD[0], i * 0.3)
            c.r(2, y0, 13, y0 + 1, top); c.r(2, y0 + 2, 13, y0 + 3, face)
        else:
            top = mix(ST[4], ST[3], i * 0.25)
            face = mix(ST[2], ST[1], 0.3 + i * 0.1)
            c.r(2, y0, 13, y0 + 1, face); c.r(2, y0 + 2, 13, y0 + 3, top)
            c.hl(2, 13, y0 + 3, mix(top, (255, 255, 255), .2)) if False else None
    c.r(0, 0, 1, 15, ST[3]); c.vl(0, 0, 15, ST[4]); c.r(14, 0, 15, 15, ST[1]); c.vl(15, 0, 15, ST[0])
    c.vl(2, 0, 15, ST[1]) if down else None
    if down:
        c.hl(2, 13, 0, ST[1]); c.r(2, 12, 13, 15, VD[0])
    else:
        c.hl(2, 13, 15, ST[5]); c.hl(2, 13, 0, ST[1])
    return c


@tile("STAIRS_D")
def b_stairs_d():
    return stairs(True)


@tile("STAIRS_U")
def b_stairs_u():
    return stairs(False)


@tile("CRACK")
def b_crack():
    c = Cv(16, 16)
    pts = [(1, 3), (3, 4), (4, 6), (6, 7), (7, 9), (9, 10), (10, 12), (13, 13)]
    for (a, b) in zip(pts, pts[1:]):
        c.ln(a[0], a[1], b[0], b[1], VD[0])
    for (a, b) in zip(pts, pts[1:]):
        c.px(a[0] + 1, a[1] + 1, ST[3]) if c.get(a[0] + 1, a[1] + 1)[3] == 0 else None
    c.ln(6, 7, 4, 10, VD[0]); c.px(3, 11, VD[0]); c.px(8, 10, ST[3]) if False else None
    c.px(5, 5, ST[0]); c.px(11, 11, ST[2]); c.px(12, 11, ST[3])
    return c


@tile("PILLAR", 1, 2)
def b_pillar():
    c = Cv(16, 32)
    c.shadow(1, 28, 14, 31, 80)
    c.r(2, 25, 13, 29, ST[3]); c.hl(2, 13, 25, ST[5]); c.hl(2, 13, 29, ST[1]); c.vl(2, 25, 29, ST[4]); c.vl(13, 25, 29, ST[1])
    c.r(4, 8, 11, 25, ST[3]); c.vl(4, 8, 25, ST[5]); c.vl(5, 8, 25, ST[4]); c.vl(9, 8, 25, ST[2]); c.vl(10, 8, 25, ST[1]); c.vl(11, 8, 25, ST[0])
    c.vl(7, 9, 24, mix(ST[3], ST[4], .5))
    c.r(2, 4, 13, 8, ST[3]); c.hl(2, 13, 4, ST[5]); c.hl(2, 13, 8, ST[1]); c.vl(2, 4, 8, ST[4]); c.vl(13, 4, 8, ST[1])
    c.r(3, 1, 12, 4, ST[4]); c.hl(3, 12, 1, ST[5]); c.hl(3, 12, 4, ST[2]); c.vl(12, 1, 4, ST[2])
    for y in (13, 18):
        c.hl(4, 11, y, ST[1])
    c.outline()
    return c


@tile("RUBBLE")
def b_rubble():
    c = Cv(16, 16)
    c.shadow(1, 12, 14, 15, 72)
    for (x0, y0, x1, y1) in ((1, 8, 7, 13), (6, 5, 12, 12), (9, 9, 14, 14), (3, 11, 8, 14)):
        c.shade_el(x0, y0, x1, y1, ST, 1, 4, bias=0.3)
    c.px(8, 6, ST[5]); c.px(3, 9, ST[5]); c.px(11, 10, ST[4])
    c.outline()
    return c


@tile("SARC", 2, 1)
def b_sarc():
    c = Cv(32, 16)
    c.shadow(1, 12, 30, 15, 72)
    c.r(1, 3, 30, 13, ST[2]); c.hl(1, 30, 3, ST[5])
    c.r(1, 4, 30, 9, ST[4]); c.hl(1, 30, 4, ST[5]); c.vl(1, 4, 9, ST[5]); c.vl(30, 4, 9, ST[3]); c.hl(1, 30, 9, ST[3])
    c.r(1, 10, 30, 13, ST[2]); c.hl(1, 30, 10, ST[3]); c.hl(1, 30, 13, ST[0]); c.vl(30, 10, 13, ST[1])
    for x in range(4, 30, 4):
        c.vl(x, 11, 12, ST[1])
    # carved figure and trim
    c.hl(3, 28, 5, GO[2]); c.hl(3, 28, 8, GO[1]) if False else None
    c.el(4, 5, 8, 8, GO[3]); c.px(5, 6, GO[5]); c.hl(10, 26, 6, GO[3]); c.hl(10, 26, 7, GO[1])
    c.px(12, 5, GO[3]); c.px(16, 5, GO[3]); c.px(20, 5, GO[3]); c.px(24, 5, GO[3])
    c.outline()
    return c


@tile("RUNE", 3, 3)
def b_rune():
    c = Cv(48, 48)
    cx = cy = 24

    def layer(col, dx, dy, shape):
        lc = Cv(48, 48)
        shape(lc, col, dx, dy)
        return lc

    def ring(r, thick=1):
        def f(lc, col, dx, dy):
            for y in range(48):
                for x in range(48):
                    d = math.hypot(x + .5 - cx - dx, y + .5 - cy - dy)
                    if r - thick <= d < r:
                        lc.px(x, y, col)
        return f

    def poly(n, r, rot):
        def f(lc, col, dx, dy):
            pts = [(cx + dx + r * math.cos(rot + i * 2 * math.pi / n), cy + dy + r * math.sin(rot + i * 2 * math.pi / n)) for i in range(n)]
            for i in range(n):
                a, b = pts[i], pts[(i + 1) % n]
                lc.ln(int(round(a[0])), int(round(a[1])), int(round(b[0])), int(round(b[1])), col)
        return f

    def poly8(r):
        def f(lc, col, dx, dy):
            pts = [(cx + dx + r * math.cos(i * math.pi / 4 + math.pi / 8), cy + dy + r * math.sin(i * math.pi / 4 + math.pi / 8)) for i in range(8)]
            for i in range(8):
                a, b = pts[i], pts[(i + 1) % 8]
                lc.ln(int(round(a[0])), int(round(a[1])), int(round(b[0])), int(round(b[1])), col)
        return f

    def star(r, rot):
        def f(lc, col, dx, dy):
            pts = [(cx + dx + r * math.cos(rot + i * math.pi / 4), cy + dy + r * math.sin(rot + i * math.pi / 4)) for i in range(8)]
            for i in range(8):
                a, b = pts[i], pts[(i + 3) % 8]
                lc.ln(int(round(a[0])), int(round(a[1])), int(round(b[0])), int(round(b[1])), col)
        return f

    def ticks(r0, r1, n):
        def f(lc, col, dx, dy):
            for i in range(n):
                a = i * 2 * math.pi / n
                lc.ln(int(cx + dx + r0 * math.cos(a)), int(cy + dy + r0 * math.sin(a)), int(cx + dx + r1 * math.cos(a)), int(cy + dy + r1 * math.sin(a)), col)
        return f

    def disc(r):
        def f(lc, col, dx, dy):
            for y in range(48):
                for x in range(48):
                    if math.hypot(x + .5 - cx - dx, y + .5 - cy - dy) < r:
                        lc.px(x, y, col)
        return f
    shapes = [(ring(22, 1), VI[3]), (ring(20, 1), VI[3]), (ticks(17, 19, 16), VI[4]), (ring(15, 1), VI[3]),
              (star(14.5, math.pi / 8), GO[3]), (poly8(10.5), GO[2]), (ring(8, 1), VI[4]), (disc(3.2), FI[3])]
    for shape, col in shapes:                    # engraved: dark offset first, then the glowing line
        c.paste(layer(VD[0], 1, 1, shape), 0, 0)
    for shape, col in shapes:
        c.paste(layer(col, 0, 0, shape), 0, 0)
    c.px(23, 23, FI[5]); c.px(24, 23, FI[4])
    return c
