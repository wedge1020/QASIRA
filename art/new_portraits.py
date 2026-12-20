"""Four more 48x48 portraits in the style of ui_portraits: IBIS, IDRIS, SAMIRA, ZAHIR."""
import math
from pixlib import *
from ui_portraits import (backdrop, frame, shoulders, neck, eye, brow, face_base, blush, nose, mouth, W)


def p_ibis():
    cv = Cv(48, 48)
    backdrop(cv, glow=True)
    # green-blue shawl with a fringe, a bone clasp
    shoulders(cv, "teal", 3)
    shawl = {p for p in ell(24, 56, 21, 22) if p[1] >= 35}
    paint(cv, shawl, "green", 3, 2, edge=col("void", 0), deep=True)
    for p in thick([(13, 36), (24, 45), (35, 36)], 1.1):
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("teal", 4))
    for (x, y) in ((10, 43), (13, 46), (36, 44), (34, 47), (22, 47), (28, 43)):
        cv.p(x, y, col("teal", 4))
    for x in range(8, 41, 3):
        cv.p(x, 47, col("teal", 5)); cv.p(x, 46, col("teal", 3))
    for k in range(3):
        cv.r(21 + k, 37 + k, 26 - k, 37 + k, col("green", 2 + (k == 0)))
    cv.r(23, 38, 24, 40, col("plaster", 5)); cv.p(23, 41, col("plaster", 3)); cv.p(24, 41, col("plaster", 3))
    neck(cv, skin=3, x0=19, x1=28, y0=29, y1=37)
    for y in (33, 35):
        cv.r(20, y, 27, y, col("skin", 2))                           # neck lines of age
    face_base(cv, skin=3, cy=22, rx=10.8, ry=11.2)
    # grey wisps of hair below the brim and a bun peeking at the side
    for sgn in (-1, 1):
        cx = 24 + sgn * 11
        hr = thick([(cx, 17), (cx + sgn * .5, 28)], 2.2, 1.6)
        paint(cv, hr, "plaster", 5, 1, edge=col("stone", 3))
    # wide straw hat: crown, band, huge brim
    crown = {p for p in ell(24, 9, 11.5, 9) if p[1] <= 12}
    paint(cv, crown, "gold", 4, 1, edge=col("gold", 1), deep=True)
    for y in (4, 6, 8, 10):
        for x in range(14, 35):
            if (x, y) in crown and (x + y // 2) % 3 == 0:
                cv.p(x, y, col("gold", 2))
    band = {p for p in ell(24, 12, 12, 3) if p in crown or True}
    band = {p for p in rectm(12, 10, 36, 13) if p in ell(24, 9, 12.2, 9) or p[1] >= 11}
    brim = {p for p in ell(24, 15, 24, 6.4) if 10 <= p[1]}
    paint(cv, brim, "gold", 4, 2, edge=col("gold", 1), deep=True)
    for y in (13, 15, 17):
        for x in range(0, 48):
            if (x, y) in brim and (x + y) % 4 == 0:
                cv.p(x, y, col("gold", 2))
            if (x, y) in brim and (x + y) % 4 == 2:
                cv.p(x, y, col("gold", 5))
    # teal hat band with a little shell
    for x in range(13, 36):
        if (x, 11) in crown:
            cv.p(x, 11, col("teal", 3)); cv.p(x, 12, col("teal", 2))
    cv.p(20, 11, col("teal", 5)); cv.p(21, 11, col("teal", 4))
    # shadow of the brim over the brow
    for x in range(13, 36):
        if cv.g(x, 19)[3] and cv.g(x, 19)[:3] != col("gold", 4)[:3]:
            cv.p(x, 19, col("skin", 2))
        if cv.g(x, 20)[3] and (x % 2 == 0) and cv.g(x, 20)[:3] != col("gold", 4)[:3]:
            cv.p(x, 20, col("skin", 2))
    # weathered face: kind eyes, crow's feet, smile lines
    brow(cv, 15, 22, 21, 21, col("plaster", 4), 1)
    brow(cv, 27, 21, 33, 22, col("plaster", 4), 1)
    eye(cv, 18.5, 25, col("wood", 3), rx=2.7, ry=2.6)
    eye(cv, 29.5, 25, col("wood", 3), rx=2.7, ry=2.6)
    for (x, y) in ((13, 25), (14, 26), (13, 27), (34, 26), (35, 25), (35, 27), (16, 30), (15, 29), (32, 30), (33, 29)):
        cv.p(x, y, col("skin", 2))
    nose(cv, 28, 2)
    mouth(cv, "soft", 31)
    blush(cv, lerp(col("skin", 3), col("red", 4), .45))
    frame(cv)
    return cv


def p_idris():
    cv = Cv(48, 48)
    backdrop(cv, glow=True)
    shoulders(cv, "indigo", 3)
    # coat collar, gold buttons and a small star brooch
    cv.r(23, 37, 24, 47, col("indigo", 1))
    for y in (39, 43, 47):
        cv.p(22, y, col("gold", 4)); cv.p(25, y, col("gold", 3))
    for p in thick([(12, 38), (23, 36), (35, 38)], 1.0):
        cv.p(p[0], p[1], col("gold", 3))
    neck(cv, skin=4, x0=19, x1=28, y0=30, y1=38)
    face_base(cv, skin=4, cy=24, rx=10.4, ry=10.6)
    # white beard
    beard = ell(24, 34, 10, 7.5) | ell(24, 31, 8.5, 3)
    beard -= ell(24, 29, 6, 2.8) | ell(24, 28, 9, 2.0)
    paint(cv, beard, "plaster", 5, 1, edge=col("stone", 3), deep=True)
    mo = thick([(17, 31), (21, 29.4), (24, 30), (27, 29.4), (31, 31)], 1.6, 1.4)
    paint(cv, mo, "plaster", 5, 1, edge=col("stone", 3))
    for (x, y) in ((21, 35), (24, 37), (27, 35), (24, 33)):
        cv.p(x, y, col("stone", 4)); cv.p(x, y + 1, col("stone", 4))
    # tall pointed starry cap, tip bent to one side
    cap = polym([(12, 20), (36, 20), (32, 11), (28, 6), (20, 6), (16, 11)])
    cap |= thick(bez((24, 7), (30, -1), (38, 5), 10), 3.2, 1.0)
    paint(cv, cap, "indigo", 3, 2, edge=col("indigo", 0), deep=True)
    # fabric folds
    for pts in ([(16, 16), (21, 11), (25, 8)], [(22, 19), (27, 13), (30, 9)]):
        for (a, b) in zip(pts[:-1], pts[1:]):
            for i in range(6):
                t = i / 5
                x, y = int(a[0] + (b[0] - a[0]) * t), int(a[1] + (b[1] - a[1]) * t)
                if (x, y) in cap:
                    cv.p(x, y, col("indigo", 2))
    # stars
    def star(x, y, c1, c2):
        cv.p(x, y, c1)
        for (dx, dy) in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            cv.p(x + dx, y + dy, c2)
    star(19, 14, col("gold", 5), col("gold", 4)); star(28, 14, col("gold", 5), col("gold", 3)); star(24, 9, col("gold", 5), col("gold", 4))
    cv.p(32, 17, col("gold", 4)); cv.p(15, 18, col("gold", 4)); cv.p(34, 3, col("gold", 5)); cv.p(26, 17, col("gold", 5))
    # brim band
    cv.r(11, 19, 36, 20, col("gold", 3)); cv.r(11, 19, 36, 19, col("gold", 4))
    cv.r(12, 21, 35, 21, col("indigo", 0))
    # hair tufts at the sides under the cap
    for sgn in (-1, 1):
        t = thick([(24 + sgn * 11.5, 21), (24 + sgn * 12, 28)], 1.6, 1.0)
        paint(cv, t, "plaster", 5, 1, edge=col("stone", 3))
    # brows, eyes behind round spectacles
    brow(cv, 15, 23, 21, 22, col("stone", 4), 2)
    brow(cv, 27, 22, 33, 23, col("stone", 4), 2)
    eye(cv, 18.5, 26, col("teal", 3), rx=2.4, ry=2.4)
    eye(cv, 29.5, 26, col("teal", 3), rx=2.4, ry=2.4)
    for cx_ in (18.5, 29.5):
        ring = ell(cx_, 26, 4.4, 4.2) - ell(cx_, 26, 3.5, 3.4)
        for p in ring:
            cv.p(p[0], p[1], col("gold", 4))
        for p in ell(cx_, 26, 3.6, 3.5) - ell(cx_, 26, 3.0, 3.0):
            pass
        cv.p(int(cx_) - 3, 23, col("gold", 5)); cv.p(int(cx_) - 2, 24, col("ice", 5)); cv.p(int(cx_) - 3, 25, col("ice", 4))
    cv.r(23, 25, 24, 25, col("gold", 4))                         # bridge
    cv.r(10, 25, 13, 25, col("gold", 3)); cv.r(35, 25, 38, 25, col("gold", 3))
    nose(cv, 29, 4)
    blush(cv, lerp(col("skin", 4), col("red", 4), .4))
    frame(cv)
    return cv


GHOST = [(60, 78, 150, 255), (104, 140, 200, 255), (160, 200, 236, 255), (206, 232, 250, 255), (232, 246, 255, 255), (255, 255, 255, 255)]


def p_samira():
    cv = Cv(48, 48)
    backdrop(cv, tint="indigo", glow=False)
    # cold glow behind the ghost
    for (rx_, ry_, c) in ((20, 22, col("indigo", 2)), (16, 18, col("indigo", 3))):
        for p in ell(24, 22, rx_, ry_):
            if (p[0] + p[1]) % 2 == 0 or rx_ == 16:
                cv.p(p[0], p[1], c)
    # long hair behind
    back = {p for p in ell(24, 25, 13, 17) if p[1] <= 47}
    paint(cv, back, "ice", 3, 2, edge=col("indigo", 2), deep=True)
    # shoulders: pale, fading into the dark with dithering
    sh = {p for p in ell(24, 54, 19, 20) if p[1] >= 35}
    paint(cv, sh, "ice", 4, 2, edge=col("ice", 2), deep=True)
    # leather apron straps
    ap = polym([(15, 36), (20, 36), (23, 48), (13, 48)]) | polym([(33, 36), (28, 36), (25, 48), (35, 48)])
    ap &= sh | rectm(0, 0, 0, 0)
    paint(cv, ap & sh, "wood", 3, 1, edge=col("wood", 1))
    cv.p(18, 40, col("gold", 5)); cv.p(30, 40, col("gold", 5))
    paint(cv, rectm(19, 29, 28, 37), GHOST, 3, 1)
    for (x, y) in ((19, 33), (20, 34), (27, 33)):
        cv.p(x, y, GHOST[1])
    paint(cv, ell(24, 21, 10.2, 10.6) | ell(24, 25.5, 8.6, 8.4), GHOST, 4, 1)
    # face shading: pale blue-white
    for (x, y) in face_pts(cv):
        pass
    # hair: centre-parted fringe, a braid over the viewer's left shoulder
    fringe = {p for p in ell(24, 15.3, 12.6, 11.2) if p[1] <= 18}
    side_l = thick([(12, 16), (11.5, 27)], 2.0, 1.6)
    side_r = thick([(36, 16), (36.5, 27)], 2.0, 1.6)
    paint(cv, fringe | side_l | side_r, "ice", 3, 2, edge=col("indigo", 2))
    for (x, y) in ((24, 11), (24, 12), (23, 13), (25, 13), (22, 14), (26, 14), (21, 15), (27, 15)):
        cv.p(x, y, col("ice", 5))
    for y in range(16, 19):
        for x in range(22 - (y - 16), 27 + (y - 16)):
            cv.p(x, y, col("ice", 5))
    for k in range(6):
        y = 33 + k * 3
        cv.r(9, y, 13, y + 2, col("ice", 3 if k % 2 else 2))
        cv.r(9, y, 9, y + 2, col("ice", 4)) if k % 2 == 0 else None
    cv.r(9, 51, 13, 51, col("gold", 3))
    # a lamp-glass hairpin
    cv.p(35, 13, col("gold", 5)); cv.p(36, 12, col("gold", 4)); cv.p(36, 13, col("gold", 3))
    # eyes: pale teal light, no pupils
    brow(cv, 15, 21, 21, 21, col("indigo", 3), 1)
    brow(cv, 27, 21, 33, 21, col("indigo", 3), 1)
    for cx_ in (18.5, 29.5):
        for p in ell(cx_, 25, 2.9, 3.2):
            cv.p(p[0], p[1], W)
        for p in ell(cx_, 25.3, 2.1, 2.5):
            cv.p(p[0], p[1], col("teal", 4))
        for p in ell(cx_, 25.6, 1.2, 1.6):
            cv.p(p[0], p[1], col("teal", 5))
        cv.p(int(cx_), 26, col("indigo", 1))
        for x in range(int(cx_ - 3), int(cx_ + 3)):
            cv.p(x, 22, col("indigo", 2))
        cv.p(int(cx_) - 1, 24, W)
        # a tear of light
    cv.p(17, 29, col("ice", 5)); cv.p(17, 30, col("ice", 4)); cv.p(31, 29, col("ice", 5)) if False else None
    cv.p(23, 28, GHOST[1]); cv.p(24, 28, GHOST[1]); cv.p(23, 27, GHOST[2])
    cv.r(22, 31, 25, 31, col("indigo", 3)); cv.p(21, 30, col("indigo", 3)); cv.p(26, 30, col("indigo", 3))
    cv.r(22, 32, 25, 32, col("ice", 3))
    for (x, y) in ((16, 28), (17, 28), (31, 28), (32, 28)):
        cv.p(x, y, lerp(GHOST[3], col("ice", 3), .6))
    # ghostly fade at the bottom and wisps
    for y in range(40, 48):
        for x in range(1, 47):
            if cv.g(x, y)[3] and ((x + y) % 2 == 0) and y >= 44:
                cv.p(x, y, backdrop_color(y))
            if cv.g(x, y)[3] and y >= 46 and x % 2 == 1:
                cv.p(x, y, backdrop_color(y))
    for (x, y) in ((6, 36), (40, 30), (43, 38), (4, 22), (37, 44), (10, 44)):
        cv.p(x, y, col("ice", 4)); cv.p(x, y - 1, col("ice", 3)) if (x + y) % 2 else None
    frame(cv)
    return cv


def backdrop_color(y):
    k = min(3, y * 4 // 48)
    return [col("indigo", 2), col("indigo", 1), col("indigo", 1), col("indigo", 0)][k]


def face_pts(cv):
    return []


def p_zahir():
    cv = Cv(48, 48)
    backdrop(cv, glow=True)
    # dark vest over a plaster shirt, red sash
    shoulders(cv, "plaster", 3)
    vest = {p for p in ell(24, 56, 21, 21) if p[1] >= 38}
    paint(cv, vest, "indigo", 2, 2, edge=col("void", 0), deep=True)
    cv.r(23, 40, 24, 47, col("plaster", 4))
    sash = thick([(8, 44), (30, 47)], 3.0)
    for p in sash:
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("red", 3))
    for p in thick([(8, 42.6), (30, 45.6)], .5):
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("red", 4))
    cv.p(21, 41, col("gold", 4)); cv.p(26, 41, col("gold", 4))
    neck(cv, skin=2, x0=19, x1=28, y0=29, y1=38)
    face_base(cv, skin=2, cy=22.5, rx=10.8, ry=11.4)
    # red headscarf: wrapped cap with a knot and long tails
    sc = {p for p in ell(24, 15.5, 13.4, 11.4) if p[1] <= 19}
    sc |= thick([(11.5, 16), (12, 25)], 1.8) | thick([(36.5, 16), (36, 25)], 1.8)
    paint(cv, sc, "red", 3, 2, edge=col("red", 0), deep=True)
    for k in range(4):
        pts = bez((12 + k * 1.5, 19 - k * 2.6), (24, 22 - k * 4.6), (36 - k * 1.5, 19 - k * 2.6), 14)
        for (x, y) in pts:
            if (int(x), int(y)) in sc:
                cv.p(int(x), int(y), col("red", 2) if k % 2 else col("red", 4))
    knot = thick([(35, 14), (41, 11)], 2.4) | thick([(35, 15), (43, 18)], 2.2)
    paint(cv, knot, "red", 3, 1, edge=col("red", 0))
    tail = thick(bez((40, 16), (45, 22), (42, 30), 8), 1.8, 1.0) | thick(bez((41, 12), (46, 11), (45, 6), 8), 1.5, .8)
    paint(cv, tail, "red", 3, 1, edge=col("red", 0))
    cv.r(14, 19, 34, 19, col("red", 1))
    cv.r(14, 18, 34, 18, col("red", 4))
    # eyes: narrow, kohl rimmed, cold
    brow(cv, 14, 22, 21, 23, col("void", 0), 2)
    brow(cv, 27, 23, 34, 22, col("void", 0), 2)
    for cx_ in (18.5, 29.5):
        for p in ell(cx_, 26, 3.0, 2.0):
            cv.p(p[0], p[1], col("plaster", 5))
        for p in ell(cx_, 26.1, 1.7, 1.8):
            cv.p(p[0], p[1], col("wood", 1))
        cv.p(int(cx_), 26, col("void", 0)); cv.p(int(cx_) - 1, 25, W)
        for x in range(int(cx_ - 4), int(cx_ + 4)):
            cv.p(x, 24, col("void", 0))
        for x in range(int(cx_ - 3), int(cx_ + 3)):
            cv.p(x, 28, col("void", 1))
    # scar through the left brow
    for (x, y) in ((14, 20), (15, 21), (16, 22), (17, 23)):
        cv.p(x, y, col("plaster", 4))
    # black face veil: from the bridge of the nose down over mouth and chin
    veil = {p for p in ell(24, 28, 11.4, 9.8) if p[1] >= 27} | polym([(14, 27), (34, 27), (31, 38), (17, 38)])
    veil = {p for p in veil if p[1] >= 27 and p[1] <= 39 and abs(p[0] - 24) <= 11 - max(0, p[1] - 33) * .5}
    paint(cv, veil, "void", 2, 1, edge=col("void", 0), deep=True)
    cv.r(14, 27, 34, 27, col("void", 3))
    for x in range(15, 34):
        cv.p(x, 28, col("void", 3) if x % 2 else col("void", 4))
    cv.p(23, 29, col("void", 4)); cv.p(24, 29, col("void", 4)); cv.p(23, 30, col("void", 3))      # nose through cloth
    for y in range(32, 37):
        cv.p(20 + (y - 32) // 2, y, col("void", 3))
        cv.p(28 - (y - 32) // 2, y, col("void", 1))
    # gold earring
    cv.p(12, 28, col("gold", 5)); cv.p(12, 29, col("gold", 4)); cv.p(12, 30, col("gold", 3))
    frame(cv)
    return cv


PORTRAITS = [("IBIS", p_ibis), ("IDRIS", p_idris), ("SAMIRA", p_samira), ("ZAHIR", p_zahir)]
