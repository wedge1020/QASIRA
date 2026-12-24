"""Small pixel-art toolkit shared by the Embers of Qasira sprite scripts.
Canvas (Cv), shape masks (sets of (x, y)), bevel shading, outlines, tinting."""
import math
import os
import sys

sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
from PIL import Image
from palette import OUTLINE, RAMPS

OL = OUTLINE + (255,)
CLEAR = (0, 0, 0, 0)
N4 = ((1, 0), (-1, 0), (0, 1), (0, -1))


def col(name, i, a=255):
    r, g, b = RAMPS[name][i]
    return (r, g, b, a)


def ramp(name):
    return [c + (255,) for c in RAMPS[name]]


def lerp(c0, c1, t):
    return tuple(int(round(c0[i] + (c1[i] - c0[i]) * t)) for i in range(3)) + (c0[3] if len(c0) > 3 else 255,)


class Cv:
    def __init__(self, w, h):
        self.w, self.h = w, h
        self.im = Image.new("RGBA", (w, h), CLEAR)
        self.px = self.im.load()

    def p(self, x, y, c):
        if c is not None and 0 <= x < self.w and 0 <= y < self.h:
            self.px[x, y] = c

    def g(self, x, y):
        if 0 <= x < self.w and 0 <= y < self.h:
            return self.px[x, y]
        return CLEAR

    def r(self, x0, y0, x1, y1, c):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                self.p(x, y, c)

    def stamp(self, rows, x, y, cmap):
        """Draw a string pixel map. '.' and ' ' are transparent."""
        for j, row in enumerate(rows):
            for i, ch in enumerate(row):
                if ch in ". ":
                    continue
                if ch not in cmap:
                    raise KeyError("pixel-map letter %r missing in %s" % (ch, sorted(cmap)))
                self.p(x + i, y + j, cmap[ch])

    def paste(self, o, x=0, y=0):
        for j in range(o.h):
            for i in range(o.w):
                c = o.px[i, j]
                if c[3]:
                    self.p(x + i, y + j, c)

    def flipped(self):
        c = Cv(self.w, self.h)
        c.im = self.im.transpose(Image.FLIP_LEFT_RIGHT)
        c.px = c.im.load()
        return c

    def mask(self):
        return {(x, y) for y in range(self.h) for x in range(self.w) if self.px[x, y][3]}

    def outline(self, color=OL):
        m = self.mask()
        add = set()
        for (x, y) in m:
            for dx, dy in N4:
                q = (x + dx, y + dy)
                if q not in m and 0 <= q[0] < self.w and 0 <= q[1] < self.h:
                    add.add(q)
        for (x, y) in add:
            self.px[x, y] = color
        return self

    def tint(self, amount=0.8, keep=None):
        keep = {OL} | ({keep} if keep else set())
        for y in range(self.h):
            for x in range(self.w):
                c = self.px[x, y]
                if c[3] and c not in keep:
                    self.px[x, y] = lerp(c, (255, 255, 255, 255), amount)
        return self

    def copy(self):
        c = Cv(self.w, self.h)
        c.im = self.im.copy()
        c.px = c.im.load()
        return c


# ---------------------------------------------------------------- masks
def ell(cx, cy, rx, ry):
    out = set()
    for y in range(int(cy - ry) - 1, int(cy + ry) + 3):
        for x in range(int(cx - rx) - 1, int(cx + rx) + 3):
            if ((x + .5 - cx) / rx) ** 2 + ((y + .5 - cy) / ry) ** 2 <= 1.0:
                out.add((x, y))
    return out


def rectm(x0, y0, x1, y1):
    return {(x, y) for y in range(y0, y1 + 1) for x in range(x0, x1 + 1)}


def thick(pts, r0, r1=None):
    """Thick polyline: stamps discs of radius r0 -> r1 along the points."""
    if r1 is None:
        r1 = r0
    out = set()
    segs = list(zip(pts[:-1], pts[1:]))
    total = sum(math.dist(a, b) for a, b in segs) or 1
    run = 0
    for a, b in segs:
        n = max(2, int(math.dist(a, b) * 2))
        for i in range(n + 1):
            t = i / n
            x, y = a[0] + (b[0] - a[0]) * t, a[1] + (b[1] - a[1]) * t
            r = r0 + (r1 - r0) * ((run + math.dist(a, b) * t) / total)
            out |= ell(x, y, max(r, .5), max(r, .5))
        run += math.dist(a, b)
    return out


