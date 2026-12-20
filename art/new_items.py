"""Quest-item icons (16x16), bag icons (8x8) and the pad button (16x16, two states) for the second atlas."""
import math
from pixlib import *


def line(cv, a, b, c):
    n = int(max(abs(b[0] - a[0]), abs(b[1] - a[1]))) or 1
    for i in range(n + 1):
        t = i / n
        cv.p(int(round(a[0] + (b[0] - a[0]) * t)), int(round(a[1] + (b[1] - a[1]) * t)), c)


def finish(cv):
    return cv.outline(OL)


def medallion(rim, body, glyph, hl):
    pass


# ---------------------------------------------------------------- 16x16 icons
def key_bronze():
    cv = Cv(16, 16)
    B = [col("wood", 1), col("terra", 1), col("terra", 3), col("gold", 3), col("gold", 4), col("gold", 5)]
    bow = ell(4.6, 4.6, 4.2, 4.2) - ell(4.6, 4.6, 1.9, 1.9)
    paint(cv, bow, B, 4, 1, edge=B[2], deep=False)
    shaft = thick([(7.5, 7.5), (13.2, 13.2)], 1.3)
    paint(cv, shaft, B, 4, 0, hi=False)
    cv.r(12, 9, 13, 10, B[3]); cv.r(9, 12, 10, 13, B[3])
    cv.r(10, 10, 11, 11, B[3])
    cv.p(2, 2, B[5]); cv.p(3, 2, B[5]); cv.p(2, 3, B[5])
    cv.p(14, 14, B[2])
    return finish(cv)


def ram():
    cv = Cv(16, 16)
    BR = [col("gold", 0), col("gold", 1), col("gold", 2), col("gold", 3), col("terra", 4), col("terra", 5)]
    path = bez((6.6, 6.2), (4.2, 1.8), (1.2, 3.0), 8) + bez((1.2, 3.0), (-1.4, 7.5), (2.2, 11.4), 8)[1:] + bez((2.2, 11.4), (5.6, 12.4), (5.0, 8.6), 8)[1:]
    for sgn in (0, 1):
        pts = [((15.0 - x) if sgn else x, y) for (x, y) in path]
        horn = thick(pts, 1.9, 0.9)
        paint(cv, horn, BR, 3, 1, edge=BR[1], deep=False)
        for (x, y) in pts[3:9:2]:
            cv.p(int(round(x)), int(round(y)) - 1, BR[5])
    face = polym([(5.2, 5.5), (10.8, 5.5), (10.4, 10.5), (8, 14.6), (5.6, 10.5)])
    paint(cv, face, BR, 4, 1, edge=BR[1], deep=True)
    cv.p(6, 8, col("void", 0)); cv.p(9, 8, col("void", 0)); cv.p(6, 7, BR[5]); cv.p(9, 7, BR[4])
    cv.p(7, 13, BR[1]); cv.p(8, 13, BR[1])
    cv.r(7, 6, 8, 6, BR[5]); cv.p(7, 7, BR[5]); cv.p(8, 5, BR[5]) if False else None
    return finish(cv)


def keel():
    cv = Cv(16, 16)
    # cork float: a plump horizontal barrel, rope wound round it, loop at the top
    body = ell(8, 9.5, 6.8, 4.6)
    paint(cv, body, "sand", 4, 2, edge=col("wood", 1), deep=True)
    for (x, y) in ((4, 8), (7, 7), (10, 8), (12, 10), (5, 11), (9, 12), (7, 10), (11, 7), (3, 10)):
        cv.p(x, y, col("sand", 2))
    for (x, y) in ((3, 8), (6, 6), (9, 6)):
        cv.p(x, y, col("sand", 5))
    # rope: two bands round the barrel with knots
    for xb in (4, 11):
        for y in range(6, 14):
            if cv.g(xb, y)[3]:
                cv.p(xb, y, col("plaster", 5) if y % 2 else col("plaster", 3))
                cv.p(xb + 1, y, col("plaster", 3)) if cv.g(xb + 1, y)[3] and y % 2 == 0 else None
    # carrying loop
    loop = ell(8, 3.2, 3.6, 2.6) - ell(8, 3.4, 2.2, 1.4)
    paint(cv, loop, "plaster", 4, 0, hi=False)
    cv.p(4, 6, col("plaster", 4)); cv.p(5, 5, col("plaster", 4)); cv.p(11, 5, col("plaster", 4)); cv.p(12, 6, col("plaster", 4))
    return finish(cv)


