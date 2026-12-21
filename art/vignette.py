"""The opening vignette: the story of the lamps of Qasira, in five pictures of 320x180.

Writes gfx/story.png: the pictures at 1x in a 3x2 grid (960x360; the sixth cell is empty), drawn
at 2x by the game (VignetteScene in src/Scenes.cs), so the five fit in one texture. Also writes
/tmp/qasira-art/story_*.png at 2x for review. Pictures, in order:
  0  long ago: a dark desert, each house with its own small light
  1  the lampwrights light the Great Lamp of Nurabad
  2  every village takes an ember of it: canyon, Reed Sea, dunes
  3  the keepers tend it: wick and oil, every evening
  4  Nurabad under the burning Lamp: nobody remembers the dark
The game draws moving lights over some of them (VignetteScene.Draw): keep those places in step."""
import math, os, random
from pxkit import *
from palette import OUTLINE
import title_scene as T

W, H = 320, 180
ROOT = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
TL, TR, RD, GO = RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI, GR = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"], RAMPS["green"]
BAYER = T.BAYER


def gradient(c, stops, y0=0, y1=H):
    """Dithered vertical gradient through (y, colour) stops."""
    for y in range(y0, y1):
        for i in range(len(stops) - 1):
            if stops[i][0] <= y < stops[i + 1][0]:
                t = (y - stops[i][0]) / (stops[i + 1][0] - stops[i][0])
                for x in range(W):
                    c.px(x, y, stops[i + 1][1] if t * 16 > BAYER[y % 4][x % 4] + .5 else stops[i][1])
                break


def warm(c, cx, cy, rx, ry, col, k, x0=0, x1=W, y0=0, y1=H):
    """Pool of warm light mixed into what is there, in a few dithered steps (no speckle)."""
    step = .1
    for y in range(max(0, y0), min(H, y1)):
        for x in range(max(0, x0), min(W, x1)):
            d = math.hypot((x - cx) / rx, (y - cy) / ry)
            if d >= 1:
                continue
            a = k * (1 - d) ** 1.6
            lv = int(a / step + BAYER[y % 4][x % 4] / 16.0) * step
            if lv > 0:
                c.px(x, y, mix(c.get(x, y)[:3], col, min(1, lv)))


def starfield(c, n, ymax, seed, dim=False):
    rnd = random.Random(seed)
    for i in range(n):
        x, y = rnd.randrange(2, W - 2), rnd.randrange(2, ymax)
        col = IN[3] if dim or y > ymax * .6 else IN[4]
        c.px(x, y, col)
        if i % 9 == 0 and not dim:
            c.px(x, y, PL[5])
            for dx, dy in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                c.px(x + dx, y + dy, IN[3])


def flame(c, x, y, s=1):
    """A small lamp flame with its foot at (x, y); s = 1 or 2 (size)."""
    for k in range(3 * s + 1):
        w = max(0, int((3 * s - k) * .45))
        c.hl(x - w, x + w, y - k, FI[3] if k < s else FI[4])
    c.vl(x, y - 3 * s - 1, y - 3 * s, FI[5])
    c.px(x, y - 1, FI[5])


def hut(c, x, y, w, h, face, side, lit=True):
    """A small mud house, x,y = bottom left; one window."""
    c.r(x, y - h, x + w - 1, y, face)
    c.vl(x + w - 1, y - h, y, side)
    c.hl(x - 1, x + w, y - h, mix(face, (255, 255, 255), .12))
    c.r(x + 1, y - h - 2, x + w - 3, y - h - 1, side)
    wx, wy = x + w // 2 - 1, y - h // 2 - 1
    if lit:
        c.r(wx, wy, wx + 1, wy + 2, GO[4]); c.px(wx, wy + 2, GO[3]); c.px(wx + 1, wy + 2, GO[3])
        warm(c, wx + 1, wy + 1, 9, 7, GO[3], .35)
        c.r(wx, wy, wx + 1, wy + 2, GO[4]); c.px(wx, wy + 2, GO[3]); c.px(wx + 1, wy + 2, GO[3])
    else:
        c.r(wx, wy, wx + 1, wy + 2, VD[0])


