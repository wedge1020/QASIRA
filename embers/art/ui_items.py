"""UI furniture: WINDOW, HAND, ARROW, SHADOW, BIGSHADOW, COIN, HEART, ORB, EMO_*, EMBER, WHITE, ICONS."""
import math
from pixlib import *


def window():
    cv = Cv(24, 24)
    fill = col("indigo", 0)
    cv.r(0, 0, 23, 23, fill)
    # subtle inner vertical glow near the edges only (keeps the 9-slice centre flat)
    for k in range(24):
        for (x, y) in ((k, 0), (k, 23), (0, k), (23, k)):
            cv.p(x, y, OL)
    for k in range(1, 23):
        for (x, y) in ((k, 1), (k, 22), (1, k), (22, k)):
            cv.p(x, y, col("gold", 3))
        for (x, y) in ((k, 2), (k, 21), (2, k), (21, k)):
            cv.p(x, y, col("gold", 1))
        for (x, y) in ((k, 3), (k, 20), (3, k), (20, k)):
            cv.p(x, y, col("indigo", 1))
    # highlight on the top/left gold line
    for k in range(2, 22):
        cv.p(k, 1, col("gold", 4)) if k % 6 else None
        cv.p(1, k, col("gold", 4)) if k % 6 else None
    # corner ornaments: little diamonds poking inside, and rounded outer corner
    for (cx, cy, sx, sy) in ((0, 0, 1, 1), (23, 0, -1, 1), (0, 23, 1, -1), (23, 23, -1, -1)):
        for (dx, dy, c) in ((1, 1, col("gold", 5)), (2, 2, col("gold", 4)), (3, 3, col("gold", 3)), (4, 1, col("gold", 4)),
                            (1, 4, col("gold", 4)), (5, 1, col("gold", 3)), (1, 5, col("gold", 3)), (4, 4, col("indigo", 3)),
                            (3, 4, col("gold", 1)), (4, 3, col("gold", 1)), (5, 5, col("gold", 4)), (6, 6, col("indigo", 2))):
            cv.p(cx + dx * sx, cy + dy * sy, c)
        cv.p(cx, cy, CLEAR)
    # keep the 8x8 corners and 8x8 edges' middle (x=8..15) free of ornaments except lines
    return cv


def hand():
    cv = Cv(16, 16)
    W = "plaster"
    cuff = rectm(0, 6, 2, 13)
    paint(cv, cuff, "gold", 3, 1, edge=col("gold", 1))
    palm = ell(7.2, 9.6, 4.6, 4.4)
    fingers = thick([(8, 7.2), (14, 7.2)], 1.3)
    thumb = thick([(5.5, 6), (8, 4)], 1.3, 1.1)
    curled = ell(9.5, 11, 3.6, 2.6)
    paint(cv, palm | fingers | thumb | curled, W, 4, 1, edge=col("plaster", 1))
    for y in (10, 12):                         # finger separation
        cv.r(9, y, 12, y, col("plaster", 2))
    cv.p(7, 12, col("plaster", 2))
    cv.outline(OL)
    return cv


def arrow():
    cv = Cv(16, 16)
    m = polym([(5, 1), (11, 1), (11, 7), (15, 7), (8, 15), (1, 7), (5, 7)])
    paint(cv, m, "gold", 4, 1, edge=col("gold", 1), deep=True)
    cv.r(6, 2, 6, 6, col("gold", 5)); cv.r(7, 2, 7, 4, col("gold", 5))
    cv.outline(OL)
    return cv


def soft_shadow(w, h):
    cv = Cv(w, h)
    for p in ell(w / 2, h / 2, w / 2, h / 2):
        cv.p(p[0], p[1], (0, 0, 0, 48))
    for p in ell(w / 2, h / 2, w / 2 - 1.6, h / 2 - 0.9):
        cv.p(p[0], p[1], (0, 0, 0, 96))
    return cv


def coin(i):
    cv = Cv(8, 8)
    if i == 0:
        m = ell(4, 4, 3.2, 3.5)
        paint(cv, m, "gold", 3, 1, edge=col("gold", 1))
        cv.r(3, 2, 4, 5, col("gold", 2)); cv.p(3, 2, col("gold", 4))
        cv.p(2, 2, col("gold", 5))
    else:
        cv.r(3, 1, 4, 6, col("gold", 3)); cv.r(3, 1, 3, 6, col("gold", 4)); cv.p(4, 6, col("gold", 2))
    cv.outline(col("gold", 0) if False else OL)
    return cv


def heart():
    cv = Cv(8, 8)
    rows = ["rr.rr.", "rRrRRr", "rRRRRr", ".rRRr.", "..rr.."]
    cv.stamp(rows, 1, 1, {"r": col("red", 3), "R": col("red", 4)})
    cv.p(2, 2, col("red", 5)); cv.p(3, 2, col("red", 5))
    cv.p(3, 4, col("red", 2)); cv.p(4, 4, col("red", 2)); cv.p(3, 5, col("red", 2)) if False else None
    cv.outline(OL)
    return cv


def orb():
    cv = Cv(8, 8)
    m = ell(4, 4, 3.0, 3.0)
    paint(cv, m, "indigo", 3, 1, edge=col("indigo", 1))
    cv.outline(OL) if False else None
    cv.p(3, 3, col("ice", 5)); cv.p(4, 3, col("ice", 4)); cv.p(3, 4, col("ice", 4))
    return cv


