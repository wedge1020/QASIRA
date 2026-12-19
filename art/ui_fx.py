"""Effects (24x24 cells) for Embers of Qasira: SLASH, BOLT, FIRE, ICE, SPARK, HEAL, SMOKE, GUARDFX."""
import math
from pixlib import *


def A(c, a):
    return c[:3] + (a,)


def slash(i):
    cv = Cv(24, 24)
    c1, r1 = (5.0, 12.0), 15.5
    c2, r2 = (-0.5, 12.0), {0: 14.2, 1: 13.4, 2: 14.8}[i]
    lo, hi = {0: (-80, 5), 1: (-82, 82), 2: (-30, 84)}[i]
    for y in range(24):
        for x in range(24):
            px_, py_ = x + .5, y + .5
            d1 = math.hypot(px_ - c1[0], py_ - c1[1])
            d2 = math.hypot(px_ - c2[0], py_ - c2[1])
            if d1 <= r1 and d2 >= r2:
                ang = math.degrees(math.atan2(py_ - c1[1], px_ - c1[0]))
                if lo <= ang <= hi:
                    e = r1 - d1
                    w = d2 - r2
                    t = min(e, w * 1.0)
                    col_ = col("gold", 3) if t < 1.2 else col("gold", 4) if t < 2.6 else col("gold", 5)
                    if t >= 3.6:
                        col_ = (255, 255, 255, 255)
                    if i == 2 and (x + y) % 3 == 0 and t < 1.6:
                        continue
                    cv.p(x, y, col_)
    sp = {0: [(20, 4), (22, 11)], 1: [(21, 3), (22, 20), (4, 12)], 2: [(21, 21), (18, 22)]}[i]
    for (x, y) in sp:
        cv.p(x, y, (255, 255, 255, 255))
        cv.p(x - 1, y, col("gold", 5)); cv.p(x + 1, y, col("gold", 5)); cv.p(x, y - 1, col("gold", 5)); cv.p(x, y + 1, col("gold", 5))
    return cv


def bolt(i):
    cv = Cv(24, 24)
    r = 6.6 if i == 0 else 7.4
    cx, cy = 12, 12
    # trailing glow to the left
    tail = flame_mask(0, 0, 1, 1)
    for (rr, cc) in ((r + 3, A(col("indigo", 3), 120)), (r + 1.8, col("indigo", 3))):
        pass
    for p in ell(cx, cy, r + 2.2, r + 2.2) - ell(cx, cy, r + .6, r + .6):
        if (p[0] + p[1] + i) % 2 == 0:
            cv.p(p[0], p[1], col("indigo", 4))
    for (rr, cc) in ((r, col("indigo", 3)), (r * .84, col("ice", 3)), (r * .62, col("ice", 4)), (r * .38, col("ice", 5)), (r * .2, (255, 255, 255, 255))):
        for p in ell(cx, cy, rr, rr):
            cv.p(p[0], p[1], cc)
    cv.p(8, 8, (255, 255, 255, 255)); cv.p(9, 8, col("ice", 5))
    pos = [(3, 5), (20, 18), (19, 4), (4, 19)] if i == 0 else [(2, 12), (21, 8), (14, 21), (8, 2)]
    for (x, y) in pos:
        cv.p(x, y, (255, 255, 255, 255))
        cv.p(x + 1, y, col("ice", 4)); cv.p(x - 1, y, col("ice", 4)); cv.p(x, y + 1, col("ice", 4)); cv.p(x, y - 1, col("ice", 4))
    return cv


def fire(i):
    cv = Cv(24, 24)
    F = [col("fire", k) for k in range(6)]
    spec = {0: [(12, 21, 8, 7, 1, 0, 0)],
            1: [(12, 22, 16, 12, 2, .5, 0), (6, 22, 9, 6, 1.5, 1, -2), (18, 22, 9, 6, 1.5, 2, 2)],
            2: [(12, 23, 22, 14, 2.5, 1.2, 0), (5, 23, 13, 8, 2, 2, -2), (19, 23, 13, 8, 2, 3, 2), (12, 23, 12, 6, 1, 4, 0)],
            3: [(8, 22, 7, 4, 1.5, 0, -1), (16, 23, 9, 5, 1.5, 2, 1), (12, 20, 5, 3, 1, 1, 0)]}[i]
    for (cx, by, h, w, sw, ph, ln) in spec:
        m = flame_mask(cx, by, h, w, sway=sw, phase=ph, lean=ln)
        layers(cv, m, [F[1], F[2], F[3], F[4], F[5]], step=2 if i != 3 else 1, dy=1)
    sparks = {0: [], 1: [(3, 10), (21, 9)], 2: [(2, 8), (22, 6), (6, 2), (17, 1)], 3: [(3, 12), (20, 11), (7, 5), (16, 4), (12, 8), (22, 17)]}[i]
    for (x, y) in sparks:
        cv.p(x, y, F[4] if i < 3 else A(F[3], 200))
    if i == 3:
        for y in range(24):
            for x in range(24):
                c = cv.px[x, y]
                if c[3]:
                    cv.px[x, y] = A(c, 200 if (x + y) % 2 == 0 else 150)
    return cv