def palm(c, x, y, h, col, lit):
    for k in range(h):
        c.px(x + int(math.sin(k / h * 1.4) * 3), y - k, col)
    tx, ty = x + int(math.sin(1.4) * 3), y - h
    for a in (-2.6, -2.0, -1.2, -.5, .3):
        for r in range(1, 9):
            px = tx + int(math.cos(a) * r)
            py = ty + int(math.sin(a) * r * .7 + r * r * .05)
            c.px(px, py, lit if r < 4 else col)


# ---- 0: long ago, before the Great Lamp
def long_ago():
    c = Cv(W, H, VD[0])
    gradient(c, [(0, VD[0]), (40, VD[1]), (80, IN[0]), (112, mix(IN[0], VI[1], .5)), (126, VI[1])], 0, 126)
    starfield(c, 150, 118, 11)
    # the milky way, a band of faint stars
    rnd = random.Random(5)
    for i in range(260):
        t = rnd.random()
        x = int(30 + t * 270 + rnd.gauss(0, 6))
        y = int(10 + t * 70 + rnd.gauss(0, 7))
        c.px(x, y, IN[2] if i % 3 else IN[3])
    T.ridge(c, 120, 4, 0.03, 1.1, mix(VI[0], VD[1], .4), VI[1], VD[1])
    T.ridge(c, 134, 6, 0.024, 2.6, mix(SA[0], VD[1], .55), mix(SA[1], VI[1], .5), VD[1], slope=.05)
    # far houses, a light in each, scattered over the dunes
    for (x, y, w, h) in ((40, 126, 8, 6), (78, 121, 7, 5), (120, 124, 9, 6), (196, 123, 8, 5), (236, 127, 9, 6), (276, 122, 7, 5)):
        hut(c, x, y, w, h, mix(PL[1], VD[1], .45), mix(PL[0], VD[1], .5))
    T.ridge(c, 148, 5, 0.02, 4.0, mix(SA[0], VD[1], .3), mix(SA[1], VI[2], .4), VD[1], slope=-.06)
    # a near house with a lamp in the door, and a palm
    hut(c, 56, 160, 26, 18, mix(PL[1], VD[1], .3), mix(PL[0], VD[0], .4))
    c.r(62, 150, 66, 160, VD[0]); c.hl(62, 66, 149, mix(PL[0], VD[0], .3))      # a dark door
    c.px(64, 155, FI[3]); c.px(64, 154, FI[4])                                     # a lamp in it
    warm(c, 64, 155, 10, 8, FI[3], .5)
    hut(c, 86, 162, 16, 12, mix(PL[0], VD[1], .4), mix(PL[0], VD[0], .55))
    palm(c, 112, 160, 28, VD[1], mix(GR[1], VD[1], .4))
    T.ridge(c, 166, 4, 0.03, .6, mix(SA[0], VD[0], .45), mix(SA[1], VI[1], .5), VD[0], slope=.04)
    # a family round a small fire, right
    fx, fy = 226, 168
    warm(c, fx, fy - 3, 26, 14, FI[2], .5, y1=H)
    for (dx, s) in ((-12, 1), (-7, 0), (8, 1), (13, 0)):
        x = fx + dx
        hh = 9 if s else 6
        c.r(x - 1, fy - hh, x + 1, fy, VD[0]); c.px(x, fy - hh - 1, VD[0])
        c.px(x + (1 if dx < 0 else -1), fy - hh + 2, mix(FI[1], VD[0], .3))
    c.hl(fx - 3, fx + 3, fy + 1, WD[1])
    flame(c, fx, fy, 2)
    return c


# ---- 1: the lampwrights light the Great Lamp
LAMP1 = (160, 50)          # the flame, in picture pixels (VignetteScene: page 1 glow)


