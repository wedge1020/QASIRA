"""Interior furniture, chests and the save lantern."""
import math
from pxkit import *

SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
GR, IC, TL, TR, RD, GO = RAMPS["green"], RAMPS["ice"], RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"]


@tile("BED", 1, 2)
def b_bed():
    c = Cv(16, 32)
    c.shadow(1, 29, 14, 31, 60)
    c.r(1, 1, 14, 30, WD[3]); c.hl(1, 14, 1, WD[5]); c.vl(1, 1, 30, WD[4]); c.vl(14, 1, 30, WD[1]); c.hl(1, 14, 30, WD[0])
    c.r(1, 1, 14, 5, WD[2]); c.hl(1, 14, 1, WD[4]); c.hl(1, 14, 5, WD[0]); c.px(3, 2, GO[4]); c.px(12, 2, GO[4])
    c.r(3, 6, 12, 28, PL[4]); c.vl(3, 6, 28, PL[5]); c.vl(12, 6, 28, PL[2])
    c.shade_el(4, 6, 11, 12, PL, 3, 5)
    c.r(3, 14, 12, 28, TL[3]); c.hl(3, 12, 14, TL[5]); c.hl(3, 12, 15, TL[4]); c.vl(3, 14, 28, TL[4]); c.vl(12, 14, 28, TL[1]); c.vl(11, 14, 28, TL[2])
    for y in (19, 24):
        c.hl(3, 12, y, TL[2])
    for x in range(4, 12, 2):
        c.px(x, 16, GO[3])
    c.hl(3, 12, 28, TL[1]); c.hl(2, 13, 29, WD[2])
    c.outline()
    return c


@tile("TABLE", 2, 1)
def b_table():
    c = Cv(32, 16)
    c.shadow(1, 12, 30, 15, 70)
    for x in (2, 27):
        c.r(x, 9, x + 2, 14, WD[2]); c.vl(x, 9, 14, WD[3]); c.vl(x + 2, 9, 14, WD[1])
    c.r(1, 2, 30, 8, WD[4]); c.hl(1, 30, 2, WD[5]); c.vl(1, 2, 8, WD[5]); c.vl(30, 2, 8, WD[3])
    for x in (10, 20):
        c.vl(x, 3, 7, WD[3])
    c.r(1, 9, 30, 10, WD[2]); c.hl(1, 30, 9, WD[3]); c.hl(1, 30, 10, WD[1])
    c.el(5, 4, 10, 7, PL[5]); c.el(6, 5, 9, 6, PL[3])          # plate
    c.r(20, 3, 23, 6, TR[3]); c.hl(20, 23, 3, TR[5]); c.vl(23, 3, 6, TR[1]); c.px(24, 4, TR[2])   # jug
    c.el(14, 4, 17, 6, RD[3]); c.px(14, 4, RD[5])
    c.outline()
    return c


@tile("STOOL")
def b_stool():
    c = Cv(16, 16)
    c.shadow(2, 12, 13, 15, 70)
    for x in (4, 7, 11):
        c.r(x, 9, x + 1, 13, WD[2]); c.vl(x, 9, 13, WD[3])
    c.el(2, 3, 13, 10, WD[4]); c.el(3, 3, 12, 8, WD[3]); c.hl(5, 9, 4, WD[5]); c.el(4, 4, 11, 7, WD[4]) if False else None
    c.hl(4, 11, 9, WD[1]) if False else None
    c.outline()
    return c


@tile("SHELF", 2, 2)
def b_shelf():
    c = Cv(32, 32)
    c.r(0, 0, 31, 31, WD[2]); c.hl(0, 31, 0, WD[4]); c.vl(0, 0, 31, WD[3]); c.vl(31, 0, 31, WD[1])
    c.hl(0, 31, 31, WD[0]); c.r(1, 1, 30, 2, WD[4])
    for y0, y1 in ((3, 12), (14, 22)):
        c.r(2, y0, 29, y1, VD[1]); c.hl(2, 29, y0, VD[0])
        c.r(2, y1 + 1, 29, y1 + 2, WD[4]); c.hl(2, 29, y1 + 2, WD[1])
    cols = [RD[3], TL[3], GO[3], IN[3], TR[3], VI[3], GR[3], RD[2], TL[2]]
    x = 3
    i = 0
    while x < 28:
        w = 2 + (i % 3)
        h = 6 + (i * 5 % 4)
        col = cols[i % len(cols)]
        c.r(x, 12 - h + 1, x + w - 1, 12, col); c.vl(x, 12 - h + 1, 12, mix(col, (255, 255, 255), .3)); c.vl(x + w - 1, 12 - h + 1, 12, mix(col, OUTLINE, .3))
        c.px(x + 1, 12 - h + 3, GO[4])
        x += w + 1
        i += 1
    for k, (x, col) in enumerate(((4, TR[3]), (10, TL[2]), (16, GO[3]), (22, TR[2]))):
        jar = 5 if k % 2 == 0 else 6
        c.r(x, 21 - jar, x + 4, 21, col); c.vl(x, 21 - jar, 21, mix(col, (255, 255, 255), .3)); c.vl(x + 4, 21 - jar, 21, mix(col, OUTLINE, .4))
        c.hl(x + 1, x + 3, 21 - jar - 1, PL[3]); c.px(x + 1, 21 - jar + 1, PL[5])
    c.r(2, 25, 29, 30, WD[3]); c.hl(2, 29, 25, WD[5]); c.vl(15, 25, 30, WD[1]); c.vl(16, 25, 30, WD[4])
    c.px(13, 27, GO[4]); c.px(18, 27, GO[4]); c.hl(2, 29, 30, WD[1])
    c.outline(sides="NEW")
    return c


