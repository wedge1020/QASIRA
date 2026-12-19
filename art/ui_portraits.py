"""48x48 character portraits (bust, dark indigo gradient backdrop, opaque)."""
import math
from pixlib import *

W = (255, 255, 255, 255)


def backdrop(cv, tint="indigo", glow=True, x=24, y=20):
    bands = [col(tint, 1), col(tint, 1), col(tint, 0), col(tint, 0)]
    for yy in range(48):
        k = min(3, yy * 4 // 48)
        c = [col(tint, 2), col(tint, 1), col(tint, 1), col(tint, 0)][k]
        for xx in range(48):
            cv.p(xx, yy, c)
        # dithered band edges
        if yy % 12 in (0, 1) and yy:
            prev = [col(tint, 2), col(tint, 1), col(tint, 1), col(tint, 0)][max(0, k - 1)]
            for xx in range(48):
                if (xx + yy) % 2 == 0:
                    cv.p(xx, yy, prev)
    if glow:
        for p in ell(x, y, 14, 16):
            cv.p(p[0], p[1], col(tint, 2))
    # a few stars
    for (sx, sy) in ((5, 6), (42, 9), (8, 32), (40, 26), (44, 40)):
        cv.p(sx, sy, col("indigo", 5) if (sx + sy) % 2 else col("indigo", 4))


def frame(cv, c=None):
    c = c or col("indigo", 0)
    for k in range(48):
        for (x, y) in ((k, 0), (k, 47), (0, k), (47, k)):
            cv.p(x, y, OL)
    for (x, y) in ((1, 1), (46, 1), (1, 46), (46, 46)):
        cv.p(x, y, OL)


def shoulders(cv, ramp_, base, edge=None, w=19, top=34):
    m = {p for p in ell(24, 54, w, 20) if p[1] >= top}
    paint(cv, m, ramp_, base, 2, edge=edge or col("void", 0), deep=True)
    return m


def neck(cv, skin=3, x0=19, x1=28, y0=28, y1=38):
    paint(cv, rectm(x0, y0, x1, y1), "skin", skin, 1)
    for x in range(x0 + 1, x1 + 1):
        cv.p(x, y0 + 7, col("skin", skin - 1)) if False else None


def eye(cv, cx, cy, iris, lid=0, rx=2.7, ry=3.0, look=0):
    base = ell(cx, cy, rx, ry)
    for p in base:
        cv.p(p[0], p[1], col("plaster", 5))
    for p in ell(cx + look, cy + .3, 1.9, 2.4):
        cv.p(p[0], p[1], iris)
    for yy in (int(cy), int(cy) + 1):
        for xx in (int(cx + look) - 1, int(cx + look)):
            cv.p(xx, yy, col("void", 0))
    cv.p(int(cx + look - 1), int(cy - 1), W)
    # upper lid line (dark)
    for x in range(int(cx - rx), int(cx + rx) + 1):
        cv.p(x, int(cy - ry) , OL)
    cv.p(int(cx - rx) - 1, int(cy - ry) + 1, OL) if False else None
    if lid:
        for yy in range(int(cy - ry), int(cy - ry) + lid + 1):
            for x in range(int(cx - rx) - 1, int(cx + rx) + 2):
                if (x, yy) in base or True:
                    pass


def brow(cv, x0, y0, x1, y1, c, th=1):
    n = max(abs(x1 - x0), abs(y1 - y0))
    for i in range(int(n) + 1):
        t = i / max(n, 1)
        x, y = x0 + (x1 - x0) * t, y0 + (y1 - y0) * t
        for k in range(th):
            cv.p(int(round(x)), int(round(y)) + k, c)


def face_base(cv, skin=3, cx=24, cy=21, rx=10.6, ry=12.2, chin=True):
    m = ell(cx, cy - 1, rx, ry - 1.0) | ell(cx, cy + 3.5, rx * .84, ry * .72)
    paint(cv, m, "skin", skin, 2)
    return m


def blush(cv, c):
    for (x, y) in ((16, 27), (17, 27), (18, 28), (30, 28), (31, 27), (32, 27)):
        cv.p(x, y, c)


def nose(cv, y=26, skin=3):
    cv.p(23, y, col("skin", skin - 1)); cv.p(24, y, col("skin", skin - 1))
    cv.p(23, y + 1, col("skin", skin - 2)) if skin > 1 else None


def mouth(cv, kind="smile", y=30):
    d = col("red", 1)
    if kind == "smile":
        cv.r(21, y, 26, y, d)
        cv.p(20, y - 1, d); cv.p(27, y - 1, d)
        cv.r(22, y + 1, 25, y + 1, col("red", 4))
    elif kind == "grin":
        cv.r(20, y, 27, y, d)
        cv.r(21, y + 1, 26, y + 1, col("plaster", 5))
        cv.r(22, y + 2, 25, y + 2, col("red", 2))
        cv.p(19, y - 1, d); cv.p(28, y - 1, d)
    elif kind == "flat":
        cv.r(21, y + 1, 26, y + 1, d)
    elif kind == "soft":
        cv.r(22, y, 25, y, d)
        cv.p(21, y - 1, d); cv.p(26, y - 1, d)
    elif kind == "stern":
        cv.r(21, y + 1, 26, y + 1, d)
        cv.p(20, y + 2, d); cv.p(27, y + 2, d)


# ---------------------------------------------------------------- the eight faces
def p_rafi():
    cv = Cv(48, 48)
    backdrop(cv)
    shoulders(cv, "plaster", 4)
    # crimson sash across the chest
    sash = thick([(13, 38), (36, 47)], 3.2)
    for p in sash:
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("red", 3))
    for p in thick([(13, 36.4), (36, 45.4)], 0.6):
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("red", 4))
    neck(cv)
    face_base(cv)
    # hair: back, then fringe
    hair = {p for p in ell(24, 15.5, 12.6, 11.6) if p[1] <= 19}
    hair |= thick([(12, 16), (12.5, 24)], 1.8) | thick([(36, 16), (35.5, 24)], 1.8)
    spikes = polym([(14, 9), (17, 3), (20, 8)]) | polym([(19, 7), (24, 1), (28, 7)]) | polym([(27, 8), (32, 3), (35, 10)])
    hair |= spikes
    paint(cv, hair, "void", 3, 2, edge=col("void", 0))
    # headband
    band = {p for p in ell(24, 17, 12.2, 12) if 14 <= p[1] <= 17}
    paint(cv, band, "red", 3, 1, edge=col("red", 1))
    tail = thick(bez((35, 16), (41, 14), (45, 20), 6), 1.6, 1.0) | thick(bez((35, 17), (42, 19), (44, 26), 6), 1.6, 0.9)
    paint(cv, tail, "red", 3, 1, edge=col("red", 1))
    # forehead fringe tufts below the band
    for (x, y) in ((16, 18), (17, 19), (18, 18), (24, 18), (30, 18), (31, 19), (32, 18)):
        cv.p(x, y, col("void", 3))
    # face
    brow(cv, 15, 22, 21, 21, col("void", 1), 2)
    brow(cv, 27, 21, 33, 22, col("void", 1), 2)
    eye(cv, 18.5, 25, col("wood", 3))
    eye(cv, 29.5, 25, col("wood", 3))
    nose(cv, 28)
    mouth(cv, "smile", 31)
    blush(cv, lerp(col("skin", 3), col("red", 4), .5))
    frame(cv)
    return cv


