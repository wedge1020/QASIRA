"""Big enemies (40x40 cells, facing LEFT): BANDIT, MUMMY, GOLEM. Frames: A, B (idle), W (attack), H (hurt)."""
import math
from pixlib import *


def part(cv, m, rmp, base, band=2, edge=None, hi=True, deep=False):
    paint(cv, m, rmp, base, band, edge=edge, hi=hi, deep=deep)


def dot(cv, x, y, c):
    cv.p(int(x), int(y), c)


# =============================================================================== BANDIT
def bandit_frame(f):
    cv = Cv(40, 40)
    E = col("void", 1)
    up = 1 if f == "b" else 0                       # breathing
    lean = {"a": 0, "b": 0, "w": -4, "h": 3, "s": 0, "z": 1}[f]     # upper body x shift
    dy = up + (1 if f == "w" else 0) + (10 if f in "sz" else 0)     # s, z: beaten, sitting down
    tr = "indigo"
    # --- legs (baggy trousers) and boots
    for (hx, kx, ax, foot, sh) in () if f in "sz" else ((16, 14, 12.5 + lean * .3, 12, 2), (24, 26.5, 27.5 - lean * .3, 28, 3)):
        leg = thick([(hx + lean * .4, 26), (kx, 31), (ax, 35.5)], 4.8, 3.2)
        part(cv, leg, tr, sh, 2, edge=E)
        cv.r(int(ax) - 3, 33, int(ax) + 3, 33, col("indigo", 4))      # cuff
    for (bx, by) in () if f in "sz" else ((11.5 + lean * .3, 37), (28.5 - lean * .3, 37)):
        boot = ell(bx, by, 4.4, 2.6)
        part(cv, boot, "wood", 2, 1, edge=E)
        cv.r(int(bx) - 3, int(by) - 1, int(bx) + 1, int(by) - 1, col("wood", 4))
    # --- hips and sash
    hips = ell(20 + lean * .5, 33 if f in "sz" else 25, 8.6, 5)
    part(cv, hips, tr, 2, 2, edge=E)
    sash = ell(20 + lean * .5, 24.5 + dy, 9, 2.8)
    part(cv, sash, "red", 3, 1, edge=col("red", 0))
    if f not in "sz":
        tail = thick([(25 + lean * .5, 25), (27 + lean * .5, 30), (26 + lean * .5, 33)], 1.6, 1.1)
        part(cv, tail, "red", 3, 1, edge=col("red", 0))
    # --- far arm (right) at the belt
    farm = thick([(27 + lean, 16 + dy), (31 + lean * .6, 21 + dy), (28 + lean * .5, 25 + dy)], 2.6, 2.2)
    part(cv, farm, "plaster", 3, 1, edge=E)
    part(cv, ell(27.6 + lean * .5, 26 + dy, 2.4, 2.2), "skin", 3, 1, edge=E)
    # --- torso: shirt + vest
    tor = ell(20 + lean * .7, 17.8 + dy, 8.8, 8.4)
    part(cv, tor, "red", 2, 2, edge=E)
    shirt = polym([(17 + lean * .7, 11.5 + dy), (23 + lean * .7, 11.5 + dy), (21.5 + lean * .7, 23 + dy), (18.5 + lean * .7, 23 + dy)])
    part(cv, shirt, "plaster", 4, 1, edge=col("plaster", 1))
    cv.r(int(18 + lean * .7), int(14 + dy), int(21 + lean * .7), int(14 + dy), col("plaster", 2))
    dot(cv, 16 + lean * .7, 15 + dy, col("gold", 4)); dot(cv, 16 + lean * .7, 19 + dy, col("gold", 3))   # vest studs
    belt = rectm(int(12 + lean * .5), int(22 + dy), int(28 + lean * .5), int(23 + dy))
    part(cv, belt & tor | belt, "wood", 1, 0, hi=False)
    cv.r(int(18 + lean * .5), int(21 + dy), int(21 + lean * .5), int(24 + dy), col("gold", 3))
    cv.r(int(19 + lean * .5), int(22 + dy), int(20 + lean * .5), int(23 + dy), col("gold", 5))
    # --- head: scarf, eyes, mask
    hx, hy = 20 + lean, 8.4 + dy * 1
    if f == "h":
        hy += 1
    head = ell(hx, hy, 6.2, 5.8)
    part(cv, head, "skin", 3, 1, edge=E)
    scarf = {p for p in ell(hx, hy - .6, 6.6, 5.8) if p[1] <= hy - 1.4}
    scarf |= thick([(hx - 6, hy - 1), (hx + 6, hy - 1)], 1.3)
    part(cv, scarf, "red", 3, 1, edge=col("red", 0))
    ktail = thick([(hx + 5, hy - 3), (hx + 10, hy - 1), (hx + 12, hy + 4)], 1.6, 1.0)
    part(cv, ktail, "red", 3, 1, edge=col("red", 0))
    ktail2 = thick([(hx + 5, hy - 3), (hx + 11, hy - 4), (hx + 14, hy - 1)], 1.3, 0.8)
    part(cv, ktail2, "red", 2, 1, edge=col("red", 0))
    mask = {p for p in ell(hx, hy + .4, 6.1, 5.3) if p[1] >= hy + 1.2}
    part(cv, mask, "void", 2, 1, edge=col("void", 0), hi=True)
    cv.r(int(hx) - 2, int(hy) + 2, int(hx) + 2, int(hy) + 2, col("void", 4))     # mask fold
    # eyes
    ey = int(hy) - 0
    dark = col("void", 0)
    cv.r(int(hx) - 5, ey, int(hx) - 2, ey, col("plaster", 5)); cv.r(int(hx) + 1, ey, int(hx) + 4, ey, col("plaster", 5))
    cv.r(int(hx) - 4, ey, int(hx) - 3, ey + 1, dark); cv.r(int(hx) + 1, ey, int(hx) + 2, ey + 1, dark)
    cv.r(int(hx) - 5, ey - 2, int(hx) - 2, ey - 2, dark); cv.p(int(hx) - 2, ey - 1, dark)
    cv.r(int(hx) + 1, ey - 2, int(hx) + 5, ey - 2, dark); cv.p(int(hx) + 1, ey - 1, dark)
    cv.p(int(hx) - 6, ey + 1, col("gold", 4)); cv.p(int(hx) - 6, ey + 2, col("gold", 3))
    if f in "sz":                                   # legs out, arms hanging, the scimitar on the ground, stars
        dy -= 1
        for d in (-1, 1):
            cv.r(int(hx) + (-5 if d < 0 else 1), ey, int(hx) + (-2 if d < 0 else 4), ey + 1, col("skin", 3))
            cv.r(int(hx) + (-5 if d < 0 else 1), ey + 1, int(hx) + (-2 if d < 0 else 4), ey + 1, dark)
            leg = thick([(20 + d * 5, 33), (20 + d * 10, 34.5), (20 + d * 12, 35)], 4.4, 3.2)
            part(cv, leg, tr, 2 if d < 0 else 3, 2, edge=E)
            boot = ell(20 + d * 14.5, 34.5, 2.8, 4)
            part(cv, boot, "wood", 2, 1, edge=E)
        arm = thick([(14, 17 + dy), (10, 22 + dy), (11, 25 + dy)], 3.0, 2.4)
        part(cv, arm, "plaster", 3, 1, edge=E)
        part(cv, ell(11, 25.5 + dy, 2.6, 2.3), "skin", 3, 1, edge=E)
        cv.outline(OL)
        for k in range(3):
            a = k * 2.1 + (1.05 if f == "z" else 0)
            x, y = int(hx + math.cos(a) * 10), int(hy - 8 + math.sin(a) * 2.5)
            cv.r(x - 1, y, x + 1, y, col("gold", 4)); cv.r(x, y - 1, x, y + 1, col("gold", 4)); cv.p(x, y, col("gold", 5))
        return cv
    # --- near arm + scimitar
    if f == "w":
        sh, el, hand = (14 + lean * .6, 16 + dy), (8, 20 + dy), (4, 24 + dy)
        blade = bez(hand, (-3, 26), (3, 36), 26)
    elif f == "h":
        sh, el, hand = (14 + lean * .6, 16 + dy), (11, 21 + dy), (11, 17 + dy)
        blade = bez(hand, (3, 8), (10, 1), 26)
    else:
        sh, el, hand = (14 + lean * .6, 16 + dy), (9, 21 + dy), (8 + up * 1, 15 + dy)
        blade = bez(hand, (-1, 8 + up), (7 + up * 2, 0.5), 26)
    # blade first (behind the hand)
    bl = set()
    n = len(blade)
    for i, (x, y) in enumerate(blade):
        r = (1.9 - 0.9 * (i / (n - 1))) * (1 if i > 1 else .6) if i > 3 else 1.2
        bl |= ell(x, y, r, r)
    part(cv, bl, "stone", 4, 1, edge=col("stone", 1))
    for (x, y) in blade[4:-2:3]:
        dot(cv, x - 1, y, col("stone", 5))
    # crossguard
    gx, gy = hand
    cv.r(int(gx) - 3, int(gy) - 2, int(gx) + 3, int(gy) - 2, col("gold", 3))
    cv.r(int(gx) - 3, int(gy) - 3, int(gx) - 3, int(gy) - 3, col("gold", 5))
    arm = thick([sh, el, hand], 3.2, 2.5)
    part(cv, arm, "plaster", 3, 1, edge=E)
    cv.r(int(el[0]) - 3, int(el[1]) - 1, int(el[0]) + 3, int(el[1]) - 1, col("gold", 3)) if False else None
    part(cv, ell(hand[0], hand[1] + .5, 2.8, 2.6), "skin", 3, 1, edge=E)
    cv.outline(OL)
    return cv