def crystal(cv, cx, base, h, w, glints=False):
    top = base - h
    L = polym([(cx - w / 2, base - h * .28), (cx - w / 2, base), (cx, base), (cx, top)])
    Rr = polym([(cx + w / 2, base - h * .28), (cx + w / 2, base), (cx, base), (cx, top)])
    for p in L:
        cv.p(p[0], p[1], col("ice", 4))
    for p in Rr:
        cv.p(p[0], p[1], col("ice", 3))
    for y in range(int(top), int(base)):
        cv.p(int(cx), y, col("ice", 5)) if y > top + 1 else None
    for p in erode(L, 1) if False else []:
        pass
    cv.p(int(cx - w / 2 + 1), int(base - h * .3), (255, 255, 255, 255))
    cv.p(int(cx - w / 2 + 1), int(base - h * .3) + 1, (255, 255, 255, 255))
    cv.r(int(cx - w / 2), int(base) - 1, int(cx + w / 2) - 1, int(base) - 1, col("ice", 2))
    cv.outline(col("ice", 0))


def ice(i):
    cv = Cv(24, 24)
    if i < 3:
        hs = {0: (6, 8, 6), 1: (11, 16, 11), 2: (14, 21, 14)}[i]
        for (cx, h, w) in ((6, hs[0], 5), (18, hs[2], 5), (12, hs[1], 6)):
            tmp = Cv(24, 24)
            crystal(tmp, cx, 22, h, w)
            cv.paste(tmp)
        if i == 2:
            for (x, y) in ((4, 4), (20, 6)):
                cv.p(x, y, (255, 255, 255, 255)); cv.p(x - 1, y, col("ice", 4)); cv.p(x + 1, y, col("ice", 4)); cv.p(x, y - 1, col("ice", 4)); cv.p(x, y + 1, col("ice", 4))
        if i == 0:
            for (x, y) in ((3, 21), (21, 21), (9, 20)):
                cv.p(x, y, col("ice", 5))
    else:
        shards = [(5, 6, -1), (18, 5, 1), (11, 2, 0), (3, 15, -1), (21, 14, 1), (9, 18, 0), (16, 19, 1), (12, 11, 0)]
        for (x, y, d) in shards:
            m = polym([(x, y - 2.2), (x + 1.6, y + 1.2), (x - 1.4, y + 1.4)]) if d >= 0 else polym([(x, y - 1.6), (x + 2.2, y + 1), (x - 1, y + 1.8)])
            for p in m:
                cv.p(p[0], p[1], col("ice", 4))
            cv.p(x, y, (255, 255, 255, 255))
        for (x, y) in ((8, 8), (15, 9), (6, 22), (19, 22)):
            cv.p(x, y, A(col("ice", 3), 160))
    return cv


def spark(i):
    cv = Cv(24, 24)
    paths = {0: [(12, 0), (9, 5), (14, 8), (8, 13), (13, 16), (10, 23)],
             1: [(14, 0), (10, 4), (15, 9), (11, 12), (16, 17), (12, 23)],
             2: [(8, 1), (13, 5), (9, 9), (14, 13), (10, 17), (15, 22)],
             3: [(12, 0), (15, 6), (10, 10), (13, 14), (9, 19), (12, 23)]}[i]
    br = {0: [(14, 8), (19, 11), (21, 16)], 1: [(11, 12), (5, 14), (3, 19)], 2: [(14, 13), (20, 12), (22, 7)], 3: [(10, 10), (5, 8), (3, 3)]}[i]
    def line(pts, w):
        m = set()
        for (a, b) in zip(pts[:-1], pts[1:]):
            n = int(max(abs(b[0] - a[0]), abs(b[1] - a[1]))) * 2
            for k in range(n + 1):
                t = k / n
                m.add((int(a[0] + (b[0] - a[0]) * t), int(a[1] + (b[1] - a[1]) * t)))
        return m
    core = line(paths, 1) | line(br, 1)
    glow = dilate(core, 1)
    for p in glow:
        cv.p(p[0], p[1], A(col("indigo", 4), 180))
    for p in dilate(core, 0):
        cv.p(p[0], p[1], col("gold", 5))
    for p in core:
        if (p[0] + p[1]) % 2 == 0:
            cv.p(p[0], p[1], (255, 255, 255, 255))
    return cv


