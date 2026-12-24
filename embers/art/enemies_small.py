"""Small enemies (24x24 cells, drawn facing LEFT). Each builder returns a dict of cells:
a, b, w (windup/attack), h (hurt). make_row() adds the mirrored A/B."""
from pixlib import *

R = ramp


def px(cv, pts, c):
    for x, y in pts:
        cv.p(x, y, c)


def finish(cv):
    return cv.outline()


def mirror_row(cells):
    a, b, w, h = cells
    return [a, b, w, h, a.flipped(), b.flipped()]


# --------------------------------------------------------------------------- JELLY
def jelly_frame(f):
    cv = Cv(24, 24)
    rx, ry, cy = {"a": (9.5, 8, 14.6), "b": (10.8, 6.6, 15.6), "w": (8, 10.4, 12.8), "h": (9.5, 8, 14.6)}[f]
    body = {p for p in ell(12, cy, rx, ry) if p[1] <= 20}
    # wavy skirt
    for x in range(int(12 - rx), int(12 + rx) + 1):
        if (x, 20) in body and (x + (1 if f == "b" else 0)) % 3 == 0:
            body.discard((x, 20))
    paint(cv, body, "gold", 3, 2)
    # translucent inner nucleus + bubbles
    nuc = ell(12.5, cy + 2.2, 3.6, 2.6)
    for (x, y) in nuc:
        if (x, y) in body:
            cv.p(x, y, col("gold", 2))
    cv.p(11, int(cy + 1.8), col("gold", 1))
    cv.p(12, int(cy + 2.8), col("gold", 1))
    for (x, y) in [(8, int(cy + 3)), (16, int(cy + 2)), (15, int(cy - 1))]:
        cv.p(x, y, col("gold", 5))
        cv.p(x, y + 1, col("gold", 4))
    # glossy highlight
    gx, gy = int(12 - rx * .55), int(cy - ry * .6)
    cv.r(gx, gy, gx + 2, gy, col("gold", 5))
    cv.p(gx - 1, gy + 1, col("gold", 5))
    cv.p(gx, gy + 1, col("gold", 5))
    cv.r(gx + 3, gy - 1, gx + 3, gy - 1, col("plaster", 5))
    # face
    ey = int(cy - 0.5)
    dark = col("wood", 0)
    if f == "h":
        for ex in (7, 14):
            cv.p(ex, ey - 1, dark); cv.p(ex + 1, ey, dark); cv.p(ex, ey + 1, dark)
            cv.p(ex + 2, ey - 1, dark); cv.p(ex + 2, ey + 1, dark)
        cv.r(10, ey + 3, 12, ey + 3, dark)
    else:
        for ex in (8, 14):
            cv.r(ex, ey - 1, ex + 1, ey + 1, dark)
            cv.p(ex, ey - 1, col("plaster", 5))
        if f == "w":
            for ex, dy in ((7, 1), (9, 0)):
                pass
            cv.r(7, ey - 3, 9, ey - 3, dark); cv.p(9, ey - 2, dark)
            cv.r(14, ey - 3, 16, ey - 3, dark); cv.p(14, ey - 2, dark)
            cv.r(10, ey + 3, 13, ey + 4, dark)
            cv.r(11, ey + 4, 12, ey + 4, col("red", 3))
        else:
            cv.p(10, ey + 3, dark); cv.p(11, ey + 4, dark); cv.p(12, ey + 4, dark); cv.p(13, ey + 3, dark)
    cv.outline(col("wood", 0))
    return cv


def jelly():
    c = [jelly_frame(f) for f in "abwh"]
    c[3].tint(.75, col("wood", 0))
    return c


