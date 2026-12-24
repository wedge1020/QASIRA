"""Opaque ground, autotiles and wall faces for Embers of Qasira."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN = RAMPS["indigo"]


def wp(c, x, y, col):
    c.px(x % 16, y % 16, col)


# ---------------------------------------------------------------- plain ground
def sand_tile(v):
    c = Cv(16, 16, SA[3])
    lit, dark = SA[4], SA[2]

    def ripple(x, y, n):
        for i in range(n):
            wp(c, x + i, y, dark)
        for i in range(1, n - 1):
            wp(c, x + i, y - 1, lit)

    def pebble(x, y):
        wp(c, x, y, dark); wp(c, x + 1, y, dark); wp(c, x + 1, y + 1, SA[1] if False else dark)
        wp(c, x, y - 1, lit)
    if v == 1:
        ripple(2, 5, 5); ripple(9, 12, 4)
    elif v == 2:
        pebble(4, 4); pebble(11, 11)
    elif v == 3:
        ripple(8, 4, 4); pebble(3, 11)
    return c


def sand_strip():
    return strip(*[sand_tile(i) for i in range(4)])


def pave_tile(v):
    mortar = mix(PL[1], PL[2], .7)
    c = Cv(16, 16, PL[2])
    joints = {0: ([5, 13], [1, 9]), 1: ([2, 10], [6, 14]), 2: ([8], [3, 11]), 3: ([4, 12], [0, 8])}[v]
    for row, js in zip((0, 8), joints):
        for y in range(8):
            for x in range(16):
                col = PL[2]
                if y == 7:
                    col = mortar
                elif x in js:
                    col = mortar
                elif y == 0 or (x - 1) % 16 in js:
                    col = mix(PL[2], PL[3], .45)
                elif y == 6:
                    col = mix(PL[2], PL[1], .35)
                wp(c, x, row + y, col)
    if v == 1:
        wp(c, 7, 3, mortar); wp(c, 8, 4, mortar)
    elif v == 2:
        wp(c, 11, 12, mortar); wp(c, 12, 12, PL[3]); wp(c, 3, 4, mortar)
    elif v == 3:
        c.ln(10, 1, 12, 5, mortar)
    return c


def floor_tile(v):
    mortar = mix(ST[0], ST[1], .45)
    c = Cv(16, 16, ST[1])
    slabs = {0: ([0, 8], [4, 12]), 1: ([3, 11], [0, 8]), 2: ([6], [2, 10]), 3: ([0, 8], [5, 13])}[v]
    for row, js in zip((0, 8), slabs):
        for y in range(8):
            for x in range(16):
                col = ST[1]
                if y == 7 or x in js:
                    col = mortar
                elif y == 0 or (x - 1) % 16 in js:
                    col = mix(ST[1], ST[2], .35)
                elif y == 6 and x % 3:
                    col = mix(ST[1], ST[0], .35)
                wp(c, x, row + y, col)
    if v == 1:
        c.ln(9, 9, 11, 12, mortar); c.px(12, 13, mortar)
    elif v == 2:
        for p in ((4, 3), (5, 3), (5, 4)):
            c.px(*p, mix(ST[1], ST[2], .6))
    elif v == 3:
        c.px(10, 3, mortar); c.px(11, 3, mortar); c.px(11, 4, mortar)
    return c


def wood_tile(v):
    c = Cv(16, 16, WD[3])
    js = ([3, 11, 7, 14], [9, 1, 13, 5])[v]
    for k in range(4):
        y0 = k * 4
        for x in range(16):
            c.px(x, y0, mix(WD[3], WD[4], .4))
            c.px(x, y0 + 1, WD[3]); c.px(x, y0 + 2, mix(WD[3], WD[2], .35)); c.px(x, y0 + 3, WD[2])
        jx = js[k]
        c.vl(jx, y0, y0 + 2, WD[2]); c.px((jx + 2) % 16, y0 + 1, WD[1])
        c.px((jx + 7) % 16, y0 + 1, mix(WD[3], WD[2], .6)); c.px((jx + 8) % 16, y0 + 1, mix(WD[3], WD[2], .6))
    return c


@tile("SAND", 4, 1)
def b_sand():
    return sand_strip()


@tile("PAVE", 4, 1)
def b_pave():
    return strip(*[pave_tile(i) for i in range(4)])


@tile("FLOOR", 4, 1)
def b_floor():
    return strip(*[floor_tile(i) for i in range(4)])


@tile("WOOD", 2, 1)
def b_wood():
    return strip(wood_tile(0), wood_tile(1))


@tile("VOID", 1, 1)
def b_void():
    return Cv(16, 16, VD[0])


@tile("HTOP", 1, 1)
def b_htop():
    c = Cv(16, 16, mix(ST[0], VD[1], .4))
    for y in range(16):
        for x in range(16):
            if (x + (y // 4) * 4) % 8 == 0 and y % 4 != 3 or y % 4 == 3:
                c.px(x, y, mix(ST[0], VD[0], .5))
    c.hl(0, 15, 15, mix(PL[0], ST[0], .5))
    c.hl(0, 15, 14, PL[0])
    return c


# ---------------------------------------------------------------- rug
@tile("RUG", 3, 3)
def b_rug():
    c = Cv(48, 48)
    for y in range(48):
        for x in range(48):
            d = min(x, y, 47 - x, 47 - y)
            if d == 0:
                col = RD[0]
            elif d == 1:
                col = GO[2]
            elif d == 2:
                col = RD[3]
            elif d == 3:
                col = RD[2]
            elif d == 4:
                col = GO[3] if (x + y) % 2 == 0 else GO[2]
            elif d == 5:
                col = RD[1]
            else:
                u, v = x % 8, y % 8
                col = IN[1]
                if abs(u - 3.5) + abs(v - 3.5) <= 2.5:
                    col = RD[2]
                if abs(u - 3.5) + abs(v - 3.5) <= 1.0:
                    col = GO[3]
                if u == 0 and v == 0:
                    col = IN[2]
            # notched corners
            if min(x, 47 - x) + min(y, 47 - y) < 2:
                c.px(x, y, (0, 0, 0, 0)); continue
            c.px(x, y, col)
    for x in range(2, 46, 3):          # fringe tassels top and bottom would break 9-slice: keep out
        pass
    return c


# ---------------------------------------------------------------- autotile engine
def autotile(interior, outside, rim_in, rim_out, E=3, ES=None, R=5, post=None):
    """16 tiles (index = mask of SAME neighbours N=1 E=2 S=4 W=8) in a row.
    interior/outside(x,y)->colour; rim_in(d,lit,x,y,base)/rim_out(d,shade,x,y,base)->colour."""
    ES = E if ES is None else ES
    out = Cv(256, 16)
    for mask in range(16):
        n, e, s, w = (bool(mask & 1), bool(mask & 2), bool(mask & 4), bool(mask & 8))
        eN, eE, eS, eW = (0 if n else E), (0 if e else E), (0 if s else ES), (0 if w else E)
        ins = [[False] * 16 for _ in range(16)]
        for y in range(16):
            for x in range(16):
                v = eW <= x <= 15 - eE and eN <= y <= 15 - eS
                if v:
                    for (ex, ey, cx, cy, hx, hy) in (
                            (eW, eN, eW + R, eN + R, x < eW + R, y < eN + R),
                            (eE, eN, 16 - eE - R, eN + R, x >= 16 - eE - R, y < eN + R),
                            (eW, eS, eW + R, 16 - eS - R, x < eW + R, y >= 16 - eS - R),
                            (eE, eS, 16 - eE - R, 16 - eS - R, x >= 16 - eE - R, y >= 16 - eS - R)):
                        if ex > 0 and ey > 0 and hx and hy and (x + .5 - cx) ** 2 + (y + .5 - cy) ** 2 > R * R:
                            v = False
                ins[y][x] = v

        def look(x, y, dx, dy, want):
            for k in range(1, 5):
                xx, yy = x + dx * k, y + dy * k
                if not (0 <= xx < 16 and 0 <= yy < 16):
                    return 99
                if ins[yy][xx] == want:
                    return k
            return 99
        t = Cv(16, 16)
        for y in range(16):
            for x in range(16):
                if ins[y][x]:
                    base = interior(x, y)
                    ds = {k: look(x, y, *v, False) for k, v in (("N", (0, -1)), ("S", (0, 1)), ("W", (-1, 0)), ("E", (1, 0)))}
                    d = min(ds.values())
                    lit = min(ds["N"], ds["W"]) <= min(ds["S"], ds["E"])
                    col = rim_in(d - 1, lit, x, y, base) if d <= 3 else base
                else:
                    base = outside(x, y)
                    ds = {k: look(x, y, *v, True) for k, v in (("N", (0, -1)), ("S", (0, 1)), ("W", (-1, 0)), ("E", (1, 0)))}
                    d = min(ds.values())
                    sh = min(ds["N"], ds["W"]) <= min(ds["S"], ds["E"])
                    col = rim_out(d - 1, sh, x, y, base) if d <= 3 else base
                if post:
                    col = post(mask, x, y, col, (not n, not e, not s, not w), ins[y][x])
                t.px(x, y, col)
        out.paste(t, mask * 16, 0)
    return out


def sand_out(x, y):
    return SA[3]


# PAVE on sand
@tile("PAVE_A", 16, 1)
def b_pave_a():
    base = pave_tile(0)
    mortar = mix(PL[1], PL[2], .7)

    def rin(d, lit, x, y, b):
        if d == 0:
            return mix(PL[2], PL[3], .6) if lit else PL[1]
        return b

    def rout(d, sh, x, y, b):
        if d == 0:
            return SA[2] if (sh or (x + y) % 2) else SA[3]
        if d == 1 and sh and (x + y) % 2 == 0:
            return SA[2]
        return b
    return autotile(lambda x, y: base.p[x, y][:3], sand_out, rin, rout, E=2, R=4)


# GRASS on sand
def grass_interior():
    c = Cv(16, 16, GR[3])
    for (x, y) in ((2, 3), (9, 2), (5, 10), (13, 8), (10, 14), (1, 14)):
        c.px(x, y, GR[2]); c.px(x, y - 1, GR[2]); c.px(x + 1, y - 2, GR[4])
    for (x, y) in ((6, 5), (14, 12), (3, 7)):
        c.px(x, y, GR[4])
    return c


@tile("GRASS_A", 16, 1)
def b_grass_a():
    g = grass_interior()

    def rin(d, lit, x, y, b):
        if d == 0:
            return GR[4] if lit else GR[1]
        if d == 1 and not lit:
            return GR[2]
        if d == 1 and (x + y) % 3 == 0:
            return GR[4]
        return b

    def rout(d, sh, x, y, b):
        if d == 0:
            return SA[2]
        if d == 1 and sh:
            return SA[2] if (x + y) % 2 == 0 else b
        return b
    return autotile(lambda x, y: g.p[x, y][:3], sand_out, rin, rout, E=3, R=6)


# WATER on sand, two frames
def water_interior(frame, base, light, glint, dark):
    c = Cv(16, 16, base)
    for y in ((3, 11) if base != TL[0] else ()):
        for x in range(16):
            if (x // 2 + y) % 4 == 0:
                c.px(x, y, mix(base, light, .45))
    spots = [(3, 4, 3), (10, 12, 2), (11, 2, 2), (4, 11, 2)] if base != TL[0] else [(3, 4, 2), (10, 11, 2)]
    for i, (x, y, n) in enumerate(spots):
        dx = 0 if frame == 0 else (2 if i % 2 else -2)
        dy = 0 if frame == 0 else 1
        for k in range(n):
            c.px(x + dx + k, y + dy, glint if (i + k) % 2 == 0 else light)
    return c


def water_tile(frame):
    w = water_interior(frame, IC[1], IC[2], IC[4], IC[0])

    def rin(d, lit, x, y, b):
        if d == 0:
            return IC[0] if lit else IC[3]
        if d == 1:
            return mix(IC[1], IC[0], .55) if lit else IC[2]
        return b

    def rout(d, sh, x, y, b):
        if d == 0:
            return SA[0]
        if d == 1:
            return SA[1]
        if d == 2 and (x + y) % 2 == 0:
            return SA[2]
        return b
    return autotile(lambda x, y: w.p[x, y][:3], sand_out, rin, rout, E=3, R=6)


@tile("WATER_A", 16, 1)
def b_water_a():
    return water_tile(0)


@tile("WATER_B", 16, 1)
def b_water_b():
    return water_tile(1)


# dark cistern water on FLOOR
def dwater_tile(frame):
    w = water_interior(frame, TL[0], TL[1], TL[3], VD[0])
    fl = floor_tile(0)

    def rin(d, lit, x, y, b):
        if d == 0:
            return VD[0] if lit else TL[2]
        if d == 1:
            return VD[1] if lit else TL[1]
        return b

    def rout(d, sh, x, y, b):
        if d == 0:
            return ST[0]
        return b
    return autotile(lambda x, y: w.p[x, y][:3], lambda x, y: fl.p[x, y][:3], rin, rout, E=2, R=4)


@tile("DWATER_A", 16, 1)
def b_dwater_a():
    return dwater_tile(0)


@tile("DWATER_B", 16, 1)
def b_dwater_b():
    return dwater_tile(1)


# CLIFF plateau top on sand
@tile("CLIFF_A", 16, 1)
def b_cliff_a():
    top = Cv(16, 16, SA[2])
    for (x, y, n) in ((3, 4, 4), (9, 10, 3), (12, 3, 2)):
        for k in range(n):
            top.px(x + k, y, SA[1])
        top.px(x + 1, y - 1, SA[3])
    for (x, y) in ((6, 13), (1, 9), (13, 7)):
        top.px(x, y, SA[3])

    def rin(d, lit, x, y, b):
        if d == 0:
            return SA[4] if lit else SA[1]
        if d == 1:
            return SA[3] if lit else mix(SA[1], SA[2], .5)
        return b

    def rout(d, sh, x, y, b):
        if d == 0:
            return SA[0]
        if d == 1 and sh:
            return SA[1] if (x + y) % 2 == 0 else SA[2]
        return b

    def post(mask, x, y, col, miss, inside):
        if miss[2] and inside:
            if y == 14:
                return SA[4]
            if y == 15:
                return SA[3]
        return col
    return autotile(lambda x, y: top.p[x, y][:3], sand_out, rin, rout, E=3, ES=0, R=6, post=post)


# dungeon wall top
@tile("DWALL_A", 16, 1)
def b_dwall_a():
    top = Cv(16, 16, ST[0])
    for y in range(16):
        for x in range(16):
            if y % 5 == 4 or (x + (y // 5) * 5) % 8 == 7 and y % 5 != 4:
                top.px(x, y, VD[1])
            elif y % 5 == 0 and x % 3 != 1:
                top.px(x, y, mix(ST[0], ST[1], .4))

    def post(mask, x, y, col, miss, inside):
        n, e, s, w = miss
        dist = min(x if w else 99, 15 - x if e else 99, y if n else 99, 15 - y if s else 99)
        if dist == 0:
            return ST[3] if (x if w else 99) <= 0 or y == 0 else ST[2]
        if dist == 1:
            return ST[2] if (n and y == 1) or (w and x == 1) else ST[1]
        return col
    return autotile(lambda x, y: top.p[x, y][:3], lambda x, y: ST[0], lambda d, l, x, y, b: b,
                    lambda d, s, x, y, b: b, E=0, ES=0, R=2, post=post)


# ---------------------------------------------------------------- faces
def cliff_face_px(x, y, row, part):
    """Colour of cliff face at tile column x, row (0/1), part L/M/R (None = sand)."""
    col = SA[1]
    # vertical strata: lit left side of each column block, dark cracks
    cx = x % 16
    if cx in (4, 11):
        col = mix(SA[0], SA[1], .5)
    elif cx in (5, 12):
        col = SA[2]
    elif cx in (6, 13):
        col = mix(SA[1], SA[2], .5)
    gy = y + row * 16
    if gy in (9, 20):
        col = mix(SA[0], SA[1], .5) if cx not in (5, 12) else col
    if gy in (10,):
        col = mix(col, SA[2], .5)
    if gy < 2:
        col = SA[0] if gy == 0 else mix(SA[0], SA[1], .5)
    return col


def cliff_tile(row, part):
    c = Cv(16, 16)
    foot = [2, 1, 1, 0, 1, 2, 3, 2, 1, 0, 0, 1, 2, 2, 1, 1]
    E = 3
    for y in range(16):
        for x in range(16):
            sand = False
            if part == "L" and x < E:
                sand = True
            if part == "R" and x > 15 - E:
                sand = True
            if row == 1 and y > 15 - foot[x]:
                sand = True
            # rounded lower outer corners
            if row == 1 and part == "L" and x < E + 4 and y > 11 and (x + .5 - (E + 4)) ** 2 + (y + .5 - 11) ** 2 > 16:
                sand = True
            if row == 1 and part == "R" and x > 15 - E - 4 and y > 11 and (x + .5 - (15 - E - 3)) ** 2 + (y + .5 - 11) ** 2 > 16:
                sand = True
            col = SA[3] if sand else cliff_face_px(x, y, row, part)
            if not sand:
                if part == "L" and x == E:
                    col = SA[2]
                if part == "R" and x == 15 - E:
                    col = SA[0]
                if row == 1 and y >= 12 and not sand:
                    col = mix(col, SA[2], .35) if y < 15 else col
            c.px(x, y, col)
    if row == 1:   # contact shadow on the sand under the foot
        for x in range(16):
            y = 15 - foot[x]
            if foot[x] and 0 <= y < 16 and c.p[x, y][:3] == SA[3]:
                c.px(x, y, SA[2])
    # ragged left/right edge in the upper row
    if row == 0 and part == "L":
        c.px(E, 6, SA[3]); c.px(E, 7, SA[2]); c.px(E + 1, 3, SA[2])
    if row == 0 and part == "R":
        c.px(15 - E, 9, SA[3]); c.px(15 - E - 1, 12, SA[0])
    return c


@tile("CLIFF_F", 3, 2)
def b_cliff_f():
    o = Cv(48, 32)
    for row in (0, 1):
        for i, part in enumerate("LMR"):
            o.paste(cliff_tile(row, part), i * 16, row * 16)
    return o


def dwall_face(v):
    c = Cv(16, 16, ST[2])
    for y in range(16):
        for x in range(16):
            r = y // 4
            off = 0 if r % 2 == 0 else 4
            if y % 4 == 3 or (x + off) % 8 == 7:
                col = ST[0] if y % 4 == 3 else ST[1]
            elif y % 4 == 0:
                col = ST[3] if (x + off) % 8 != 0 else ST[2]
            else:
                col = ST[2]
            c.px(x, y, col)
    for x in range(16):               # shaded foot
        c.px(x, 15, ST[0]); c.px(x, 14, ST[1])
    for x in range(16):               # shadow under the top rim
        pass
    if v == 1:
        for (x, y) in ((3, 5), (12, 9)):
            c.px(x, y, ST[1]); c.px(x + 1, y, ST[1])
    elif v == 2:
        for p in ((7, 0), (7, 1), (8, 2), (8, 3), (7, 4), (6, 5), (6, 6), (7, 7), (8, 8), (8, 9), (9, 10), (9, 11)):
            c.px(*p, VD[0])
        for p in ((8, 1), (9, 3), (8, 4), (7, 6), (9, 9)):
            c.px(*p, ST[1])
    elif v == 3:
        c.r(4, 4, 11, 11, VD[0])
        c.r(5, 3, 10, 3, ST[1]); c.r(4, 4, 4, 11, ST[1]); c.hl(4, 11, 12, ST[1])
        for x in (6, 8, 10):
            c.vl(x, 5, 11, ST[1])
        c.hl(5, 10, 6, ST[0]); c.hl(5, 10, 9, ST[0])
        for p in ((7, 13), (8, 13), (7, 14), (8, 14)):
            c.px(*p, TL[1])
        c.px(7, 15, TL[2])
    return c


@tile("DWALL_F", 4, 1)
def b_dwall_f():
    return strip(*[dwall_face(i) for i in range(4)])


def hwall(part):
    c = Cv(16, 16, PL[3])
    for y in range(16):
        for x in range(16):
            if y <= 1:
                c.px(x, y, mix(PL[2], PL[3], .5) if y == 1 else PL[2])
    for (x, y) in ((3, 5), (11, 8), (7, 3)):
        c.px(x, y, PL[2]); c.px(x + 1, y, PL[2])
    c.px(9, 6, PL[4]); c.px(2, 9, PL[4])
    # skirting board
    c.hl(0, 15, 10, PL[1])
    c.hl(0, 15, 11, WD[4])
    c.r(0, 12, 15, 14, WD[3])
    c.hl(0, 15, 15, WD[1])
    for x in range(16):
        if x % 8 == 7:
            c.vl(x, 12, 14, WD[2])
    if part == "L":
        c.vl(0, 0, 15, WD[1]); c.vl(1, 0, 10, PL[4]); c.vl(1, 11, 14, WD[4])
    if part == "R":
        c.vl(15, 0, 15, WD[1]); c.vl(14, 0, 10, PL[2]); c.vl(14, 11, 14, WD[2])
    return c


@tile("HWALL", 3, 1)
def b_hwall():
    return strip(hwall("L"), hwall("M"), hwall("R"))


# ---------------------------------------------------------------- bridges
def bridge(vertical):
    c = Cv(16, 16, WD[0])
    if not vertical:
        for x in range(16):
            for y in range(4, 12):
                col = WD[3]
                if x % 4 == 3:
                    col = WD[1]
                elif x % 4 == 0:
                    col = WD[4]
                c.px(x, y, col)
        for y in range(4, 12):
            if y == 4:
                for x in range(16):
                    c.px(x, y, mix(c.p[x, y][:3], WD[1], .5))
        for rail in (0, 12):
            c.hl(0, 15, rail, WD[1] if rail else WD[0])
            c.hl(0, 15, rail + 1, WD[5]); c.hl(0, 15, rail + 2, WD[4]); c.hl(0, 15, rail + 3, WD[2])
        for rail in (0, 11):
            c.r(7, rail, 8, rail + 4, WD[3]); c.px(7, rail, WD[5]); c.px(8, rail, WD[4]); c.vl(8, rail + 1, rail + 4, WD[2])
        c.hl(0, 15, 15, WD[0])
    else:
        for y in range(16):
            for x in range(4, 12):
                col = WD[3]
                if y % 4 == 3:
                    col = WD[1]
                elif y % 4 == 0:
                    col = WD[4]
                c.px(x, y, col)
        for rail in (0, 12):
            c.vl(rail, 0, 15, WD[0] if rail == 0 else WD[1])
            c.vl(rail + 1, 0, 15, WD[5]); c.vl(rail + 2, 0, 15, WD[4]); c.vl(rail + 3, 0, 15, WD[2])
        for rail in (1, 11):
            c.r(rail - 1 if rail == 1 else rail, 7, rail + 3 if rail == 1 else rail + 4, 8, WD[3])
        c.vl(15, 0, 15, WD[0])
    return c


@tile("BRIDGE_H")
def b_bridge_h():
    return bridge(False)


@tile("BRIDGE_V")
def b_bridge_v():
    return bridge(True)