def polym(pts):
    """Filled polygon (scanline, pixel centres)."""
    out = set()
    ys = [p[1] for p in pts]
    for y in range(int(min(ys)), int(max(ys)) + 1):
        yc = y + .5
        xs = []
        for (x0, y0), (x1, y1) in zip(pts, pts[1:] + pts[:1]):
            if (y0 <= yc < y1) or (y1 <= yc < y0):
                xs.append(x0 + (yc - y0) * (x1 - x0) / (y1 - y0))
        xs.sort()
        for a, b in zip(xs[::2], xs[1::2]):
            for x in range(int(math.floor(a + .5)), int(math.floor(b + .5))):
                out.add((x, y))
    return out


def bez(p0, p1, p2, n=16):
    return [((1 - t) ** 2 * p0[0] + 2 * (1 - t) * t * p1[0] + t * t * p2[0],
             (1 - t) ** 2 * p0[1] + 2 * (1 - t) * t * p1[1] + t * t * p2[1]) for t in [i / n for i in range(n + 1)]]


def shift(m, dx, dy):
    return {(x + dx, y + dy) for x, y in m}


def erode(m, n=1):
    for _ in range(n):
        m = {p for p in m if all((p[0] + dx, p[1] + dy) in m for dx, dy in N4)}
    return m


def dilate(m, n=1):
    for _ in range(n):
        m = m | {(x + dx, y + dy) for x, y in m for dx, dy in N4}
    return m


def flame_mask(cx, base, h, w, sway=0.0, phase=0.0, lean=0.0):
    """A flame / smoke tongue rising from (cx, base); returns pixel set."""
    out = set()
    for t in range(int(h) + 1):
        f = t / h
        half = w / 2 * (math.sin(math.pi * min(1, (f ** .6) * .92 + .08)) ** .8) * (1 - f * .25)
        c = cx + sway * math.sin(phase + f * 4.2) * f + lean * f * f
        for x in range(int(c - half - 1), int(c + half + 2)):
            if abs(x + .5 - c) <= half:
                out.add((x, int(base - t)))
    return out


# ---------------------------------------------------------------- painting
def _dist(m, x, y, dx, dy, cap=4):
    n = 0
    while n < cap and (x + dx * (n + 1), y + dy * (n + 1)) in m:
        n += 1
    return n + 1


def paint(cv, m, rmp, base, band=1, edge=None, hi=True, deep=False):
    """Bevel-shade mask m with ramp (name or list). Light from the top left: left/top
    rim lighter, right/bottom band darker. edge colour draws a 1px inner contour."""
    cols = ramp(rmp) if isinstance(rmp, str) else rmp

    def tone(i):
        return cols[max(0, min(len(cols) - 1, i))]
    inner = erode(m, 1) if edge else m
    for (x, y) in m:
        if edge and (x, y) not in inner:
            cv.p(x, y, edge)
            continue
        s = min(_dist(inner, x, y, 1, 0), _dist(inner, x, y, 0, 1), _dist(inner, x, y, 1, 1))
        l = min(_dist(inner, x, y, -1, 0), _dist(inner, x, y, 0, -1), _dist(inner, x, y, -1, -1))
        i = base
        if s <= band:
            i = base - 1
            if deep and s == 1:
                i = base - 2
        elif hi and l == 1:
            i = base + 1
        cv.p(x, y, tone(i))


def layers(cv, m, colors, step=2, dy=1):
    """Nested layers by erosion (flames, glows): colors outer -> inner."""
    cur = m
    for i, c in enumerate(colors):
        for (x, y) in cur:
            cv.p(x, y, c)
        cur = shift(erode(cur, step), 0, dy)


def sheet_save(cv, path, scale=2):
    cv.im.resize((cv.w * scale, cv.h * scale), Image.NEAREST).save(path)