# --------------------------------------------------------------------------- SCORPION
def scorp_frame(f):
    cv = Cv(24, 24)
    B = "terra"
    E = col("terra", 1)
    dy = 1 if f == "b" else 0
    legs_a = f in ("a", "h")
    for i, x in enumerate((9, 11, 14, 16)):
        ph = (i + (0 if legs_a else 1)) % 2
        paint(cv, thick([(x, 16 + dy), (x - 2 + 4 * ph, 18.5), (x - 3 + 5 * ph, 21.5)], .75), B, 2, 1, hi=False)
    # tail: one curved, segmented stalk ending in a stinger
    if f == "w":
        path = bez((17.5, 14), (26, -2), (8, 1.5), 24)
        sting = bez((8, 1.8), (5, 3), (5.5, 7.5), 8)
    else:
        up = 0 if f in ("a", "h") else 1
        path = bez((17.5, 14 + dy), (26, 7 + up), (12.5, 3.5 + up), 24)
        sting = bez((12.5, 3.8 + up), (9.5, 4.6 + up), (10, 8.5 + up), 8)
    n = len(path)
    tail = set()
    for i, (x, y) in enumerate(path):
        r = 2.5 - 1.2 * i / (n - 1)
        tail |= ell(x, y, r, r)
    paint(cv, tail, B, 3, 1)
    for i in range(3, n - 2, 4):
        x, y = path[i]
        cv.p(int(x), int(y), col("terra", 1))
        cv.p(int(x) + 1, int(y), col("terra", 1))
    paint(cv, thick(sting, .9, .45), "gold", 4, 1)
    ex, ey = sting[-1]
    cv.p(int(ex), int(ey), col("plaster", 5))
    # body: three segments + head
    for (x, y, rx, ry, c) in ((16.4, 14, 3.0, 3.1, 3), (13.4, 14, 3.3, 3.4, 3)):
        paint(cv, ell(x, y + dy, rx, ry), B, c, 1, edge=E)
    paint(cv, ell(9.6, 13.6 + dy, 4.2, 3.5), B, 4, 1, edge=E)
    cv.p(7, 11 + dy, col("gold", 5)); cv.p(9, 11 + dy, col("gold", 5))
    cv.p(7, 12 + dy, col("wood", 0)); cv.p(9, 12 + dy, col("wood", 0))
    # claws: near (big) and far (small), pincers open or closed
    pin = {"a": 2.4, "b": 0.6, "w": 3.2, "h": 1.6}[f]
    for (ax, ay, cx, cy, r, c) in ((7.0, 14.5, 3.8, 15.5 - (2 if f == "w" else 0), 1.3, 3), (7.5, 11.5, 4.2, 9.0 - (2 if f == "w" else 0), 1.0, 2)):
        cy += dy
        paint(cv, thick([(ax, ay + dy), (cx, cy)], r), B, c, 1, edge=E)
        up_t = (cx - 3.2, cy - pin * .6)
        lo_t = (cx - 3.2, cy + pin * .6 + .6)
        paint(cv, thick([(cx, cy - .5), up_t], r * .9, r * .5), B, c, 1)
        paint(cv, thick([(cx, cy + .5), lo_t], r * .9, r * .5), B, c, 1)
        paint(cv, ell(cx, cy, r + .9, r + .9), B, c, 1, edge=E)
    cv.outline(OL)
    return cv


def scorp():
    c = [scorp_frame(f) for f in "abwh"]
    c[3].tint(.75, col("terra", 0))
    return c