def p_noor():
    cv = Cv(48, 48)
    backdrop(cv, glow=True)
    shoulders(cv, "indigo", 3)
    for p in thick([(17, 36), (31, 36)], 1.0):
        cv.p(p[0], p[1], col("gold", 3))
    cv.r(23, 37, 24, 47, col("gold", 3))
    # long hair back
    back = ell(24, 24, 14, 18)
    back = {p for p in back if p[1] <= 47}
    paint(cv, back, "violet", 1, 2, edge=col("void", 0))
    neck(cv, skin=4)
    face_base(cv, skin=4)
    # hair framing
    fringe = {p for p in ell(24, 15.5, 12.8, 11.5) if p[1] <= 18}
    fringe -= polym([(24, 10), (20, 19), (28, 19)]) if False else set()
    side_l = thick([(12.5, 16), (11.5, 26), (13, 34)], 2.2, 1.6)
    side_r = thick([(35.5, 16), (36.5, 26), (35, 34)], 2.2, 1.6)
    paint(cv, fringe | side_l | side_r, "violet", 2, 2, edge=col("violet", 0))
    # centre parting reveal
    for (x, y) in ((24, 12), (24, 13), (23, 14), (25, 14), (22, 15), (26, 15), (21, 16), (27, 16)):
        cv.p(x, y, col("skin", 4))
    for y in range(16, 19):
        for x in range(21 - (y - 16), 28 + (y - 16)):
            pass
    cv.r(22, 17, 26, 18, col("skin", 4))
    # braid over the viewer-left shoulder
    for k in range(5):
        y = 34 + k * 3
        cv.r(10, y, 14, y + 2, col("violet", 3 if k % 2 else 2))
        cv.r(10, y, 10, y + 2, col("violet", 4)) if k % 2 == 0 else None
    cv.r(10, 47, 14, 47, col("gold", 3))
    # circlet
    cv.r(14, 15, 34, 15, col("gold", 3))
    for x in range(14, 35):
        cv.p(x, 14, col("gold", 4) if x % 3 else col("gold", 5))
    cv.p(24, 14, col("teal", 5)); cv.p(23, 15, col("teal", 4)); cv.p(24, 15, col("teal", 4)); cv.p(25, 15, col("teal", 3)); cv.p(24, 16, col("teal", 3))
    brow(cv, 15, 22, 21, 21, col("violet", 0), 1)
    brow(cv, 27, 21, 33, 22, col("violet", 0), 1)
    eye(cv, 18.5, 25, col("violet", 3), rx=2.9, ry=3.3)
    eye(cv, 29.5, 25, col("violet", 3), rx=2.9, ry=3.3)
    nose(cv, 28, 4)
    mouth(cv, "soft", 31)
    blush(cv, lerp(col("skin", 4), col("red", 4), .5))
    frame(cv)
    return cv


