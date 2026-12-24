"""Town building kit and town props (transparent backgrounds)."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI, SK = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"], RAMPS["skin"]


def assemble(w, h, parts):
    """parts: {(col,row): Cv16}"""
    o = Cv(16 * w, 16 * h)
    for (c, r), t in parts.items():
        o.paste(t, c * 16, r * 16)
    return o


# ----------------------------------------------------------------- wall
def wall_tile(row, part):
    c = Cv(16, 16, PL[3])
    if row == 0:
        c.hl(0, 15, 0, PL[0]); c.hl(0, 15, 1, PL[1]); c.hl(0, 15, 2, PL[2])
        c.hl(0, 15, 3, mix(PL[2], PL[3], .5))
    for (x, y) in ((3, 8), (10, 12), (6, 5)):
        c.px(x, y, PL[2]); c.px(x + 1, y, PL[2])
    c.px(12, 7, PL[4]); c.px(2, 13, PL[4]); c.px(9, 10, PL[2])
    if row == 1:
        for (x, y) in ((4, 3), (11, 6)):
            c.px(x, y, PL[2]); c.px(x + 1, y, PL[2]); c.px(x + 1, y + 1, PL[2])
        c.hl(0, 15, 11, PL[2])
        c.hl(0, 15, 12, SA[3]); c.r(0, 13, 15, 14, SA[2]); c.hl(0, 15, 15, OUTLINE)
        for x in range(16):
            if x % 8 == 4:
                c.vl(x, 13, 14, SA[1])
    if part == "L":
        c.vl(0, 0, 15, OUTLINE); c.vl(1, 4 if row == 0 else 0, 11 if row else 15, PL[5]); c.vl(2, 4 if row == 0 else 0, 11 if row else 15, PL[4])
        if row == 1:
            c.vl(1, 12, 14, SA[4]); c.px(0, 15, OUTLINE)
    if part == "R":
        c.vl(15, 0, 15, OUTLINE); c.vl(14, 3 if row == 0 else 0, 11 if row else 14, PL[2]); c.vl(13, 4 if row == 0 else 0, 11 if row else 14, mix(PL[2], PL[3], .5))
        if row == 1:
            c.vl(14, 12, 14, SA[1])
    return c


@tile("WALL", 3, 2)
def b_wall():
    return assemble(3, 2, {(i, r): wall_tile(r, p) for r in (0, 1) for i, p in enumerate("LMR")})


@tile("WIN")
def b_win():
    c = wall_tile(0, "M")
    # arched window frame
    for y in range(5, 15):
        for x in range(3, 13):
            arch = y >= 8 or (x + .5 - 8) ** 2 / 25 + (y + .5 - 8) ** 2 / 9.0 <= 1.0
            if arch:
                c.px(x, y, SA[4] if (x in (3, 12) or y == 5) else SA[3])
    for y in range(6, 14):
        for x in range(4, 12):
            arch = y >= 8 or (x + .5 - 8) ** 2 / 16 + (y + .5 - 8) ** 2 / 4.0 <= 1.0
            if arch:
                c.px(x, y, GO[4] if (x + y) % 2 == 0 else GO[3])
    for x in (6, 9):
        c.vl(x, 6, 13, TR[1])
    c.hl(4, 11, 10, TR[1]); c.px(4, 7, GO[5]); c.px(5, 6, GO[5])
    c.vl(11, 9, 13, GO[2])
    c.hl(2, 13, 14, SA[2]); c.hl(2, 13, 15, SA[1])
    c.vl(2, 8, 13, PL[2]); c.vl(13, 8, 13, PL[2])
    return c


def door(open_):
    c = Cv(16, 32)
    c.paste(wall_tile(0, "M"), 0, 0)
    c.paste(wall_tile(1, "M"), 0, 16)
    c.r(0, 16, 15, 31, PL[3])
    c.r(0, 25, 15, 31, PL[3])
    c.paste(wall_tile(1, "M").sub(0, 0, 16, 10), 0, 16)
    for y in range(4, 32):
        for x in range(2, 14):
            arch = y >= 10 or (x + .5 - 8) ** 2 / 36 + (y + .5 - 10) ** 2 / 36.0 <= 1.0
            if arch:
                c.px(x, y, SA[4] if x == 2 or y == 4 else SA[3])
    for y in range(5, 29):
        for x in range(3, 13):
            arch = y >= 10 or (x + .5 - 8) ** 2 / 25 + (y + .5 - 10) ** 2 / 25.0 <= 1.0
            if not arch:
                continue
            if open_:
                col = VD[0] if x > 5 else VD[1]
                if x == 3:
                    col = WD[3]
                if x == 4:
                    col = WD[2]
                if x == 5:
                    col = WD[1]
                if y >= 26:
                    col = mix(col, GO[2], .35) if x > 5 else col
            else:
                col = WD[3]
                if (x - 3) % 3 == 2:
                    col = WD[1]
                elif (x - 3) % 3 == 0:
                    col = WD[4]
                if y in (14, 24):
                    col = WD[0] if x % 3 else WD[1]
            c.px(x, y, col)
    if not open_:
        c.px(10, 20, GO[4]); c.px(10, 21, GO[3]); c.px(9, 20, GO[2])
        for (x, y) in ((3, 14), (12, 14), (3, 24), (12, 24)):
            c.px(x, y, GO[3])
    c.r(1, 29, 14, 30, SA[3]); c.hl(1, 14, 29, SA[4]); c.hl(1, 14, 31, OUTLINE); c.vl(1, 29, 31, OUTLINE); c.vl(14, 29, 31, OUTLINE)
    c.vl(1, 4, 28, OUTLINE); c.vl(14, 4, 28, OUTLINE)
    c.hl(6, 9, 3, OUTLINE); c.px(4, 4, OUTLINE); c.px(5, 3, OUTLINE); c.px(10, 3, OUTLINE); c.px(11, 4, OUTLINE)
    c.px(3, 4, OUTLINE); c.px(12, 4, OUTLINE)
    return c


@tile("DOOR", 1, 2)
def b_door():
    return door(False)


@tile("DOORO", 1, 2)
def b_dooro():
    return door(True)


# ----------------------------------------------------------------- roofs
def roof_tile(rampc, row, part):
    R = rampc
    c = Cv(16, 16, mix(R[2], R[3], .5))
    # floor texture: clay tile courses
    for y in range(16):
        yy = y + row * 16
        for x in range(16):
            seam_x = 0 if (yy // 4) % 2 == 0 else 4
            if yy % 4 == 3:
                c.px(x, y, mix(R[2], R[1], .4))
            elif (x + seam_x) % 8 == 7:
                c.px(x, y, mix(R[2], R[1], .4))
            elif yy % 4 == 0 and x % 8 < 5:
                c.px(x, y, R[3])
    if row == 0:
        c.hl(0, 15, 0, OUTLINE); c.hl(0, 15, 1, R[5]); c.hl(0, 15, 2, R[4]); c.hl(0, 15, 3, R[3])
        c.hl(0, 15, 4, R[3]); c.hl(0, 15, 5, R[2]); c.hl(0, 15, 6, R[1]); c.hl(0, 15, 7, R[1])
        c.hl(0, 15, 8, mix(R[1], R[2], .5))
    else:
        c.hl(0, 15, 8, R[1])
        c.hl(0, 15, 9, R[5]); c.hl(0, 15, 10, R[4]); c.hl(0, 15, 11, R[3]); c.hl(0, 15, 12, R[3])
        c.hl(0, 15, 13, R[2]); c.hl(0, 15, 14, R[1]); c.hl(0, 15, 15, R[0])
    if part == "L":
        top = 0 if row == 0 else 0
        bot = 15 if row == 1 else 15
        c.r(1, 1 if row == 0 else 0, 3, 14 if row == 1 else 15, R[4]); c.vl(1, 1 if row == 0 else 0, 15 if row == 0 else 12, R[5])
        c.r(4, 3 if row == 0 else 0, 5, 12 if row == 1 else 15, R[1]); c.vl(5, 4 if row == 0 else 0, 12 if row == 1 else 15, R[0])
        c.vl(0, 0 if row == 1 else 0, 15, OUTLINE)
        if row == 1:
            c.r(1, 9, 3, 12, R[4]); c.vl(1, 9, 12, R[5]); c.r(1, 13, 5, 14, R[2]); c.hl(0, 5, 15, R[0])
    if part == "R":
        c.r(12, 1 if row == 0 else 0, 14, 14 if row == 1 else 15, R[3]); c.vl(12, 1 if row == 0 else 0, 15, R[4])
        c.r(10, 3 if row == 0 else 0, 11, 12 if row == 1 else 15, R[3]); c.vl(11, 3 if row == 0 else 0, 12 if row == 1 else 15, R[4])
        c.vl(15, 0, 15, OUTLINE)
        if row == 1:
            c.r(12, 9, 14, 12, R[4]); c.vl(12, 9, 12, R[5]); c.r(10, 13, 14, 14, R[2]); c.hl(10, 15, 15, R[0]); c.vl(15, 0, 15, OUTLINE)
    return c


def roof(rampc):
    return assemble(3, 2, {(i, r): roof_tile(rampc, r, p) for r in (0, 1) for i, p in enumerate("LMR")})


@tile("ROOF", 3, 2)
def b_roof():
    return roof(TR)


@tile("ROOF2", 3, 2)
def b_roof2():
    return roof(TL)


@tile("DOME", 4, 3)
def b_dome():
    c = Cv(64, 48)
    cx, cy, rx, ry = 32, 40, 26, 34
    # base drum ring (gold)
    c.r(5, 38, 58, 45, GO[2])
    c.hl(5, 58, 38, GO[4]); c.hl(5, 58, 39, GO[3]); c.hl(5, 58, 44, GO[1]); c.hl(5, 58, 45, GO[0])
    for x in range(7, 58, 6):
        c.vl(x, 40, 43, GO[1]); c.px(x - 1, 40, GO[4])
    c.vl(5, 38, 45, GO[4]); c.vl(58, 38, 45, GO[0])
    # dome body, sphere shading in teal
    n = math.sqrt(0.5 ** 2 + 0.6 ** 2 + 0.62 ** 2)
    for y in range(7, 39):
        for x in range(6, 58):
            nx, ny = (x + .5 - cx) / rx, (y + .5 - cy) / ry
            d = nx * nx + ny * ny
            if d > 1:
                continue
            # onion dome: slightly pinched top
            z = math.sqrt(1 - d)
            i = (-0.5 * nx - 0.6 * ny + 0.62 * z) / n
            t = max(0.0, min(1.0, (i + .15) / 1.15))
            col = TL[1 + int(round(t * 3))]
            u = nx / max(0.2, math.sqrt(1 - ny * ny))
            if any(abs(u - k * 0.45) < 0.045 for k in (-2, -1, 0, 1, 2)):
                col = GO[3] if t > .45 else GO[2]
            if i > 0.9 and abs(u) > 0.5:
                col = TL[5]
            c.px(x, y, col)
    # gold crown band and finial
    c.r(28, 5, 35, 8, GO[3]); c.hl(28, 35, 5, GO[5]); c.vl(28, 5, 8, GO[4]); c.vl(35, 5, 8, GO[1])
    c.el(29, 1, 34, 5, GO[4]); c.px(30, 2, GO[5]); c.px(30, 3, GO[5])
    c.px(31, 0, GO[5]); c.px(32, 0, GO[3])
    c.outline()
    return c


# ----------------------------------------------------------------- awnings
def awn_tile(c1, c2, part):
    c = Cv(16, 16)
    for x in range(16):
        s = (x % 8) < 4
        base = c1 if s else c2
        for y in range(0, 9):                       # canopy top surface, shaded toward the front
            c.px(x, y, mix(base, base, 0))
        c.px(x, 0, OUTLINE)
        c.px(x, 1, mix(base, (255, 255, 255), .15))
        # valance with scallops
        edge = 13 + (1 if (x % 4) in (1, 2) else 0)
        for y in range(9, edge + 1):
            c.px(x, y, mix(base, OUTLINE, .22) if y > 9 else mix(base, OUTLINE, .45))
        c.px(x, edge + 1, OUTLINE)
        if x % 4 in (0, 3):
            c.px(x, edge, mix(base, OUTLINE, .45))
    for x in range(16):                              # shade under awning
        for y in (15,):
            pass
    if part == "L":
        c.vl(0, 0, 13, OUTLINE); c.vl(1, 1, 12, mix(c1, (255, 255, 255), .3))
    if part == "R":
        c.vl(15, 0, 13, OUTLINE); c.vl(14, 1, 12, mix(c1 if (14 % 8) < 4 else c2, OUTLINE, .4))
    return c


def awn(c1, c2):
    return strip(*[awn_tile(c1, c2, p) for p in "LMR"])


@tile("AWN", 3, 1)
def b_awn():
    return awn(RD[3], PL[5])


@tile("AWN2", 3, 1)
def b_awn2():
    return awn(TL[3], PL[5])


# ----------------------------------------------------------------- signs
def bracket(c):
    c.hl(1, 14, 1, OUTLINE); c.hl(1, 14, 2, ST[2]); c.hl(1, 14, 3, OUTLINE)
    c.vl(1, 0, 4, OUTLINE); c.vl(2, 1, 2, ST[3]); c.px(14, 0, OUTLINE)
    for x in (4, 11):
        c.vl(x, 4, 5, ST[3])


def board(c, base=WD):
    c.r(2, 6, 13, 14, base[3]); c.hl(2, 13, 6, base[4]); c.vl(2, 6, 14, base[4]); c.hl(2, 13, 14, base[1]); c.vl(13, 6, 14, base[2])
    c.r(3, 7, 12, 13, IN[1]); c.hl(3, 12, 7, IN[0]); c.vl(3, 7, 13, IN[0])


@tile("SIGN_INN")
def b_sign_inn():
    c = Cv(16, 16)
    bracket(c); board(c)
    c.el(5, 8, 10, 13, GO[4]); c.el(7, 8, 11, 13, IN[1])  # crescent
    c.px(5, 9, GO[5]); c.px(6, 11, GO[3])
    c.px(11, 9, GO[5])
    c.outline()
    return c


@tile("SIGN_SHOP")
def b_sign_shop():
    c = Cv(16, 16)
    bracket(c); board(c)
    c.el(5, 9, 10, 13, GO[3]); c.hl(6, 9, 8, GO[4]); c.px(5, 10, GO[5]); c.px(9, 13, GO[1]); c.hl(6, 9, 9, GO[2])
    c.px(7, 11, GO[5]); c.px(8, 11, GO[1]); c.vl(7, 12, 12, GO[1])
    c.outline()
    return c


@tile("SIGN_GUILD")
def b_sign_guild():
    c = Cv(16, 16)
    bracket(c); board(c)
    c.ln(4, 12, 11, 8, ST[5]); c.ln(4, 11, 11, 7, ST[4]); c.px(4, 12, GO[3]); c.px(5, 12, GO[3])
    c.ln(11, 12, 4, 8, GO[4]); c.px(11, 12, TR[3]); c.px(4, 8, GO[5])
    c.px(8, 10, GO[3])
    c.outline()
    return c


@tile("BANNER", 1, 2)
def b_banner():
    c = Cv(16, 32)
    c.r(1, 1, 14, 2, GO[3]); c.hl(1, 14, 1, GO[5]); c.hl(1, 14, 2, GO[2])
    c.el(0, 0, 2, 3, GO[4]); c.el(13, 0, 15, 3, GO[2])
    for y in range(3, 29):
        edge = 0 if y < 22 else (y - 22) // 1
        for x in range(3, 13):
            if y >= 22:
                if abs(x - 7.5) < (y - 22) * 1.0 and False:
                    continue
                cut = 5 - (y - 22) if x < 8 else 5 - (y - 22)
                if abs(x - 7.5) + (y - 22) < 3.5 and y > 24 and False:
                    pass
            col = RD[3]
            if x <= 4:
                col = RD[4]
            if x >= 11:
                col = RD[2]
            c.px(x, y, col)
    for y in range(24, 29):          # swallowtail notch
        k = y - 24
        c.r(7 - (4 - k) if False else 8 - (5 - k) + 0, y, 7 + (5 - k) - 1, y, (0, 0, 0, 0)) if False else None
    notch = [(7, 28), (8, 28), (7, 27), (8, 27), (6, 28), (9, 28), (7, 26), (8, 26), (7, 25), (8, 25)]
    for p in notch:
        c.px(*p, (0, 0, 0, 0))
    c.r(3, 3, 12, 4, RD[1]); c.hl(3, 12, 5, RD[2])
    c.el(5, 9, 10, 15, GO[3]); c.el(7, 9, 11, 15, RD[3]); c.px(5, 11, GO[5])     # crescent
    c.px(9, 12, GO[5]); c.hl(5, 10, 19, GO[3]); c.hl(5, 10, 21, GO[3]) if False else None
    c.vl(3, 3, 28, GO[3]); c.vl(12, 3, 28, GO[3])
    c.outline()
    return c


# ----------------------------------------------------------------- lanterns
def lantern(lit):
    c = Cv(16, 32)
    c.shadow(3, 29, 12, 31, 70)
    c.r(7, 11, 8, 28, ST[2]); c.vl(7, 11, 28, ST[3]); c.vl(8, 11, 28, ST[1])
    c.r(5, 27, 10, 28, ST[3]); c.hl(5, 10, 27, ST[4]); c.hl(5, 10, 28, ST[1])
    c.r(4, 29, 11, 30, ST[2]); c.hl(4, 11, 29, ST[3]); c.hl(4, 11, 30, ST[1])
    c.r(4, 10, 11, 11, GO[2]); c.hl(4, 11, 10, GO[4]); c.hl(4, 11, 11, GO[1])
    glass = FI[4] if lit else VD[2]
    c.r(5, 4, 10, 9, glass)
    if lit:
        c.r(6, 5, 9, 8, FI[5]); c.px(5, 4, FI[3]); c.px(10, 9, FI[3])
    else:
        c.px(6, 5, VD[4]); c.px(6, 6, VD[3]); c.px(9, 8, VD[1])
    c.vl(5, 4, 9, GO[3]); c.vl(10, 4, 9, GO[1]); c.vl(7, 4, 9, GO[2]) if not lit else None
    c.poly([(4, 4), (11, 4), (9, 1), (6, 1)], GO[3]); c.hl(5, 10, 3, GO[2]); c.hl(6, 9, 1, GO[5])
    c.px(7, 0, GO[4]); c.px(8, 0, GO[2])
    c.outline()
    if lit:
        c.glow(8, 7, 7.5, FI[3], 80)
    return c


@tile("LANTERN", 1, 2)
def b_lantern():
    return lantern(False)


@tile("LANTERN_L", 1, 2)
def b_lantern_l():
    return lantern(True)


# ----------------------------------------------------------------- great lamp
def glamp(lit):
    c = Cv(48, 64)
    c.shadow(2, 59, 45, 63, 70)
    # tiled stone plinth: two steps, tiled top
    c.r(4, 50, 43, 61, ST[3])
    c.hl(4, 43, 50, ST[5]); c.hl(4, 43, 51, ST[4]); c.r(4, 55, 43, 61, ST[2]); c.hl(4, 43, 55, ST[3])
    c.hl(4, 43, 61, ST[0]); c.hl(4, 43, 60, ST[1])
    for x in range(4, 44, 6):
        c.vl(x, 56, 59, ST[1])
    c.vl(4, 50, 61, ST[4]); c.vl(43, 50, 61, ST[1])
    c.r(9, 44, 38, 50, ST[4]); c.hl(9, 38, 44, ST[5]); c.vl(9, 44, 50, ST[5]); c.vl(38, 44, 50, ST[2]); c.hl(9, 38, 49, ST[3])
    for i, x in enumerate(range(10, 38, 4)):          # coloured tile pattern on the plinth top
        col = TL[3] if i % 2 == 0 else GO[3]
        c.r(x, 45, x + 2, 47, col); c.px(x, 45, mix(col, (255, 255, 255), .35)); c.hl(x, x + 2, 47, mix(col, OUTLINE, .3))
    c.hl(9, 38, 48, ST[2])
    # pedestal stem
    c.r(19, 33, 28, 44, GO[2]); c.vl(19, 33, 44, GO[4]); c.vl(20, 33, 44, GO[3]); c.vl(27, 33, 44, GO[1]); c.vl(28, 33, 44, GO[0])
    c.r(16, 42, 31, 44, GO[3]); c.hl(16, 31, 42, GO[5]); c.hl(16, 31, 44, GO[1])
    c.hl(17, 30, 36, GO[1]); c.hl(17, 30, 38, GO[1])
    # lamp bowl
    c.shade_el(6, 20, 41, 36, GO, 0, 4, spec=GO[5])
    c.r(8, 27, 39, 28, GO[3]) if False else None
    for x in range(10, 38):                           # decorative band
        y = 28
        c.px(x, y, GO[1] if x % 2 else GO[4])
    # spout toward the upper left
    c.poly([(8, 24), (4, 19), (2, 15), (4, 14), (9, 20), (12, 22)], GO[3])
    c.ln(4, 15, 8, 20, GO[5]); c.ln(5, 16, 9, 21, GO[4]); c.ln(10, 23, 4, 17, GO[2]) if False else None
    c.r(1, 12, 5, 14, GO[4]); c.hl(1, 5, 12, GO[5]); c.hl(1, 5, 14, GO[2])
    # handle
    for t in range(0, 15):
        a = -math.pi / 2 + t * math.pi / 14
        x, y = 40 + 5.5 * math.cos(a), 28 + 7 * math.sin(a)
        c.px(int(round(x)), int(round(y)), GO[2]); c.px(int(round(x)) - 1, int(round(y)), GO[3])
    # lid and filler cap with a tall finial
    c.shade_el(19, 14, 30, 22, GO, 1, 5, spec=GO[5])
    c.r(22, 4, 26, 15, GO[3]); c.vl(22, 4, 15, GO[5]); c.vl(23, 4, 15, GO[4]); c.vl(26, 4, 15, GO[1])
    c.el(21, 1, 27, 6, GO[4]); c.px(22, 2, GO[5]); c.px(23, 2, GO[5]); c.hl(21, 27, 5, GO[2])
    c.hl(20, 28, 9, GO[2]); c.hl(20, 28, 10, GO[1])
    c.outline()
    # wick / flame
    if lit:
        fx, fy = 3, 11
        c.poly([(fx, fy + 1), (fx - 2, fy - 3), (fx, fy - 8), (fx + 2, fy - 3)], FI[2])
        c.poly([(fx, fy), (fx - 1, fy - 3), (fx, fy - 6), (fx + 1, fy - 3)], FI[4])
        c.px(fx, fy - 2, FI[5]); c.px(fx, fy - 1, FI[5]); c.px(fx, fy - 3, FI[5])
        for p in ((fx - 3, fy - 5), (fx + 3, fy - 7), (fx + 4, fy - 4)):
            c.px(*p, FI[4])
        c.glow(fx, fy - 2, 11, FI[3], 90)
    else:
        c.px(3, 11, VD[1]); c.px(3, 10, VD[2]); c.px(2, 9, ST[3]); c.px(4, 8, ST[2]); c.px(3, 7, ST[2])
    return c


@tile("GLAMP", 3, 4)
def b_glamp():
    return glamp(False)


@tile("GLAMP_L", 3, 4)
def b_glamp_l():
    return glamp(True)


# ----------------------------------------------------------------- fountain
def octagon(cx, cy, rx, ry, k):
    return [(cx - rx, cy - k), (cx - rx + k * 1.4, cy - ry), (cx + rx - k * 1.4, cy - ry), (cx + rx, cy - k),
            (cx + rx, cy + k), (cx + rx - k * 1.4, cy + ry), (cx - rx + k * 1.4, cy + ry), (cx - rx, cy + k)]


def fountain(frame):
    c = Cv(48, 48)
    cx, cy = 24, 31
    H = 6
    # south faces of the rim (extruded)
    rim = octagon(cx, cy, 22, 13, 5)
    low = [(x, y + H) for x, y in rim]
    c.poly(low, ST[1])
    c.poly([rim[0], rim[7], low[7], low[0]], ST[1])
    # lit/dark faces: left south-west diagonal lit, front mid, right dark
    for x in range(0, 48):
        for y in range(cy + 5, cy + 13 + H + 1):
            pass
    sw = [rim[7], rim[6], low[6], low[7]]
    fr = [rim[6], rim[5], low[5], low[6]]
    se = [rim[5], rim[4], low[4], low[5]]
    c.poly([rim[0], rim[7], low[7], low[0]], ST[3]); c.poly(sw, ST[3]); c.poly(fr, ST[2])
    c.poly([rim[5], rim[4], low[4], low[5]], ST[1]); c.poly([rim[4], rim[3], low[3], low[4]], ST[1]); c.poly(se, ST[1])
    c.poly(rim, ST[4])
    c.poly(rim, ST[4])
    inner = octagon(cx, cy, 18, 9, 3.5)
    c.poly(inner, ST[2])
    # top cap highlight along the north-west rim
    c.ln(int(rim[0][0] + 1), int(rim[0][1]), int(rim[1][0]), int(rim[1][1] + 1), ST[5])
    c.hl(int(rim[1][0]), int(rim[2][0]), int(rim[1][1]) + 1, ST[5])
    water = octagon(cx, cy + 1, 17, 8, 3)
    c.poly(water, IC[2])
    # inner wall shadow, north and west
    for y in range(cy - 10, cy + 8):
        for x in range(cx - 18, cx + 18):
            if c.get(x, y)[:3] == IC[2] and (y < cy - 5 or (x < cx - 13 and y < cy + 1)):
                if y <= cy - 6 or x <= cx - 14:
                    c.px(x, y, IC[1] if (y <= cy - 7 or x <= cx - 15) else IC[2])
    # ripples (animated)
    rr = (5, 9) if frame == 0 else (7, 11)
    for r in rr:
        for t in range(0, 360, 6):
            a = math.radians(t)
            x, y = cx + r * 1.7 * math.cos(a), cy + 3 + r * 0.85 * math.sin(a)
            if c.get(int(x), int(y))[:3] in (IC[2], IC[1]):
                c.px(int(x), int(y), IC[4] if (t // 6) % 3 else IC[3])
    # pedestal and upper bowl
    c.r(22, 20, 26, 31, ST[3]); c.vl(22, 20, 31, ST[4]); c.vl(26, 20, 31, ST[1]); c.vl(25, 20, 31, ST[2])
    c.el(21, 29, 27, 32, ST[2]); c.hl(22, 26, 29, ST[4])
    c.el(15, 15, 32, 22, ST[3]); c.el(16, 15, 31, 20, ST[4]); c.el(18, 16, 29, 20, IC[2]); c.hl(19, 28, 16, IC[1])
    c.hl(16, 22, 15, ST[5]); c.vl(15, 18, 19, ST[4]); c.hl(17, 30, 22, ST[1]); c.hl(19, 28, 23, ST[1]) if False else None
    c.r(23, 9, 24, 15, GO[3]); c.px(23, 9, GO[5]); c.el(22, 7, 25, 10, GO[4]); c.px(22, 7, GO[5])
    # animated jet and drops
    jet = 8 if frame == 0 else 10
    c.r(23, 15 - jet + 5, 24, 16, IC[4]); c.px(23, 15 - jet + 5, IC[5])
    c.px(23, 13 - jet + 5, IC[5]) if frame else None
    drops = [(19, 17), (29, 17), (17, 19), (31, 19)] if frame == 0 else [(20, 16), (28, 16), (18, 18), (30, 18)]
    for x, y in drops:
        c.px(x, y, IC[4]); c.px(x, y + 1, IC[3])
    outer = c.im.copy()
    c.outline(sides="NEWS")
    return c


@tile("FOUNT", 3, 3)
def b_fount():
    return fountain(0)


@tile("FOUNT2", 3, 3)
def b_fount2():
    return fountain(1)


# ----------------------------------------------------------------- stalls
def fruit(c, x, y, col, hi):
    c.el(x, y, x + 3, y + 3, col); c.px(x + 1, y + 1, hi)


def jar(c, x, y, h, col, lit, dark):
    c.r(x + 1, y, x + 4, y + 1, dark if False else col)
    c.r(x, y + 2, x + 5, y + h, col); c.vl(x, y + 2, y + h, lit); c.vl(x + 5, y + 2, y + h, dark)
    c.hl(x + 1, x + 4, y, lit); c.px(x + 1, y + 3, mix(lit, (255, 255, 255), .4))


def stall(c1, goods):
    c = Cv(48, 32)
    c.shadow(2, 29, 45, 31, 70)
    for x in (3, 43):                                         # posts
        c.r(x, 9, x + 1, 29, WD[3]); c.vl(x, 9, 29, WD[4]); c.vl(x + 1, 9, 29, WD[1])
    # table top and front cloth
    c.r(3, 17, 44, 19, WD[4]); c.hl(3, 44, 17, WD[5])
    c.r(3, 20, 44, 29, c1[3] if False else WD[2])
    # canopy
    for x in range(0, 48):
        base = c1 if (x % 8) < 4 else PL[5]
        for y in range(0, 6):
            col = base
            if y == 0:
                col = OUTLINE
            c.px(x, y, mix(col, (255, 255, 255), .12) if y == 1 else col)
        edge = 6 + (1 if x % 4 in (1, 2) else 0) + 2
        for y in range(6, edge + 1):
            c.px(x, y, mix(base, OUTLINE, .25))
        c.px(x, edge + 1, OUTLINE)
    c.vl(0, 0, 10, OUTLINE); c.vl(47, 0, 10, OUTLINE)
    goods(c)
    c.hl(3, 44, 29, WD[0])
    c.outline(sides="WES")
    return c


def goods_fruit(c):
    for i, (x, y, col, hi) in enumerate(((6, 13, RD[3], RD[5]), (9, 14, RD[3], RD[5]), (12, 13, FI[2], FI[4]), (15, 14, FI[2], FI[4]),
                                         (19, 13, GR[3], GR[5]), (22, 14, GR[3], GR[5]))):
        fruit(c, x, y, col, hi)
    c.hl(5, 26, 17, WD[2]) if False else None
    for x in range(30, 43, 2):                                 # cloth bolts on the right
        pass
    c.r(31, 12, 42, 16, IN[3]); c.hl(31, 42, 12, IN[4]); c.r(33, 8, 42, 11, VI[3]) if False else None
    c.r(33, 13, 40, 14, IN[2]) if False else None
    c.r(31, 16, 42, 16, IN[1])
    c.r(32, 10, 41, 12, VI[3]); c.hl(32, 41, 10, VI[4]); c.hl(32, 41, 12, VI[2])
    for x in range(33, 42, 3):
        c.vl(x, 13, 15, IN[2])
    # draped cloth front
    for x in range(4, 44):
        k = x % 10
        col = RD[2] if k < 5 else GO[3]
        c.vl(x, 20, 28, col)
        if x % 5 == 0:
            c.vl(x, 20, 28, mix(col, OUTLINE, .35))
        if x % 5 == 1:
            c.vl(x, 20, 28, mix(col, (255, 255, 255), .2))
    c.hl(4, 43, 20, OUTLINE) if False else None
    c.hl(4, 43, 26, mix(RD[2], OUTLINE, .3)) if False else None


def goods_pottery(c):
    jar(c, 6, 9, 7, TR[3], TR[5], TR[1])
    jar(c, 13, 11, 5, TR[2], TR[4], TR[0])
    c.el(20, 13, 28, 17, GO[3]); c.hl(21, 27, 13, GO[5]); c.hl(21, 27, 14, GO[1]) if False else None
    c.px(22, 14, GO[1]); c.el(21, 14, 27, 16, GO[1]) if False else None
    c.el(21, 14, 27, 16, GO[2]); c.hl(21, 26, 14, GO[4])
    jar(c, 32, 9, 7, TL[2], TL[4], TL[0])
    jar(c, 39, 11, 5, TR[3], TR[5], TR[1])
    for x in range(4, 44):
        k = x % 8
        col = TL[2] if k < 4 else PL[4]
        c.vl(x, 20, 28, col)
        if x % 4 == 0:
            c.vl(x, 20, 28, mix(col, OUTLINE, .3))
    for x in range(8, 44, 12):
        c.hl(x, x + 2, 24, GO[3]); c.px(x + 1, 25, GO[3])


@tile("STALL", 3, 2)
def b_stall():
    return stall(RD[3], goods_fruit)


@tile("STALL2", 3, 2)
def b_stall2():
    return stall(TL[3], goods_pottery)


# ----------------------------------------------------------------- well
@tile("WELL", 2, 2)
def b_well():
    c = Cv(32, 32)
    c.shadow(3, 27, 28, 31, 70)
    # posts and crossbeam
    for x in (4, 26):
        c.r(x, 5, x + 2, 24, WD[3]); c.vl(x, 5, 24, WD[4]); c.vl(x + 2, 5, 24, WD[1])
    c.r(3, 3, 29, 6, WD[3]); c.hl(3, 29, 3, WD[5]); c.hl(3, 29, 4, WD[4]); c.hl(3, 29, 6, WD[1])
    # little tiled roof over the beam
    c.poly([(1, 3), (30, 3), (26, 0), (5, 0)], TL[2]); c.hl(5, 26, 0, TL[4]); c.hl(2, 29, 3, TL[1])
    # stone ring
    c.el(4, 15, 27, 27, ST[2]); c.r(4, 21, 27, 27, ST[2])
    c.el(4, 15, 27, 27, ST[2])
    c.r(4, 21, 27, 26, ST[2]); c.hl(4, 27, 26, ST[1]);
    c.el(4, 22, 27, 28, ST[2]) if False else None
    c.shade_el(4, 14, 27, 26, ST, 2, 4)
    c.el(7, 16, 24, 23, ST[0]); c.el(8, 17, 23, 22, VD[1]); c.el(10, 19, 21, 22, TL[1]); c.px(12, 20, TL[3])
    c.px(7, 20, ST[5]) if False else None
    for x in range(5, 27, 5):
        c.vl(x, 24, 26, ST[1])
    # rope and bucket
    c.vl(16, 7, 14, WD[5]); c.vl(15, 7, 14, WD[2]) if False else None
    c.r(13, 13, 18, 17, WD[3]); c.hl(13, 18, 13, WD[5]); c.hl(13, 18, 17, WD[1]); c.hl(13, 18, 15, ST[3])
    c.outline()
    return c


# ----------------------------------------------------------------- palm
def frond(c, x0, y0, ang, length, droop, lift):
    pts = []
    n = 28
    for i in range(n + 1):
        t = i / n
        x = x0 + math.cos(ang) * length * t
        y = y0 + math.sin(ang) * length * t + droop * t * t * length - lift * math.sin(math.pi * t) * length * 0.5
        pts.append((x, y, t))
    for (x, y, t) in pts:
        rad = 3.2 * (1 - t) ** 0.7 + 0.5
        for dy in range(-4, 5):
            for dx in range(-4, 5):
                if dx * dx + dy * dy <= rad * rad:
                    c.px(int(round(x)) + dx, int(round(y)) + dy, GR[2])
    for (x, y, t) in pts[1::2]:
        c.px(int(round(x)), int(round(y - 1)), GR[4])
        c.px(int(round(x)), int(round(y)), GR[3])
    for (x, y, t) in pts[2:-1:2]:
        c.px(int(round(x)), int(round(y + 3.2 * (1 - t) ** 0.7 + 0.6)), GR[1])
        c.px(int(round(x)) + 1, int(round(y + 3.2 * (1 - t) ** 0.7 + 0.6)), GR[1])


@tile("PALM", 3, 3)
def b_palm():
    c = Cv(48, 48)
    c.shadow(11, 43, 36, 47, 70)
    # trunk (bottom-middle tile): slight lean, rings
    for y in range(22, 47):
        lean = int(round((y - 22) * -0.0))
        x0 = 21 + lean - (1 if y < 28 else 0) + (1 if y > 40 else 0)
        wdt = 6 if y < 40 else 7 + (1 if y > 43 else 0)
        c.r(x0, y, x0 + wdt - 1, y, WD[3])
        c.px(x0, y, WD[4]); c.px(x0 + 1, y, WD[4]); c.px(x0 + wdt - 1, y, WD[1]); c.px(x0 + wdt - 2, y, WD[2])
        if y % 4 == 0:
            c.hl(x0, x0 + wdt - 1, y, WD[1] if y % 8 else WD[2])
    # crown
    for ang, ln, dr, lf in ((170, 22, 0.55, 0.5), (10, 22, 0.55, 0.5), (-165, 22, 0.5, 0.6), (-15, 22, 0.5, 0.6),
                            (-130, 19, 0.45, 0.55), (-50, 19, 0.45, 0.55), (-100, 14, 0.2, 0.4), (-80, 14, 0.2, 0.4),
                            (145, 15, 0.6, 0.2), (35, 15, 0.6, 0.2)):
        frond(c, 24, 21, math.radians(ang), ln, dr, lf)
    c.el(20, 20, 27, 26, WD[3]); c.el(21, 21, 25, 24, WD[4]); c.el(22, 24, 24, 26, GO[3])
    for p in ((20, 25), (26, 25), (23, 27)):
        c.el(p[0], p[1], p[0] + 2, p[1] + 2, GO[2]); c.px(p[0], p[1], GO[4])
    c.outline()
    return c


# ----------------------------------------------------------------- crates and pots
@tile("POT")
def b_pot():
    c = Cv(16, 16)
    c.shadow(2, 13, 13, 15, 72)
    c.shade_el(3, 4, 12, 14, TR, 1, 4)
    c.r(5, 2, 10, 4, TR[3]); c.hl(5, 10, 2, TR[5]); c.hl(5, 10, 4, TR[1]); c.vl(5, 2, 4, TR[4])
    c.hl(4, 11, 7, GO[3]); c.hl(4, 11, 8, GO[1]) if False else None
    for x in range(4, 12, 2):
        c.px(x, 9, GO[3])
    c.px(7, 10, TR[1]); c.px(8, 11, TR[1])
    c.outline()
    return c


@tile("BARREL")
def b_barrel():
    c = Cv(16, 16)
    c.shadow(2, 13, 13, 15, 72)
    c.r(2, 4, 13, 13, WD[3])
    c.shade_el(2, 2, 13, 7, WD, 2, 4)
    c.r(2, 5, 13, 13, WD[3]); c.vl(2, 5, 13, WD[4]); c.vl(3, 5, 13, WD[4]); c.vl(12, 5, 13, WD[2]); c.vl(13, 5, 13, WD[1])
    for x in (5, 8, 10):
        c.vl(x, 6, 13, WD[2])
    for y in (7, 12):
        c.hl(2, 13, y, ST[2]); c.hl(2, 13, y + 1, ST[1]); c.px(3, y, ST[4]); c.px(2, y, ST[3])
    c.el(3, 3, 12, 7, WD[2]); c.el(4, 4, 11, 6, WD[3]); c.hl(5, 8, 4, WD[4])
    c.outline()
    return c


@tile("CRATE")
def b_crate():
    c = Cv(16, 16)
    c.shadow(1, 13, 14, 15, 72)
    c.r(1, 2, 14, 13, WD[3]); c.hl(1, 14, 2, WD[5]); c.hl(1, 14, 3, WD[4])
    c.r(1, 4, 14, 13, WD[3])
    c.vl(1, 4, 13, WD[4]); c.vl(14, 4, 13, WD[1]); c.hl(1, 14, 13, WD[1]); c.vl(13, 4, 12, WD[2])
    for x in (2, 13):
        c.vl(x, 4, 12, WD[2]) if False else None
    c.r(2, 5, 4, 12, WD[2]) if False else None
    c.ln(3, 5, 12, 12, WD[1]); c.ln(3, 6, 11, 12, WD[2]) if False else None
    c.ln(12, 5, 3, 12, WD[2])
    c.hl(2, 13, 8, WD[2]) if False else None
    c.px(2, 4, GO[3]); c.px(13, 4, GO[3]); c.px(2, 12, GO[2]); c.px(13, 12, GO[2])
    c.outline()
    return c


@tile("SACK")
def b_sack():
    c = Cv(16, 16)
    c.shadow(2, 13, 13, 15, 72)
    c.shade_el(2, 5, 13, 14, PL, 1, 4)
    c.poly([(5, 5), (10, 5), (9, 2), (6, 2)], PL[3]); c.hl(6, 9, 2, PL[4])
    c.hl(5, 10, 5, RD[3]); c.hl(5, 10, 6, RD[2]); c.px(6, 4, PL[2]); c.px(10, 4, PL[2])
    c.px(6, 10, PL[2]); c.px(6, 11, PL[2]); c.px(9, 9, PL[4]); c.px(9, 12, PL[1])
    c.outline()
    return c


@tile("FENCE", 3, 1)
def b_fence():
    def f(part):
        c = Cv(16, 16)
        c.shadow(0, 13, 15, 15, 60)
        for y in (6, 10):
            c.r(0, y, 15, y + 1, WD[3]); c.hl(0, 15, y, WD[5]); c.hl(0, 15, y + 1, WD[2])
        xs = {"L": (3,), "M": (7,), "R": (11,)}[part]
        for x in xs:
            c.r(x, 2, x + 2, 14, WD[3]); c.vl(x, 2, 14, WD[4]); c.vl(x + 2, 2, 14, WD[1]); c.px(x, 2, WD[5]); c.px(x + 1, 1, WD[4])
            c.px(x + 1, 6, WD[4]) if False else None
        c.outline(sides="NS")
        for x in xs:
            c.px(x - 1, 2, OUTLINE); c.px(x - 1, 3, OUTLINE); c.vl(x - 1, 2, 14, OUTLINE); c.vl(x + 3, 2, 14, OUTLINE)
        # the rails run past posts; outline only top/bottom of rails
        if part == "L":
            c.vl(0, 6, 11, OUTLINE)
        if part == "R":
            c.vl(15, 6, 11, OUTLINE)
        return c
    return strip(f("L"), f("M"), f("R"))


# ----------------------------------------------------------------- camel
@tile("CAMEL", 2, 2)
def b_camel():
    c = Cv(32, 32)
    c.shadow(4, 26, 30, 31, 72)
    B = WD
    # folded legs
    c.r(6, 25, 16, 27, B[3]); c.hl(6, 16, 25, B[4]); c.hl(6, 16, 27, B[1])
    c.r(20, 25, 29, 27, B[3]); c.hl(20, 29, 25, B[4]); c.hl(20, 29, 27, B[1])
    # body
    c.shade_el(8, 14, 29, 26, B, 2, 5, bias=0.3)
    # hump
    c.shade_el(14, 8, 22, 17, B, 2, 5, bias=0.3)
    # blanket
    c.r(12, 14, 24, 21, RD[3]); c.hl(12, 24, 14, RD[4]); c.hl(12, 24, 16, GO[3]); c.hl(12, 24, 20, GO[3]); c.hl(12, 24, 21, RD[1])
    c.vl(12, 14, 21, RD[4]); c.vl(24, 14, 21, RD[2]); c.px(18, 18, GO[4]); c.px(17, 18, GO[3])
    c.shade_el(14, 8, 22, 12, B, 3, 5, bias=0.4)
    # neck and head
    c.poly([(8, 20), (12, 20), (10, 9), (6, 9)], B[3]); c.vl(7, 10, 19, B[4]); c.vl(11, 15, 19, B[2])
    c.shade_el(2, 6, 11, 12, B, 2, 5)
    c.px(4, 8, OUTLINE); c.px(5, 8, OUTLINE) if False else None
    c.r(2, 9, 5, 11, B[4]); c.px(3, 10, B[1]); c.hl(6, 8, 6, B[1]) if False else None
    c.px(8, 6, B[1]); c.px(9, 6, B[1]) ; c.px(6, 7, OUTLINE)
    # tail
    c.vl(29, 17, 21, B[2]); c.px(30, 22, B[1])
    c.outline()
    return c