# --------------------------------------------------------------------------- BAT
def bat_frame(f):
    cv = Cv(24, 24)
    wing = col("violet", 3)
    up = f in ("a", "h")
    if f == "w":
        tip_far, tip_near = (4, 2), (1, 6)
    elif up:
        tip_far, tip_near = (23, 5), (1, 5)
    else:
        tip_far, tip_near = (23, 18), (1, 18)
    # far wing (right), a little smaller and darker
    for side, tip, shade in ((1, tip_far, 1), (-1, tip_near, 0)):
        sx = 15 if side == 1 else 9
        sy = 12
        bone = [(sx, sy), ((sx + tip[0]) / 2, (sy + tip[1]) / 2 - (2 if tip[1] < 12 else -1)), tip]
        mem = [(sx, sy - 1), tip]
        # membrane polygon with scallops along the trailing edge
        mid = ((sx + tip[0]) / 2, (sy + tip[1]) / 2)
        edge = [tip,
                (tip[0] + (sx - tip[0]) * .30, tip[1] + (19 - tip[1]) * .26 + (3 if tip[1] < 12 else -2)),
                (tip[0] + (sx - tip[0]) * .42, tip[1] + (19 - tip[1]) * .34 + (3 if tip[1] < 12 else -2) - 1),
                (tip[0] + (sx - tip[0]) * .62, tip[1] + (19 - tip[1]) * .50),
                (tip[0] + (sx - tip[0]) * .74, tip[1] + (19 - tip[1]) * .56 - 1),
                (sx + (-1 if side == -1 else 1), 18)]
        if f == "w" and side == 1:
            continue
        poly = polym([(sx, sy - 2)] + [tip] + edge[1:] + [(sx, 17)])
        paint(cv, poly, "violet", 3 if shade == 0 else 2, 1, edge=col("violet", 0))
        paint(cv, thick(bone, .7), "violet", 1, 0, hi=False)
        for t in (.3, .6):
            bx = tip[0] + (sx - tip[0]) * t
            by = tip[1] + (14 - tip[1]) * t + 2
            cv.p(int(bx), int(by), col("violet", 1))
    if f == "w":
        # second wing mirrored high
        poly = polym([(15, 10), (22, 2), (19, 9), (21, 11), (17, 13), (16, 17)])
        paint(cv, poly, "violet", 2, 1, edge=col("violet", 0))
    # body + head
    paint(cv, ell(12.5, 14.5, 3.8, 4.6), "violet", 3, 1, edge=col("violet", 0))
    cv.r(11, 14, 13, 16, col("violet", 4)) if False else None
    ears = [polym([(8, 8), (7, 2), (11, 6)]), polym([(15, 8), (17, 2), (13, 6)])]
    for e in ears:
        paint(cv, e, "violet", 3, 1, edge=col("violet", 0))
    cv.p(8, 6, col("red", 4)); cv.p(16, 6, col("red", 4))
    paint(cv, ell(12, 10, 4.2, 3.6), "violet", 3, 1, edge=col("violet", 0))
    # face
    cv.r(9, 9, 10, 9, col("fire", 3)); cv.r(14, 9, 15, 9, col("fire", 3))
    cv.p(9, 9, col("fire", 5)); cv.p(14, 9, col("fire", 5))
    if f == "w":
        cv.r(10, 11, 14, 13, col("red", 0))
        cv.p(10, 11, col("plaster", 5)); cv.p(14, 11, col("plaster", 5)); cv.p(11, 12, col("plaster", 5)); cv.p(13, 12, col("plaster", 5))
        cv.r(11, 13, 13, 13, col("red", 3))
        cv.r(9, 8, 10, 8, col("violet", 0)); cv.r(14, 8, 15, 8, col("violet", 0))
    else:
        cv.p(11, 12, col("plaster", 5)); cv.p(13, 12, col("plaster", 5))
        cv.p(12, 11, col("violet", 0))
    # feet
    cv.r(11, 19, 11, 20, col("violet", 1)); cv.r(14, 19, 14, 20, col("violet", 1))
    cv.outline(col("violet", 0))
    return cv


def bat():
    c = [bat_frame(f) for f in "abwh"]
    c[3].tint(.75, col("violet", 0))
    return c


# --------------------------------------------------------------------------- COBRA
def cobra_frame(f):
    cv = Cv(24, 24)
    sway = {"a": 0, "b": 1, "w": 3, "h": 0}[f]
    # coils
    paint(cv, {p for p in ell(13, 19.2, 9.4, 3.6) if p[1] <= 22}, "green", 3, 2, edge=col("green", 0))
    paint(cv, ell(15, 16.4, 6.4, 3.2), "green", 3, 1, edge=col("green", 0))
    for x in (8, 11, 14, 17, 20):
        for y in range(16, 22):
            if cv.g(x, y)[3] and cv.g(x, y) != col("green", 0):
                cv.p(x, y, col("sand", 4) if y % 2 else col("green", 4))
    # neck
    top = (9.5 + sway, 8.2 + (1 if f == "w" else 0))
    neck = thick(bez((13.5, 16), (14, 11), top, 10), 2.8, 2.2)
    paint(cv, neck, "green", 3, 1, edge=col("green", 0))
    for y in range(10, 17):         # belly scales on the front edge
        for x in range(7, 16):
            if (x, y) in neck and cv.g(x - 1, y)[3] == 0 or ((x, y) in neck and cv.g(x - 1, y) == col("green", 0)):
                cv.p(x, y, col("sand", 4))
    # hood
    hood_c = (top[0] + 0.5, top[1] - 0.5)
    hw = 5.6 if f == "w" else 4.6
    hood = ell(hood_c[0], hood_c[1], hw, 6.4)
    paint(cv, hood, "green", 2, 2, edge=col("green", 0))
    inner = ell(hood_c[0] - 0.5, hood_c[1] + .5, hw - 2, 4.2)
    for (x, y) in inner:
        cv.p(x, y, col("green", 3))
    # spectacle mark
    cv.r(int(hood_c[0]) - 1, int(hood_c[1]) - 2, int(hood_c[0]) + 1, int(hood_c[1]) - 2, col("sand", 5))
    cv.p(int(hood_c[0]) - 2, int(hood_c[1]) - 1, col("sand", 4)); cv.p(int(hood_c[0]) + 2, int(hood_c[1]) - 1, col("sand", 4))
    cv.p(int(hood_c[0]) - 1, int(hood_c[1]) + 1, col("sand", 3)); cv.p(int(hood_c[0]), int(hood_c[1]) + 2, col("sand", 3))
    # head
    hx = top[0] - 3.2
    head = ell(hx, top[1] + (1.5 if f != "w" else 0), 3.4, 2.5)
    paint(cv, head, "green", 4, 1, edge=col("green", 0))
    cv.p(int(hx), int(top[1]) + (0 if f == "w" else 1), col("fire", 3))
    cv.p(int(hx), int(top[1]) + (1 if f == "w" else 2), col("wood", 0))
    # mouth / tongue
    ty = int(top[1]) + (3 if f != "w" else 2)
    mx = int(hx - 3)
    if f == "w":
        cv.r(mx, ty, mx + 4, ty + 1, col("red", 0))
        cv.p(mx + 1, ty + 1, col("plaster", 5)); cv.p(mx + 3, ty + 1, col("plaster", 5))
        cv.p(mx + 1, ty, col("plaster", 5)); cv.p(mx + 3, ty, col("plaster", 5))
    else:
        cv.r(mx - 1 + (1 if f == "a" else 0), ty, mx + 1, ty, col("red", 4))
        cv.p(mx - 2 + (1 if f == "a" else 0), ty - 1, col("red", 4)); cv.p(mx - 2 + (1 if f == "a" else 0), ty + 1, col("red", 4))
    cv.outline(col("green", 0))
    return cv