@tile("COUNTER", 3, 1)
def b_counter():
    def part(p):
        c = Cv(16, 16)
        c.shadow(0, 13, 15, 15, 60)
        c.r(0, 3, 15, 13, WD[2])
        c.hl(0, 15, 3, WD[5]); c.r(0, 4, 15, 8, WD[4]); c.hl(0, 15, 4, WD[5]); c.hl(0, 15, 8, WD[3])
        for x in range(16):
            if x % 8 == 3:
                c.vl(x, 5, 7, WD[3])
        c.r(0, 9, 15, 13, WD[2]); c.hl(0, 15, 9, WD[1]); c.hl(0, 15, 13, WD[0])
        c.r(2, 10, 6, 12, WD[3]); c.hl(2, 6, 10, WD[4]); c.r(9, 10, 13, 12, WD[3]); c.hl(9, 13, 10, WD[4])
        c.px(4, 11, GO[3]); c.px(11, 11, GO[3])
        if p == "L":
            c.vl(0, 3, 13, WD[1]); c.vl(1, 4, 8, WD[5])
        if p == "R":
            c.vl(15, 3, 13, WD[1]); c.vl(14, 4, 8, WD[2])
        c.outline(sides="NS" if p == "M" else "NSEW" if False else ("NSW" if p == "L" else "NSE"))
        return c
    return strip(part("L"), part("M"), part("R"))


@tile("STOVE", 1, 2)
def b_stove():
    c = Cv(16, 32)
    c.shadow(1, 29, 14, 31, 70)
    c.r(6, 1, 9, 12, ST[2]); c.vl(6, 1, 12, ST[4]); c.vl(9, 1, 12, ST[1]); c.hl(5, 10, 1, ST[3]); c.hl(5, 10, 6, ST[1]) if False else None
    c.shade_el(1, 10, 14, 17, TR, 2, 4) if False else None
    c.r(1, 11, 14, 29, TR[3]); c.hl(1, 14, 11, TR[5]); c.hl(1, 14, 12, TR[4]); c.vl(1, 11, 29, TR[4]); c.vl(14, 11, 29, TR[1]); c.vl(13, 12, 29, TR[2])
    c.hl(1, 14, 29, TR[0]); c.hl(1, 14, 28, TR[1])
    for y in (16, 24):
        c.hl(2, 13, y, TR[2])
    c.r(4, 17, 11, 23, VD[0]); c.hl(4, 11, 17, ST[1]); c.vl(4, 17, 23, ST[1]); c.hl(4, 11, 23, ST[3]); c.vl(11, 17, 23, ST[2])
    c.r(5, 20, 10, 22, FI[2]); c.r(6, 21, 9, 22, FI[4]); c.px(7, 19, FI[3]); c.px(8, 19, FI[2]); c.hl(7, 8, 22, FI[5])
    c.r(5, 8, 10, 11, ST[3]); c.hl(5, 10, 8, ST[5]); c.hl(5, 10, 11, ST[1])
    c.px(3, 26, GO[3]); c.px(12, 26, GO[3])
    c.outline()
    return c


@tile("PLANT")
def b_plant():
    c = Cv(16, 16)
    c.shadow(3, 13, 12, 15, 70)
    c.poly([(4, 9), (11, 9), (10, 14), (5, 14)], TR[3]); c.hl(3, 12, 9, TR[4]); c.hl(3, 12, 10, TR[2]); c.vl(5, 11, 13, TR[4]); c.hl(5, 10, 14, TR[1])
    c.hl(4, 11, 11, GO[3]) if False else None
    for ang, ln in ((-100, 7), (-60, 6), (-140, 6), (-20, 5), (-160, 4), (-85, 5)):
        for t in range(ln + 1):
            x = 8 + math.cos(math.radians(ang)) * t * 1.1
            y = 9 + math.sin(math.radians(ang)) * t * 1.1 + (t * t) * 0.06
            c.px(int(round(x)), int(round(y)), GR[3]); c.px(int(round(x)) + 1, int(round(y)), GR[2]); c.px(int(round(x)), int(round(y)) - 1, GR[4])
    c.outline()
    return c