def p_tik():
    cv = Cv(48, 48)
    backdrop(cv)
    G = lambda i: col("gold", i)
    # shell behind the shoulders
    shell = {p for p in ell(24, 38, 22, 22) if p[1] >= 8}
    paint(cv, shell, "gold", 3, 2, edge=G(1), deep=True)
    for (x0, y0, x1, y1) in ((6, 24, 17, 24), (31, 24, 42, 24)):
        cv.r(x0, y0, x1, y1, G(1))
    for (x, y) in ((11, 15), (37, 15), (24, 7)):
        for p in ell(x, y, 3, 2.4):
            if p in shell:
                cv.p(p[0], p[1], G(2))
    # body plate / shoulders
    body = {p for p in ell(24, 54, 15, 17) if p[1] >= 37}
    paint(cv, body, "gold", 4, 2, edge=G(1))
    cv.r(21, 40, 26, 46, col("teal", 3)); cv.r(22, 41, 25, 45, col("teal", 4)); cv.p(22, 41, col("teal", 5))
    head = ell(24, 23, 11.4, 11.6)
    paint(cv, head, "gold", 4, 2, edge=G(1), deep=True)
    # helmet crest and rivets
    crest = {p for p in ell(24, 15, 9, 6) if p[1] <= 14}
    paint(cv, crest, "gold", 3, 1, edge=G(1))
    cv.r(23, 6, 24, 13, col("teal", 4)); cv.r(23, 6, 23, 12, col("teal", 5))
    for (x, y) in ((14, 24), (33, 24), (24, 17)):
        cv.p(x, y, G(1)); cv.p(x + 1, y, G(5))
    # big round teal eyes with gold rims
    for cx in (18.5, 29.5):
        for p in ell(cx, 24, 4.2, 4.2):
            cv.p(p[0], p[1], G(2))
        for p in ell(cx, 24, 3.2, 3.2):
            cv.p(p[0], p[1], col("teal", 3))
        for p in ell(cx, 24.4, 2.2, 2.2):
            cv.p(p[0], p[1], col("teal", 4))
        for p in ell(cx, 24.8, 1.0, 1.0):
            cv.p(p[0], p[1], col("void", 0))
        cv.p(int(cx) - 1, 22, W); cv.p(int(cx) - 2, 22, col("teal", 5))
    # beak / mouth plate
    cv.r(21, 29, 26, 31, G(2)); cv.r(22, 29, 25, 29, G(3)); cv.r(22, 31, 25, 31, G(1))
    cv.r(23, 30, 24, 30, col("void", 0))
    # cheek gears
    cv.p(13, 29, G(1)); cv.p(34, 29, G(1))
    # winding key peeking over shoulder
    cv.r(39, 30, 40, 38, col("teal", 3)); cv.r(37, 28, 42, 29, col("teal", 4)); cv.r(37, 28, 42, 28, col("teal", 5))
    frame(cv)
    return cv