def cobra():
    c = [cobra_frame(f) for f in "abwh"]
    c[3].tint(.75, col("green", 0))
    return c


# --------------------------------------------------------------------------- JACKAL
def jackal_frame(f):
    cv = Cv(24, 24)
    fur = "sand"
    E = col("wood", 2)
    low = 2 if f == "w" else 0
    ph = {"a": 0, "b": 1, "w": 2, "h": 0}[f]
    legs = {0: [((9, 15), (6.5, 21)), ((18, 15), (20.5, 21))],
            1: [((9, 15), (11.5, 21)), ((18, 15), (15.5, 21))],
            2: [((9, 15), (6, 21)), ((18, 15), (20, 21))]}[ph]
    far = {0: [((11, 15), (13.5, 20.5)), ((16, 15), (14, 20.5))],
           1: [((11, 15), (8.5, 20.5)), ((16, 15), (18.5, 20.5))],
           2: [((11, 15), (12, 20.5)), ((16, 15), (15, 20.5))]}[ph]
    for (a, b) in far:
        paint(cv, thick([(a[0], a[1] + low), (b[0], b[1])], 1.2), fur, 2, 1, edge=E)
    tail = thick([(20, 11 + low), (23, 13 + low), (22.5, 17 + low)], 1.4, 1.7)
    paint(cv, tail, fur, 3, 1, edge=E)
    cv.p(22, 17 + low, col("plaster", 5)); cv.p(22, 18 + low, col("plaster", 4))
    body = ell(13.8, 12.2 + low, 6.8, 3.9) | ell(8.5, 11.8 + low, 4.2, 4.0) | ell(18.5, 12.5 + low, 3.8, 3.8)
    paint(cv, body, fur, 3, 2, edge=E)
    inner = erode(body, 1)
    for (x, y) in inner:
        if y >= 14 + low and 8 <= x <= 17:
            cv.p(x, y, col("sand", 5))
        elif y <= 10 + low and 5 <= x <= 20:
            cv.p(x, y, col("wood", 3) if (x + y) % 5 else col("wood", 2))
    for (a, b) in legs:
        paint(cv, thick([(a[0], a[1] + low), (b[0], b[1])], 1.3), fur, 4, 1, edge=E)
        cv.p(int(b[0]), 21, col("wood", 1))
        cv.p(int(b[0]) - 1, 21, col("wood", 1))
    neck = thick([(8, 9.5 + low), (6.2, 7.5 + low)], 3.0, 2.6)
    paint(cv, neck, fur, 3, 1, edge=E)
    head = ell(5.6, 7.6 + low, 3.6, 3.0)
    snout = thick([(4, 8.4 + low), (1.2, 9.4 + low)], 1.7, 1.2)
    paint(cv, head | snout, fur, 4, 1, edge=E)
    cv.p(0, 9 + low, col("void", 0)); cv.p(1, 9 + low, col("void", 0))
    if f == "w":
        cv.r(2, 10 + low, 5, 11 + low, col("red", 0))
        cv.p(2, 10 + low, col("plaster", 5)); cv.p(4, 10 + low, col("plaster", 5)); cv.p(3, 11 + low, col("plaster", 5))
    else:
        cv.r(2, 10 + low, 4, 10 + low, col("wood", 1))
    for e, c in ((polym([(4.5, 6 + low), (3.2, -0.5 + low), (8.3, 4.5 + low)]), 4), (polym([(8, 5.5 + low), (10.5, 0.5 + low), (11.2, 6 + low)]), 3)):
        paint(cv, e, fur, c, 1, edge=E)
    cv.p(4, 2 + low, col("red", 4)); cv.p(4, 3 + low, col("red", 3)); cv.p(5, 3 + low, col("red", 3))
    cv.p(3, 7 + low, col("gold", 5)); cv.p(4, 7 + low, col("wood", 0))
    if f == "w":
        cv.r(2, 5 + low, 5, 5 + low, col("wood", 0)); cv.p(2, 6 + low, col("wood", 0))
    cv.p(0, 8 + low, col("sand", 5))
    cv.outline(OL)
    return cv


