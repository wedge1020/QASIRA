"""Title backdrop: Qasira at dusk, 320x180, opaque, no text."""
import math, random
from pxkit import *

W, H = 320, 180
SA, PL, ST, WD, VD = RAMPS["sand"], RAMPS["plaster"], RAMPS["stone"], RAMPS["wood"], RAMPS["void"]
TL, TR, RD, GO = RAMPS["teal"], RAMPS["terra"], RAMPS["red"], RAMPS["gold"]
IN, FI, VI = RAMPS["indigo"], RAMPS["fire"], RAMPS["violet"]
BAYER = [[0, 8, 2, 10], [12, 4, 14, 6], [3, 11, 1, 9], [15, 7, 13, 5]]


def sky(c):
    stops = [(0, IN[0]), (26, IN[1]), (50, mix(IN[1], VI[1], .6)), (70, VI[1]), (84, VI[2]), (96, TR[1]),
             (106, TR[2]), (114, FI[1]), (121, FI[2]), (128, FI[3])]
    for y in range(0, 134):
        for x in range(W):
            for i in range(len(stops) - 1):
                if stops[i][0] <= y < stops[i + 1][0]:
                    t = (y - stops[i][0]) / (stops[i + 1][0] - stops[i][0])
                    # dithered step between two ramp colours
                    c.px(x, y, stops[i + 1][1] if t * 16 > BAYER[y % 4][x % 4] + .5 else stops[i][1])
                    break
    # glow around the sunset point behind the town
    for y in range(70, 134):
        for x in range(W):
            d = math.hypot((x - 160) / 150.0, (y - 128) / 46.0)
            if d < 1 and (1 - d) * 7 > BAYER[y % 4][x % 4] + 3:
                c.px(x, y, mix(c.get(x, y)[:3], FI[3], .45))


def stars(c):
    rnd = random.Random(7)
    for i in range(46):
        x, y = rnd.randrange(4, 316), rnd.randrange(2, 84)
        if 60 < x < 260 and y < 40 and i % 3:      # keep the title area calm: few, dim stars
            continue
        col = IN[3] if y < 40 else IN[4]
        if i % 11 == 0:
            col = PL[5]
            c.px(x - 1, y, IN[3]); c.px(x + 1, y, IN[3]); c.px(x, y - 1, IN[3]); c.px(x, y + 1, IN[3])
        c.px(x, y, col)


def moon(c):
    cx, cy = 276, 34
    for y in range(cy - 16, cy + 17):                     # soft halo
        for x in range(cx - 16, cx + 17):
            d = math.hypot(x - cx, y - cy)
            if False:
                c.px(x, y, mix(c.get(x, y)[:3], IN[3], .55))
    for y in range(cy - 11, cy + 12):
        for x in range(cx - 11, cx + 12):
            if math.hypot(x - cx, y - cy) <= 10.5 and math.hypot(x - cx - 5, y - cy + 2) > 9:
                c.px(x, y, SA[5] if x < cx - 3 else SA[4])
    c.px(cx - 9, cy - 3, PL[5])


def ridge(c, base, amp, freq, phase, top_col, lit, shade, step=0, bottom=H, slope=0.0):
    """Dune silhouette: filled below the ridge, with a lit crest line and a shaded far slope."""
    prev = None
    for x in range(W):
        y = base + amp * math.sin(x * freq + phase) + amp * .5 * math.sin(x * freq * 2.3 + phase * 1.7) + slope * (x - 160)
        y = int(round(y))
        for yy in range(y, bottom):
            col = top_col
            if yy == y:
                col = lit
            else:
                # shadow side: where the ridge descends to the right, shade fades down from the crest
                slope_d = prev is not None and y > prev
                if slope_d and yy < y + 4 + (x % 3):
                    col = shade
                elif not slope_d and yy < y + 2:
                    col = mix(top_col, lit, .5)
            c.px(x, yy, col)
        prev = y


