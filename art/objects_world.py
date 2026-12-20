"""World / puzzle props for the extended game: breakables, sealed doors, emblems, statues, etc."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"]
ROCKC = [(60, 42, 58), (98, 70, 80), (140, 102, 100), (178, 138, 122), (212, 176, 146), (238, 208, 176)]
GS = [mix(ST[i], GR[min(5, i + 1)], .42) for i in range(6)]          # greenish stone


def disc(c, cx, cy, r, col):
    for y in range(int(cy - r) - 1, int(cy + r) + 2):
        for x in range(int(cx - r) - 1, int(cx + r) + 2):
            if math.hypot(x + .5 - cx, y + .5 - cy) <= r:
                c.px(x, y, col)


# ------------------------------------------------------------------ breakables
@tile("ROCKC")
def b_rockc():
    c = Cv(16, 16)
    c.shadow(0, 12, 15, 15, 60)
    c.shade_el(0, 0, 15, 15, ROCKC, 1, 4, bias=0.35)
    c.r(0, 6, 15, 15, ROCKC[2]) if False else None
    # big crack running from the top through to the bottom, with a gap
    pts = [(8, 0), (7, 3), (9, 5), (7, 8), (8, 10), (6, 12), (7, 15)]
    for a, b in zip(pts, pts[1:]):
        c.ln(a[0], a[1], b[0], b[1], VD[0])
        c.ln(a[0] + 1, a[1], b[0] + 1, b[1], ROCKC[0])
    c.px(9, 5, VD[0]); c.px(7, 8, VD[0])
    # lit lip on the left of the crack, shaded chips
    for (x, y) in ((6, 3), (6, 4), (5, 8), (5, 9), (5, 10)):
        c.px(x, y, ROCKC[5])
    # branch cracks
    c.ln(9, 5, 13, 6, ROCKC[0]); c.ln(13, 6, 14, 9, ROCKC[0])
    c.ln(7, 8, 3, 9, ROCKC[0]); c.ln(3, 9, 2, 12, ROCKC[0])
    c.ln(8, 10, 11, 12, ROCKC[0]); c.ln(11, 12, 12, 14, ROCKC[0])
    c.px(3, 3, ROCKC[5]); c.px(4, 3, ROCKC[4]); c.px(12, 9, ROCKC[1]); c.px(11, 3, ROCKC[4])
    c.outline()
    return c


@tile("THORN")
def b_thorn():
    c = Cv(16, 16, GR[0])
    for (x, y) in ((2, 2), (9, 1), (13, 6), (5, 8), (1, 12), (10, 11), (6, 14), (14, 14)):
        for dx, dy in ((0, 0), (1, 0), (0, 1), (-1, 0), (0, -1)):
            c.px((x + dx) % 16, (y + dy) % 16, GR[1])
    canes = [[(0, 4), (4, 7), (9, 3), (14, 6), (16, 4)], [(0, 13), (5, 10), (10, 13), (16, 10)],
             [(3, 0), (6, 4), (3, 9), (7, 13), (6, 16)], [(11, 0), (9, 6), (13, 10), (11, 16)]]
    for cane in canes:
        for a, b in zip(cane, cane[1:]):
            for ox in (-16, 0, 16):
                for oy in (-16, 0, 16):
                    c.ln(a[0] + ox, a[1] + oy, b[0] + ox, b[1] + oy, VI[0])
                    c.ln(a[0] + ox, a[1] + oy - 1, b[0] + ox, b[1] + oy - 1, WD[2] if (a[0] + b[0]) % 2 else VI[1])
    for (x, y) in ((1, 3), (7, 6), (10, 2), (14, 5), (6, 11), (2, 11), (12, 12), (4, 5), (9, 8), (8, 14), (1, 15), (13, 15)):
        c.px(x, y, RD[5]); c.px(x, y - 1, RD[4]); c.px(x + 1, y - 1, RD[3]) if x % 2 else c.px(x - 1, y - 1, RD[3])
        c.px(x, y + 1, RD[2]); c.px(x + (1 if x % 2 else -1), y + 1, RD[1])
    return c


@tile("BLOCK")
def b_block():
    c = Cv(16, 16)
    c.shadow(1, 12, 15, 15, 80)
    # top face (parallelogram-ish, slightly narrower than the front at the back)
    c.poly([(3, 1), (14, 1), (15, 5), (1, 5)], ST[4])
    c.hl(3, 14, 1, ST[5]); c.hl(2, 14, 2, ST[5]); c.hl(1, 15, 5, ST[3])
    c.px(5, 3, ST[3]); c.px(10, 3, ST[3]); c.px(11, 4, ST[3])
    # front face with sun
    c.r(1, 6, 15, 14, SA[2])
    c.r(1, 6, 14, 14, SA[3]); c.hl(1, 15, 6, SA[5]); c.vl(1, 6, 14, SA[4])
    c.vl(14, 7, 14, SA[2]); c.vl(15, 6, 14, SA[1]); c.hl(1, 15, 14, SA[1]); c.hl(2, 14, 13, SA[2])
    # sun face: disc, rays, eyes
    cx, cy = 8, 10
    for (dx, dy) in ((0, -4), (0, 4), (-4, 0), (4, 0), (-3, -3), (3, -3), (-3, 3), (3, 3)):
        c.px(cx + dx, cy + dy, GO[2] if dy >= 0 else GO[3])
    c.px(cx, cy - 3, GO[3]); c.px(cx - 3, cy, GO[3]); c.px(cx + 3, cy, GO[2]); c.px(cx, cy + 3, GO[2])
    c.el(6, 8, 10, 12, GO[3]); c.px(6, 9, GO[4]); c.px(7, 8, GO[5]); c.hl(8, 10, 12, GO[2])
    c.px(7, 10, GO[0]); c.px(9, 10, GO[0]); c.hl(7, 9, 11, GO[1]) if False else None
    c.px(8, 11, GO[1])
    c.outline()
    c.hl(1, 15, 15, OUTLINE)
    return c


# ------------------------------------------------------------------ doors
def door_frame_tall(c):
    """Same stone frame as gate(), 16x32."""
    c.r(0, 0, 15, 31, VD[0])
    c.r(0, 0, 1, 31, ST[3]); c.vl(0, 0, 31, ST[4]); c.vl(1, 0, 31, ST[2])
    c.r(14, 0, 15, 31, ST[2]); c.vl(14, 0, 31, ST[3]); c.vl(15, 0, 31, ST[1])
    c.r(0, 0, 15, 4, ST[3]); c.hl(0, 15, 0, ST[5]); c.hl(0, 15, 1, ST[4]); c.hl(0, 15, 4, ST[1])
    c.r(5, 2, 10, 3, GO[3]); c.hl(5, 10, 2, GO[5])
    for y in range(5, 32):
        c.px(2, y, ST[1]); c.px(13, y, ST[1])
    c.r(0, 29, 15, 31, ST[3]); c.hl(0, 15, 29, ST[5]); c.hl(0, 15, 31, ST[1])


@tile("LOCK", 1, 2)
def b_lock():
    c = Cv(16, 32, VD[0])
    door_frame_tall(c)
    # heavy plank door
    c.r(3, 5, 12, 28, WD[2])
    for x in (3, 6, 9, 12):
        pass
    c.r(3, 5, 12, 28, WD[3])
    for x in (3, 6, 9):
        c.vl(x, 5, 28, WD[4]); c.vl(x + 1, 5, 28, WD[3]); c.vl(x + 2, 5, 28, WD[2])
    c.vl(12, 5, 28, WD[1])
    c.hl(3, 12, 5, WD[1]); c.hl(3, 12, 28, WD[0])
    # iron bands with rivets
    for y in (8, 24):
        c.hl(3, 12, y, ST[4]); c.hl(3, 12, y + 1, ST[2]); c.hl(3, 12, y + 2, ST[0])
        for x in (4, 7, 10):
            c.px(x, y, ST[5])
    # golden keyhole plate
    c.r(4, 12, 11, 20, GO[3]); c.hl(4, 11, 12, GO[5]); c.vl(4, 12, 20, GO[4]); c.hl(4, 11, 20, GO[1]); c.vl(11, 12, 20, GO[1])
    c.vl(10, 13, 19, GO[2]); c.hl(5, 10, 19, GO[2])
    c.px(4, 12, GO[5]); c.px(11, 12, GO[2]); c.px(4, 20, GO[2])
    c.el(6, 13, 9, 16, OUTLINE)
    c.poly([(7, 16), (9, 16), (10, 19), (6, 19)], OUTLINE)
    c.px(6, 13, GO[1]) if False else None
    c.px(5, 13, GO[5]); c.px(10, 19, GO[0])
    return c


# ------------------------------------------------------------------ sealed double door
def emblem(c, cx, cy, kind, lit):
    """Round medallion, radius 5, with a sun / crescent / star inside."""
    if lit:
        for rr, col in ((7.2, (255, 214, 90, 60)), (6.2, (255, 214, 90, 120))):
            for y in range(int(cy - 8), int(cy + 9)):
                for x in range(int(cx - 8), int(cx + 9)):
                    if math.hypot(x + .5 - cx, y + .5 - cy) <= rr and c.get(x, y)[3] == 0:
                        c.px(x, y, col)
        disc(c, cx, cy, 5.3, GO[1]); disc(c, cx, cy, 4.4, GO[0] if False else VD[1])
        ring = GO[4]
        for y in range(cy - 6, cy + 6):
            for x in range(cx - 6, cx + 6):
                d = math.hypot(x + .5 - cx, y + .5 - cy)
                if 4.4 <= d <= 5.3:
                    c.px(x, y, ring)
        fg, fg2 = GO[5], GO[4]
    else:
        disc(c, cx, cy, 5.3, ST[0]); disc(c, cx, cy, 4.4, ST[1])
        for y in range(cy - 6, cy + 6):
            for x in range(cx - 6, cx + 6):
                d = math.hypot(x + .5 - cx, y + .5 - cy)
                if 4.4 <= d <= 5.3:
                    c.px(x, y, ST[4] if (x + y) < 2 * cx + 1 - 3 or True else ST[3])
        fg, fg2 = GO[3], GO[2]
    if kind == "sun":
        disc(c, cx, cy, 1.9, fg)
        for (dx, dy) in ((0, -3), (0, 2), (-3, 0), (2, 0), (-2, -2), (1, -2), (-2, 1), (1, 1)):
            c.px(cx + dx, cy + dy, fg2 if lit else fg2)
        c.px(cx - 1, cy - 1, fg)
    elif kind == "moon":
        for y in range(cy - 4, cy + 4):
            for x in range(cx - 4, cx + 4):
                in1 = math.hypot(x + .5 - cx, y + .5 - cy) <= 3.2
                in2 = math.hypot(x + .5 - cx - 1.6, y + .5 - cy + .3) <= 2.7
                if in1 and not in2:
                    c.px(x, y, fg)
    else:
        pts = [(cx, cy - 4), (cx + 1, cy - 1), (cx + 4, cy), (cx + 1, cy + 1), (cx, cy + 4), (cx - 1, cy + 1), (cx - 4, cy), (cx - 1, cy - 1)]
        c.poly(pts, fg)
        c.px(cx, cy, fg2) if False else None


def sealed(open_):
    c = Cv(48, 48)
    c.shadow(0, 44, 47, 47, 60)
    # stone mass
    c.r(0, 0, 47, 47, ST[3])
    # lintel
    c.r(0, 0, 47, 13, ST[3]); c.hl(0, 47, 0, ST[5]); c.hl(0, 47, 1, ST[4]); c.hl(0, 47, 12, ST[1]); c.hl(0, 47, 13, ST[0])
    for x in range(0, 48, 12):
        c.vl(x, 2, 11, ST[2])
    # jambs
    c.r(0, 14, 5, 47, ST[3]); c.vl(0, 14, 47, ST[5]); c.vl(1, 14, 47, ST[4]); c.vl(4, 14, 47, ST[2]); c.vl(5, 14, 47, ST[1])
    c.r(42, 14, 47, 47, ST[2]); c.vl(42, 14, 47, ST[3]); c.vl(43, 14, 47, ST[2]); c.vl(47, 14, 47, ST[0]); c.vl(46, 14, 47, ST[1])
    for y in range(20, 47, 9):
        c.hl(0, 5, y, ST[1]); c.hl(42, 47, y, ST[1])
    # door opening
    c.r(6, 14, 41, 47, ST[2])
    c.hl(6, 41, 14, ST[0]); c.hl(6, 41, 15, ST[1])
    if not open_:
        # two leaves
        for (x0, x1, lit) in ((6, 23, True), (24, 41, False)):
            c.r(x0, 16, x1, 43, ST[2] if lit else ST[1])
            c.vl(x0, 16, 43, ST[3] if lit else ST[2]); c.vl(x1, 16, 43, ST[1] if lit else ST[0])
            for y in range(16, 44, 7):
                c.hl(x0, x1, y, ST[1] if lit else ST[0])
            # inner panel
            c.r(x0 + 3, 20, x1 - 3, 39, ST[3] if lit else ST[2])
            c.hl(x0 + 3, x1 - 3, 20, ST[4] if lit else ST[3]); c.vl(x0 + 3, 20, 39, ST[4] if lit else ST[3])
            c.hl(x0 + 3, x1 - 3, 39, ST[1]); c.vl(x1 - 3, 20, 39, ST[1])
        c.vl(23, 16, 43, ST[0]); c.vl(24, 16, 43, ST[0])
        # big carved sun ring across both leaves
        for y in range(18, 43):
            for x in range(8, 40):
                d = math.hypot(x + .5 - 24, y + .5 - 30)
                if 8.5 <= d < 9.5:
                    c.px(x, y, ST[0] if (x + y) > 52 else ST[4])
                elif 6.0 <= d < 7.0 and (x - 24) ** 2 + (y - 30) ** 2 > 0:
                    c.px(x, y, ST[1] if (x + y) > 52 else ST[3])
    else:
        # dark passage, doors swung to the sides
        c.r(8, 16, 39, 47, VD[0])
        c.r(8, 16, 39, 17, VD[1])
        for y in range(18, 47):
            for x in range(8, 40):
                if (x + y) % 7 == 0 and y > 36:
                    c.px(x, y, VD[1])
        c.r(6, 16, 8, 43, ST[1]); c.vl(6, 16, 43, ST[2]); c.vl(8, 16, 43, ST[0])
        c.r(39, 16, 41, 43, ST[0]); c.vl(39, 16, 43, ST[1])
        for y in range(16, 44, 7):
            c.hl(6, 8, y, ST[0]); c.hl(39, 41, y, ST[0])
    # threshold steps
    c.r(0, 44, 47, 47, ST[4]); c.hl(0, 47, 44, ST[5]); c.hl(0, 47, 46, ST[3]); c.hl(0, 47, 47, ST[1])
    c.vl(16, 45, 45, ST[3]); c.vl(32, 45, 45, ST[3])
    # lintel emblems: sun, crescent moon, star
    for cx, kind in ((9, "sun"), (24, "moon"), (39, "star")):
        emblem(c, cx, 7, kind, open_)
    if open_:
        for cx in (9, 24, 39):                       # gold light bleeding onto the lintel
            pass
        # emblems echoed above the passage as glowing lines
        c.hl(10, 37, 16, mix(VD[1], GO[3], .5))
    else:
        # sealed: a single bar of gold-dull inlay across the doors
        c.hl(6, 41, 17, ST[4])
    c.outline()
    return c


@tile("SEALD", 3, 3)
def b_seald():
    return sealed(False)


@tile("SEALDO", 3, 3)
def b_sealdo():
    return sealed(True)


# ------------------------------------------------------------------ obelisk
@tile("OBEL", 1, 3)
def b_obel():
    c = Cv(16, 48)
    c.shadow(1, 43, 15, 47, 80)
    # base steps
    c.r(1, 41, 14, 45, SA[3]); c.hl(1, 14, 41, SA[5]); c.vl(1, 41, 45, SA[4]); c.hl(1, 14, 45, SA[1]); c.vl(14, 42, 45, SA[2])
    c.r(2, 38, 13, 41, SA[4]); c.hl(2, 13, 38, SA[5]); c.vl(13, 39, 41, SA[2]); c.hl(2, 13, 41, SA[2])
    # shaft, tapering
    for y in range(8, 38):
        t = (y - 8) / 29
        half = 2.6 + 2.2 * t
        x0 = int(round(8 - half)); x1 = int(round(8 + half)) - 1
        for x in range(x0, x1 + 1):
            u = (x - x0) / max(1, x1 - x0)
            c.px(x, y, SA[5] if u < .12 else SA[4] if u < .45 else SA[3] if u < .7 else SA[2] if u < .92 else SA[1])
    # pyramid cap with gold tip
    c.poly([(8, 1), (12, 8), (4, 8)], SA[4])
    c.poly([(8, 1), (8, 8), (4, 8)], SA[5]); c.poly([(8, 1), (12, 8), (8, 8)], SA[2])
    c.vl(8, 2, 8, SA[3])
    c.r(7, 0, 8, 2, GO[4]); c.px(7, 0, GO[5]); c.px(8, 2, GO[2])
    # glyphs
    ink = SA[0]
    for (x, y, k) in ((6, 12, 0), (9, 12, 1), (6, 17, 2), (9, 17, 3), (6, 22, 1), (9, 22, 0), (6, 27, 3), (9, 27, 2), (7, 32, 0), (10, 32, 1)):
        if k == 0:
            c.px(x, y, ink); c.px(x, y + 1, ink); c.px(x, y + 2, ink)
        elif k == 1:
            c.hl(x - 1, x + 1, y, ink); c.px(x, y + 1, ink); c.px(x, y + 2, ink)
        elif k == 2:
            c.px(x, y, ink); c.px(x - 1, y + 1, ink); c.px(x + 1, y + 1, ink); c.px(x, y + 2, ink)
        else:
            c.px(x, y, ink); c.px(x + 1, y + 1, ink); c.px(x, y + 2, ink)
    c.hl(5, 11, 14, SA[2]); c.hl(5, 11, 19, SA[2]); c.hl(5, 11, 24, SA[2]); c.hl(5, 11, 29, SA[2])
    c.outline()
    return c


# ------------------------------------------------------------------ mangrove
@tile("MANGRO", 3, 3)
def b_mangro():
    c = Cv(48, 48)
    c.shadow(6, 43, 41, 47, 70, col=(20, 40, 44))
    MS = [(30, 54, 50), (60, 86, 70), (100, 118, 92), (140, 150, 112), (176, 184, 140)]   # moss, grey-green
    # arching prop roots
    for (x0, x1, y1) in ((8, 21, 33), (40, 27, 33), (14, 22, 36), (34, 27, 36)):
        for ox in (0, 1, 2):
            c.ln(x0 + ox, 46, x1 + ox, y1, WD[2] if ox == 0 else WD[1])
        c.ln(x0, 45, x1, y1 - 1, WD[3])
    # trunk, twisted: sways
    for y in range(18, 47):
        sway = int(round(2.5 * math.sin((y - 18) * 0.22)))
        w = 6 + (y - 18) // 8 + (3 if y > 40 else 0)
        x0 = 21 + sway - (y - 18) // 14
        c.r(x0, y, x0 + w - 1, y, WD[2])
        c.px(x0, y, WD[4]); c.px(x0 + 1, y, WD[3]); c.px(x0 + w - 1, y, WD[0]); c.px(x0 + w - 2, y, WD[1])
        if y % 5 == 0:
            c.hl(x0 + 1, x0 + w - 2, y, WD[1])
    # branches into canopy
    c.ln(23, 24, 11, 16, WD[2]); c.ln(24, 24, 12, 16, WD[1]); c.ln(27, 23, 38, 14, WD[2]); c.ln(28, 23, 39, 14, WD[1])
    # canopy blobs (teal green)
    CAN = [mix(TL[i], GR[i], .45) for i in range(6)]
    for (x0, y0, x1, y1) in ((2, 8, 22, 24), (24, 6, 46, 24), (12, 0, 34, 16), (0, 14, 12, 24), (36, 14, 47, 25), (14, 12, 34, 26)):
        c.shade_el(x0, y0, x1, y1, CAN, 1, 4, bias=0.3)
    for (x, y) in ((8, 8), (18, 4), (30, 3), (38, 9), (14, 15), (27, 14), (6, 17), (42, 18)):
        c.px(x, y, CAN[5]); c.px(x + 1, y, CAN[4]); c.px(x, y + 1, CAN[4])
    for (x, y) in ((11, 20), (22, 21), (33, 22), (4, 21), (40, 22)):
        c.hl(x, x + 3, y, CAN[0])
    for x in range(0, 48):                         # shaded underside of the canopy
        for y in range(10, 30):
            if c.get(x, y)[3] and c.get(x, y + 1)[3] == 0 and c.get(x, y)[:3] in CAN:
                c.px(x, y, CAN[0]); c.px(x, y - 1, CAN[1]) if c.get(x, y - 1)[:3] in CAN else None
    # hanging moss strands
    for (x, y0, ln) in ((4, 22, 12), (8, 21, 8), (12, 23, 14), (17, 24, 7), (31, 24, 9), (35, 23, 15), (39, 24, 8), (43, 24, 12), (46, 23, 6), (2, 22, 6)):
        for k in range(ln):
            xx = x + (1 if (k // 3) % 2 else 0)
            c.px(xx, y0 + k, MS[2] if k % 4 else MS[3])
        c.px(x, y0 + ln - 1, MS[1]); c.px(x + 1, y0 + ln, MS[1]) if ln > 8 else None
        c.px(x, y0, MS[4]) if False else None
    c.outline()
    return c


@tile("LILY")
def b_lily():
    c = Cv(16, 16)
    disc(c, 8, 9, 6.5, GR[1])
    disc(c, 8, 8.6, 5.6, GR[3])
    disc(c, 7.4, 8, 3.8, GR[4])
    for (x, y) in ((4, 6), (5, 5), (6, 4)):
        c.px(x, y, GR[5])
    for y in range(8, 12):                      # small notch, bottom right
        for x in range(10, 16):
            if x - 10 >= (y - 8) * 1.2 and y - 8 <= 1 + (x - 10) * 0.3:
                c.px(x, y, (0, 0, 0, 0)) if (x - 10) > (y - 8) else None
    for (x, y) in ((8, 12), (5, 11), (11, 6)):
        c.px(x, y, GR[2])
    for (x, y) in ((6, 6), (8, 5), (10, 6), (9, 8), (7, 8)):
        c.el(x - 1, y - 1, x + 1, y + 1, RD[4])
    for (x, y) in ((7, 6), (9, 6), (8, 7)):
        c.px(x, y, RD[5])
    c.px(8, 6, GO[4]); c.px(8, 7, GO[3])
    c.outline()
    return c


# ------------------------------------------------------------------ thatched roof
THAT = [(88, 58, 36), (128, 86, 44), (170, 124, 66), (208, 164, 90), (234, 198, 124), (250, 224, 158)]


def thatch_tile(row, part):
    R = THAT
    c = Cv(16, 16, R[2])
    # bundles: vertical straw streaks, staggered courses of 4 rows; horizontal period 8 so it tiles
    for y in range(16):
        yy = y + row * 16
        off = 0 if (yy // 4) % 2 == 0 else 4
        for x in range(16):
            u = (x + off) % 8
            k = yy % 4
            col = R[2]
            if u in (1, 4, 6):
                col = R[3]
            if u == 3:
                col = R[1]
            if u == 7 and k < 3:
                col = R[1]
            if k == 3:
                col = R[1] if u % 2 == 0 else R[0]
            if k == 0 and u not in (3, 7):
                col = R[4] if u in (1, 4, 6) else R[3]
            c.px(x, y, col)
    # extra straw flecks
    for (x, y) in ((2, 5), (9, 9), (13, 2), (5, 13), (11, 13)):
        c.px(x, y, R[4]) if (x + y + row) % 2 else c.px(x, y, R[1])
    # binding rope along the ridge
    if row == 0:
        c.hl(0, 15, 0, OUTLINE); c.hl(0, 15, 1, R[5]); c.hl(0, 15, 2, R[4]); c.hl(0, 15, 3, R[3])
        for x in range(16):
            if x % 4 == 1:
                c.px(x, 3, WD[1]); c.px(x, 4, WD[2])
            if x % 4 == 0:
                c.px(x, 2, R[5])
        c.hl(0, 15, 7, R[1]); c.hl(0, 15, 8, R[1])
    else:
        c.hl(0, 15, 0, R[1])
        c.hl(0, 15, 9, R[0] if False else R[1])
        # ragged hanging eave and dark underside
        for x in range(16):
            ln = 12 + ((x * 5 + 3) % 4 == 0) * 0 + (1 if x % 3 == 0 else 0) + (1 if x % 5 == 2 else 0)
            for y in range(ln, 16):
                c.px(x, y, R[0])
        c.hl(0, 15, 15, OUTLINE)
        for x in range(16):
            c.px(x, 14, R[0]) if x % 2 else None
    if part == "L":
        c.vl(0, 0, 15, OUTLINE); c.vl(1, 1 if row == 0 else 0, 14 if row else 15, R[4]); c.vl(2, 1 if row == 0 else 0, 14 if row else 15, R[3])
        if row == 0:
            c.px(0, 0, OUTLINE)
    if part == "R":
        c.vl(15, 0, 15, OUTLINE); c.vl(14, 1 if row == 0 else 0, 14 if row else 15, R[1]); c.vl(13, 1 if row == 0 else 0, 14 if row else 15, R[2])
    return c


@tile("ROOF3", 3, 2)
def b_roof3():
    o = Cv(48, 32)
    for r in (0, 1):
        for i, p in enumerate("LMR"):
            o.paste(thatch_tile(r, p), i * 16, r * 16)
    return o


# ------------------------------------------------------------------ telescope
@tile("SCOPE", 2, 2)
def b_scope():
    c = Cv(32, 32)
    c.shadow(4, 27, 27, 31, 70)
    # tripod legs
    c.ln(14, 15, 6, 29, WD[3]); c.ln(15, 15, 7, 29, WD[2])
    c.ln(16, 15, 25, 29, WD[2]); c.ln(17, 15, 26, 29, WD[1])
    c.ln(15, 16, 15, 29, WD[4]); c.ln(16, 16, 16, 29, WD[2])
    c.px(6, 29, WD[1]); c.px(26, 29, WD[1])
    c.hl(10, 22, 24, WD[1]) if False else None
    # pivot head
    c.r(12, 13, 19, 17, GO[2]); c.hl(12, 19, 13, GO[5]); c.vl(12, 13, 17, GO[4]); c.hl(12, 19, 17, GO[0]); c.vl(19, 13, 17, GO[1])
    # tube angled up to the right, brass with rings
    pts = [(9, 17), (10, 12), (28, 4), (29, 9)]
    c.poly(pts, GO[3])
    c.poly([(10, 12), (28, 4), (28, 6), (10, 14)], GO[5]) if False else None
    c.ln(9, 17, 29, 9, GO[1]); c.ln(9, 16, 29, 8, GO[2])
    c.ln(10, 12, 28, 4, GO[5]); c.ln(10, 13, 28, 5, GO[4])
    # bands
    for (x0, y0, x1, y1) in ((14, 9, 15, 16), (21, 6, 22, 13)):
        c.poly([(x0, y0), (x0 + 2, y0 - 1), (x1 + 2, y1 - 1), (x1, y1)], GO[1])
        c.ln(x0, y0, x0 + 2, y0 - 1, GO[5])
    # big front lens
    c.poly([(27, 3), (31, 4), (31, 10), (28, 10)], GO[2])
    c.ln(27, 3, 31, 5, GO[5]); c.ln(28, 4, 30, 5, GO[4]) if False else None
    c.poly([(29, 5), (31, 6), (31, 9), (29, 9)], IC[3])
    c.px(30, 6, IC[5]); c.px(30, 7, IC[4])
    # eyepiece
    c.r(7, 16, 10, 19, GO[1]); c.px(7, 16, GO[3]); c.hl(7, 10, 19, GO[0])
    c.px(8, 17, OUTLINE)
    c.outline()
    return c


# ------------------------------------------------------------------ floor emblems
def floor_emblem(base, rim, rim2, draw, glow):
    c = Cv(48, 48)
    cx = cy = 24

    def circ(r, col, dx=0, dy=0, thick=1):
        for y in range(48):
            for x in range(48):
                d = math.hypot(x + .5 - cx - dx, y + .5 - cy - dy)
                if r - thick <= d < r:
                    c.px(x, y, col)
    disc(c, 24, 24, 22, base[1])
    disc(c, 24, 24, 20.5, base[0])
    # engraved rim rings (dark offset then colour)
    circ(22, base[0], 1, 1); circ(22, rim)
    circ(19, VD[0], 1, 1); circ(19, rim2)
    # ticks around
    for i in range(24):
        a = i * 2 * math.pi / 24
        x0, y0 = cx + 20.3 * math.cos(a), cy + 20.3 * math.sin(a)
        x1, y1 = cx + 21.5 * math.cos(a), cy + 21.5 * math.sin(a)
        c.px(int(x0), int(y0), rim2) if False else None
    disc(c, 24, 24, 17.8, base[2] if False else mix(base[0], VD[0], .3))
    draw(c)
    return c


def stroke_poly(c, pts, col, dark=VD[0]):
    c.poly([(x + 1, y + 1) for x, y in pts], dark)
    c.poly(pts, col)


@tile("STARP", 3, 3)
def b_starp():
    BL = [IN[0], IN[1], IN[2]]

    def draw(c):
        cx = cy = 24
        # constellation lines and dots
        stars = [(10, 14), (16, 9), (24, 12), (33, 8), (38, 16), (33, 24), (38, 33), (28, 38), (18, 36), (11, 28), (15, 22)]
        for a, b in zip(stars, stars[1:]):
            c.ln(a[0], a[1], b[0], b[1], IN[3])
        for (x, y) in stars:
            c.px(x, y, GO[4]); c.px(x + 1, y, GO[3]); c.px(x, y + 1, GO[3])
        # big eight-point star
        pts = []
        for i in range(16):
            r = 13.5 if i % 2 == 0 else 5.2
            a = -math.pi / 2 + i * math.pi / 8
            pts.append((cx + r * math.cos(a), cy + r * math.sin(a)))
        stroke_poly(c, pts, GO[3])
        half = [(cx, cy)] + pts[:9] if False else None
        c.poly([(cx, cy), pts[0], pts[1]], GO[4]); c.poly([(cx, cy), pts[2], pts[3]], GO[4])
        c.poly([(cx, cy), pts[4], pts[5]], GO[2]); c.poly([(cx, cy), pts[8], pts[9]], GO[2]); c.poly([(cx, cy), pts[12], pts[13]], GO[4])
        c.px(24, 24, GO[5]); c.px(23, 23, GO[5]); c.px(24, 10, GO[5]); c.px(23, 12, GO[5])
        c.hl(10, 12, 24, IN[3]) if False else None
    return floor_emblem(BL, IN[4], GO[3], draw, None)


@tile("MOONP", 3, 3)
def b_moonp():
    BS = [mix(ST[0], TL[0], .5), mix(ST[1], TL[1], .5), mix(ST[2], TL[2], .4)]

    def draw(c):
        # big crescent: outer disc minus offset disc
        for y in range(48):
            for x in range(48):
                d1 = math.hypot(x + .5 - 23, y + .5 - 24)
                d2 = math.hypot(x + .5 - 29, y + .5 - 21)
                if d1 <= 13 and d2 > 11.2:
                    k = (x - 12) / 24 + (y - 11) / 40
                    col = ST[5] if d1 > 10.8 and k < .55 and x < 24 else ST[4]
                    if d1 > 11.5 and x > 20 and y > 28:
                        col = ST[3]
                    c.px(x, y, col)
        # engraved dark inner edge
        for y in range(48):
            for x in range(48):
                d1 = math.hypot(x + .5 - 23, y + .5 - 24)
                d2 = math.hypot(x + .5 - 29, y + .5 - 21)
                if d1 <= 13 and 11.2 < d2 <= 12.2:
                    c.px(x, y, ST[2])
        # small stars
        for (x, y, col) in ((34, 14, TL[4]), (38, 24, TL[5]), (33, 33, TL[4]), (12, 11, TL[3]), (13, 38, TL[3])):
            c.px(x, y, col); c.px(x - 1, y, col) if col == TL[5] else None; c.px(x + 1, y, col); c.px(x, y - 1, col); c.px(x, y + 1, col)
        # teal glow band inside rim
        for i in range(60):
            a = i * 2 * math.pi / 60
            c.px(int(24 + 17 * math.cos(a)), int(24 + 17 * math.sin(a)), TL[3])
    return floor_emblem(BS, ST[4], TL[4], draw, None)


@tile("SUNP", 3, 3)
def b_sunp():
    BR = [mix(TR[0], RD[0], .5), mix(TR[1], RD[1], .5), TR[1]]

    def draw(c):
        cx = cy = 24
        # alternating long/short rays
        for i in range(16):
            a = i * math.pi / 8
            long = i % 2 == 0
            r1 = 15.5 if long else 12.5
            w = 0.2 if long else 0.16
            pts = [(cx + 8 * math.cos(a - w), cy + 8 * math.sin(a - w)), (cx + r1 * math.cos(a), cy + r1 * math.sin(a)), (cx + 8 * math.cos(a + w), cy + 8 * math.sin(a + w))]
            stroke_poly(c, pts, GO[3] if long else RD[4])
        disc(c, cx + 1, cy + 1, 8, VD[0])
        disc(c, cx, cy, 8, GO[2])
        disc(c, cx - .5, cy - .5, 6.5, GO[3])
        disc(c, cx - 1.5, cy - 1.5, 4, GO[4])
        c.px(21, 21, GO[5]); c.px(22, 21, GO[5]); c.px(21, 22, GO[5])
        # red ring
        for y in range(48):
            for x in range(48):
                d = math.hypot(x + .5 - cx, y + .5 - cy)
                if 8 <= d < 9:
                    c.px(x, y, RD[3])
    return floor_emblem(BR, RD[4], GO[3], draw, None)


# ------------------------------------------------------------------ statues
@tile("STATUE", 1, 2)
def b_statue():
    c = Cv(16, 32)
    c.shadow(1, 28, 15, 31, 80)
    c.r(1, 26, 14, 30, SA[3]); c.hl(1, 14, 26, SA[5]); c.vl(1, 26, 30, SA[4]); c.vl(14, 27, 30, SA[1]); c.hl(1, 14, 30, SA[0])
    c.hl(2, 13, 28, SA[2])
    # seated body: broad shoulders, knees
    c.r(3, 13, 12, 22, SA[3]); c.vl(3, 13, 22, SA[5]); c.vl(4, 13, 22, SA[4]); c.vl(11, 13, 22, SA[2]); c.vl(12, 13, 22, SA[1])
    c.r(2, 22, 13, 26, SA[3]); c.hl(2, 13, 22, SA[5]); c.vl(2, 22, 26, SA[4]); c.vl(13, 23, 26, SA[1]); c.hl(2, 13, 26, SA[1])
    c.vl(8, 23, 26, SA[2]); c.hl(3, 12, 24, SA[4]) if False else None
    # forearms on knees
    c.r(4, 17, 5, 22, SA[4]); c.vl(5, 17, 22, SA[2]); c.r(10, 17, 11, 22, SA[3]); c.vl(11, 17, 22, SA[1])
    # broad gold collar and belt
    c.hl(4, 11, 13, GO[4]); c.hl(3, 12, 14, GO[3]); c.hl(4, 11, 15, GO[2]); c.hl(5, 10, 16, GO[1])
    for x in (5, 7, 9):
        c.px(x, 14, GO[5]); c.px(x, 15, GO[1]) if False else None
    c.hl(4, 11, 19, GO[2]); c.px(4, 19, GO[4])
    # jackal head: wide skull, two tall ears, long pale muzzle
    c.r(4, 4, 11, 12, SA[4]); c.vl(4, 4, 12, SA[5]); c.vl(11, 5, 12, SA[2]); c.vl(10, 5, 12, SA[3])
    c.poly([(4, 7), (1, 0), (6, 4)], SA[4]); c.poly([(11, 7), (14, 0), (9, 4)], SA[3])
    c.px(2, 1, SA[5]); c.px(3, 3, SA[5]); c.px(13, 1, SA[1]); c.px(12, 3, SA[1])
    c.r(5, 9, 10, 12, SA[5]); c.hl(5, 10, 12, SA[3]); c.vl(10, 9, 12, SA[3])
    c.px(7, 9, SA[0]); c.px(8, 9, SA[0]); c.px(7, 10, SA[1]) if False else None   # nose
    c.hl(6, 9, 11, SA[2])
    c.px(5, 7, SA[0]); c.px(6, 7, GO[4]); c.px(10, 7, SA[0]); c.px(9, 7, GO[3])
    c.hl(5, 10, 6, SA[3]) if False else None
    c.outline()
    return c


@tile("SNAKEST", 1, 2)
def b_snakest():
    c = Cv(16, 32)
    c.shadow(1, 28, 15, 31, 80)
    c.r(1, 26, 14, 30, GS[3]); c.hl(1, 14, 26, GS[5]); c.vl(1, 26, 30, GS[4]); c.vl(14, 27, 30, GS[1]); c.hl(1, 14, 30, GS[0])
    c.hl(2, 13, 28, GS[2])
    # coils spread low
    c.shade_el(1, 22, 14, 27, GS, 1, 4, bias=0.3)
    c.shade_el(3, 19, 12, 24, GS, 1, 4, bias=0.3)
    for x in (3, 6, 9, 12):
        c.px(x, 25, GS[1]); c.px(x, 21, GS[1])
    c.px(5, 22, GS[5]); c.px(8, 21, GS[5])
    # body rising behind the hood
    for y in range(14, 21):
        c.r(5, y, 9, y, GS[3]); c.px(5, y, GS[5]); c.px(6, y, GS[4]); c.px(9, y, GS[1])
        if y % 2:
            c.hl(6, 8, y, GS[2])
    # big flared hood, vertical oval, slightly left of centre
    c.shade_el(1, 3, 11, 15, GS, 1, 4, bias=0.25)
    c.shade_el(2, 3, 5, 12, GS, 3, 5, bias=0.4) if False else None
    for y in range(6, 14):
        c.px(6, y, GS[1]) if y % 2 == 0 else None
    c.vl(4, 6, 12, GS[2]); c.vl(8, 6, 12, GS[2])
    c.px(6, 7, GS[1]); c.px(6, 8, GS[0]); c.px(5, 8, GS[0]); c.px(7, 8, GS[0])
    # head poking out to the right
    c.shade_el(8, 1, 14, 6, GS, 2, 5, bias=0.2)
    c.px(12, 3, OUTLINE); c.px(11, 2, GS[5])
    c.px(14, 4, RD[4]); c.px(15, 4, RD[3]); c.px(15, 5, RD[3]); c.px(15, 3, RD[3])
    c.outline()
    return c


@tile("PEDEST")
def b_pedest():
    c = Cv(16, 16)
    c.shadow(1, 12, 15, 15, 80)
    # top slab (top face) and column front
    c.r(2, 5, 13, 7, ST[4]); c.hl(2, 13, 5, ST[5]); c.vl(2, 5, 7, ST[5]); c.hl(3, 12, 6, ST[4])
    c.hl(2, 13, 7, ST[2]); c.hl(3, 12, 6, ST[5]) if False else None
    c.r(2, 8, 13, 9, ST[3]); c.hl(2, 13, 8, ST[4]); c.hl(2, 13, 9, ST[1])
    c.r(4, 10, 11, 12, ST[3]); c.vl(4, 10, 12, ST[4]); c.vl(11, 10, 12, ST[1]); c.vl(10, 10, 12, ST[2])
    c.r(2, 13, 13, 14, ST[3]); c.hl(2, 13, 13, ST[5]); c.hl(2, 13, 14, ST[1]); c.vl(13, 13, 14, ST[1])
    c.px(6, 11, ST[2]); c.px(8, 11, ST[2])
    c.outline()
    return c


# ------------------------------------------------------------------ crystals
def crystal(lit):
    c = Cv(16, 16)
    c.shadow(1, 12, 14, 15, 80)
    # stone foot
    c.r(2, 11, 13, 14, ST[3]); c.hl(2, 13, 11, ST[5]); c.vl(2, 11, 14, ST[4]); c.vl(13, 12, 14, ST[1]); c.hl(2, 13, 14, ST[1])
    c.r(4, 10, 11, 10, ST[4])
    if lit:
        a, b, d, e, hi = IC[4], IC[3], IC[2], IC[1], IC[5]
    else:
        a, b, d, e, hi = IN[3], IN[2], IN[1], IN[0], IN[4]
    # faceted crystal: left/right facets and pointed top
    c.poly([(8, 0), (12, 4), (12, 10), (4, 10), (4, 4)], b)
    c.poly([(8, 0), (8, 10), (4, 10), (4, 4)], a)
    c.poly([(8, 0), (12, 4), (12, 10), (8, 10)], d)
    c.poly([(8, 0), (10, 4), (10, 10), (8, 10)], e) if False else None
    c.vl(8, 1, 10, b if not lit else IC[4])
    c.vl(12, 5, 10, e); c.hl(4, 12, 10, e)
    c.px(5, 4, hi); c.px(5, 5, hi); c.px(6, 3, hi); c.px(5, 6, a)
    if lit:
        c.r(7, 4, 9, 8, hi); c.px(8, 2, hi)
    else:
        c.px(10, 6, IN[1]); c.px(7, 7, IN[1])
    # small side shards
    c.poly([(2, 10), (3, 6), (4, 10)], a if lit else b); c.poly([(11, 10), (13, 7), (14, 10)], d)
    c.outline()
    if lit:
        c.glow(8, 6, 9, IC[4], 90)
    return c


@tile("CRYS")
def b_crys():
    return crystal(False)


@tile("CRYS_L")
def b_crys_l():
    return crystal(True)


# ------------------------------------------------------------------ tablet and signpost
@tile("TABLET")
def b_tablet():
    c = Cv(16, 16)
    c.shadow(1, 13, 14, 15, 80)
    c.r(2, 13, 13, 14, ST[2]); c.hl(2, 13, 13, ST[4]); c.hl(2, 13, 14, ST[1])
    # slab with rounded top
    c.r(3, 2, 12, 13, ST[3])
    c.poly([(3, 4), (5, 1), (10, 1), (12, 4)], ST[3])
    c.vl(3, 3, 12, ST[5]); c.vl(4, 2, 12, ST[4]); c.hl(5, 10, 1, ST[5]); c.vl(11, 3, 12, ST[2]); c.vl(12, 4, 12, ST[1]); c.hl(3, 12, 13, ST[1])
    # carved lines
    for (y, x0, x1) in ((4, 6, 10), (6, 5, 10), (8, 5, 9), (10, 6, 10)):
        c.hl(x0, x1, y, ST[0]); c.hl(x0 + 1, x1 + 1, y + 1, ST[4]) if False else None
    for (x, y) in ((6, 5), (8, 7), (7, 9), (9, 11)):
        c.px(x, y, ST[1])
    c.px(8, 3, GO[3])
    c.outline()
    return c


@tile("SIGNP")
def b_signp():
    c = Cv(16, 16)
    c.shadow(3, 13, 12, 15, 72)
    c.r(7, 4, 8, 14, WD[3]); c.vl(7, 4, 14, WD[4]); c.vl(8, 4, 14, WD[1])
    c.hl(5, 10, 14, WD[1]) if False else None
    # arrow board pointing right
    c.poly([(2, 3), (11, 3), (14, 5), (11, 7), (2, 7)], WD[4])
    c.hl(2, 11, 3, WD[5]); c.hl(2, 11, 7, WD[2]); c.px(12, 4, WD[5])
    c.hl(4, 9, 5, WD[1]); c.px(3, 5, WD[1]) if False else None
    # second small board pointing left
    c.poly([(5, 9), (13, 9), (13, 11), (5, 11), (3, 10)], WD[3])
    c.hl(5, 13, 9, WD[4]); c.hl(5, 13, 11, WD[1]); c.hl(6, 10, 10, WD[1]) if False else None
    c.px(7, 10, WD[1]); c.px(9, 10, WD[1]); c.px(11, 10, WD[1])
    c.px(7, 5, WD[0]) if False else None
    c.px(7, 4, GO[2]) if False else None
    c.outline()
    return c


# ------------------------------------------------------------------ jetty (opaque, over dark water)
def jetty_water(c):
    c.r(0, 0, 15, 15, IC[0])
    for (x, y) in ((2, 1), (3, 1), (11, 14), (12, 14), (9, 1), (5, 14)):
        c.px(x, y, mix(IC[0], IC[1], .8))


def jetty(vertical):
    c = Cv(16, 16)
    jetty_water(c)
    P = [WD[3], WD[4], WD[2], WD[1]]
    if not vertical:                        # walkway runs left to right, boards run up/down
        y0, y1 = 2, 13
        for x in range(16):
            k = x % 4
            col = P[0] if k < 3 else P[3]
            for y in range(y0, y1 + 1):
                c.px(x, y, col)
            if k == 0:
                c.px(x, y0, WD[5])
            if k < 3:
                c.px(x, y0, WD[5] if k == 0 else WD[4])
            c.px(x, y1, WD[1]); c.px(x, y1 + 1, VD[0]) if False else None
        # edge rails/stringers
        c.hl(0, 15, y0 - 1, WD[1]); c.hl(0, 15, y1 + 1, WD[0]); c.hl(0, 15, y1 + 2, mix(IC[0], VD[0], .5))
        # nail heads and grain
        for x in (1, 5, 9, 13):
            c.px(x, 4, WD[1]); c.px(x, 11, WD[1]); c.px(x + 1, 7, WD[2])
        c.vl(2, 6, 9, WD[2]) if False else None
    else:
        x0, x1 = 2, 13
        for y in range(16):
            k = y % 4
            col = P[0] if k < 3 else P[3]
            for x in range(x0, x1 + 1):
                c.px(x, y, col)
            if k == 0:
                c.px(x0, y, WD[5])
            c.px(x0, y, WD[5] if k == 0 else WD[4]) if k < 3 else None
            c.px(x1, y, WD[1])
        c.vl(x0 - 1, 0, 15, WD[1]); c.vl(x1 + 1, 0, 15, WD[0]); c.vl(x1 + 2, 0, 15, mix(IC[0], VD[0], .5))
        for y in (1, 5, 9, 13):
            c.px(4, y, WD[1]); c.px(11, y, WD[1]); c.px(7, y + 1, WD[2])
    return c


@tile("JETTY")
def b_jetty():
    return jetty(False)


@tile("JETTY_V")
def b_jetty_v():
    return jetty(True)


# ------------------------------------------------------------------ camp
@tile("CAMPF")
def b_campf():
    c = Cv(16, 16)
    c.shadow(0, 11, 15, 15, 70)
    c.el(2, 7, 13, 13, VD[1]); c.el(3, 8, 12, 12, VD[0])
    c.px(5, 11, VD[3]); c.px(10, 11, VD[2])
    for i in range(10):                      # stone ring
        a = i * 2 * math.pi / 10 + 0.3
        x = int(round(7.5 + 6.0 * math.cos(a))); y = int(round(10.0 + 3.6 * math.sin(a)))
        c.shade_el(x - 1, y - 1, x + 1, y + 1, ST, 1, 5, bias=0.2)
    # crossed logs on top, with pale cut ends
    for (x0, y0, x1, y1, col, hi) in ((4, 12, 12, 6, WD[3], WD[5]), (12, 12, 4, 6, WD[2], WD[4])):
        for dy in (-1, 0, 1):
            c.ln(x0, y0 + dy, x1, y1 + dy, col)
        c.ln(x0, y0 - 1, x1, y1 - 1, hi)
        c.px(x1, y1 - 1, SA[4]); c.px(x1, y1, SA[3])
    c.ln(5, 9, 11, 9, WD[1])
    c.outline()
    return c


@tile("CRATEF")
def b_cratef():
    c = Cv(16, 16)
    c.shadow(1, 13, 14, 15, 72)
    # figs and fruit heaped on top
    for (x, y, col, hl) in ((2, 1, VI[2], VI[4]), (6, 0, RD[3], RD[5]), (10, 1, VI[3], VI[5]), (4, 3, TR[4], TR[5]),
                            (8, 3, VI[2], VI[4]), (12, 3, GR[3], GR[5]), (1, 4, RD[3], RD[5])):
        c.shade_el(x, y, x + 3, y + 3, [col, col, col, col, col, col], 0, 0) if False else None
        c.el(x, y, x + 3, y + 3, col)
        c.px(x + 1, y, hl); c.px(x + 1, y + 1, hl)
        c.px(x + 2, y + 3, mix(col, OUTLINE, .5))
    c.px(5, 3, GR[2]) if False else None
    # crate body
    c.r(1, 5, 14, 13, WD[3]); c.hl(1, 14, 5, WD[5])
    c.vl(1, 5, 13, WD[4]); c.vl(14, 5, 13, WD[1]); c.hl(1, 14, 13, WD[1]); c.vl(13, 6, 12, WD[2])
    c.hl(2, 13, 8, WD[2]); c.hl(2, 13, 9, WD[4]) if False else None
    c.hl(2, 13, 10, WD[1]) if False else None
    c.px(2, 6, GO[3]); c.px(13, 6, GO[3]); c.px(2, 12, GO[2]); c.px(13, 12, GO[2])
    c.hl(3, 12, 7, WD[4]); c.hl(3, 12, 11, WD[2])
    c.px(5, 9, WD[1]); c.px(9, 9, WD[1])
    c.outline()
    return c


@tile("TENT2", 3, 2)
def b_tent2():
    c = Cv(48, 32)
    c.shadow(1, 28, 46, 31, 70)
    cloth = [IN[1], IN[2], IN[3], IN[4]]

    def col_at(x, half):
        stripe = ((x + 48) // 4) % 2 == 0
        base = IN[3] if stripe else PL[5]
        lo = IN[2] if stripe else PL[3]
        if x < 24 - half + 3:
            return IN[4] if stripe else PL[5]
        if (x - 24) > half - 3:
            return IN[1] if stripe else PL[2]
        return base if abs(x - 24) < 10 else lo if False else base
    for y in range(4, 29):
        half = (y - 4) * 0.92 + 1
        for x in range(int(24 - half), int(24 + half) + 1):
            c.px(x, y, col_at(x, half))
    # fold lines of cloth
    for y in range(9, 29, 7):
        for x in range(48):
            p = c.get(x, y)
            if p[3] and p[:3] != OUTLINE:
                c.px(x, y, mix(p[:3], IN[0], .35))
    # entrance
    c.poly([(24, 12), (15, 28), (33, 28)], VD[0])
    c.ln(24, 11, 14, 28, PL[4]); c.ln(25, 11, 34, 28, IN[4]); c.ln(23, 12, 15, 28, PL[5]); c.ln(24, 12, 33, 28, PL[2])
    # pole and gold pennant
    c.vl(24, 0, 4, WD[3]); c.poly([(25, 0), (31, 2), (25, 4)], GO[3]); c.hl(25, 29, 1, GO[4])
    c.ln(10, 15, 3, 28, WD[4]); c.ln(38, 15, 45, 28, WD[2])
    c.r(2, 27, 3, 29, WD[3]); c.r(44, 27, 45, 29, WD[2])
    # crescent emblem
    c.el(22, 6, 26, 10, GO[4]); c.el(23, 6, 27, 9, IN[3] if False else PL[5] if False else IN[4])
    c.px(24, 8, GO[5]) if False else None
    c.outline()
    return c


# ------------------------------------------------------------------ canyon decoration
@tile("SKULLR", 2, 2)
def b_skullr():
    c = Cv(32, 32)
    c.shadow(0, 26, 31, 31, 60)
    BN = [PL[0], PL[1], PL[2], PL[3], PL[4], PL[5]]
    # horn curving up at the back left
    c.poly([(5, 14), (2, 6), (0, 1), (4, 4), (8, 10), (9, 15)], BN[3])
    c.ln(5, 13, 2, 5, BN[5]); c.ln(7, 13, 4, 6, BN[2]); c.px(0, 1, BN[4])
    # cranium dome
    c.shade_el(4, 6, 24, 28, BN, 1, 5, bias=0.25)
    # long snout/muzzle jutting right
    c.shade_el(16, 14, 31, 26, BN, 1, 4, bias=0.25)
    # brow ridge
    c.hl(8, 21, 12, BN[2]) if False else None
    c.ln(8, 11, 15, 11, BN[5])
    # eye socket
    c.shade_el(10, 13, 17, 20, [VD[0]] * 6, 0, 0)
    c.px(11, 14, VD[1]); c.px(12, 14, VD[2]) if False else None
    c.hl(10, 17, 20, BN[1])
    # nasal hole
    c.el(26, 16, 28, 18, VD[0])
    # teeth
    for x in range(18, 31, 3):
        c.vl(x, 24, 27, BN[5]); c.vl(x + 1, 24, 26, BN[3])
    c.hl(17, 31, 24, BN[1])
    # cracks
    c.ln(14, 7, 12, 11, BN[1]); c.ln(18, 8, 20, 13, BN[1]); c.px(21, 14, BN[1])
    c.outline()
    # buried in sand: mound over the bottom third
    for x in range(0, 32):
        top = 24 + int(round(2.2 * math.sin(x * 0.35 + 1) + 1.5 * math.sin(x * 0.13)))
        for y in range(top, 32):
            c.px(x, y, SA[3] if y > top else SA[4])
        c.px(x, top - 1, OUTLINE) if False else None
    for (x, y) in ((4, 30), (11, 29), (20, 30), (27, 28), (15, 31)):
        c.px(x, y, SA[2]); c.px(x + 1, y, SA[2])
    return c


@tile("CARTW", 2, 2)
def b_cartw():
    c = Cv(32, 32)
    c.shadow(1, 26, 30, 31, 70)
    # shaft poles tipped up on the left
    c.ln(8, 17, 0, 8, WD[3]); c.ln(8, 18, 0, 9, WD[1]); c.ln(10, 15, 3, 6, WD[4]); c.ln(10, 16, 3, 7, WD[2])
    # cart box
    c.r(6, 11, 25, 22, WD[3])
    c.hl(6, 25, 11, WD[5]); c.hl(6, 25, 12, WD[4]); c.vl(6, 11, 22, WD[4]); c.vl(25, 11, 22, WD[1]); c.hl(6, 25, 22, WD[0])
    for y in (15, 19):
        c.hl(7, 24, y, WD[1]); c.hl(7, 24, y - 1, WD[4]) if False else None
    for x in (11, 17, 22):
        c.vl(x, 12, 21, WD[2])
    # broken planks: dark gap and splinters
    c.poly([(13, 12), (17, 12), (16, 17), (14, 15)], VD[1])
    c.px(13, 17, WD[5]); c.px(17, 17, WD[5]); c.px(15, 18, WD[5]); c.px(12, 15, WD[5])
    # iron corner brackets
    c.px(7, 12, ST[4]); c.px(24, 12, ST[4]); c.px(7, 21, ST[2]); c.px(24, 21, ST[2])
    # intact wheel, front right
    cx, cy = 22, 21
    for y in range(12, 31):
        for x in range(13, 32):
            d = math.hypot(x + .5 - cx, y + .5 - cy)
            if 6.0 <= d <= 8.0:
                c.px(x, y, WD[4] if x + y < 43 else WD[2])
            elif 3.0 <= d < 6.0 and ((x + y) % 2 == 0 or False):
                pass
    for i in range(8):
        a = i * math.pi / 4 + 0.2
        c.ln(cx, cy, int(round(cx + 6 * math.cos(a))), int(round(cy + 6 * math.sin(a))), WD[3])
        c.ln(cx + 1, cy, int(round(cx + 1 + 6 * math.cos(a))), int(round(cy + 6 * math.sin(a))), WD[1]) if False else None
    c.el(cx - 1, cy - 1, cx + 1, cy + 1, ST[3]); c.px(cx - 1, cy - 1, ST[5])
    # broken wheel on the ground, left: half rim with missing spokes
    for i in range(0, 9):
        a = math.pi * 0.95 + i * 0.3
        x = int(round(10 + 6 * math.cos(a))); y = int(round(27 + 3 * math.sin(a)))
        c.px(x, y, WD[4]); c.px(x, y + 1, WD[1])
    c.ln(10, 27, 5, 26, WD[3]); c.ln(10, 27, 15, 26, WD[3]); c.ln(10, 27, 9, 23, WD[2])
    c.el(9, 26, 11, 28, ST[3])
    # spilled sack
    c.shade_el(13, 25, 20, 29, SA, 2, 5, bias=0.3)
    c.px(17, 25, SA[1])
    c.outline()
    return c