BAL = [
    "..OOOOOOOOOOOO..",
    ".OWWWWWWWWWWWWO.",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    "OWWWWWWWWWWWWWWO",
    ".OWWWWWWWWWWWWO.",
    "..OOOWWWWWWOOO..",
    "...OWWOOOOO.....",
    "...OWO..........",
    "...OO...........",
]


def balloon(kind):
    cv = Cv(16, 16)
    cv.stamp([r for r in BAL], 0, 1, {"O": OL, "W": col("plaster", 5)})
    cv.r(13, 3, 14, 3, col("plaster", 4)) if False else None
    for x in range(1, 15):
        if cv.g(x, 10) == col("plaster", 5):
            pass
    sym = {
        "EXCL": (["r", "r", "r", "r", "r", ".", "r"], col("red", 3)),
        "DOTS": None,
    }
    if kind == "EXCL":
        for y in (3, 4, 5, 6, 7):
            cv.r(7, y, 8, y, col("red", 3))
        cv.r(7, 9, 8, 10, col("red", 3))
        cv.p(7, 3, col("red", 4))
    elif kind == "QUES":
        c = col("indigo", 3)
        for (x, y) in ((5, 4), (6, 3), (7, 3), (8, 3), (9, 3), (10, 4), (10, 5), (9, 6), (8, 7), (7, 8), (7, 9)):
            cv.p(x, y, c)
        cv.r(7, 11, 8, 11, c) if False else None
        cv.p(7, 10, c); cv.p(8, 10, c)
        cv.p(7, 11, c) if False else None
    elif kind == "HEART":
        rows = [".rr.rr.", "rRRrRRr", "rRRRRRr", ".rRRRr.", "..rRr..", "...r..."]
        cv.stamp(rows, 4, 3, {"r": col("red", 3), "R": col("red", 4)})
        cv.p(5, 4, col("red", 5))
    elif kind == "DOTS":
        for x in (4, 7, 10):
            cv.r(x, 6, x + 1, 7, col("stone", 2))
    return cv


def ember(i):
    cv = Cv(16, 16)
    rock = polym([(3, 5), (8, 2), (13, 5), (14, 10), (10, 14), (4, 13), (2, 9)])
    paint(cv, rock, "void", 2, 1, edge=col("void", 0))
    cracks = [(5, 6), (6, 7), (7, 8), (8, 9), (9, 10), (6, 10), (7, 9), (10, 6), (9, 7), (8, 8), (11, 9)]
    for (x, y) in cracks:
        cv.p(x, y, col("fire", 2))
    glow = ell(8, 8.5, 3.0 + i * .6, 2.8 + i * .6)
    for (r, c) in ((3.0 + i * .6, col("fire", 2)), (2.2 + i * .4, col("fire", 3)), (1.4 + i * .3, col("fire", 4)), (0.7, col("fire", 5))):
        for p in ell(8, 8.5, r, r * .95):
            cv.p(p[0], p[1], c)
    sp = [(4, 2), (12, 2), (8, 0)] if i == 0 else [(3, 3), (13, 1), (6, 0), (11, 3)]
    for (x, y) in sp:
        cv.p(x, y, col("fire", 4))
    cv.outline(OL)
    cv.p(8, 0, col("fire", 3) if i else CLEAR)
    return cv


def white():
    cv = Cv(8, 8)
    cv.r(0, 0, 7, 7, (255, 255, 255, 255))
    return cv


ICON_MAPS = {
    "SWORD": (["....ww", "...wWs", "..wWs.", "g.Ws..", ".gg...", "bg...."], {}),
    "ROD": (["...Tt.", "..tTt.", "..bt..", ".bG..", "bb....", "b....."], {}),
    "ARMOR": (["w....w", "wWWWWw", ".WwwW.", ".WgGW.", ".WWWW.", "..WW.."], {}),
    "RING": (["..tT..", ".gGGg.", "gG..Gg", "g....g", "gG..Gg", ".gggg."], {}),
    "POTION": (["..bb..", "..ww..", ".wRRw.", "wRRrRw", "wRRRRw", ".wwww."], {}),
    "LEAF": (["....gG", "..gGGg", ".gGGg.", "gGGg..", "gg....", "g....."], {}),
    "KEY": (["GGG...", "G.G...", "GGG...", ".G....", ".GG...", ".G...."], {}),
    "STAR": (["..Y...", "..YY..", "YYYYYY", ".YYYY.", ".YY.YY", "......"], {}),
}
ICON_COL = {"w": col("stone", 5), "W": col("stone", 4), "s": col("stone", 2), "g": col("gold", 3), "G": col("gold", 4),
            "b": col("wood", 3), "t": col("teal", 4), "T": col("teal", 5), "R": col("red", 4), "r": col("red", 3),
            "Y": col("gold", 5), "y": col("gold", 3)}


def icon(name):
    cv = Cv(8, 8)
    rows = ICON_MAPS[name][0]
    c = dict(ICON_COL)
    if name == "STAR":
        c["Y"] = col("gold", 4)
    cv.stamp(rows, 1, 1, c)
    if name == "STAR":
        cv.p(3, 3, col("gold", 5)); cv.p(3, 2, col("gold", 5)); cv.p(2, 4, col("gold", 5))
    if name == "ROD":
        cv.p(4, 1, col("teal", 5))
    if name == "POTION":
        cv.p(2, 5, col("red", 5))
    cv.outline(OL)
    return cv


ICONS = ["SWORD", "ROD", "ARMOR", "RING", "POTION", "LEAF", "KEY", "STAR"]