def jackal():
    c = [jackal_frame(f) for f in "abwh"]
    c[3].tint(.75, col("wood", 0))
    return c


# --------------------------------------------------------------------------- WISP
def wisp_frame(f):
    cv = Cv(24, 24)
    sway = {"a": 1.5, "b": -1.5, "w": 0.5, "h": 1.5}[f]
    big = 1.25 if f == "w" else 1.0
    base = ell(12, 15.5, 6.4 * big, 6.4 * big)
    tongue = flame_mask(12, 12, 11 * big, 8.6 * big, sway=2.2, phase=0 if f != "b" else 2.4, lean=-3 * (1 if f != "b" else -.4))
    side = flame_mask(17, 15, 6 * big, 3.8, sway=1, phase=1 if f != "b" else 3, lean=2)
    side2 = flame_mask(7.5, 16, 5, 3.4, sway=1, phase=2 if f != "b" else 0, lean=-2)
    m = base | tongue | side | side2
    m = {p for p in m if 0 <= p[1] < 22}
    layers(cv, m, [col("ice", 0), col("ice", 1), col("ice", 2), col("ice", 3), col("ice", 4)], step=2, dy=1)
    # glow core
    core = ell(12, 17, 4, 3.6)
    for p in core:
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("ice", 4))
    # face
    dark = col("indigo", 0)
    ey = 15 if f != "w" else 14
    if f == "h":
        for ex in (8, 14):
            cv.p(ex, ey, dark); cv.p(ex + 1, ey + 1, dark); cv.p(ex + 2, ey, dark); cv.p(ex + 1, ey - 1, dark) if False else None
        cv.r(10, ey + 4, 13, ey + 4, dark)
    else:
        for ex in (8, 14):
            cv.r(ex, ey, ex + 1, ey + 2, dark)
            cv.p(ex, ey, col("ice", 5))
        if f == "w":
            cv.r(7, ey - 2, 9, ey - 1, dark); cv.p(9, ey - 1, dark)
            cv.p(7, ey - 2, dark)
            cv.r(15, ey - 2, 16, ey - 1, dark)
            cv.r(10, ey + 4, 13, ey + 5, dark)
            cv.r(11, ey + 5, 12, ey + 5, col("ice", 3))
        else:
            cv.r(11, ey + 4, 12, ey + 4, dark)
            cv.p(10, ey + 3, dark); cv.p(13, ey + 3, dark)
    # drifting sparks
    for (x, y) in {"a": [(4, 8), (19, 6), (21, 13)], "b": [(3, 10), (20, 8), (5, 4)], "w": [(3, 6), (21, 5), (22, 11), (2, 13)], "h": [(4, 8), (19, 6)]}[f]:
        cv.p(x, y, col("ice", 4))
        cv.p(x, y + 1, col("ice", 2))
    cv.outline(col("indigo", 0))
    return cv


def wisp():
    c = [wisp_frame(f) for f in "abwh"]
    c[3].tint(.7, col("indigo", 0))
    return c