def bandit():
    c = [bandit_frame(f) for f in "abwh"]
    c[3].tint(.72, col("void", 1))
    return c


# =============================================================================== MUMMY
def wraps(cv, m, c0, c1, k=6, a=1):
    """Diagonal bandage bands on an already painted mask."""
    inner = erode(m, 1)
    for (x, y) in inner:
        if (x * a + y * 2) % k == 0:
            cv.p(x, y, c1)
        elif (x * a + y * 2) % k == 1:
            cv.p(x, y, c0)


def mummy_frame(f):
    cv = Cv(40, 40)
    E = col("plaster", 0)
    lean = {"a": 0, "b": 0, "w": -2, "h": 3}[f]
    dy = 1 if f == "b" else 0
    BAND = [col("plaster", 1), col("plaster", 2), col("plaster", 3), col("plaster", 4), col("plaster", 5), col("plaster", 5)]
    # legs
    for (x0, x1, fx, k) in ((17 + lean * .3, 16, 14.5 + lean * .2, 3), (23 + lean * .3, 24.5, 26 - lean * .2, 2)):
        leg = thick([(x0, 28), (x1, 33), (fx + 1.5, 36)], 4.4, 3.4)
        part(cv, leg, "plaster", k, 1, edge=E)
        wraps(cv, leg, col("plaster", 3), col("plaster", 1), 6, 1)
    for fx in (14 + lean * .2, 26.5 - lean * .2):
        foot = ell(fx, 37.2, 4.4, 2.2)
        part(cv, foot, "plaster", 3, 1, edge=E)
    # far arm
    far = thick([(27 + lean, 17 + dy), (24 + lean * .8, 23 + dy), (16 + lean * .5, 22 + dy)], 2.8, 2.4)
    part(cv, far, "plaster", 2, 1, edge=E)
    wraps(cv, far, col("plaster", 2), col("plaster", 1), 5, 1)
    # torso
    waist = ell(20 + lean * .5, 28, 6.6, 4)
    part(cv, waist, "plaster", 3, 1, edge=E)
    wraps(cv, waist, col("plaster", 3), col("plaster", 1), 6, -1)
    tor = ell(20 + lean * .7, 19.5 + dy, 8.2, 9.2)
    part(cv, tor, "plaster", 4, 2, edge=E)
    wraps(cv, tor, col("plaster", 3), col("plaster", 2), 7, 1)
    # usekh collar
    collar = thick(bez((12.2 + lean * .7, 14.5 + dy), (20 + lean * .7, 28 + dy), (27.8 + lean * .7, 14.5 + dy), 14), 1.7)
    part(cv, collar, "gold", 3, 1, edge=col("gold", 1))
    for i, (x, y) in enumerate(bez((13.5 + lean * .7, 16.5 + dy), (20 + lean * .7, 26 + dy), (26.5 + lean * .7, 16.5 + dy), 8)):
        if i % 2 == 0:
            dot(cv, x, y, col("teal", 4))
        else:
            dot(cv, x, y, col("red", 4))
    dot(cv, 20 + lean * .7, 24 + dy, col("teal", 5))
    # gold belt
    cv.r(int(14 + lean * .5), 26 + dy, int(26 + lean * .5), 27 + dy, col("gold", 3))
    cv.r(int(14 + lean * .5), 27 + dy, int(26 + lean * .5), 27 + dy, col("gold", 2))
    # head
    hx, hy = 20 + lean, 10 + dy + (1 if f == "h" else 0)
    head = ell(hx, hy + .5, 5.6, 6)
    part(cv, head, "plaster", 4, 1, edge=E)
    wraps(cv, head, col("plaster", 3), col("plaster", 2), 5, -1)
    # nemes headdress
    lap = polym([(hx - 7, hy - 3), (hx - 4.5, hy - 5.5), (hx - 3.5, hy + 4), (hx - 4, hy + 9), (hx - 9.5, hy + 9), (hx - 9.5, hy)])
    lap2 = polym([(hx + 7, hy - 3), (hx + 4.5, hy - 5.5), (hx + 3.5, hy + 4), (hx + 4, hy + 9), (hx + 9.5, hy + 9), (hx + 9.5, hy)])
    for lp in (lap, lap2):
        part(cv, lp, "gold", 3, 1, edge=col("gold", 1))
        for (x, y) in erode(lp, 1):
            if y % 3 == 0:
                cv.p(x, y, col("teal", 3) if (y // 3) % 2 else col("gold", 1))
    cap = {p for p in ell(hx, hy - 1.6, 7.4, 5.6) if p[1] <= hy - 1}
    part(cv, cap, "gold", 3, 1, edge=col("gold", 1))
    cv.r(int(hx) - 6, int(hy) - 1, int(hx) + 6, int(hy) - 1, col("gold", 1))
    # uraeus
    cv.r(int(hx) - 1, int(hy) - 5, int(hx), int(hy) - 2, col("gold", 5))
    cv.p(int(hx) - 1, int(hy) - 6, col("red", 4)); cv.p(int(hx), int(hy) - 6, col("red", 3))
    # face
    ey = int(hy) + 1
    cv.r(int(hx) - 4, ey - 1, int(hx) + 3, ey + 2, col("void", 0))
    cv.r(int(hx) - 3, ey, int(hx) - 2, ey + 1, col("teal", 5)); cv.r(int(hx) + 1, ey, int(hx) + 2, ey + 1, col("teal", 5))
    cv.p(int(hx) - 3, ey, col("plaster", 5)); cv.p(int(hx) + 1, ey, col("plaster", 5))
    cv.r(int(hx) - 2, int(hy) + 5, int(hx) + 1, int(hy) + 5, col("void", 0))
    cv.r(int(hx) - 2, int(hy) + 6, int(hx) + 1, int(hy) + 7, col("plaster", 2))
    # false beard
    beard = rectm(int(hx) - 1, int(hy) + 6, int(hx), int(hy) + 11)
    part(cv, beard, "gold", 3, 0, edge=col("gold", 1))
    for y in range(int(hy) + 7, int(hy) + 11, 2):
        cv.r(int(hx) - 1, y, int(hx), y, col("teal", 3))
    # near arm reaching forward
    if f == "w":
        pts = [(13 + lean * .5, 17 + dy), (6, 11 + dy), (2, 4 + dy)]
    elif f == "h":
        pts = [(13 + lean * .5, 17 + dy), (11, 24 + dy), (14, 27 + dy)]
    else:
        pts = [(13 + lean * .5, 17 + dy), (7, 21 + dy), (2.5, 17 + dy - (1 if f == "b" else 0))]
    arm = thick(pts, 3.1, 2.6)
    part(cv, arm, "plaster", 4, 1, edge=E)
    wraps(cv, arm, col("plaster", 3), col("plaster", 1), 5, 1)
    hand = ell(pts[-1][0], pts[-1][1], 3.0, 3.0)
    part(cv, hand, "plaster", 3, 1, edge=E)
    wraps(cv, hand, col("plaster", 3), col("plaster", 1), 4, 1)
    cv.r(int(pts[1][0]) - 2, int(pts[1][1]) - 1, int(pts[1][0]) + 2, int(pts[1][1]), col("gold", 3))
    # fingers
    for k in (-1, 0, 1):
        dot(cv, pts[-1][0] - 2.5 + (0 if f != "w" else 0), pts[-1][1] + k * 1.5, col("plaster", 3))
    # tatters
    for (sx, sy, ex, ey_) in ((pts[1][0] + 1, pts[1][1] + 2, pts[1][0] + 3, pts[1][1] + 8), (24 + lean * .6, 31, 28 + lean * .5, 37), (15 + lean * .5, 33, 11 + lean * .5, 38)):
        part(cv, thick([(sx, sy), ((sx + ex) / 2 + 1, (sy + ey_) / 2), (ex, ey_)], 1.2, .7), "plaster", 3, 1, edge=E)
    cv.outline(OL)
    return cv


def mummy():
    c = [mummy_frame(f) for f in "abwh"]
    c[3].tint(.7, col("plaster", 0))
    return c


# =============================================================================== GOLEM
def golem_frame(f):
    cv = Cv(40, 40)
    E = col("sand", 0)
    S = "sand"
    lean = {"a": 0, "b": 0, "w": 0, "h": 3}[f]
    dy = 1 if f == "b" else (3 if f == "w" else 0)
    up = f == "w"
    # legs and feet
    for (x0, fx) in ((15.5, 15), (24.5, 25)):
        leg = polym([(x0 - 4.5 + lean * .3, 27), (x0 + 4.5 + lean * .3, 27), (fx + 4.8, 36), (fx - 4.8, 36)])
        part(cv, leg, S, 2, 2, edge=E)
        foot = ell(fx - .5, 37.2, 6, 2.4)
        part(cv, foot, S, 3, 1, edge=E)
        cv.r(int(fx) - 3, 31, int(fx) + 3, 31, col("sand", 1))
    waist = ell(20 + lean * .5, 27.5, 8, 3.6)
    part(cv, waist, S, 2, 2, edge=E)
    # far arm (behind torso) - right
    if up:
        farm = thick([(32 + lean, 16 + dy), (35, 9), (34, 3)], 3.8, 3.4)
    else:
        farm = thick([(32 + lean, 17 + dy), (34, 23 + dy), (33.5 + lean * .6, 28 + dy)], 4.0, 3.6)
    part(cv, farm, S, 2, 2, edge=E)
    # torso
    tor = ell(20 + lean * .7, 20 + dy, 11.2, 9.6)
    part(cv, tor, S, 3, 2, edge=E, deep=True)
    for (x, y) in erode(tor, 2):                     # strata
        if y % 5 == 0 and (x + y) % 9 not in (0, 1, 2):
            cv.p(x, y, col("sand", 2))
    # cracks
    for pts in ([(15, 14 + dy), (13, 17 + dy), (14, 21 + dy)], [(26, 25 + dy), (29, 22 + dy), (28, 18 + dy)], [(18, 28), (17, 30)]):
        for (a, b) in zip(pts[:-1], pts[1:]):
            n = max(abs(b[0] - a[0]), abs(b[1] - a[1]))
            for i in range(int(n) + 1):
                t = i / max(n, 1)
                cv.p(int(a[0] + (b[0] - a[0]) * t + lean * .7), int(a[1] + (b[1] - a[1]) * t), col("sand", 0))
    # core
    ccx, ccy = 20 + lean * .7, 20.5 + dy
    big = 1 if f in ("w", "b") else 0
    rim = ell(ccx, ccy, 5.8 + big * .6, 5.8 + big * .6)
    part(cv, rim, "stone", 1, 0, hi=False)
    layers(cv, ell(ccx, ccy, 4.6 + big * .6, 4.6 + big * .6), [col("fire", 1), col("fire", 2), col("fire", 3), col("fire", 4), col("fire", 5)], step=1, dy=0)
    for k in range(8):                                # radiating lines around the core
        import math
        a = k * math.pi / 4 + 0.3
        for r in (6.6, 7.4):
            dot(cv, ccx + math.cos(a) * (r + big), ccy + math.sin(a) * (r + big), col("fire", 3 if r < 7 else 2))
    # shoulders
    for (sx, k) in ((8.5 + lean * .6, 0), (31.5 + lean * .8, 1)):
        sy = 15 + dy - (4 if (up and k == 0) else 0)
        part(cv, ell(sx, sy, 6.4, 5.8), S, 3, 2, edge=E, deep=True)
    # head
    hx, hy = 20 + lean, 9 + dy
    head = ell(hx, hy, 5.8, 5.0)
    part(cv, head, S, 3, 1, edge=E)
    cv.r(int(hx) - 4, int(hy) - 1, int(hx) + 4, int(hy) - 1, col("sand", 0))           # brow ridge
    cv.r(int(hx) - 4, int(hy), int(hx) + 4, int(hy) + 1, col("void", 0))
    cv.r(int(hx) - 3, int(hy), int(hx) + 3, int(hy), col("fire", 4))
    cv.r(int(hx) - 2, int(hy), int(hx) + 2, int(hy), col("fire", 5))
    cv.r(int(hx) - 3, int(hy) + 3, int(hx) + 3, int(hy) + 3, col("sand", 1))
    for x in range(int(hx) - 3, int(hx) + 4, 2):
        cv.p(x, int(hy) + 3, col("sand", 0))
    # near arm
    if up:
        arm = thick([(8.5 + lean, 16 + dy), (5, 9), (6, 3)], 3.8, 3.4)
        fist = ell(6, 3.5, 5.0, 4.6)
    elif f == "h":
        arm = thick([(8.5 + lean * .6, 17 + dy), (8, 23 + dy), (9, 28 + dy)], 4.0, 3.6)
        fist = ell(9, 31 + dy, 5.0, 4.6)
    else:
        arm = thick([(8.5 + lean * .6, 17 + dy), (6.5, 23 + dy), (6, 28 + dy)], 4.0, 3.6)
        fist = ell(6, 31.5 + dy, 5.2, 4.8)
    part(cv, arm, S, 3, 2, edge=E)
    part(cv, fist, S, 4, 2, edge=E, deep=True)
    fx, fy = fist and (min(p[0] for p in fist), 0)
    for p in sorted(fist)[:0]:
        pass
    ys = [p[1] for p in fist]; xs = [p[0] for p in fist]
    for k in (1, 2):                                   # knuckle lines
        cv.r(min(xs) + 1, min(ys) + 3 + k, min(xs) + 3, min(ys) + 3 + k, col("sand", 1))
    if up:   # far fist
        part(cv, ell(34, 3.5, 5.0, 4.6), S, 3, 2, edge=E, deep=True)
    elif f != "h":
        part(cv, ell(33.5 + lean * .6, 31.5 + dy, 5.0, 4.6), S, 3, 2, edge=E, deep=True)
    else:
        part(cv, ell(33.5 + lean * .6, 31.5 + dy, 5.0, 4.6), S, 3, 2, edge=E, deep=True)
    cv.outline(OL)
    return cv


def golem():
    c = [golem_frame(f) for f in "abwh"]
    c[3].tint(.7, col("sand", 0))
    return c


BIG = {"BANDIT": bandit, "MUMMY": mummy, "GOLEM": golem}
BIG_ORDER = ["BANDIT", "MUMMY", "GOLEM"]


def big_row(name):
    return BIG[name]()