def lighting():
    c = Cv(W, H, VD[0])
    gradient(c, [(0, VD[1]), (30, IN[0]), (60, mix(IN[1], VI[1], .5)), (96, mix(VI[2], TR[1], .5)), (124, TR[2]), (140, TR[2])], 0, 140)
    starfield(c, 70, 60, 23, dim=True)
    cx, top = LAMP1[0], LAMP1[1] + 6
    # rays of light from the lamp, across the sky
    for k in range(13):
        a = -math.pi + (k + .5) * math.pi / 13
        for r in range(16, 170):
            x, y = int(cx + math.cos(a) * r), int(top - 2 + math.sin(a) * r * .8)
            if 0 <= x < W and 0 <= y < 124 and r % 2 == 0:
                c.px(x, y, mix(c.get(x, y)[:3], GO[4], max(0, .35 - r / 500)))
    warm(c, cx, top, 120, 80, GO[3], .55, y1=124)
    warm(c, cx, top, 40, 30, GO[4], .7, y1=124)
    T.ridge(c, 128, 3, 0.04, .3, mix(TR[1], VI[1], .3), TR[3], TR[0])
    # the tower, in scaffolding
    base = 150
    T.great_lamp(c, cx, top + 4, base)
    c.r(cx - 5, top + 6, cx + 5, top + 11, GO[5]); c.r(cx - 3, top + 7, cx + 3, top + 10, (255, 255, 236))
    for (x0, x1) in ((cx - 16, cx - 12), (cx + 12, cx + 16)):
        for x in (x0, x1):
            c.vl(x, top + 18, base, WD[1])
        for y in range(top + 22, base, 10):
            c.hl(x0, x1, y, WD[2]); c.ln(x0, y, x1, y + 9, WD[0])
    c.hl(cx - 16, cx - 9, top + 18, WD[3]); c.hl(cx + 9, cx + 16, top + 18, WD[3])
    # sands and the crowd of lampwrights, looking up
    T.ridge(c, 146, 3, 0.03, 2.2, SA[1], mix(SA[3], GO[3], .4), SA[0])
    T.ridge(c, 160, 4, 0.025, 4.1, mix(SA[1], SA[2], .3), mix(SA[4], GO[4], .3), SA[0])
    rnd = random.Random(3)
    for i in range(17):
        x = 54 + i * 13 + rnd.randrange(-3, 4)
        if abs(x - cx) < 12:
            continue
        y = 170 + rnd.randrange(-2, 3)
        h = rnd.randrange(9, 12)
        robe = [RD[1], TL[1], WD[1], VI[1], TR[1]][i % 5]
        s = 1 if x < cx else -1
        c.r(x - 2, y - h + 4, x + 2, y, robe)                                  # robe, lit on the lamp side
        c.vl(x + 2 * s, y - h + 5, y, mix(robe, GO[3], .45))
        c.hl(x - 3, x + 3, y, mix(robe, VD[0], .4))
        c.el(x - 2, y - h, x + 2, y - h + 4, OUTLINE)                          # head, from behind
        c.px(x + 2 * s, y - h + 2, mix(RAMPS["skin"][2], GO[4], .3))
        if i % 4 == 1:                                                          # an arm raised to the light
            c.ln(x + 2 * s, y - h + 5, x + 4 * s, y - h - 1, robe)
            c.px(x + 4 * s, y - h - 2, RAMPS["skin"][3])
    T.ridge(c, 176, 2, 0.03, 1.0, SA[0], mix(SA[2], GO[3], .3), mix(SA[0], VD[0], .3))
    return c


# ---- 2: every village takes an ember
LAMP2 = (160, 58)          # the Great Lamp
DEST2 = [(266, 70), (54, 104), (230, 150), (84, 152)]   # canyon beacon, Reed Sea, dune fires, a village