def lens():
    cv = Cv(16, 16)
    ring = ell(8, 7.5, 6.6, 6.6) - ell(8, 7.5, 4.6, 4.6)
    paint(cv, ring, "gold", 4, 1, edge=col("gold", 1), deep=False)
    glass = ell(8, 7.5, 4.6, 4.6)
    for (x, y) in glass:
        d = math.hypot(x + .5 - 6.4, y + .5 - 5.8)
        cv.p(x, y, col("ice", 5) if d < 1.6 else col("ice", 4) if d < 3.2 else col("ice", 3) if d < 4.6 else col("ice", 2))
    cv.p(5, 4, (255, 255, 255, 255)); cv.p(6, 4, (255, 255, 255, 255)); cv.p(5, 5, (255, 255, 255, 255))
    for (x, y) in ((10, 10), (11, 9), (9, 11)):
        cv.p(x, y, col("ice", 1))
    # handle
    handle = thick([(12.2, 12.2), (14.5, 14.5)], 1.2)
    paint(cv, handle, "wood", 3, 0, hi=False)
    cv.p(12, 12, col("gold", 3)); cv.p(11, 12, col("gold", 3)); cv.p(12, 11, col("gold", 3))
    return finish(cv)


def whistle():
    cv = Cv(16, 16)
    # string
    pts = bez((2, 7), (0, 1), (6, 0), 8) + bez((6, 0), (10, 0), (11, 5), 8)[1:]
    for (x, y) in pts:
        cv.p(int(round(x)), int(round(y)), col("sand", 4))
    # bone whistle (slanted): tube + mouthpiece bump + sound window
    tube = thick([(4, 11.5), (12, 6.5)], 2.7, 2.2)
    paint(cv, tube, "plaster", 5, 1, edge=col("plaster", 2), deep=False)
    mouth = ell(3.4, 12.2, 2.3, 2.0)
    paint(cv, mouth, "plaster", 4, 1, edge=col("plaster", 2))
    cv.r(8, 7, 9, 8, col("void", 0)); cv.p(8, 6, col("plaster", 3)); cv.p(9, 6, col("plaster", 4))
    cv.p(11, 7, col("plaster", 2)); cv.p(12, 6, col("plaster", 3))
    cv.p(3, 11, (255, 255, 255, 255)); cv.p(4, 10, col("plaster", 5)); cv.p(5, 10, (255, 255, 255, 255))
    cv.r(1, 7, 2, 8, col("sand", 4))
    return finish(cv)


def camelbell():
    cv = Cv(16, 16)
    B = [col("gold", 0), col("gold", 1), col("gold", 2), col("gold", 3), col("gold", 4), col("gold", 5)]
    # ribbon on top
    ribbon = thick(bez((8, 1), (3, 1), (3, 5), 6), 1.2) | thick(bez((8, 1), (13, 1), (13, 5), 6), 1.2)
    paint(cv, ribbon, "red", 3, 0, hi=False, edge=None)
    cv.r(7, 1, 9, 3, col("red", 3)); cv.p(8, 2, col("red", 4))
    cv.p(3, 7, col("red", 3)); cv.p(3, 8, col("red", 2)); cv.p(13, 7, col("red", 3)); cv.p(13, 8, col("red", 2))
    # bell body
    bell = polym([(5, 5), (11, 5), (13, 12), (3, 12)]) | ell(8, 6, 3.3, 2.0)
    paint(cv, bell, B, 3, 1, edge=B[1], deep=True)
    cv.r(3, 12, 12, 13, B[2]); cv.r(3, 12, 12, 12, B[4])
    cv.p(6, 7, B[5]); cv.p(6, 8, B[5]); cv.p(7, 6, B[5]); cv.p(5, 9, B[4]); cv.p(5, 10, B[4])
    cv.r(6, 14, 9, 14, B[3]); cv.r(7, 14, 8, 15, B[4])                      # clapper
    return finish(cv)