# --------------------------------------------------------------------------- SKELETON
def skel_frame(f):
    cv = Cv(24, 24)
    BONE = [col("plaster", 1), col("plaster", 2), col("plaster", 3), col("plaster", 4), col("plaster", 5), col("plaster", 5)]
    dark = col("void", 0)
    ph = {"a": 0, "b": 1, "w": 0, "h": 0}[f]
    ox = 3
    lean = 1 if f == "w" else 0
    # far arm (behind)
    paint(cv, thick([(16 + ox + lean, 12), (18 + ox + lean, 15), (16 + ox + lean, 17)], .8), BONE, 2, 0, hi=False)
    # legs: thigh + shin, feet
    if f == "w":
        legs = [((11 + ox, 18), (8 + ox, 22.5)), ((14 + ox, 18), (17 + ox, 22.5))]
    elif ph == 0:
        legs = [((11 + ox, 18), (9 + ox, 22.5)), ((14 + ox, 18), (16 + ox, 22.5))]
    else:
        legs = [((11 + ox, 18), (12 + ox, 22.5)), ((14 + ox, 18), (13.5 + ox, 22.5))]
    for k, (a, b) in enumerate(legs):
        paint(cv, thick([a, ((a[0] + b[0]) / 2, 20.3), b], .9), BONE, 3 if k == 0 else 2, 0, hi=False)
        cv.r(int(b[0]) - 1 - (1 if k == 0 else 0), 22, int(b[0]) + (1 if k else 0), 22, BONE[3])
        cv.p(int(a[0]), 20, BONE[5])
    # sword (behind the skull for the windup)
    if f == "w":
        hand = (11 + ox, 3)
        blade = bez(hand, (20 + ox, -1), (20 + ox, 8), 22)
        arm = thick([(10 + ox + lean, 12), (8 + ox, 8), hand], .9)
    else:
        hand = (2 + ox + ph, 13)
        blade = bez(hand, (-1 + ox + ph, 7), (4 + ox + ph, 1.5), 22)
        arm = thick([(8 + ox, 12), (5 + ox + ph, 15), hand], .9)
    paint(cv, thick(blade, 1.3, .8), "terra", 4, 1)
    for (x, y) in blade[2:-2:5]:
        cv.p(int(x), int(y), col("terra", 1))
    # pelvis, ribcage, spine
    paint(cv, ell(12.5 + ox, 17.6, 3.4, 1.7), BONE, 3, 1, edge=BONE[1])
    cage = ell(12 + ox + lean, 14.6, 4.6, 3.6)
    paint(cv, cage, BONE, 3, 1, edge=BONE[1])
    for y in (13, 15, 17):
        for x in range(int(8 + ox + lean), int(17 + ox + lean)):
            if (x, y) in cage and (x, y) not in {p for p in cage if p not in erode(cage, 1)}:
                cv.p(x, y, dark if abs(x - (12 + ox + lean)) > 0 else BONE[2])
    for y in range(11, 18):
        cv.p(12 + ox + lean, y, BONE[4])
    paint(cv, arm, BONE, 3, 0, hi=False)
    cv.p(int(hand[0]) - 1, int(hand[1]) + 1, col("wood", 2)); cv.p(int(hand[0]), int(hand[1]) + 1, col("gold", 3))
    cv.p(int(hand[0]) + 1, int(hand[1]) + 1, col("wood", 2))
    cv.p(int(hand[0]), int(hand[1]), BONE[4])
    # skull
    sx = 12.5 + ox + lean
    skull = ell(sx, 5.8, 5.2, 4.4)
    jaw = rectm(int(sx) - 3, 9, int(sx) + 3, 10)
    paint(cv, skull | jaw, BONE, 4, 1, edge=BONE[1])
    cv.r(int(sx) - 4, 5, int(sx) - 2, 7, dark)
    cv.r(int(sx) + 1, 5, int(sx) + 3, 7, dark)
    cv.p(int(sx) - 3, 6, col("fire", 4)); cv.p(int(sx) + 2, 6, col("fire", 4))
    cv.p(int(sx) - 3, 5, col("fire", 3)) if f == "w" else None
    cv.p(int(sx) - 1, 8, dark); cv.p(int(sx), 8, dark)
    for x in range(int(sx) - 3, int(sx) + 4):
        cv.p(x, 10, dark if (x - int(sx)) % 2 else BONE[4])
    cv.outline(OL)
    return cv


def skel():
    c = [skel_frame(f) for f in "abwh"]
    c[3].tint(.75)
    return c


ENEMIES = {"JELLY": jelly, "SCORP": scorp, "BATTY": bat, "COBRA": cobra, "JACKAL": jackal, "WISP": wisp, "SKEL": skel}
SMALL_ORDER = ["JELLY", "SCORP", "BATTY", "COBRA", "JACKAL", "WISP", "SKEL"]


def small_row(name):
    return mirror_row(ENEMIES[name]())
