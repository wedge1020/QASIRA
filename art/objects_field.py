"""Desert and field props (transparent backgrounds)."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"]
ROCKC = [(60, 42, 58), (98, 70, 80), (140, 102, 100), (178, 138, 122), (212, 176, 146), (238, 208, 176)]


@tile("CACTUS", 1, 2)
def b_cactus():
    c = Cv(16, 32)
    c.shadow(2, 28, 13, 31, 72)
    def col(x0, y0, x1, y1):
        c.r(x0, y0, x1, y1, GR[3]); c.vl(x0, y0, y1, GR[4]); c.vl(x1, y0, y1, GR[1]); c.vl(x1 - 1, y0, y1, GR[2])
        c.vl((x0 + x1) // 2, y0 + 1, y1, GR[2])
    col(6, 4, 10, 29)
    c.hl(7, 9, 3, GR[3]); c.px(7, 3, GR[4])
    c.r(2, 15, 6, 17, GR[3]); col(2, 8, 4, 16); c.hl(2, 6, 15, GR[3]); c.px(2, 15, GR[4])
    c.r(10, 19, 14, 21, GR[3]); col(12, 12, 14, 20); c.hl(10, 14, 19, GR[3])
    c.px(8, 2, RD[4]); c.px(7, 2, RD[3]); c.px(8, 1, FI[4])
    for (x, y) in ((6, 9), (10, 12), (7, 22), (3, 10), (13, 15), (9, 26)):
        c.px(x, y, PL[5])
    c.outline()
    return c


def rock_blob(c, x0, y0, x1, y1):
    c.shade_el(x0, y0, x1, y1, ROCKC, 1, 4, bias=0.35)
    h = y1 - y0
    c.r(x0 + 1, y0 + h // 2 + 1, x1 - 1, y1, ROCKC[2]) if False else None


@tile("ROCK")
def b_rock():
    c = Cv(16, 16)
    c.shadow(1, 12, 14, 15, 72)
    rock_blob(c, 2, 4, 13, 13)
    c.px(5, 6, ROCKC[5]); c.px(6, 6, ROCKC[4]); c.px(10, 10, ROCKC[1]); c.hl(8, 10, 9, ROCKC[1]); c.px(4, 10, ROCKC[1])
    c.outline()
    return c


@tile("ROCK2", 2, 2)
def b_rock2():
    c = Cv(32, 32)
    c.shadow(2, 25, 29, 31, 72)
    rock_blob(c, 3, 7, 21, 25)
    rock_blob(c, 17, 16, 29, 27)
    for (x, y) in ((8, 11), (9, 11), (8, 12)):
        c.px(x, y, ROCKC[5])
    c.ln(11, 15, 15, 20, ROCKC[1]); c.ln(12, 15, 16, 20, ROCKC[2]); c.ln(14, 20, 12, 23, ROCKC[1])
    c.px(22, 20, ROCKC[5]); c.px(23, 20, ROCKC[4]); c.hl(23, 26, 24, ROCKC[1])
    c.outline()
    return c


@tile("BUSH")
def b_bush():
    c = Cv(16, 16)
    c.shadow(1, 12, 14, 15, 72)
    c.shade_el(1, 6, 8, 14, GR, 1, 4); c.shade_el(6, 3, 14, 13, GR, 1, 4); c.shade_el(3, 3, 10, 10, GR, 1, 5)
    for p in ((5, 5), (8, 8), (11, 6), (4, 10), (10, 11)):
        c.px(*p, GR[1]) if (p[0] + p[1]) % 2 else c.px(*p, GR[4])
    for p in ((9, 5), (4, 8), (11, 10)):
        c.px(*p, RD[4]); c.px(p[0], p[1] + 1, RD[2])
    c.outline()
    return c


@tile("FLOWER")
def b_flower():
    c = Cv(16, 16)
    for (x, y, col, hi) in ((4, 6, RD[4], PL[5]), (9, 3, GO[4], PL[5]), (11, 8, VI[4], PL[5])):
        c.vl(x, y + 2, 13, GR[3]); c.px(x - 1, y + 5, GR[2]); c.px(x + 1, y + 6, GR[2])
        c.el(x - 1, y, x + 1, y + 2, col); c.px(x, y + 1, hi)
        c.px(x - 1, y, mix(col, OUTLINE, .3)) if False else None
    c.hl(3, 12, 14, GR[2]); c.px(3, 13, GR[3]); c.px(12, 13, GR[3])
    c.outline()
    return c


@tile("REEDS")
def b_reeds():
    c = Cv(16, 16)
    for x, top in ((3, 3), (6, 1), (9, 4), (12, 2), (7, 6)):
        c.vl(x, top + 1, 15, GR[3]); c.vl(x + 1, top + 2, 15, GR[2])
        c.px(x - 1, top + 6, GR[3]); c.px(x + 2, top + 8, GR[2])
    for x, top in ((6, 1), (12, 2), (3, 3)):
        c.r(x, top, x + 1, top + 3, WD[3]); c.vl(x, top, top + 3, WD[4]); c.vl(x + 1, top, top + 3, WD[1])
    c.hl(2, 13, 15, GR[1])
    c.outline(sides="NEW")
    return c


@tile("BONES", 2, 1)
def b_bones():
    c = Cv(32, 16)
    c.shadow(2, 11, 29, 15, 60)
    # skull
    c.shade_el(3, 4, 11, 11, PL, 2, 5)
    c.r(5, 10, 10, 12, PL[3]); c.hl(5, 10, 12, PL[1]); c.px(6, 12, OUTLINE); c.px(8, 12, OUTLINE) if False else None
    c.r(4, 7, 6, 9, OUTLINE); c.r(8, 7, 10, 9, OUTLINE); c.px(7, 10, PL[1])
    # ribs
    for k in range(4):
        x = 16 + k * 3
        c.ln(x, 5, x + 1, 8, PL[4]); c.ln(x + 1, 8, x + 1, 11, PL[3]); c.px(x, 5, PL[5])
    c.hl(15, 28, 12, PL[2]) if False else None
    c.ln(14, 4, 28, 4, PL[3]); c.hl(15, 27, 3, PL[5]) if False else None
    # femur
    c.ln(14, 13, 27, 13, PL[4]); c.hl(14, 27, 14, PL[2]); c.el(12, 12, 15, 15, PL[5]); c.el(26, 12, 29, 15, PL[5])
    c.outline()
    return c


@tile("COLUMN", 1, 2)
def b_column():
    c = Cv(16, 32)
    c.shadow(1, 27, 14, 31, 72)
    c.r(2, 26, 13, 29, SA[3]); c.hl(2, 13, 26, SA[5]); c.hl(2, 13, 29, SA[1])
    c.r(4, 10, 11, 26, SA[4]); c.vl(4, 10, 26, SA[5]); c.vl(5, 10, 26, SA[5]); c.vl(10, 10, 26, SA[3]); c.vl(11, 10, 26, SA[2])
    for x in (7, 8):
        c.vl(x, 11, 26, SA[3])
    # broken jagged top
    for x, y in ((4, 9), (5, 8), (6, 9), (7, 7), (8, 8), (9, 6), (10, 9), (11, 8)):
        c.px(x, y, SA[4]); c.vl(x, y + 1, 10, SA[3])
    c.px(9, 6, SA[5]); c.px(7, 7, SA[5])
    # fallen drum
    c.r(9, 22, 14, 27, SA[4]); c.hl(9, 14, 22, SA[5]); c.hl(9, 14, 27, SA[1]); c.vl(14, 22, 27, SA[2]); c.hl(10, 13, 25, SA[3])
    c.vl(11, 15, 18, SA[2]); c.px(6, 16, SA[2])
    c.outline()
    return c


@tile("RUIN", 3, 3)
def b_ruin():
    c = Cv(48, 48)
    S = ST
    # broken pediment silhouette
    c.r(2, 10, 45, 47, S[3])
    c.r(10, 4, 37, 10, S[3]); c.r(15, 1, 32, 4, S[3])
    for x, y in ((2, 9), (3, 8), (4, 9), (44, 9), (45, 8), (42, 9)):
        c.px(x, y, S[3])
    # masonry courses
    for y in range(2, 48):
        for x in range(2, 46):
            if c.get(x, y)[3] == 0:
                continue
            row = (y - 2) // 6
            off = 0 if row % 2 == 0 else 6
            col = S[3]
            if (y - 2) % 6 == 5:
                col = S[1]
            elif (x + off) % 12 == 11:
                col = S[2]
            elif (y - 2) % 6 == 0:
                col = S[4]
            c.px(x, y, col)
    # pilasters
    for x0, x1 in ((2, 9), (38, 45)):
        c.r(x0, 8, x1, 46, S[4]); c.vl(x0, 8, 46, S[5]); c.vl(x1, 8, 46, S[2]); c.vl(x1 - 1, 8, 46, S[3])
        for y in range(11, 46, 8):
            c.hl(x0, x1, y, S[2])
        c.r(x0 - 1 if x0 > 2 else x0, 6, x1, 8, S[5]); c.hl(x0, x1, 8, S[3])
    # arch ring around the doorway (centre 24,34)
    for y in range(20, 48):
        for x in range(8, 40):
            d = math.hypot(x + .5 - 24, (y + .5 - 34) * 1.0)
            if y <= 34 and d <= 14.5:
                c.px(x, y, S[5] if d > 12.5 else S[4]) if d > 10.5 else None
            if y > 34 and 10.5 <= abs(x + .5 - 24) <= 14.5:
                c.px(x, y, S[5] if abs(x + .5 - 24) > 12.5 and x < 24 else S[4] if x < 24 else S[3])
    # dark doorway (bottom-middle tile)
    for y in range(24, 47):
        for x in range(13, 36):
            inside = (y > 34 and abs(x + .5 - 24) <= 10.0) or (y <= 34 and math.hypot(x + .5 - 24, y + .5 - 34) <= 10.0)
            if inside and y >= 31:
                c.px(x, y, VD[0])
            elif inside:
                c.px(x, y, S[4] if False else S[3])
    # make doorway strictly in bottom-middle tile
    for y in range(32, 47):
        for x in range(16, 32):
            inside = (y > 35 and abs(x + .5 - 24) <= 7.5) or (y <= 35 and math.hypot(x + .5 - 24, (y + .5 - 35) * 1.15) <= 7.5)
            c.px(x, y, VD[0] if inside else c.get(x, y)[:3])
    # glyph band and keystone
    c.r(21, 17, 26, 21, GO[3]); c.hl(21, 26, 17, GO[5]); c.vl(21, 17, 21, GO[4]); c.hl(21, 26, 21, GO[1])
    c.px(23, 19, VD[0]); c.px(24, 19, GO[1])
    for x in range(13, 36, 3):
        c.px(x, 14, TL[3]); c.px(x + 1, 14, TL[2])
    for x in range(4, 8, 2):
        c.px(x, 14, TL[3]); c.px(x + 38, 14, TL[3])
    c.hl(16, 31, 32, VD[2]); c.px(16, 33, VD[1])
    # sand drifts burying the foot
    for x in range(0, 48):
        h = 3 + int(2.5 * math.sin(x * 0.45) + 2 * math.sin(x * 0.17 + 1))
        if 14 < x < 33:
            h = 0 + (1 if x in (14, 15, 32, 33) else 0)
        for y in range(47 - h, 48):
            c.px(x, y, SA[3] if y > 47 - h else SA[4])
    for x in range(0, 14):
        c.px(x, 46 - (3 + int(2.5 * math.sin(x * 0.45) + 2 * math.sin(x * 0.17 + 1))), SA[4])
    c.hl(16, 31, 47, SA[3])
    # fallen block
    c.r(35, 38, 44, 44, S[4]); c.hl(35, 44, 38, S[5]); c.hl(35, 44, 44, S[1]) if False else None
    c.outline()
    return c


@tile("CAVE")
def b_cave():
    c = Cv(16, 16)
    c.shadow(0, 12, 15, 15, 60)
    c.shade_el(0, 1, 15, 15, ROCKC, 1, 4, bias=0.4)
    c.r(0, 9, 15, 14, ROCKC[2]) if False else None
    c.shade_el(0, 8, 15, 15, ROCKC, 1, 3, bias=0.5)
    for y in range(7, 15):
        for x in range(3, 13):
            arch = y >= 10 or math.hypot((x + .5 - 8) / 5.0, (y + .5 - 10) / 3.0) <= 1
            if arch:
                c.px(x, y, VD[0])
    c.hl(3, 12, 14, ROCKC[2]); c.px(5, 5, ROCKC[5]); c.hl(5, 8, 4, ROCKC[4]); c.px(2, 8, ROCKC[1]); c.px(13, 9, ROCKC[1])
    c.outline()
    return c


@tile("TENT", 3, 2)
def b_tent():
    c = Cv(48, 32)
    c.shadow(1, 28, 46, 31, 70)
    # canvas A-frame, front gable
    for y in range(4, 29):
        half = (y - 4) * 0.92 + 1
        for x in range(int(24 - half), int(24 + half) + 1):
            col = RD[2]
            if x < 24 - 12 * 0 and (x - (24 - half)) < 3:
                col = RD[3]
            if (x - 24) > half - 3:
                col = RD[1]
            c.px(x, y, col)
    # stripes of darker cloth
    for y in range(8, 29, 6):
        for x in range(0, 48):
            if c.get(x, y)[3] and c.get(x, y)[:3] in (RD[2], RD[3]):
                c.px(x, y, RD[1] if c.get(x, y)[:3] == RD[2] else RD[2])
    # entrance, folded flaps
    c.poly([(24, 12), (15, 28), (33, 28)], VD[0])
    c.poly([(24, 12), (22, 28), (15, 28)], mix(VD[0], RD[0], .3)) if False else None
    c.ln(24, 11, 14, 28, PL[3]); c.ln(25, 11, 34, 28, PL[2]); c.ln(23, 12, 15, 28, PL[4]); c.ln(24, 12, 33, 28, PL[1])
    c.hl(18, 30, 28, GO[1]) if False else None
    # pole and pennant
    c.vl(24, 0, 4, WD[3]); c.poly([(25, 0), (31, 2), (25, 4)], IN[3]); c.hl(25, 29, 1, IN[4])
    # ropes and stakes
    c.ln(10, 15, 3, 28, WD[4]); c.ln(38, 15, 45, 28, WD[2])
    c.r(2, 27, 3, 29, WD[3]); c.r(44, 27, 45, 29, WD[2])
    c.hl(2, 45, 29, WD[0]) if False else None
    # skull emblem
    c.el(22, 6, 26, 9, PL[4]); c.px(23, 7, OUTLINE); c.px(25, 7, OUTLINE)
    c.outline()
    return c