def p_elder():
    cv = Cv(48, 48)
    backdrop(cv)
    shoulders(cv, "teal", 3)
    cv.r(14, 36, 34, 37, col("gold", 3))
    neck(cv, skin=3)
    face_base(cv, skin=3, cy=19.5, ry=11.2)
    # hair tufts at the sides
    for sgn in (-1, 1):
        cx = 24 + sgn * 11.5
        t = ell(cx, 22, 2.8, 5) | thick([(cx - sgn, 17), (cx + sgn * 1.5, 14)], 1.5)
        paint(cv, t, "plaster", 5, 1, edge=col("stone", 3))
    # head highlight (bald)
    for (x, y) in ((17, 11), (18, 10), (19, 9), (20, 9), (17, 12)):
        cv.p(x, y, col("skin", 5))
    # wrinkles
    for (x, y) in ((22, 12), (23, 11), (24, 11), (25, 11), (26, 12), (20, 14), (28, 14)):
        cv.p(x, y, col("skin", 2))
    # bushy brows
    for x0 in (14, 27):
        m = thick([(x0, 20), (x0 + 3, 18.4), (x0 + 7, 19.6)], 1.6, 1.8)
        paint(cv, m, "plaster", 5, 1, edge=col("stone", 3))
    # eyes: kindly, small, half-lidded
    for cx in (18.5, 29.5):
        for p in ell(cx, 23.5, 2.5, 2.0):
            cv.p(p[0], p[1], col("plaster", 5))
        for p in ell(cx, 23.8, 1.6, 1.6):
            cv.p(p[0], p[1], col("wood", 3))
        cv.p(int(cx), 24, col("void", 0)); cv.p(int(cx) - 1, 23, W)
        cv.r(int(cx - 3), 22, int(cx + 2), 22, col("skin", 1))
    cv.p(23, 27, col("skin", 2)); cv.p(24, 27, col("skin", 2)); cv.p(23, 26, col("skin", 4)); cv.p(24, 26, col("skin", 4))
    # big white beard and moustache
    beard = ell(24, 34, 12.5, 11) | ell(24, 28, 11, 4.2)
    beard -= ell(24, 26, 9, 5) - ell(24, 30, 7.5, 3.5)
    beard = {p for p in beard if p[1] >= 27 or True}
    mo = thick([(15, 31), (19, 28.5), (24, 29.2), (29, 28.5), (33, 31)], 2.4, 2.0)
    bd = ell(24, 36, 11, 9.5) | ell(24, 31, 9.5, 5)
    paint(cv, bd, "plaster", 5, 2, edge=col("stone", 3), deep=True)
    paint(cv, mo, "plaster", 5, 1, edge=col("stone", 3))
    for (x, y) in ((20, 36), (24, 38), (28, 36), (22, 41), (26, 41), (24, 33)):
        cv.p(x, y, col("stone", 4)); cv.p(x, y + 1, col("stone", 4))
    cv.r(22, 31, 26, 31, col("red", 2)) if False else None
    frame(cv)
    return cv


def p_keeper():
    cv = Cv(48, 48)
    backdrop(cv)
    shoulders(cv, "green", 3)
    apron = {p for p in polym([(14, 40), (34, 40), (38, 48), (10, 48)])}
    paint(cv, apron, "plaster", 5, 1, edge=col("plaster", 3))
    for p in thick([(16, 36), (20, 41)], .8) | thick([(32, 36), (28, 41)], .8):
        cv.p(p[0], p[1], col("plaster", 4))
    neck(cv)
    face_base(cv, skin=3, cx=24, cy=22, rx=11.6, ry=11.8)
    # headscarf (mustard)
    sc = {p for p in ell(24, 15, 13.4, 12) if p[1] <= 18 or abs(p[0] - 24) >= 11}
    sc |= thick([(11, 16), (11.5, 28)], 2.0) | thick([(37, 16), (36.5, 28)], 2.0)
    paint(cv, sc, "gold", 3, 2, edge=col("gold", 1))
    cv.r(14, 18, 34, 18, col("gold", 2))
    knot = thick([(37, 12), (42, 9)], 2.2) | thick([(37, 13), (43, 15)], 2.0)
    paint(cv, knot, "gold", 3, 1, edge=col("gold", 1))
    # curls peeking out
    for (x, y) in ((17, 19), (18, 20), (30, 19), (31, 20)):
        cv.p(x, y, col("wood", 2))
    # face
    eye(cv, 18.5, 25, col("wood", 3), rx=2.6, ry=3.0)
    eye(cv, 29.5, 25, col("wood", 3), rx=2.6, ry=3.0)
    brow(cv, 16, 21, 21, 20, col("wood", 1), 1)
    brow(cv, 27, 20, 32, 21, col("wood", 1), 1)
    nose(cv, 28)
    mouth(cv, "grin", 31)
    for (x, y) in ((14, 27), (15, 27), (16, 28), (15, 28), (31, 28), (32, 28), (33, 27), (32, 27), (14, 28), (33, 28)):
        cv.p(x, y, lerp(col("skin", 3), col("red", 4), .6))
    frame(cv)
    return cv