def seal(kind):
    cv = Cv(16, 16)
    if kind == "STAR":
        rim, body, hl = "gold", "indigo", None
    elif kind == "MOON":
        rim, body = "stone", "teal"
    else:
        rim, body = "gold", "red"
    # round medallion with a bevelled rim
    ringm = ell(8, 8, 7.4, 7.4)
    paint(cv, ringm, rim, 4, 1, edge=col(rim, 1) if rim != "stone" else col("stone", 1), deep=True)
    inner = ell(8, 8, 5.3, 5.3)
    paint(cv, inner, body, 3, 1, edge=col(body, 0))
    # tiny rivets on the rim
    for k in range(8):
        a = k * math.pi / 4 + .39
        cv.p(int(8 + math.cos(a) * 6.4), int(8 + math.sin(a) * 6.4), col(rim, 5 if rim != "stone" else 5))
    if kind == "STAR":
        pts = []
        for k in range(10):
            a = -math.pi / 2 + k * math.pi / 5
            r = 5.0 if k % 2 == 0 else 2.2
            pts.append((8 + math.cos(a) * r, 8.4 + math.sin(a) * r))
        st = polym(pts)
        paint(cv, st, "gold", 4, 1, edge=col("gold", 2))
        cv.p(8, 5, col("gold", 5)); cv.p(7, 7, col("gold", 5))
    elif kind == "MOON":
        cres = ell(7.4, 8, 4.0, 4.0) - ell(9.6, 7.2, 3.4, 3.4)
        paint(cv, cres, "stone", 5, 1, edge=col("stone", 3))
        cv.p(6, 6, (255, 255, 255, 255)); cv.p(5, 7, col("plaster", 5))
        cv.p(11, 6, col("ice", 5)); cv.p(10, 10, col("ice", 4))
    else:
        disc_ = ell(8, 8, 2.6, 2.6)
        paint(cv, disc_, "gold", 4, 1, edge=col("gold", 2))
        cv.p(7, 7, col("gold", 5))
        for k in range(8):
            a = k * math.pi / 4
            x1, y1 = 8 + math.cos(a) * 3.6, 8 + math.sin(a) * 3.6
            x2, y2 = 8 + math.cos(a) * 4.9, 8 + math.sin(a) * 4.9
            line(cv, (x1, y1), (x2, y2), col("gold", 4 if k % 2 == 0 else 3))
    return finish(cv)


def key_small():
    cv = Cv(16, 16)
    I = [col("stone", 0), col("stone", 1), col("stone", 2), col("stone", 3), col("stone", 4), col("stone", 5)]
    bow = ell(11.5, 4.5, 3.2, 3.2) - ell(11.5, 4.5, 1.3, 1.3)
    paint(cv, bow, I, 4, 1, edge=I[1], deep=False)
    shaft = thick([(9.5, 6.5), (3, 13)], 1.1)
    paint(cv, shaft, I, 3, 0, hi=False)
    cv.r(2, 11, 4, 12, I[3]); cv.r(2, 13, 4, 14, I[2]); cv.r(5, 11, 6, 12, I[3]) if False else None
    cv.p(5, 10, I[3]); cv.p(6, 9, I[3])
    cv.p(10, 2, I[5]); cv.p(11, 2, I[5])
    return finish(cv)


def date():
    cv = Cv(16, 16)
    body = ell(8, 9, 4.2, 5.8)
    paint(cv, body, "gold", 3, 2, edge=col("gold", 1), deep=True)
    for (x, y) in ((6, 6), (6, 7), (7, 6)):
        cv.p(x, y, col("gold", 5))
    cv.p(6, 8, col("gold", 4))
    for (x, y) in ((9, 11), (8, 12), (10, 9)):
        cv.p(x, y, col("gold", 1))
    # wrinkles
    for y in (8, 10):
        cv.p(8, y, col("gold", 2))
    # stem and a leaf
    cv.r(8, 3, 8, 4, col("green", 2)); cv.p(9, 2, col("green", 3))
    leaf = polym([(8, 3), (13, 1), (12, 4)])
    paint(cv, leaf, "green", 3, 0, hi=False)
    cv.p(10, 2, col("green", 5))
    return finish(cv)


def fig():
    cv = Cv(16, 16)
    # star-shaped blue fig: five-lobed star with a stem
    pts = []
    for k in range(10):
        a = -math.pi / 2 + k * math.pi / 5
        r = 6.9 if k % 2 == 0 else 3.8
        pts.append((8 + math.cos(a) * r, 9.2 + math.sin(a) * r))
    star = polym(pts) | ell(8, 9.2, 3.8, 3.8)
    paint(cv, star, "indigo", 4, 1, edge=col("indigo", 1), deep=True)
    for (x, y) in ((6, 7), (7, 6), (6, 6), (7, 7)):
        cv.p(x, y, col("ice", 4) if (x + y) % 2 else col("indigo", 5))
    cv.p(5, 7, col("ice", 5))
    for (x, y) in ((9, 11), (8, 12), (10, 10), (7, 11), (11, 8)):
        cv.p(x, y, col("indigo", 2))
    cv.p(8, 9, col("violet", 4)); cv.p(9, 9, col("violet", 3))
    cv.r(8, 1, 8, 2, col("green", 3)); cv.p(9, 1, col("green", 4))
    return finish(cv)