@tile("CUSHION")
def b_cushion():
    c = Cv(16, 16)
    c.shadow(1, 11, 14, 15, 60)
    c.shade_el(2, 4, 13, 12, RD, 1, 4)
    c.px(8, 8, GO[4]); c.px(7, 8, GO[3]); c.px(8, 7, GO[3]); c.px(9, 8, GO[3]); c.px(8, 9, GO[3])
    c.ln(5, 6, 6, 7, GO[2]) if False else None
    c.px(2, 13, GO[3]); c.px(2, 14, GO[2]); c.px(13, 13, GO[3]); c.px(13, 14, GO[2])
    c.outline()
    return c


@tile("MAT")
def b_mat():
    c = Cv(16, 16)
    c.r(1, 3, 14, 12, RD[2]); c.hl(1, 14, 3, RD[4]); c.vl(1, 3, 12, RD[4]); c.hl(1, 14, 12, RD[0]); c.vl(14, 3, 12, RD[1])
    c.r(3, 5, 12, 10, IN[2]); c.hl(3, 12, 5, IN[1]); c.vl(3, 5, 10, IN[1]); c.hl(3, 12, 10, IN[3])
    c.px(6, 7, GO[4]); c.px(7, 8, GO[4]); c.px(8, 7, GO[4]); c.px(9, 8, GO[4]) if False else None
    for x in range(4, 12, 2):
        c.px(x, 7, GO[3])
    for x in range(1, 15, 2):
        c.px(x, 13, RD[3]); c.px(x, 2, RD[3])
    c.outline(sides="WE")
    return c


def chest(open_):
    c = Cv(16, 16)
    c.shadow(1, 13, 14, 15, 72)
    c.r(2, 8, 13, 14, WD[3]); c.vl(2, 8, 14, WD[4]); c.vl(13, 8, 14, WD[1]); c.hl(2, 13, 14, WD[0]); c.vl(12, 8, 13, WD[2])
    c.hl(2, 13, 8, WD[2])
    c.r(2, 10, 13, 10, ST[3]) if False else None
    for x in (4, 11):
        c.vl(x, 8, 14, ST[3]); c.vl(x + 1, 8, 14, ST[1])
    c.hl(2, 13, 12, WD[2])
    if not open_:
        c.shade_el(2, 2, 13, 9, WD, 2, 5, bias=.4)
        c.r(2, 6, 13, 9, WD[3]) if False else None
        for x in (4, 11):
            c.vl(x, 4, 8, ST[3]); c.vl(x + 1, 4, 8, ST[1])
        c.r(7, 7, 9, 10, GO[3]); c.px(7, 7, GO[5]); c.px(8, 9, OUTLINE); c.hl(7, 9, 10, GO[1])
    else:
        c.r(3, 3, 12, 8, GO[1]); c.hl(3, 12, 8, GO[0]) if False else None
        c.el(3, 4, 12, 9, GO[3]); c.el(4, 4, 7, 7, GO[4]); c.el(8, 5, 12, 8, GO[2]); c.px(5, 5, GO[5]); c.px(10, 6, GO[5]); c.px(7, 4, FI[4])
        c.r(2, 0, 13, 3, WD[2]); c.hl(2, 13, 0, WD[4]); c.vl(2, 0, 3, WD[4]); c.hl(2, 13, 3, WD[1])
        for x in (4, 11):
            c.vl(x, 0, 3, ST[3])
        c.hl(2, 13, 9, WD[3]); c.hl(2, 13, 8, WD[2]) if False else None
        c.px(7, 10, GO[3]); c.px(8, 10, GO[3])
    c.outline()
    return c


@tile("CHEST")
def b_chest():
    return chest(False)


@tile("CHESTO")
def b_chesto():
    return chest(True)


def save(frame):
    c = Cv(16, 16)
    dy = 0 if frame == 0 else 1
    c.shadow(4 + frame, 13, 11 - frame, 15, 70 - frame * 20)
    y0 = 2 + dy
    c.glow(8, y0 + 5, 7.5, IC[3], 70 if frame == 0 else 90)
    c.r(7, y0 - 1, 8, y0, GO[3]); c.px(7, y0 - 2, GO[4]) if False else None
    c.poly([(5, y0 + 2), (10, y0 + 2), (8, y0)], GO[3]); c.hl(6, 9, y0 + 1, GO[4])
    c.r(5, y0 + 3, 10, y0 + 8, IC[4]); c.r(6, y0 + 4, 9, y0 + 7, IC[5]); c.px(5, y0 + 3, IC[3]); c.px(10, y0 + 8, IC[3])
    c.vl(5, y0 + 3, y0 + 8, GO[3]); c.vl(10, y0 + 3, y0 + 8, GO[1])
    c.r(5, y0 + 9, 10, y0 + 10, GO[2]); c.hl(5, 10, y0 + 9, GO[4]); c.hl(5, 10, y0 + 10, GO[1])
    c.outline()
    return c


@tile("SAVE", 2, 1)
def b_save():
    return strip(save(0), save(1))