def p_merch():
    cv = Cv(48, 48)
    backdrop(cv)
    shoulders(cv, "red", 3)
    for p in thick([(14, 37), (24, 42), (34, 37)], 1.6):
        cv.p(p[0], p[1], col("gold", 3))
    neck(cv, skin=2)
    face_base(cv, skin=2, cy=23, rx=11, ry=11)
    # turban
    tb = {p for p in ell(24, 12, 16, 11.5) if p[1] <= 19}
    paint(cv, tb, "gold", 3, 2, edge=col("gold", 1), deep=True)
    for k in range(4):
        pts = bez((10 + k, 17 - k * 2), (24, 24 - k * 3 - 4), (38 - k, 17 - k * 2), 14)
        for (x, y) in pts:
            if (int(x), int(y)) in tb:
                cv.p(int(x), int(y), col("gold", 1) if k % 2 else col("gold", 4))
    top = ell(24, 5, 8, 5)
    paint(cv, top, "gold", 4, 1, edge=col("gold", 1))
    # ruby
    for p in ell(24, 15, 2.8, 3.2):
        cv.p(p[0], p[1], col("red", 3))
    cv.p(23, 14, col("red", 5)); cv.p(24, 14, col("red", 4)); cv.p(24, 17, col("red", 2))
    cv.p(24, 11, col("gold", 5)); cv.p(23, 12, col("gold", 5)); cv.p(25, 12, col("gold", 5))
    # face
    brow(cv, 15, 22, 21, 21, col("void", 1), 2)
    brow(cv, 27, 19, 33, 22, col("void", 1), 2)
    eye(cv, 18.5, 25.5, col("wood", 1), rx=2.5, ry=2.5)
    eye(cv, 29.5, 25.5, col("wood", 1), rx=2.5, ry=2.7, look=0)
    nose(cv, 28, 2)
    cv.p(24, 29, col("skin", 1)); cv.p(23, 28, col("skin", 3))
    mo = thick(bez((24, 30), (18, 27), (11, 34), 8), 1.8, 1.0) | thick(bez((24, 30), (30, 27), (37, 34), 8), 1.8, 1.0)
    paint(cv, mo, "void", 2, 1, edge=col("void", 0))
    cv.r(21, 33, 26, 33, col("red", 2)); cv.r(22, 34, 25, 34, col("plaster", 5))
    cv.p(12, 31, col("gold", 4)); cv.p(12, 32, col("gold", 3))
    frame(cv)
    return cv


def p_master():
    cv = Cv(48, 48)
    backdrop(cv)
    shoulders(cv, "violet", 2)
    # high collar
    col_ = polym([(12, 34), (19, 34), (24, 41), (29, 34), (36, 34), (36, 44), (12, 44)])
    paint(cv, col_, "violet", 3, 1, edge=col("violet", 0))
    cv.r(23, 41, 24, 48, col("gold", 3))
    for y in (43, 46):
        cv.p(25, y, col("gold", 4))
    neck(cv, skin=4, x0=20, x1=27, y0=28, y1=36)
    face_base(cv, skin=4, cx=24, cy=22, rx=10, ry=12.2)
    hair = {p for p in ell(24, 14.5, 12.2, 10.5) if p[1] <= 17}
    hair |= thick([(12.5, 16), (13.5, 26)], 1.6) | thick([(35.5, 16), (34.5, 26)], 1.6)
    paint(cv, hair, "stone", 4, 2, edge=col("stone", 1))
    bun = ell(24, 4.5, 6, 4.4)
    paint(cv, bun, "stone", 4, 1, edge=col("stone", 1))
    cv.r(19, 9, 29, 9, col("gold", 3)); cv.r(20, 10, 28, 10, col("gold", 2))
    # strands
    for (x, y) in ((17, 12), (19, 14), (22, 13), (26, 13), (30, 14), (32, 12)):
        cv.p(x, y, col("stone", 5))
    # face: stern
    brow(cv, 15, 20, 21, 22, col("stone", 2), 1)
    brow(cv, 27, 22, 33, 20, col("stone", 2), 1)
    eye(cv, 18.5, 25.5, col("teal", 3), rx=2.6, ry=2.4)
    eye(cv, 29.5, 25.5, col("teal", 3), rx=2.6, ry=2.4)
    cv.r(15, 23, 21, 23, col("skin", 1)); cv.r(27, 23, 33, 23, col("skin", 1))
    nose(cv, 28, 4)
    mouth(cv, "stern", 31)
    cv.p(14, 28, col("skin", 2)); cv.p(14, 29, col("skin", 2)); cv.p(33, 29, col("skin", 2))
    # scar over the left brow
    cv.p(15, 19, col("red", 2)); cv.p(16, 20, col("red", 2))
    frame(cv)
    return cv


