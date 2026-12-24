"""SHADE, the Lamp-Eater: 80x80 cells (idle A, idle B, attack, hurt)."""
import math
from pixlib import *

SMOKE = [col("void", 0), col("void", 1), col("void", 2), col("indigo", 2), col("indigo", 3), col("indigo", 4)]
FLAME = [col("indigo", 0), col("indigo", 1), col("indigo", 2), col("indigo", 3), col("indigo", 4), col("ice", 4)]
FIRE = [col("fire", i) for i in range(6)]
E = col("void", 0)


def blob(cv, m, base=2, band=2, deep=True, edge=None):
    paint(cv, m, SMOKE, base, band, edge=edge, deep=deep)


def flames(cv, items, ph):
    """Indigo flame tongues behind the body."""
    for (cx, by, h, w, sw, p0, lean) in items:
        m = flame_mask(cx, by, h, w, sway=sw, phase=ph + p0, lean=lean)
        layers(cv, m, [col("indigo", 1), col("indigo", 2), col("indigo", 3), col("indigo", 4), col("ice", 3)], step=2, dy=2)
    return cv


def boss_frame(f):
    cv = Cv(80, 80)
    ph = {"a": 0.0, "b": math.pi * .9, "w": 1.6, "h": 0.4}[f]
    atk = f == "w"
    hdy = 2 if atk else (1 if f == "b" else 0)
    lean = 3 if f == "h" else 0
    # ---------------------------------------------------------- aura flames (behind everything)
    fl = [(11 + lean, 44, 24, 11, 2.2, 0.0, -5), (69 + lean, 44, 24, 11, 2.2, 2.0, 5),
          (22 + lean, 34, 32, 12, 2.6, 1.0, -4), (58 + lean, 34, 32, 12, 2.6, 3.0, 4),
          (30 + lean, 24 + hdy, 28, 10, 2.4, .5, -4), (50 + lean, 24 + hdy, 28, 10, 2.4, 2.5, 4),
          (40 + lean, 22 + hdy, 30, 13, 2.0, 1.7, 0)]
    if atk:
        fl = [(x, y - 2, h + 5, w, s, p, l) for (x, y, h, w, s, p, l) in fl]
    flames(cv, fl, ph)
    # ---------------------------------------------------------- smoke tail
    tail = set()
    n = 30
    prev = None
    for i in range(n + 1):
        t = i / n
        x = 40 + lean * (1 - t) + 10 * math.sin(ph + t * 4.6) * t
        y = 46 + 32 * t
        r = 11.5 * (1 - t) ** 1.15 + 1.2
        tail |= ell(x, y, r, r * .95)
        if i % 3 == 0:
            side = 1 if (i // 3) % 2 else -1
            tail |= ell(x + side * r * .85, y + 1, r * .45, r * .45)
    blob(cv, tail, 2, 3, deep=True)
    for (x, y) in sorted(tail):                      # inner smoke curls
        pass
    # smoke swirl accents
    for k in range(5):
        t = .25 + k * .15
        x = 40 + lean * (1 - t) + 10 * math.sin(ph + t * 4.6) * t
        y = 46 + 32 * t
        for dx in range(-2, 3):
            cv.p(int(x) + dx - 3, int(y) + abs(dx) // 2, col("indigo", 3 if k % 2 else 2))
    # ---------------------------------------------------------- torso
    tor = ell(40 + lean, 33, 15.5, 11.5) | ell(40 + lean * .8, 44, 9.5, 8)
    blob(cv, tor, 2, 3)
    # shoulders
    for sx in (24, 56):
        blob(cv, ell(sx + lean, 28 + (hdy if False else 0), 8.5, 7), 2, 3)
    # pectoral and abdominal lines
    for k, sx in enumerate((-1, 1)):
        for i in range(8):
            cv.p(int(40 + lean + sx * (3 + i * 1.3)), int(30 + 1.5 * math.sin(i / 7 * 2.4)) + 3 - (i // 6), col("indigo", 2))
    for y in (41, 44, 47):
        cv.r(int(37 + lean * .8), y, int(43 + lean * .8), y, col("void", 1))
    # ---------------------------------------------------------- arms
    if atk:
        arms = [([(26 + lean, 30), (17, 22), (15, 9)], (15, 9)), ([(54 + lean, 30), (63, 22), (65, 9)], (65, 9))]
    elif f == "b":
        arms = [([(26 + lean, 31), (14, 31), (8, 20)], (8, 20)), ([(54 + lean, 31), (66, 31), (72, 20)], (72, 20))]
    elif f == "h":
        arms = [([(26 + lean, 31), (17, 36), (13, 44)], (13, 44)), ([(54 + lean, 31), (65, 28), (68, 20)], (68, 20))]
    else:
        arms = [([(26 + lean, 31), (14, 33), (9, 23)], (9, 23)), ([(54 + lean, 31), (66, 33), (71, 23)], (71, 23))]
    for pts, hand in arms:
        blob(cv, thick(pts, 6.0, 3.6), 2, 2)
        # forearm rim accents
        hx, hy = hand
        fing = set()
        for k, a in enumerate((-.9, -.3, .3, .9)):
            ang = -math.pi / 2 + a * (1.0 if hand[0] < 40 else 1.0)
            ln = 7 if k in (1, 2) else 5.5
            fing |= thick([(hx, hy), (hx + math.cos(ang) * ln, hy + math.sin(ang) * ln)], 1.5, .5)
        blob(cv, ell(hx, hy + 1, 4.6, 4.4), 2, 2)
        paint(cv, fing, SMOKE, 3, 0, hi=False)
        for k, a in enumerate((-.9, -.3, .3, .9)):
            ang = -math.pi / 2 + a
            ln = 7 if k in (1, 2) else 5.5
            cv.p(int(hx + math.cos(ang) * ln), int(hy + math.sin(ang) * ln), col("fire", 3))
        if atk:                                       # orb of indigo fire in each hand
            for (rr, cc) in ((5.5, FLAME[2]), (4.3, FLAME[3]), (3.0, FLAME[4]), (1.6, FLAME[5])):
                for p in ell(hx, hy - 4, rr, rr):
                    cv.p(p[0], p[1], cc)
    # ---------------------------------------------------------- head
    hx, hy = 40 + lean, 18 + hdy
    # horns
    for sgn in (-1, 1):
        base = (hx + sgn * 7, hy - 5)
        mid = (hx + sgn * 8, hy - 20)
        tip = (hx + sgn * 21 + (sgn * 1 if atk else 0), hy - 16)
        pts = bez(base, mid, tip, 16)
        horn = set()
        for i, (x, y) in enumerate(pts):
            r = 3.4 * (1 - i / 16) ** .8 + .7
            horn |= ell(x, y, r, r)
        paint(cv, horn, "stone", 3, 1, deep=True)
        # ember-lit tip
        for (x, y) in pts[-4:]:
            cv.p(int(x), int(y), col("fire", 3))
        cv.p(int(pts[-1][0]), int(pts[-1][1]), col("fire", 5))
        # ridges
        for (x, y) in pts[2:-4:3]:
            cv.p(int(x) - sgn, int(y) + 1, col("stone", 1))
    head = ell(hx, hy, 8.2, 9.2)
    jaw = ell(hx, hy + 5, 6.2, 5.4)
    blob(cv, head | jaw, 2, 2)
    # brow and cheek definition
    cv.r(int(hx) - 7, int(hy) - 2, int(hx) - 2, int(hy) - 2, col("void", 0))
    cv.r(int(hx) + 1, int(hy) - 2, int(hx) + 6, int(hy) - 2, col("void", 0))
    cv.p(int(hx) - 2, int(hy) - 1, col("void", 0)); cv.p(int(hx) + 1, int(hy) - 1, col("void", 0))
    cv.r(int(hx) - 6, int(hy) - 3, int(hx) - 3, int(hy) - 3, col("indigo", 3))
    # eyes: angry glowing slits, white-hot core
    ey = int(hy)
    hxi = int(hx)
    left_eye = [(-8, -2, 3), (-7, -2, 3), (-8, -1, 4), (-7, -1, 4), (-6, -1, 5), (-5, -1, 5), (-4, -1, 4),
                (-6, 0, 4), (-5, 0, 5), (-4, 0, 5), (-3, 0, 4), (-2, 0, 3), (-4, 1, 3), (-3, 1, 3)]
    if f == "h":
        left_eye = [(-8, -1, 3), (-7, 0, 4), (-6, 1, 4), (-5, 0, 4), (-4, -1, 4), (-3, 0, 3)]
    for (dx, dy_, ci) in left_eye:
        cv.p(hxi + dx, ey + dy_, col("fire", ci))
        cv.p(2 * hxi - 1 - (hxi + dx) + (0 if f != "h" else 0), ey + dy_, col("fire", ci))
    # glow edge around the eyes
    for sgn in (-1, 1):
        for (dx, dy_, ci) in left_eye[:2] + left_eye[-3:]:
            xx = hxi + dx if sgn < 0 else 2 * hxi - 1 - (hxi + dx)
            for ox, oy in ((0, -1), (-1, 0)):
                if not cv.g(xx + ox, ey + dy_ + oy)[3] or cv.g(xx + ox, ey + dy_ + oy) in (SMOKE[2], SMOKE[1]):
                    pass
    # cheekbone rims
    for (dx, dy_) in ((-7, 3), (-6, 4), (-5, 5)):
        cv.p(hxi + dx, ey + dy_, col("indigo", 3)); cv.p(2 * hxi - 1 - (hxi + dx), ey + dy_, col("indigo", 2))
    # mouth
    my = int(hy) + 7
    if atk:
        cv.r(int(hx) - 4, my - 1, int(hx) + 3, my + 3, col("void", 0))
        cv.r(int(hx) - 3, my, int(hx) + 2, my + 2, col("fire", 4))
        cv.r(int(hx) - 2, my + 1, int(hx) + 1, my + 2, col("fire", 5))
        for x in (int(hx) - 3, int(hx) - 1, int(hx) + 1):
            cv.p(x, my, col("plaster", 5)); cv.p(x, my + 1, col("plaster", 5))
    else:
        for i, x in enumerate(range(int(hx) - 5, int(hx) + 5)):
            cv.p(x, my + (1 if i % 2 else 0), col("fire", 4) if 2 <= i <= 7 else col("fire", 3))
        for x in (int(hx) - 4, int(hx) - 1, int(hx) + 1, int(hx) + 3):
            cv.p(x, my - 1, col("plaster", 5))
        cv.p(int(hx) - 2, my + 2, col("plaster", 5)); cv.p(int(hx) + 2, my + 2, col("plaster", 5))
    # ---------------------------------------------------------- the stolen ember (chest)
    cx, cy = 40 + lean, 35
    rad = {"a": 6.0, "b": 7.0, "w": 8.2, "h": 5.2}[f]
    cage = ell(cx, cy, rad + 2.6, rad + 2.6)
    for p in cage:
        if cv.g(*p)[3]:
            cv.p(p[0], p[1], col("void", 0))
    for ring, color in ((rad, FIRE[1]), (rad * .82, FIRE[2]), (rad * .6, FIRE[3]), (rad * .42, FIRE[4]), (rad * .22, FIRE[5])):
        for p in ell(cx, cy, ring, ring):
            cv.p(p[0], p[1], color)
    # glow halo (dithered) and cage bars
    for (x, y) in ell(cx, cy, rad + 3.4, rad + 3.4) - ell(cx, cy, rad + 1.6, rad + 1.6):
        if (x + y) % 2 == 0 and cv.g(x, y)[3]:
            cv.p(x, y, col("fire", 0))
    for dx in (-1, 1):
        pts = bez((cx + dx * 2, cy - rad - 2), (cx + dx * (rad + 3), cy), (cx + dx * 2, cy + rad + 2), 12)
        for (x, y) in pts:
            cv.p(int(x), int(y), col("void", 0))
    # ember sparks drifting up
    for (dx, dy_) in ((-4, -12), (3, -15), (-8, -9), (7, -10)):
        sy = dy_ - (3 if f == "b" else 0)
        cv.p(int(cx + dx), int(cy + sy), col("fire", 4))
    # ---------------------------------------------------------- smoke wisps floating around
    wisps = {"a": [(10, 58), (68, 52), (16, 70), (62, 66)], "b": [(8, 54), (71, 56), (13, 66), (66, 70)],
             "w": [(9, 50), (70, 48), (14, 62), (65, 64)], "h": [(10, 58), (68, 52)]}[f]
    for k, (x, y) in enumerate(wisps):
        m = flame_mask(x, y, 9, 5, sway=1.5, phase=ph + k, lean=(-2 if x < 40 else 2))
        layers(cv, m, [col("indigo", 1), col("indigo", 3), col("indigo", 4), col("ice", 3)], step=1, dy=1)
    cv.outline(OL)
    return cv


def boss():
    c = [boss_frame(f) for f in "abwh"]
    c[3].tint(.6, col("void", 0))
    return c