def embers():
    c = Cv(W, H, VD[0])
    gradient(c, [(0, VD[1]), (24, IN[0]), (44, IN[1]), (62, mix(VI[1], IN[1], .4)), (76, VI[2])], 0, 76)
    starfield(c, 60, 50, 41, dim=True)
    # the land seen from high up: a long view to the horizon
    gradient(c, [(76, mix(TR[1], VI[1], .5)), (100, TR[1]), (130, mix(SA[1], TR[1], .4)), (180, SA[1])], 76, H)
    # the red canyon, east
    for x in range(222, W):
        h = int(26 + 10 * math.sin(x * .09) + 6 * math.sin(x * .23))
        for y in range(80 - h // 2, 96):
            c.px(x, y, TR[2] if y < 80 - h // 2 + 2 else TR[1] if (x // 4) % 3 else TR[0])
    c.r(262, 70, 270, 82, PL[1]); c.vl(270, 70, 82, PL[0]); c.r(263, 66, 269, 69, VD[0])
    # the Reed Sea, west: water with reeds and small lamps on posts
    for y in range(96, 116):
        for x in range(0, 120):
            if ((x - 50) / 64.0) ** 2 + ((y - 106) / 9.5) ** 2 < 1:
                c.px(x, y, TL[1] if (x + y * 3) % 7 else TL[2])
    for x in range(8, 110, 5):
        y = int(106 + 7 * math.sin(x * .3))
        if ((x - 50) / 64.0) ** 2 < .9:
            c.vl(x, y - 3, y, GR[2]); c.px(x + 1, y - 2, GR[3])
    for x in (34, 54, 74):
        c.vl(x, 98, 104, WD[2]); c.px(x, 97, VD[0])
    # dunes and the tents of the dune folk, south-east
    T.ridge(c, 136, 4, 0.04, 1.3, mix(SA[1], TR[1], .3), SA[3], SA[0])
    for (x, y) in ((212, 152), (240, 148), (252, 156)):
        c.poly([(x - 8, y), (x + 8, y), (x, y - 9)], RD[2]); c.ln(x, y - 9, x + 8, y, RD[1]); c.vl(x, y - 4, y, VD[0])
    c.r(229, 151, 231, 152, WD[1])
    # a village of mud houses, south-west
    for (x, y, w, h) in ((66, 156, 12, 8), (80, 158, 10, 7), (94, 155, 11, 9)):
        T.building(c, x, y - h, w, h, PL[1], PL[0], TR[2])
        c.r(x + 3, y - h + 3, x + 3, y - h + 4, VD[1])
    # Nurabad in the middle distance, with the Lamp
    cx, ly = LAMP2
    for (x, w, h) in ((136, 10, 10), (146, 8, 14), (170, 10, 11), (180, 9, 8)):
        T.building(c, x, 96 - h, w, h, PL[2], PL[1], TR[3])
    T.great_lamp(c, cx, ly + 4, 96)
    c.r(cx - 5, ly + 6, cx + 5, ly + 11, GO[5]); c.r(cx - 3, ly + 7, cx + 3, ly + 10, (255, 255, 236))
    warm(c, cx, ly + 8, 70, 40, GO[3], .45)
    c.r(cx - 3, ly + 7, cx + 3, ly + 10, (255, 255, 236))
    # the paths the embers took: faint dotted arcs
    for (dx, dy) in DEST2:
        sx, sy = cx, ly + 6
        for i in range(0, 41):
            t = i / 40.0
            x = sx + (dx - sx) * t
            y = sy + (dy - sy) * t - math.sin(t * math.pi) * 26
            if i % 3 == 0:
                c.px(int(x), int(y), mix(c.get(int(x), int(y))[:3], GO[4], .6))
        warm(c, dx, dy, 10, 7, FI[3], .55)
        flame(c, dx, dy + 2, 1)
    # a frame of near rock at the bottom corners
    for y in range(160, H):
        for x in range(W):
            d = abs(x - 160) / 160.0
            if d > .78 and (d - .78) * 8 > BAYER[y % 4][x % 4] + (H - y) / 8.0 - 1:
                c.px(x, y, mix(c.get(x, y)[:3], VD[0], .55))
    return c


def arc(page, i, t):
    """Where the i-th ember is at time t (0..1), in picture pixels: the same curve as embers()."""
    sx, sy = LAMP2[0], LAMP2[1] + 6
    dx, dy = DEST2[i]
    return sx + (dx - sx) * t, sy + (dy - sy) * t - math.sin(t * math.pi) * 26


# ---- 3: the keepers tend the Lamp
FLAME3 = (120, 74)         # the flame's foot


def tending():
    c = Cv(W, H, VD[1])
    # inside the lamp room: plaster walls lit warm, an arched window on the night
    gradient(c, [(0, mix(PL[0], VD[1], .5)), (60, PL[0]), (130, mix(PL[1], TR[1], .3)), (180, PL[0])])
    ax, ay, aw = 236, 30, 52
    for y in range(ay - aw // 2, 128):
        for x in range(ax - aw // 2, ax + aw // 2 + 1):
            inside = y >= ay or (x - ax) ** 2 + ((y - ay) * 1.0) ** 2 <= (aw // 2) ** 2
            if inside:
                c.px(x, y, VD[1] if y < 70 else IN[0])
    starfield_r = random.Random(9)
    for i in range(30):
        x, y = ax + starfield_r.randrange(-24, 25), starfield_r.randrange(ay - 20, 120)
        if c.get(x, y)[:3] in (VD[1], IN[0]):
            c.px(x, y, IN[3] if i % 4 else PL[5])
    for y in range(ay - aw // 2 - 2, 130):
        for x in range(ax - aw // 2 - 3, ax + aw // 2 + 4):
            inside = y >= ay or (x - ax) ** 2 + (y - ay) ** 2 <= (aw // 2) ** 2
            near = y >= ay - 2 or (x - ax) ** 2 + (y - ay) ** 2 <= (aw // 2 + 3) ** 2
            if near and not inside and y < 130:
                c.px(x, y, PL[3] if x < ax else PL[2])
    c.r(ax - aw // 2 - 4, 128, ax + aw // 2 + 4, 132, PL[3]); c.hl(ax - aw // 2 - 4, ax + aw // 2 + 4, 132, PL[1])
    # the ledge the lamp stands on
    c.r(0, 118, 200, 124, ST[3]); c.hl(0, 200, 118, ST[4]); c.r(0, 125, 200, 128, ST[1]); c.vl(200, 118, 128, ST[2])
    for x in range(10, 200, 22):
        c.vl(x, 125, 128, ST[0])
    fx, fy = FLAME3
    warm(c, fx, fy - 6, 120, 80, GO[3], .5)
    # the great brass lamp: a wide, low body with a long spout
    bx, by = fx - 44, 112
    c.shade_el(bx - 34, by - 22, bx + 34, by + 6, GO, 0, 5, spec=GO[5])
    c.r(bx - 34, by - 8, bx + 34, by + 6, (0, 0, 0, 0)) if False else None
    for x in range(bx - 34, bx + 35):                                     # flat bottom
        for y in range(by - 1, by + 7):
            if c.get(x, y)[3]:
                c.px(x, y, GO[0] if y > by + 2 else c.get(x, y)[:3])
    c.r(bx - 14, by + 4, bx + 14, by + 6, GO[1]); c.hl(bx - 16, bx + 16, by + 6, GO[0])
    c.hl(bx - 30, bx + 30, by - 10, GO[1])                                  # a band of engraving
    for x in range(bx - 28, bx + 29, 4):
        c.px(x, by - 12, GO[4]); c.px(x + 2, by - 8, GO[2])
    c.r(bx - 8, by - 26, bx + 8, by - 21, GO[2]); c.hl(bx - 8, bx + 8, by - 26, GO[4])   # the filling hole
    c.el(bx - 5, by - 29, bx + 5, by - 25, GO[3]); c.el(bx - 3, by - 28, bx + 3, by - 26, VD[0])
    # spout, rising to the wick
    for i in range(0, 41):
        t = i / 40.0
        x = int(bx + 30 + (fx - bx - 30) * t)
        y = int(by - 6 + (fy + 4 - by + 6) * t - math.sin(t * math.pi) * 4)
        w = int(5 - 3 * t)
        c.vl(x, y - w, y + w, GO[2]); c.px(x, y - w, GO[4]); c.px(x, y + w, GO[1])
    # handle, left
    for a in range(0, 30):
        t = a / 29.0 * math.pi
        x, y = int(bx - 34 - math.sin(t) * 12), int(by - 16 + math.cos(t) * -9 + 9)
        c.r(x, y, x + 1, y + 1, GO[1]); c.px(x, y, GO[3])
    # the wick and its flame, big
    c.r(fx - 1, fy, fx + 1, fy + 3, WD[0])
    for k in range(22):
        w = int(6 * math.sin((k + 2) / 24 * math.pi) * (1 - k / 30))
        col = FI[2] if k < 4 else FI[3] if k < 9 else FI[4] if k < 16 else FI[5]
        c.hl(fx - w, fx + w, fy - k, col)
        if w > 2:
            c.hl(fx - w + 2, fx + w - 2, fy - k, FI[5] if k > 5 else FI[4])
    c.r(fx - 1, fy - 3, fx + 1, fy - 1, (90, 140, 230))                        # blue at the root
    # the keeper's hand, pouring oil from a jug into the filling hole
    jx, jy = bx + 18, 52
    c.shade_el(jx - 12, jy - 12, jx + 12, jy + 12, TR, 0, 5, spec=TR[5])
    c.r(jx - 4, jy - 18, jx + 4, jy - 11, TR[2]); c.hl(jx - 6, jx + 6, jy - 18, TR[4])
    c.ln(jx - 12, jy - 2, jx - 20, jy - 10, TR[3]); c.ln(jx - 12, jy - 1, jx - 20, jy - 9, TR[2])   # its lip
    for y in range(jy - 9, by - 28):                                        # the thin stream of oil
        c.px(bx + (1 if y % 3 else 0) - 2 + int((y - jy) * .02), y, GO[4] if y % 2 else GO[3])
    hx, hy = jx + 14, jy - 4
    SK = RAMPS["skin"]
    c.r(hx - 2, hy - 6, hx + 6, hy + 6, SK[3]); c.vl(hx + 6, hy - 6, hy + 6, SK[2])
    c.hl(hx - 4, hx, hy - 4, SK[4]); c.hl(hx - 4, hx, hy, SK[3]); c.hl(hx - 4, hx, hy + 4, SK[3])
    # the keeper's sleeve, reaching down from above the picture
    c.poly([(hx + 4, hy - 8), (hx + 8, hy + 6), (hx + 52, -1), (hx + 30, -1)], TL[1])
    c.ln(hx + 4, hy - 8, hx + 30, -1, TL[3]); c.ln(hx + 5, hy - 8, hx + 31, -1, TL[2])
    c.ln(hx + 8, hy + 6, hx + 52, -1, TL[0])
    c.hl(hx + 3, hx + 8, hy - 7, GO[3]); c.ln(hx + 3, hy - 7, hx + 8, hy + 6, GO[3])   # a gold cuff
    for k in range(3):
        c.px(hx + 18 + k * 7, hy - 12 - k * 9, GO[3])
    # spare wicks coiled on the ledge, and a little oil flask
    for i, x in enumerate((176, 186)):
        c.el(x - 5, 112, x + 5, 117, WD[3]); c.el(x - 3, 113, x + 3, 116, WD[2]); c.px(x, 114, WD[4])
    c.r(150, 104, 158, 117, TL[2]); c.vl(158, 104, 117, TL[1]); c.r(152, 100, 156, 103, TL[3]); c.r(153, 98, 155, 99, WD[1])
    c.px(151, 106, TL[4]); c.px(151, 107, TL[4])
    return c


# ---- 4: Nurabad under the burning Lamp
LAMP4 = (160, 70)


def lit_town():
    c = T.make()
    cx, top = 160, 70
    # light the Great Lamp
    c.r(cx - 5, top + 2, cx + 5, top + 7, GO[5]); c.r(cx - 3, top + 3, cx + 3, top + 6, (255, 255, 236))
    warm(c, cx, top + 4, 150, 90, GO[3], .35)
    warm(c, cx, top + 4, 46, 30, GO[4], .55)
    c.r(cx - 3, top + 3, cx + 3, top + 6, (255, 255, 236))
    # light the far towers and every window that was dark
    for (x, y) in ((40, 96), (282, 98)):
        c.r(x - 2, y - 5, x + 2, y - 1, FI[3]); c.px(x, y - 4, FI[5]); c.px(x, y - 3, FI[5])
        warm(c, x, y - 3, 8, 6, FI[3], .4)
    for y in range(60, 150):
        for x in range(W):
            if c.get(x, y)[:3] == VD[0] and 100 < y < 146 and not (150 <= x <= 170):
                c.px(x, y, GO[3])
    return c


PAGES = [long_ago, lighting, embers, tending, lit_town]


def main():
    sheet = Cv(3 * W, 2 * H)
    os.makedirs("/tmp/qasira-art", exist_ok=True)
    for i, make in enumerate(PAGES):
        c = make()
        c.im.resize((W * 2, H * 2), 0).save("/tmp/qasira-art/story_%d.png" % i)
        sheet.im.paste(c.im, ((i % 3) * W, (i // 3) * H))
    os.makedirs(os.path.join(ROOT, "gfx"), exist_ok=True)
    sheet.im.save(os.path.join(ROOT, "gfx", "story.png"))
    print("story: %d pictures" % len(PAGES))


if __name__ == "__main__":
    main()