def p_shade():
    cv = Cv(48, 48)
    backdrop(cv, tint="void", glow=False)
    # flames behind
    for (cx, by, h, w, sw, ph, ln) in ((9, 40, 26, 10, 2, 0, -3), (39, 40, 26, 10, 2, 2, 3), (17, 30, 28, 10, 2, 1, -2), (31, 30, 28, 10, 2, 3, 2), (24, 24, 30, 12, 2, 1.5, 0)):
        layers(cv, flame_mask(cx, by, h, w, sway=sw, phase=ph, lean=ln), [col("indigo", 1), col("indigo", 2), col("indigo", 3), col("indigo", 4)], step=2, dy=2)
    sh = {p for p in ell(24, 56, 20, 21) if p[1] >= 36}
    paint(cv, sh, [col("void", 0), col("void", 1), col("void", 2), col("indigo", 2), col("indigo", 3), col("indigo", 4)], 2, 2, deep=True)
    # horns
    for sgn in (-1, 1):
        pts = bez((24 + sgn * 8, 11), (24 + sgn * 26, 11), (24 + sgn * 19, -1), 14)
        horn = set()
        for i, (x, y) in enumerate(pts):
            r = 3.4 * (1 - i / 14) + .8
            horn |= ell(x, y, r, r)
        paint(cv, horn, "stone", 3, 1, edge=col("stone", 0))
        for (x, y) in pts[-3:]:
            cv.p(int(x), int(y), col("fire", 3))
    head = ell(24, 22, 10.6, 12) | ell(24, 28, 8, 8)
    paint(cv, head, [col("void", 0), col("void", 1), col("void", 2), col("indigo", 2), col("indigo", 3), col("indigo", 4)], 2, 2, edge=col("void", 0))
    # brow ridges + glowing eyes
    brow(cv, 13, 17, 21, 21, col("void", 0), 3)
    brow(cv, 35, 17, 27, 21, col("void", 0), 3)
    for sgn in (-1, 1):
        pts = [(-11, -2, 3), (-10, -1, 4), (-9, -1, 4), (-8, 0, 5), (-7, 0, 5), (-6, 0, 5), (-5, 1, 4), (-4, 1, 4), (-3, 1, 3)]
        for (dx, dy, ci) in pts:
            x = 24 + dx if sgn < 0 else 23 - dx
            for yy in (23 + dy, 24 + dy):
                cv.p(x, yy, col("fire", ci))
    # nose slits and jagged mouth with fangs
    cv.p(23, 28, col("void", 0)); cv.p(24, 28, col("void", 0))
    for i, x in enumerate(range(15, 33)):
        cv.p(x, 33 + (1 if i % 2 else 0), col("fire", 4) if 4 < i < 13 else col("fire", 3))
    for x in (17, 21, 26, 30):
        cv.p(x, 32, col("plaster", 5)); cv.p(x, 33, col("plaster", 4))
    for x in (19, 24, 28):
        cv.p(x, 35, col("plaster", 5))
    # the stolen ember in the chest
    for (r, c) in ((6, col("fire", 1)), (5, col("fire", 2)), (3.8, col("fire", 3)), (2.4, col("fire", 4)), (1.2, col("fire", 5))):
        for p in ell(24, 45, r, r):
            cv.p(p[0], p[1], c)
    frame(cv)
    return cv


PORTRAITS = [("RAFI", p_rafi), ("NOOR", p_noor), ("TIK", p_tik), ("ELDER", p_elder),
             ("KEEPER", p_keeper), ("MERCH", p_merch), ("MASTER", p_master), ("SHADE", p_shade)]