def heal(i):
    cv = Cv(24, 24)
    G3, G4, G5, Y, Y4 = col("green", 3), col("green", 4), col("green", 5), col("gold", 5), col("gold", 4)
    # (x, start_y, kind): kind 0 big diamond sparkle, 1 plus, 2 round mote
    motes = [(5, 22, 1), (11, 24, 0), (18, 21, 2), (8, 29, 2), (15, 27, 1), (20, 31, 0), (3, 33, 2), (12, 34, 1)]
    for k, (x, y0, kind) in enumerate(motes):
        y = y0 - i * 7
        if y < 1 or y > 23:
            continue
        a = 255 if y > 6 else 150
        if i == 3:
            a = min(a, 170)
        c, c2 = (Y, Y4) if k % 2 == 0 else (G5, G4)
        if kind == 0:
            cv.p(x, y, A((255, 255, 255, 255), a))
            for (dx, dy) in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                cv.p(x + dx, y + dy, A(c, a))
            for (dx, dy) in ((-2, 0), (2, 0), (0, -2), (0, 2)):
                cv.p(x + dx, y + dy, A(c2, a))
        elif kind == 1:
            cv.p(x, y, A(c, a))
            for (dx, dy) in ((-1, 0), (1, 0), (0, -1), (0, 1)):
                cv.p(x + dx, y + dy, A(c2, a))
        else:
            for (dx, dy, cc) in ((0, 0, c), (1, 0, c2), (0, 1, c2), (1, 1, G3)):
                cv.p(x + dx, y + dy, A(cc, a))
    ring_r = 9 - i * 1.2
    if i < 3:
        for p in ell(12, 21, ring_r, 3) - ell(12, 21, ring_r - 2, 1.6):
            cv.p(p[0], p[1], A(Y4 if (p[0] + p[1]) % 2 else G4, 230 - i * 40))
    return cv


def smoke(i):
    cv = Cv(24, 24)
    blobs = {0: [(12, 15, 4.5), (9, 16, 3.4), (15, 16, 3.4)],
             1: [(12, 12, 6.5), (6.5, 15, 4.4), (17.5, 15, 4.4), (12, 17, 5)],
             2: [(12, 11, 6.5), (5.5, 13, 3.8), (18.5, 13, 3.8), (7.5, 18, 3.8), (16.5, 18, 3.8), (12, 4.5, 3.2)],
             3: [(5, 7, 2.6), (19, 8, 2.6), (11, 2.5, 2.2), (4, 17, 2.2), (20, 18, 2.4), (12, 21, 1.8), (14, 11, 1.6)]}[i]
    m = set()
    for (x, y, r) in blobs:
        m |= ell(x, y, r, r)
    tmp = Cv(24, 24)
    paint(tmp, m, "stone", 4 if i < 2 else 3, 1 if i < 2 else 1, deep=i < 2)
    tmp.outline(col("stone", 0)) if i < 3 else None
    a = {0: 255, 1: 255, 2: 215, 3: 170}[i]
    for y in range(24):
        for x in range(24):
            c = tmp.px[x, y]
            if c[3]:
                cv.px[x, y] = A(c, a)
    return cv


def guardfx():
    cv = Cv(24, 24)
    sh = polym([(6, 5), (18, 5), (18, 13), (12, 20), (6, 13)])
    paint(cv, sh, "ice", 3, 1, edge=col("ice", 1))
    cv.r(11, 7, 12, 17, col("ice", 5)); cv.r(8, 10, 15, 11, col("ice", 5))
    cv.outline(col("indigo", 0))
    for (x, y, r) in ((7, 6, 3),):
        cv.p(x, y, (255, 255, 255, 255))
        for k in range(1, r + 1):
            cv.p(x - k, y, (255, 255, 255, 255 - k * 40)); cv.p(x + k, y, (255, 255, 255, 255 - k * 40))
            cv.p(x, y - k, (255, 255, 255, 255 - k * 40)); cv.p(x, y + k, (255, 255, 255, 255 - k * 40))
    return cv


FX = {"SLASH": [slash(i) for i in range(3)], "BOLT": [bolt(i) for i in range(2)], "FIRE": [fire(i) for i in range(4)],
      "ICE": [ice(i) for i in range(4)], "SPARK": [spark(i) for i in range(4)], "HEAL": [heal(i) for i in range(4)],
      "SMOKE": [smoke(i) for i in range(4)], "GUARDFX": [guardfx()]}
