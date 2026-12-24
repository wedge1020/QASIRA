"""Small pixel-art toolkit shared by the Qasira art scripts (Pillow only, deterministic)."""
import math
from PIL import Image, ImageDraw
from palette import OUTLINE, RAMPS

ENTRIES = []   # (name, w, h, builder) registered by @tile


def tile(name, w=1, h=1):
    def deco(fn):
        ENTRIES.append((name, w, h, fn))
        return fn
    return deco


def A(c, a=255):
    return (c[0], c[1], c[2], c[3] if len(c) == 4 else a)


def mix(a, b, t):
    return tuple(int(round(a[i] + (b[i] - a[i]) * t)) for i in range(3))


class Cv:
    """RGBA canvas with inclusive-coordinate drawing helpers."""

    def __init__(self, w, h, bg=(0, 0, 0, 0)):
        self.w, self.h = w, h
        self.im = Image.new("RGBA", (w, h), A(bg) if len(bg) == 3 else bg)
        self.p = self.im.load()

    def px(self, x, y, c):
        if 0 <= x < self.w and 0 <= y < self.h:
            self.p[x, y] = A(c)

    def get(self, x, y):
        return self.p[x, y] if 0 <= x < self.w and 0 <= y < self.h else (0, 0, 0, 0)

    def r(self, x0, y0, x1, y1, c):
        c = A(c)
        for y in range(max(y0, 0), min(y1, self.h - 1) + 1):
            for x in range(max(x0, 0), min(x1, self.w - 1) + 1):
                self.p[x, y] = c

    def hl(self, x0, x1, y, c):
        self.r(x0, y, x1, y, c)

    def vl(self, x, y0, y1, c):
        self.r(x, y0, x, y1, c)

    def ln(self, x0, y0, x1, y1, c):
        dx, dy = abs(x1 - x0), -abs(y1 - y0)
        sx, sy = (1 if x0 < x1 else -1), (1 if y0 < y1 else -1)
        err = dx + dy
        while True:
            self.px(x0, y0, c)
            if x0 == x1 and y0 == y1:
                break
            e2 = 2 * err
            if e2 >= dy:
                err += dy
                x0 += sx
            if e2 <= dx:
                err += dx
                y0 += sy

    def el(self, x0, y0, x1, y1, c):
        cx, cy = (x0 + x1 + 1) / 2, (y0 + y1 + 1) / 2
        rx, ry = (x1 - x0 + 1) / 2, (y1 - y0 + 1) / 2
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if ((x + .5 - cx) / rx) ** 2 + ((y + .5 - cy) / ry) ** 2 <= 1.0:
                    self.px(x, y, c)

    def shade_el(self, x0, y0, x1, y1, ramp, lo, hi, light=(-0.5, -0.6, 0.62), bias=0.15, spec=None):
        """Ellipsoid shaded from the top left, banded into ramp[lo..hi]."""
        cx, cy = (x0 + x1 + 1) / 2, (y0 + y1 + 1) / 2
        rx, ry = (x1 - x0 + 1) / 2, (y1 - y0 + 1) / 2
        n = math.sqrt(sum(v * v for v in light))
        lx, ly, lz = (v / n for v in light)
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                nx, ny = (x + .5 - cx) / rx, (y + .5 - cy) / ry
                d = nx * nx + ny * ny
                if d > 1.0:
                    continue
                z = math.sqrt(1 - d)
                i = nx * lx + ny * ly + z * lz
                t = max(0.0, min(1.0, (i + bias) / (1 + bias)))
                self.px(x, y, ramp[lo + int(round(t * (hi - lo)))])
                if spec is not None and i > 0.93:
                    self.px(x, y, spec)

    def poly(self, pts, c):
        ImageDraw.Draw(self.im).polygon([tuple(p) for p in pts], fill=A(c))

    def shadow(self, x0, y0, x1, y1, a=72, col=(52, 26, 46)):
        cx, cy = (x0 + x1 + 1) / 2, (y0 + y1 + 1) / 2
        rx, ry = (x1 - x0 + 1) / 2, (y1 - y0 + 1) / 2
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if ((x + .5 - cx) / rx) ** 2 + ((y + .5 - cy) / ry) ** 2 <= 1.0 and 0 <= x < self.w and 0 <= y < self.h:
                    if self.p[x, y][3] == 0:
                        self.p[x, y] = (col[0], col[1], col[2], a)

    def glow(self, cx, cy, rad, col, a=70):
        """Soft dithered glow (partial alpha), only over empty pixels."""
        for y in range(int(cy - rad), int(cy + rad) + 1):
            for x in range(int(cx - rad), int(cx + rad) + 1):
                d = math.hypot(x + .5 - cx, y + .5 - cy)
                if d <= rad and 0 <= x < self.w and 0 <= y < self.h and self.p[x, y][3] == 0:
                    k = 1 - d / rad
                    if k > 0.55 or (k > 0.25 and (x + y) % 2 == 0):
                        self.p[x, y] = (col[0], col[1], col[2], int(a * (0.6 + 0.4 * k)))

    def outline(self, col=OUTLINE, sides="NESW"):
        """1px outline on empty pixels next to opaque ones; sides = which sides of the object."""
        src = self.im.copy().load()
        for y in range(self.h):
            for x in range(self.w):
                if src[x, y][3] != 0:
                    continue
                for s, (dx, dy) in (("N", (0, 1)), ("S", (0, -1)), ("W", (1, 0)), ("E", (-1, 0))):
                    if s in sides:
                        xx, yy = x + dx, y + dy
                        if 0 <= xx < self.w and 0 <= yy < self.h and src[xx, yy][3] == 255:
                            self.p[x, y] = A(col)
                            break

    def paste(self, o, x, y):
        for yy in range(o.h):
            for xx in range(o.w):
                v = o.p[xx, yy]
                if v[3] and 0 <= x + xx < self.w and 0 <= y + yy < self.h:
                    self.p[x + xx, y + yy] = v

    def sub(self, x, y, w, h):
        o = Cv(w, h)
        o.im.paste(self.im.crop((x, y, x + w, y + h)), (0, 0))
        return o

    def flip(self):
        o = Cv(self.w, self.h)
        o.im = self.im.transpose(Image.FLIP_LEFT_RIGHT)
        o.p = o.im.load()
        return o


def strip(*cvs):
    """Join canvases left to right."""
    o = Cv(sum(c.w for c in cvs), max(c.h for c in cvs))
    x = 0
    for c in cvs:
        o.paste(c, x, 0)
        x += c.w
    return o


def ramp(name):
    return RAMPS[name]