def building(c, x, y, w, h, face, side, roof, win=None, dome=None):
    c.r(x, y, x + w - 1, y + h - 1, face)
    c.vl(x + w - 1, y, y + h - 1, side)
    c.hl(x - 1, x + w, y, roof); c.hl(x, x + w - 1, y + 1, mix(face, roof, .3))
    for k in range(y + 3, y + h - 1, 4):
        c.hl(x, x + w - 2, k, mix(face, side, .35))
    if dome:
        r = w // 2 - 1
        for yy in range(-r, 1):
            for xx in range(-r, r + 1):
                if xx * xx + yy * yy * 1.0 <= r * r + .5:
                    col = TL[2] if xx > -r // 3 else TL[3]
                    if xx > r // 2:
                        col = TL[1]
                    c.px(x + w // 2 + xx, y + yy - 1, col)
        c.px(x + w // 2, y - r - 2, GO[4]); c.px(x + w // 2, y - r - 3, GO[3])
        c.px(x + w // 2 - 1, y - r // 2 - 2, TL[4])
    for (wx, wy) in (win or []):
        c.px(x + wx, y + wy, GO[4]); c.px(x + wx, y + wy + 1, GO[3])


def tower(c, x, y, w, h, face, side, lit):
    """Slender lamp tower; x = centre."""
    c.r(x - w // 2, y, x + w // 2, y + h, face); c.vl(x + w // 2, y, y + h, side)
    c.r(x - w // 2 - 1, y, x + w // 2 + 1, y + 1, mix(face, side, .4))
    c.r(x - 2, y - 5, x + 2, y - 1, VD[0] if not lit else FI[3])
    if lit:
        c.px(x, y - 4, FI[5]); c.px(x - 1, y - 3, FI[4]); c.px(x, y - 3, FI[5]); c.px(x + 1, y - 3, FI[4])
        for yy in range(y - 12, y + 3):
            for xx in range(x - 6, x + 7):
                d = math.hypot(xx - x, (yy - (y - 3)) * 1.2)
                if d < 6 and (6 - d) > BAYER[yy % 4][xx % 4] + 2 and c.get(xx, yy)[:3] not in (FI[3], FI[4], FI[5]):
                    c.px(xx, yy, mix(c.get(xx, yy)[:3], FI[3], .35))
    c.poly([(x - 3, y - 5), (x + 3, y - 5), (x, y - 11)], TL[2] if not lit else TL[3])
    c.vl(x + 1, y - 9, y - 6, TL[1]); c.px(x, y - 12, GO[4])
    c.px(x - 1, y + 6, GO[3] if lit else VD[1]); c.px(x - 1, y + 14, GO[3] if lit else VD[1])


def great_lamp(c, cx, top, base):
    face, side = PL[1], PL[0]
    # tapered shaft with bands
    for y in range(top + 14, base):
        t = (y - top) / (base - top)
        hw = int(4 + 4 * t)
        c.r(cx - hw, y, cx + hw, y, face)
        c.px(cx + hw, y, side); c.px(cx + hw - 1, y, side)
        c.px(cx - hw, y, PL[2])
    for yy in range(top + 20, base, 9):
        hw = int(4 + 4 * (yy - top) / (base - top)) + 1
        c.hl(cx - hw, cx + hw, yy, PL[0])
    for yy in (top + 26, top + 40):
        c.px(cx - 1, yy, ST[2]); c.px(cx + 1, yy, ST[2]); c.vl(cx, yy, yy + 2, VD[1])
    # balcony and lamp chamber
    c.r(cx - 9, top + 11, cx + 9, top + 13, PL[2]); c.hl(cx - 9, cx + 9, top + 11, PL[3]); c.hl(cx - 9, cx + 9, top + 13, PL[0])
    for xx in range(cx - 8, cx + 9, 3):
        c.vl(xx, top + 9, top + 10, PL[1])
    c.hl(cx - 9, cx + 9, top + 8, PL[2])
    c.r(cx - 6, top + 1, cx + 6, top + 8, GO[1]); c.vl(cx + 6, top + 1, top + 8, GO[0])
    c.r(cx - 5, top + 2, cx + 5, top + 7, VD[0])                 # unlit lamp room: dark
    c.px(cx - 4, top + 3, VD[3]); c.px(cx - 3, top + 3, VD[2])
    for xx in (cx - 2, cx + 2):
        c.vl(xx, top + 2, top + 7, GO[1])
    c.poly([(cx - 8, top + 1), (cx + 8, top + 1), (cx, top - 9)], GO[2])
    c.poly([(cx - 8, top + 1), (cx - 1, top + 1), (cx - 1, top - 6)], GO[3]) if False else None
    c.ln(cx - 7, top, cx - 1, top - 7, GO[4]); c.vl(cx, top - 14, top - 9, GO[3]); c.px(cx, top - 15, GO[5])
    c.el(cx - 1, top - 12, cx + 1, top - 10, GO[4])


def town(c):
    hz = 128      # town ground line
    # far houses
    far = PL[0]
    for (x, w, h) in ((54, 14, 14), (70, 12, 18), (88, 18, 12), (224, 16, 16), (242, 14, 12), (256, 18, 18)):
        building(c, x, hz - h - 6, w, h + 6, mix(PL[1], VI[1], .35), mix(PL[0], VI[0], .4), TR[2])
    # towers with lit lamps
    tower(c, 112, 78, 5, 44, PL[1], PL[0], True)
    tower(c, 214, 84, 5, 40, PL[1], PL[0], True)
    tower(c, 40, 96, 4, 32, mix(PL[1], VI[1], .3), PL[0], False)
    tower(c, 282, 98, 4, 30, mix(PL[1], VI[1], .3), PL[0], False)
    # main buildings behind the wall
    building(c, 70, 98, 26, 30, PL[2], PL[1], TR[3], [(5, 8), (13, 8), (20, 8), (5, 17), (20, 18)], dome=True)
    building(c, 128 - 40 + 14, 104, 22, 24, PL[1], PL[0], TR[3], [(4, 8), (14, 9)])
    building(c, 192, 100, 24, 28, PL[2], PL[1], TR[3], [(6, 8), (16, 8), (16, 17)], dome=True)
    building(c, 222, 108, 22, 20, PL[1], PL[0], TR[2], [(5, 6)])
    building(c, 244, 96, 20, 32, PL[2], PL[1], TR[3], [(5, 9), (12, 9), (12, 19)])
    building(c, 52, 106, 20, 22, PL[1], PL[0], TR[2], [(6, 6)])
    great_lamp(c, 160, 70, 130)
    # city wall with crenellations and a gate
    c.r(36, 126, 284, 140, PL[1]); c.r(36, 126, 284, 127, PL[3]); c.hl(36, 284, 128, PL[2])
    for x in range(36, 284, 6):
        c.r(x, 122, x + 3, 125, PL[2]); c.hl(x, x + 3, 122, PL[3]); c.vl(x + 3, 122, 125, PL[1])
    for x in range(36, 284, 12):
        c.vl(x, 130, 139, PL[0])
    c.r(36, 140, 284, 143, PL[0])
    c.r(150, 129, 170, 143, PL[2])
    c.r(153, 131, 167, 143, VD[0]); c.r(154, 129, 166, 131, VD[0]); c.hl(152, 168, 129, PL[3]); c.hl(153, 167, 130, PL[0])
    for yy in range(133, 143):                  # lit passage in the gate
        c.px(160, yy, FI[2] if yy % 2 else FI[1])
    for (x, y) in ((60, 132), (84, 133), (118, 132), (200, 133), (232, 132), (260, 134)):
        c.px(x, y, GO[4]); c.px(x, y + 1, GO[3])
    for x in (146, 174):
        tower(c, x, 112, 4, 18, PL[2], PL[1], True)


def dunes(c):
    ridge(c, 136, 3, 0.035, 0.5, mix(TR[1], VI[1], .3), TR[3], TR[0])
    ridge(c, 146, 5, 0.022, 2.0, SA[0], mix(SA[2], FI[2], .35), mix(SA[0], VI[0], .5), slope=0.0)
    # left and right foreground dunes, big and layered
    ridge(c, 158, 7, 0.018, 4.4, SA[1], SA[3], SA[0], slope=0.12)
    ridge(c, 168, 6, 0.02, 0.9, mix(SA[1], SA[2], .4), SA[4], SA[0], slope=-0.1)


def path(c):
    # caravan path winding from the gate toward the viewer
    for y in range(143, H):
        t = (y - 143) / (H - 143)
        cx = 160 + 34 * math.sin(t * 3.3) * t + 0
        hw = 4 + 22 * t
        for x in range(int(cx - hw), int(cx + hw) + 1):
            e = abs(x - cx) / hw
            col = SA[3]
            if e > .85:
                col = SA[2]
            if (x + y) % 7 == 0 and e < .6:
                col = SA[4]
            if e > .93:
                col = SA[1]
            c.px(x, y, col)
        if y % 6 == 0:       # wheel ruts
            c.px(int(cx - hw * .4), y, SA[2]); c.px(int(cx + hw * .4), y, SA[2])
    return lambda t: (160 + 34 * math.sin(t * 3.3) * t, 143 + t * (H - 143))


def caravan(c, pos):
    for i, t in enumerate((0.22, 0.42, 0.6)):
        x, y = pos(t)
        x, y = int(x), int(y)
        s = 1 if t < .5 else 2
        # camel + rider silhouette (dark)
        col = VD[1]
        c.r(x - 4 * s, y - 3 * s, x + 3 * s, y - 1 * s, col)          # body
        c.r(x + 2 * s, y - 6 * s, x + 3 * s, y - 3 * s, col); c.r(x + 3 * s, y - 6 * s, x + 4 * s, y - 5 * s, col)  # neck/head
        for lx in (-3, 2):
            c.vl(x + lx * s, y, y + 2 * s, col)
        c.r(x - 2 * s, y - 6 * s, x - 1 * s, y - 4 * s, RD[1])       # rider
        c.px(x - 2 * s, y - 7 * s, VD[0])
        c.px(x, y - 4 * s, GO[3])                                      # lantern glint on the pack
        # long shadow
        for k in range(1, 4 * s):
            c.px(x - 4 * s - k, y + 2 * s, mix(c.get(x - 4 * s - k, y + 2 * s)[:3], VD[0], .35))


def make():
    c = Cv(W, H, VD[0])
    sky(c)
    stars(c)
    moon(c)
    ridge(c, 124, 2, 0.05, 0.3, mix(VI[2], TR[1], .5), mix(TR[3], VI[3], .5), VI[1])
    town(c)
    dunes(c)
    pos = path(c)
    caravan(c, pos)
    # vignette at the bottom corners: deeper foreground
    for y in range(150, H):
        for x in range(W):
            d = max(abs(x - 160) / 160.0, 0)
            if d > .72 and (d - .72) * 9 > BAYER[y % 4][x % 4] + (H - y) / 10.0 - 1:
                c.px(x, y, mix(c.get(x, y)[:3], VI[0], .5))
    return c