ITEMS = [("KEY_BRONZE", key_bronze), ("RAM", ram), ("KEEL", keel), ("LENS", lens), ("WHISTLE", whistle), ("CAMELBELL", camelbell),
         ("SEAL_STAR", lambda: seal("STAR")), ("SEAL_MOON", lambda: seal("MOON")), ("SEAL_SUN", lambda: seal("SUN")),
         ("KEY_SMALL", key_small), ("DATE", date), ("FIG", fig)]


# ---------------------------------------------------------------- 8x8 bag icons (matching ui_items.ICONS: 6x6 map at (1,1), outline)
ICON_COL = {"w": col("stone", 5), "W": col("stone", 4), "s": col("stone", 2), "g": col("gold", 3), "G": col("gold", 4),
            "b": col("wood", 3), "B": col("wood", 4), "t": col("teal", 4), "T": col("teal", 5), "R": col("red", 4), "r": col("red", 3),
            "Y": col("gold", 5), "y": col("gold", 3), "o": col("fire", 4), "O": col("fire", 5), "p": col("plaster", 5), "P": col("plaster", 3),
            "i": col("ice", 4), "I": col("ice", 5), "d": col("indigo", 3), "e": col("stone", 1)}
ICON_MAPS = {
    "FLASK": ["..bb..", "..pp..", ".pooP.", "poOoOP", "pooooP", ".pPPp."],      # fire flask: corked glass bottle with flame
    "SOUP": ["..o.o.", ".o.o..", "GGGGGG", "goOogg", ".gggg.", "..gg.."],       # bowl with steam
    "BELL": ["..rr..", "..gg..", ".gGGg.", ".gGGg.", "gGGGGg", "..yy.."],
    "KEY": ["..gg..", ".g..g.", ".g..g.", "..gg..", "..gg..", "..gGg."],
    "RAM": ["g....g", "gG..Gg", "g.GG.g", ".gGGg.", ".gGGg.", "..gg.."],
    "FLOAT": ["..ss..", ".sBBs.", "sBbBbs", "sbBbBs", ".sbbs.", "..ss.."],
    "LENS": [".gGGg.", "gIiiIg", "GIiiig", "gIiiig", ".gGGg.", "....bb"],
    "SEAL": [".gGGg.", "gGYYGg", "GYddYG", "GYddYG", "gGYYGg", ".gGGg."],
}
ICONS = ["FLASK", "SOUP", "BELL", "KEY", "RAM", "FLOAT", "LENS", "SEAL"]


def icon(name):
    cv = Cv(8, 8)
    cv.stamp(ICON_MAPS[name], 1, 1, ICON_COL)
    cv.outline(OL)
    return cv


# ---------------------------------------------------------------- pad button
def button(pressed):
    cv = Cv(16, 16)
    cy = 8 + (1 if pressed else 0)
    base = ell(8, 8.5, 7.4, 7.4)
    if not pressed:
        paint(cv, base, "red", 3, 2, edge=col("red", 0), deep=True)
        top = ell(8, 7.5, 6.0, 6.0)
    else:
        paint(cv, ell(8, 9, 7.2, 6.4), "red", 2, 1, edge=col("red", 0))
        top = ell(8, 9, 5.8, 5.0)
    for (x, y) in top:
        d = math.hypot(x + .5 - 6.4, y + .5 - (cy - 2.0))
        c = col("red", 4) if d < 3.4 else col("red", 3)
        if pressed:
            c = col("red", 3) if d < 3.0 else col("red", 2)
        cv.p(x, y, c)
    # a glint
    if not pressed:
        cv.p(4, 3, col("red", 5)); cv.p(5, 2, col("red", 5)); cv.p(5, 3, col("red", 5)); cv.p(6, 2, col("red", 4))
    # white letter A
    wcol = (255, 255, 255, 255)
    A = [".WW.", "W..W", "W..W", "WWWW", "W..W", "W..W"]
    ox, oy = 6, (4 if not pressed else 5)
    for j, row in enumerate(A):
        for i, ch in enumerate(row):
            if ch == "W":
                cv.p(ox + i - 1 + 0, oy + j, wcol)
    # drop shadow of the glyph
    for j, row in enumerate(A):
        for i, ch in enumerate(row):
            if ch == "W" and cv.g(ox + i, oy + j + 1)[3] and cv.g(ox + i, oy + j + 1) != wcol and (ox + i, oy + j + 1):
                pass
    return cv.outline(OL)
