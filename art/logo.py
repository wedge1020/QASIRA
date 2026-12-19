"""LOGO: 'EMBERS OF / QASIRA', hand-built stroke lettering, gold-to-fire gradient, dark outline. 192x48."""
import math
from pixlib import *


def arc(cx, cy, rx, ry, a0, a1, n=14):
    return [(cx + rx * math.cos(math.radians(a0 + (a1 - a0) * i / n)), cy + ry * math.sin(math.radians(a0 + (a1 - a0) * i / n))) for i in range(n + 1)]


# glyph strokes in a unit box (x 0..1, y 0..1); each stroke is a polyline
def glyph(ch):
    if ch == "E":
        return [[(.12, 0), (.12, 1)], [(.12, 0), (.95, 0)], [(.12, .5), (.78, .5)], [(.12, 1), (.95, 1)]]
    if ch == "M":
        return [[(.08, 1), (.08, 0), (.5, .66), (.92, 0), (.92, 1)]]
    if ch == "B":
        return [[(.12, 0), (.12, 1)], [(.12, 0), (.55, 0)] + arc(.55, .25, .33, .25, -90, 90), [(.12, .5), (.6, .5)],
                [(.12, 1), (.6, 1)] + arc(.6, .75, .35, .25, -90, 90)[::-1][::-1]]
    if ch == "R":
        return [[(.12, 0), (.12, 1)], [(.12, 0), (.55, 0)] + arc(.55, .25, .33, .25, -90, 90) + [(.12, .5)],
                [(.5, .5), (.92, 1)]]
    if ch == "S":
        return [arc(.5, .26, .36, .26, -30, -270, 16) + arc(.5, .75, .4, .27, -90, 150, 16)]
    if ch == "O":
        return [arc(.5, .5, .43, .5, 0, 360, 24)]
    if ch == "F":
        return [[(.12, 0), (.12, 1)], [(.12, 0), (.95, 0)], [(.12, .5), (.75, .5)]]
    if ch == "Q":
        return [arc(.5, .5, .43, .5, 0, 360, 24), [(.58, .72), (.95, 1.08)]]
    if ch == "A":
        return [[(.04, 1), (.5, 0), (.96, 1)], arc(.5, .94, .21, .34, 180, 360, 10)]
    if ch == "I":
        return [[(.5, 0), (.5, 1)], [(.2, 0), (.8, 0)], [(.2, 1), (.8, 1)]]
    raise KeyError(ch)


def render_glyph(ch, x, y, w, h, r):
    m = set()
    for stroke in glyph(ch):
        pts = [(x + px * w, y + py * h) for px, py in stroke]
        m |= thick(pts, r)
    return m


def render_text(s, x, y, w, h, adv, r, space):
    m = set()
    cx = x
    for ch in s:
        if ch == " ":
            cx += space
            continue
        m |= render_glyph(ch, cx, y, w, h, r)
        cx += adv
    return m, cx


GRAD = [col("gold", 5), col("gold", 4), col("gold", 3), col("fire", 3), col("fire", 2), col("fire", 1)]


def fill_gradient(cv, m, y0, y1):
    ys = sorted({p[1] for p in m})
    top, bot = ys[0], ys[-1]
    for (x, y) in m:
        t = (y - top) / max(1, bot - top)
        i = min(len(GRAD) - 1, int(t * len(GRAD)))
        cv.p(x, y, GRAD[i])
    # bevel: top-left rim brighter, bottom-right rim darker
    for (x, y) in m:
        if (x, y - 1) not in m or (x - 1, y) not in m:
            c = cv.g(x, y)
            cv.p(x, y, lerp(c, (255, 255, 255, 255), .45))
        elif (x, y + 1) not in m or (x + 1, y) not in m:
            c = cv.g(x, y)
            cv.p(x, y, lerp(c, col("fire", 0), .45))


def star8(cv, cx, cy, r, c1, c2):
    for k in range(-r, r + 1):
        cv.p(cx + k, cy, c2 if abs(k) > 1 else c1)
        cv.p(cx, cy + k, c2 if abs(k) > 1 else c1)
    for k in (-1, 1):
        for j in (-1, 1):
            cv.p(cx + k, cy + j, c1)
    cv.p(cx - 2, cy - 2, c2); cv.p(cx + 2, cy - 2, c2); cv.p(cx - 2, cy + 2, c2); cv.p(cx + 2, cy + 2, c2)


def logo():
    cv = Cv(192, 48)
    shadow = Cv(192, 48)
    # line 1: EMBERS OF (small), line 2: QASIRA (big)
    m1, x1 = render_text("EMBERS OF", 0, 0, 10, 12, 13, 1.3, 8)
    w1 = x1 - 3
    ox1 = (192 - w1) // 2 + 1
    m1 = {(x + ox1, y + 3) for x, y in m1}
    m2, x2 = render_text("QASIRA", 0, 0, 17, 22, 22, 2.1, 0)
    w2 = x2 - 5
    ox2 = (192 - w2) // 2 + 1
    m2 = {(x + ox2, y + 21) for x, y in m2}
    # outline pass: dilate masks for dark outline + drop shadow
    for m in (m1, m2):
        for (x, y) in dilate(m, 1) | {(x + 1, y + 1) for x, y in dilate(m, 1)}:
            if (x, y) not in m:
                cv.p(x, y, OL)
    fill_gradient(cv, m1, 0, 0)
    fill_gradient(cv, m2, 0, 0)
    for (x, y) in dilate(m1, 1) | dilate(m2, 1):
        if (x, y) not in m1 and (x, y) not in m2 and cv.g(x, y) != OL:
            cv.p(x, y, OL)
    # flourish: arches and stars flanking line 1, thin lines under line 2
    gold, gl = col("gold", 3), col("gold", 4)
    for sgn, cx0 in ((-1, ox1 - 8), (1, ox1 + w1 + 8)):
        star8(cv, int(cx0), 9, 4, col("gold", 5), col("gold", 3))
        for k in range(1, 20):
            y = 9 + int(2.2 * math.sin(k * .5))
            cv.p(int(cx0 + sgn * (6 + k)), y, gold)
            cv.p(int(cx0 + sgn * (6 + k)), y + 1, OL) if k % 2 == 0 else None
    # crescent between letters' feet
    for sgn, cx0 in ((-1, ox2 - 12), (1, ox2 + w2 + 12)):
        for p in ell(cx0, 34, 7, 7) - ell(cx0 + sgn * 3, 33, 6, 6):
            cv.p(p[0], p[1], col("gold", 4))
        for p in ell(cx0, 34, 8, 8) - ell(cx0, 34, 7, 7) - ell(cx0 + sgn * 3, 33, 6, 6):
            if cv.g(*p)[3] == 0:
                cv.p(p[0], p[1], OL)
        cv.p(int(cx0 + sgn * 4), 34, col("gold", 5))
    # base line with a diamond
    for x in range(34, 158):
        cv.p(x, 46, col("gold", 2)) if abs(x - 96) > 3 else None
    for dx in range(-3, 4):
        cv.p(96 + dx, 46, col("gold", 5) if abs(dx) < 1 else col("gold", 3))
    cv.p(96, 45, col("gold", 4)); cv.p(96, 47, col("gold", 2))
    return cv
