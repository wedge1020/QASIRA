"""Three 80x80 bosses (idle A, idle B, attack, hurt): ORRERY, SERPENT (moon serpent), SUNKING."""
import math
from pixlib import *

# ---------------------------------------------------------------------------- shared bits
GOLD = [col("gold", i) for i in range(6)]
SILV = [(46, 50, 86, 255), (84, 92, 134, 255), (128, 140, 176, 255), (176, 190, 214, 255), (216, 226, 242, 255), (250, 252, 255, 255)]


def line(cv, a, b, c):
    n = int(max(abs(b[0] - a[0]), abs(b[1] - a[1]))) or 1
    for i in range(n + 1):
        t = i / n
        cv.p(int(round(a[0] + (b[0] - a[0]) * t)), int(round(a[1] + (b[1] - a[1]) * t)), c)


def dot(cv, x, y, c):
    cv.p(int(round(x)), int(round(y)), c)


def disc(cv, cx, cy, r, c):
    for p in ell(cx, cy, r, r):
        cv.p(p[0], p[1], c)


def sphere(cv, cx, cy, r, rmp, base=3, edge=None):
    """Small shaded ball, light from the top left."""
    cols = ramp(rmp) if isinstance(rmp, str) else rmp
    m = ell(cx, cy, r, r)
    for (x, y) in m:
        d = math.hypot(x + .5 - (cx - r * .35), y + .5 - (cy - r * .35)) / (r * 1.5)
        i = base + 1 - int(d * 3.2)
        cv.p(x, y, cols[max(0, min(len(cols) - 1, i))])
    if edge:
        for (x, y) in m - erode(m, 1):
            cv.p(x, y, edge)
    hx, hy = int(cx - r * .45), int(cy - r * .5)
    cv.p(hx, hy, cols[min(len(cols) - 1, base + 2)])


def dither(cv, m, c, parity=0, only_empty=True):
    for (x, y) in m:
        if (x + y) % 2 == parity and (not only_empty or not cv.g(x, y)[3]):
            cv.p(x, y, c)


def tint_hurt(cv, keep):
    cv.tint(.6, keep)
    return cv


# =========================================================================== ORRERY
def rot_x(p, a):
    x, y, z = p
    return (x, y * math.cos(a) - z * math.sin(a), y * math.sin(a) + z * math.cos(a))


def rot_y(p, a):
    x, y, z = p
    return (x * math.cos(a) + z * math.sin(a), y, -x * math.sin(a) + z * math.cos(a))


def ring_pts(R, yaw, incl, cam, n=72, plane="eq", spin=0.0):
    """Points of a ring in 3D: plane 'eq' (horizontal), 'mer' (vertical, at yaw), 'inc' (inclined about the yaw axis)."""
    out = []
    for i in range(n + 1):
        t = i / n * 2 * math.pi + spin
        if plane == "eq":
            p = (R * math.cos(t), 0.0, R * math.sin(t))
            p = rot_y(p, yaw)
        elif plane == "mer":
            p = (0.0, R * math.sin(t), R * math.cos(t))
            p = rot_y(p, yaw)
        else:
            p = (R * math.cos(t), 0.0, R * math.sin(t))
            p = rot_x(p, incl)
            p = rot_y(p, yaw)
        p = rot_x(p, cam)
        out.append(p)
    return out


def split_runs(pts, cx, cy):
    """Split projected points into contiguous front (z>0) and back runs."""
    runs = []
    cur = []
    side = None
    for (x, y, z) in pts:
        s = z >= 0
        if side is None:
            side = s
        if s != side:
            if cur:
                cur.append((x + cx, y + cy))
                runs.append((side, cur))
            cur = [(x + cx, y + cy)]
            side = s
        else:
            cur.append((x + cx, y + cy))
    if cur:
        runs.append((side, cur))
    return runs


def draw_ring(cv, runs, front, width, base_front=4, base_back=2, ramp_=None):
    for side, pts in runs:
        if side != front or len(pts) < 2:
            continue
        m = thick(pts, width / 2.0)
        paint(cv, m, ramp_ or GOLD, base_front if front else base_back, 1, edge=col("gold", 0), deep=False)
        if front:
            for (x, y) in pts[1::3]:
                dot(cv, x - 0.5, y - 0.5, col("gold", 5))


def cog(cv, cx, cy, r, teeth, ph, body=3, hole=True):
    m = ell(cx, cy, r, r)
    for k in range(teeth):
        a = k * 2 * math.pi / teeth + ph
        tx, ty = cx + math.cos(a) * (r + 1.5), cy + math.sin(a) * (r + 1.5)
        m |= ell(tx, ty, 1.5, 1.5)
    paint(cv, m, GOLD, body, 1, edge=col("gold", 0))
    if hole:
        disc(cv, cx, cy, max(1.2, r * .35), col("void", 0))
        dot(cv, cx, cy, col("gold", 3))
    for k in range(4):
        a = k * math.pi / 2 + ph
        line(cv, (cx + math.cos(a) * r * .4, cy + math.sin(a) * r * .4), (cx + math.cos(a) * r * .85, cy + math.sin(a) * r * .85), col("gold", 1))


PLANET = {"red": ("red", 3), "teal": ("teal", 3), "violet": ("violet", 3), "gold": ("gold", 3), "ice": ("ice", 3)}


def orrery_frame(f):
    cv = Cv(80, 80)
    cx, cy = 40, 33
    ph = {"a": 0.0, "b": 0.5, "w": 1.1, "h": 0.0}[f]
    atk = f == "w"
    dy = 1 if f == "b" else 0
    cy += dy
    cam = 0.34
    k = 1.05 if atk else 1.0
    R1, R2, R3, R4 = 31.5 * k, 28.5 * k, 27.5 * k, 20 * k
    yaw = 0.35 + ph
    rings = [
        ("eq", R1, yaw * .3, 0.0, 4.6),
        ("mer", R2, yaw + 0.0, 0.0, 4.4),
        ("mer", R3, yaw + 1.2, 0.0, 4.0),
        ("inc", R4, yaw * 1.5 + 0.5, 0.75, 3.6),
    ]
    allruns = []
    for (pl, R, yw, inc, w) in rings:
        allruns.append((ring_pts(R, yw, inc, cam, plane=pl), w))
    runs = [(split_runs(pts, cx, cy), w) for pts, w in allruns]

    # ------------------------------------------------ lower pendulum / base (behind everything, at the south pole)
    py = cy + 33
    chain = [(cx, py - 3), (cx, py + 2)]
    # ------------------------------------------------ back halves of the rings
    for r_, w in runs:
        draw_ring(cv, r_, False, w, base_back=2)
    # spokes tying the core to the equatorial ring
    for a in (0.0, math.pi / 2, math.pi, 3 * math.pi / 2):
        ex = cx + math.cos(a + yaw * .3) * 15
        ey = cy + math.sin(a + yaw * .3) * 15 * math.sin(cam) * 1.0
        line(cv, (cx, cy), (ex, ey), col("gold", 1))
    # back planets
    planets = [(0, 0.9 + ph * 1.3, "red", 3.8), (3, 3.9 + ph * 1.7, "teal", 4.2), (1, 4.6 - ph * 1.1, "violet", 5.0), (0, 3.4 + ph * 1.3, "gold", 3.2)]
    pl_pts = []
    for (ri, t, cname, r) in planets:
        pl, R, yw, inc, w = rings[ri]
        p = ring_pts(R, yw, inc, cam, n=1, plane=pl, spin=t)[0]
        pl_pts.append((p[2], p[0] + cx, p[1] + cy, cname, r))
    for (z, x, y, cname, r) in sorted(pl_pts):
        if z < 0:
            sphere(cv, x, y, r, *PLANET[cname], edge=col("void", 0))
    # ------------------------------------------------ front halves of the rings
    for r_, w in runs:
        draw_ring(cv, r_, True, w, base_front=4)
    # ------------------------------------------------ the core: iris mechanism around one blue eye
    rr = 14 if not atk else 15
    # outer brass housing
    paint(cv, ell(cx, cy, rr, rr), GOLD, 3, 2, edge=col("gold", 0), deep=True)
    for k_ in range(12):
        a = k_ * math.pi / 6 + ph * .5
        line(cv, (cx + math.cos(a) * (rr - 1), cy + math.sin(a) * (rr - 1)), (cx + math.cos(a) * (rr - 4.5), cy + math.sin(a) * (rr - 4.5)), col("gold", 1))
        dot(cv, cx + math.cos(a + .26) * (rr - 2), cy + math.sin(a + .26) * (rr - 2), col("gold", 5))
    disc(cv, cx, cy, rr - 5, col("void", 0))
    dither(cv, ell(cx, cy, rr - 2.2, rr - 2.2) - ell(cx, cy, rr - 4.4, rr - 4.4), col("ice", 2), 0, only_empty=False)
    # the eye: glowing blue
    er = rr - 6 + (1 if atk else 0)
    ICE = [col("indigo", 1), col("indigo", 3), col("ice", 2), col("ice", 3), col("ice", 4), col("ice", 5)]
    for (r_, c) in ((er, ICE[1]), (er - 1.0, ICE[2]), (er - 2.2, ICE[3]), (er - 3.6, ICE[4])):
        disc(cv, cx, cy, max(r_, 1), c)
    # iris fibres
    for k_ in range(16):
        a = k_ * math.pi / 8
        line(cv, (cx + math.cos(a) * 2.5, cy + math.sin(a) * 2.5), (cx + math.cos(a) * (er - 1), cy + math.sin(a) * (er - 1)), ICE[2] if k_ % 2 else ICE[3])
    disc(cv, cx, cy, er - 3.2, ICE[4])
    # pupil: vertical slit, wider when attacking
    look = {"a": 0, "b": 1, "w": 0, "h": -1}[f]
    pw = 1.2 if not atk else 2.0
    for p in ell(cx + look, cy, pw, 3.6 if not atk else 4.4):
        cv.p(p[0], p[1], col("void", 0))
    for p in ell(cx + look, cy, pw * .5, 2.6):
        cv.p(p[0], p[1], col("indigo", 1))
    # catchlights
    dot(cv, cx - 3, cy - 3, (255, 255, 255, 255)); dot(cv, cx - 2, cy - 3, ICE[5]); dot(cv, cx - 3, cy - 2, ICE[5])
    dot(cv, cx + 3, cy + 3, ICE[5])
    # graduations on the equator
    for k_ in range(24):
        t = k_ * math.pi / 12
        p = ring_pts(R1, yaw * .3, 0, cam, n=1, plane="eq", spin=t)[0]
        if p[2] > 0:
            dot(cv, p[0] + cx, p[1] + cy - 0.0, col("gold", 1) if k_ % 3 else col("gold", 5))
    # teal gems where the meridians cross the equator front
    for (ri, t) in ((1, 0.0), (1, math.pi), (2, 0.0), (2, math.pi)):
        pl, R, yw, inc, w = rings[ri]
        p = ring_pts(R, yw, inc, cam, n=1, plane=pl, spin=t)[0]
    # front planets
    for (z, x, y, cname, r) in sorted(pl_pts):
        if z >= 0:
            sphere(cv, x, y, r, *PLANET[cname], edge=col("void", 0))
    # a tiny moon around the violet planet
    for (z, x, y, cname, r) in pl_pts:
        if cname == "violet":
            a = 1.3 + ph * 2.5
            sphere(cv, x + math.cos(a) * 7, y + math.sin(a) * 4, 1.6, "plaster", 4, edge=col("void", 0))
            if z >= 0:
                # little ring on the violet planet
                for t in range(0, 360, 12):
                    xx = x + math.cos(math.radians(t)) * 7
                    yy = y + math.sin(math.radians(t)) * 2.0
                    if math.sin(math.radians(t)) > 0 or True:
                        dot(cv, xx, yy, col("violet", 4))
    # ------------------------------------------------ poles: crown finial on top, cradle and plumb crystal below
    top = int(cy - R2 - 2)
    paint(cv, ell(cx, top + 2, 4.2, 3.0), GOLD, 4, 1, edge=col("gold", 0))
    for dx in (-2, 0, 2):
        cv.r(cx + dx, top - 2 - (1 if dx == 0 else 0), cx + dx, top, col("gold", 4))
    dot(cv, cx, top - 3, col("teal", 5))
    bot = int(cy + R2 + 1)
    # cradle: ring, hull, struts
    for sgn in (-1, 1):
        strut = thick(bez((cx + sgn * 6, bot - 3), (cx + sgn * 17, bot - 2), (cx + sgn * 15, bot + 4), 10), 1.6, 1.2)
        paint(cv, strut, GOLD, 3, 1, edge=col("gold", 0), hi=False)
    hull = polym([(cx - 14, bot + 2), (cx + 14, bot + 2), (cx + 8, bot + 9), (cx - 8, bot + 9)])
    paint(cv, hull, GOLD, 3, 1, edge=col("gold", 0), deep=True)
    for xx in range(cx - 9, cx + 10, 3):
        line(cv, (xx, bot + 3), (xx * .8 + cx * .2, bot + 8), col("gold", 1))
    paint(cv, ell(cx, bot + 2, 14.5, 3.4), GOLD, 4, 1, edge=col("gold", 0))
    for xx in range(cx - 10, cx + 11, 4):
        dot(cv, xx, bot + 2, col("gold", 5))
    crys = polym([(cx, bot + 8), (cx + 5, bot + 12), (cx, min(79, bot + 17)), (cx - 5, bot + 12)])
    paint(cv, crys, "teal", 4, 1, edge=col("teal", 1), hi=True)
    dot(cv, cx - 2, bot + 11, col("teal", 5)); dot(cv, cx - 1, bot + 10, col("ice", 5))
    # cogs mounted on the frame
    cog(cv, cx - 28, cy + 22, 7.5, 10, ph * 1.4 + 0.2)
    cog(cv, cx + 28, cy - 20, 5.5, 8, -ph * 1.9 + 0.5)
    cog(cv, cx + 30, cy + 18, 4.0, 7, ph * 2.2)
    cv.outline(OL)
    # energy: lightning arcs and a halo around the eye (after the outline, so they stay clean)
    if atk:
        for k_ in range(10):
            a = k_ * math.pi / 5 + .25
            r0, r1 = rr + 1, rr + 6 + (k_ % 3) * 2
            x0, y0 = cx + math.cos(a) * r0, cy + math.sin(a) * r0
            x1, y1 = cx + math.cos(a) * r1, cy + math.sin(a) * r1
            mid = ((x0 + x1) / 2 + (2 if k_ % 2 else -2) * math.sin(a), (y0 + y1) / 2 - (2 if k_ % 2 else -2) * math.cos(a))
            line(cv, (x0, y0), mid, col("ice", 4)); line(cv, mid, (x1, y1), col("ice", 5))
            dot(cv, x1, y1, (255, 255, 255, 255))
        for k_ in range(0, 360, 6):
            a = math.radians(k_)
            for rr_, c in ((rr + 2.5, col("ice", 3)),):
                x, y = cx + math.cos(a) * rr_, cy + math.sin(a) * rr_
                if k_ % 12 == 0:
                    dot(cv, x, y, c)
    else:
        for (dx, dy_) in ((-4, -10), (5, 9), (-8, 7), (9, -7)):
            if cv.g(cx + dx, cy + dy_)[3] == 0:
                dot(cv, cx + dx, cy + dy_, col("ice", 5))
    return cv


def orrery():
    c = [orrery_frame(f) for f in "abwh"]
    c[3].tint(.62, col("void", 0))
    return c


# =========================================================================== SERPENT (moon serpent)
VOIDE = col("void", 0)


def torus(cv, cx, cy, rx, ry, r, base=3, top_light=True, edge=None):
    """Elliptic coil of radius r: shaded so the top is lit and the underside dark."""
    pts = [(cx + math.cos(t * math.pi / 40) * rx, cy + math.sin(t * math.pi / 40) * ry) for t in range(81)]
    m = thick(pts, r)
    for (x, y) in m:
        u = (x + .5 - cx) / rx
        u = max(-1, min(1, u))
        yc_f = cy + ry * math.sqrt(max(0, 1 - u * u))
        yc_b = cy - ry * math.sqrt(max(0, 1 - u * u))
        yc = yc_f if abs(y + .5 - yc_f) <= abs(y + .5 - yc_b) else yc_b
        v = (y + .5 - yc) / r                     # -1 top .. +1 bottom
        i = base + 1.2 - (v + 1) * 1.55 + (0.5 if (yc == yc_f) else -0.4)
        # keep the front arc brighter than the back one
        tone = SILV[max(0, min(5, int(round(i))))]
        cv.p(x, y, tone)
    for (x, y) in m - erode(m, 1):
        cv.p(x, y, edge or SILV[0])
    return m


def sprinkle(cv, m, c, step=5, off=0):
    inner = erode(m, 2)
    for (x, y) in inner:
        if (x * 2 + y * 3 + off) % step == 0:
            cv.p(x, y, c)


def serpent_frame(f):
    cv = Cv(80, 80)
    atk = f == "w"
    sway = {"a": 0, "b": 2, "w": 0, "h": -2}[f]
    bob = {"a": 0, "b": 1, "w": 0, "h": 0}[f]
    # ------------------------------------------------ coils: three stacked tori, bottom to top
    torus(cv, 40, 66.5, 34, 7.0, 5.2, base=3)
    # tail tip curling up on the right
    tailp = bez((72, 64), (84, 60), (75, 49), 16)
    tm = thick(tailp, 4.4, .5)
    for (x, y) in tm:
        cv.p(x, y, SILV[3] if (x - y) % 7 else SILV[2])
    paint(cv, tm, SILV, 3, 1, edge=SILV[0])
    torus(cv, 40, 58.5, 26.5, 6.0, 5.0, base=3)
    torus(cv, 40, 51.5, 19, 4.6, 4.6, base=3)
    for (cx_, cy_, rx_, ry_, r_) in ((40, 66.5, 34, 7.0, 5.2), (40, 58.5, 26.5, 6.0, 5.0)):
        for t in range(0, 360, 14):
            x = cx_ + math.cos(math.radians(t)) * rx_
            y = cy_ + math.sin(math.radians(t)) * ry_
            if math.sin(math.radians(t)) > 0.2:
                dot(cv, x, y + 1, col("plaster", 5) if t % 28 == 0 else SILV[5])
    for (cx_, cy_, rx_, ry_, r_) in ((40, 66.5, 34, 7.0, 5.2), (40, 58.5, 26.5, 6.0, 5.0), (40, 51.5, 19, 4.6, 4.6)):
        for t in range(0, 181, 9):
            x = cx_ + math.cos(math.radians(t)) * rx_
            y = cy_ + math.sin(math.radians(t)) * ry_
            for k in range(2, 5):
                cv.p(int(x), int(y) + k - 1, SILV[2]) if cv.g(int(x), int(y) + k - 1)[3] else None
    # ------------------------------------------------ hood: smooth fan with a teal rim
    hx = 40 + sway
    hy = 28
    wid = 22 if not atk else 25
    hood = ell(hx, hy, wid, 16.5) | polym([(hx - wid + 3, hy + 3), (hx + wid - 3, hy + 3), (hx + 7, 50), (hx - 7, 50)])
    hood = {p for p in hood if p[1] >= 11 and p[1] <= 50}
    neckm = thick([(hx, 40), (40 + sway * .3, 50)], 7.5)
    paint(cv, hood | neckm, SILV, 3, 2, edge=SILV[0], deep=True)
    # darker underside shade on the right of the hood (light from upper left)
    for (x, y) in hood:
        if x > hx + wid * .55 and (x, y) in erode(hood, 3):
            cv.p(x, y, SILV[2])
    # teal ribbed rim
    rim = hood - erode(hood, 2)
    for (x, y) in rim:
        if y < 46:
            cv.p(x, y, col("teal", 3) if (x + y) % 4 else col("teal", 4))
    for (x, y) in hood - erode(hood, 1):
        cv.p(x, y, col("teal", 0))
    # ribs
    for k in range(-5, 6):
        a = -math.pi / 2 + k * 0.30
        ex, ey = hx + math.cos(a) * (wid - 4), hy + math.sin(a) * 12
        line(cv, (hx + k * 0.9, hy - 5), (ex, ey + (1 if abs(k) > 3 else 0)), SILV[2])
    sprinkle(cv, hood, SILV[4], 13, 1)
    # ventral belly plates in the neck
    for y in range(42, 52, 2):
        cv.r(hx - 2, y, hx + 2, y, col("plaster", 5) if (y % 4 == 0) else col("plaster", 4))
    # ------------------------------------------------ crescent mark (a waning moon with a star), glowing teal
    my = 38
    cres = ell(hx - 3, my, 8.6, 8.6) - ell(hx + 0.6, my - .6, 7.4, 7.6)
    cres = {p for p in cres if p[1] <= 46}
    for (x, y) in dilate(cres, 1) - cres:
        if cv.g(x, y)[3]:
            cv.p(x, y, col("teal", 1))
    paint(cv, cres, "teal", 4, 1, edge=col("teal", 2), hi=True)
    for (x, y) in cres:
        if (x - 1, y) not in cres:
            cv.p(x, y, col("ice", 5) if (x + y) % 2 else col("teal", 5))
    sx, sy = hx + 6, my - 1
    dot(cv, sx, sy, col("ice", 5))
    for (ox, oy) in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        dot(cv, sx + ox, sy + oy, col("teal", 5))
    dot(cv, sx, sy - 2, col("teal", 4)); dot(cv, sx, sy + 2, col("teal", 4)); dot(cv, sx - 2, sy, col("teal", 4)); dot(cv, sx + 2, sy, col("teal", 4))
    # glimmers either side
    for (dx, dy_) in ((-16, 22), (17, 24), (-14, 36), (15, 38)):
        x, y = hx + dx, dy_
        dot(cv, x, y, col("ice", 5))
        for (ox, oy) in ((-1, 0), (1, 0), (0, -1), (0, 1)):
            dot(cv, x + ox, y + oy, col("ice", 3))
    # ------------------------------------------------ head (front on)
    hdx = hx + (1 if f == "b" else 0)
    hdy = 16 + (6 if atk else 0) + bob
    head = ell(hdx, hdy, 10.8, 8.6) | polym([(hdx - 9, hdy + 2), (hdx + 9, hdy + 2), (hdx + 6, hdy + 12), (hdx - 6, hdy + 12)])
    paint(cv, head, SILV, 4, 1, edge=SILV[0], deep=False)
    for (x, y) in head:
        if cv.g(x, y) == SILV[4]:
            cv.p(x, y, SILV[5])
    for (x, y) in head:
        if x > hdx + 4 and (x, y) in erode(head, 1):
            cv.p(x, y, SILV[3])
    sprinkle(cv, head, SILV[2], 8, 3)
    # brow ridges and a small teal gem on the forehead
    for sgn in (-1, 1):
        line(cv, (hdx + sgn * 2, hdy - 3), (hdx + sgn * 9, hdy - 5), SILV[2])
        line(cv, (hdx + sgn * 2, hdy - 4), (hdx + sgn * 8, hdy - 6), SILV[5])
    cv.r(int(hdx) - 1, int(hdy) - 7, int(hdx), int(hdy) - 5, col("teal", 4))
    dot(cv, hdx - 1, hdy - 7, col("teal", 5))
    # eyes
    for sgn in (-1, 1):
        ex = hdx + sgn * 5.5
        ey = hdy - 1
        for p in ell(ex, ey, 3.6, 2.6):
            cv.p(p[0], p[1], col("teal", 1))
        for p in ell(ex, ey, 3.0, 2.0):
            cv.p(p[0], p[1], col("teal", 3))
        for p in ell(ex, ey + .2, 2.2, 1.4):
            cv.p(p[0], p[1], col("teal", 4))
        for p in ell(ex - sgn * .6, ey, 1.2, 1.0):
            cv.p(p[0], p[1], col("teal", 5))
        xx = int(ex) - (0 if sgn < 0 else 0)
        cv.r(xx, int(ey) - 1, xx, int(ey) + 1, VOIDE)
        dot(cv, ex - sgn * 2, ey - 1, (255, 255, 255, 255))
    # nostrils, mouth, fangs, tongue
    dot(cv, hdx - 1, hdy + 5, VOIDE); dot(cv, hdx + 1, hdy + 5, VOIDE)
    my2 = int(hdy) + 8
    if atk:
        cv.r(hdx - 8, hdy + 5, hdx + 7, hdy + 15, VOIDE)
        cv.r(hdx - 7, hdy + 6, hdx + 6, hdy + 14, col("red", 1))
        cv.r(hdx - 5, hdy + 10, hdx + 4, hdy + 14, col("red", 3))
        for sgn in (-1, 1):
            xx = hdx + (-6 if sgn < 0 else 5)
            for k in range(7):
                dot(cv, xx, hdy + 6 + k, col("plaster", 5)); dot(cv, xx + sgn * 1, hdy + 6 + k, col("plaster", 4)) if k < 3 else None
        line(cv, (hdx, hdy + 14), (hdx, hdy + 18), col("violet", 3))
        line(cv, (hdx, hdy + 18), (hdx - 3, hdy + 21), col("violet", 4)); line(cv, (hdx, hdy + 18), (hdx + 3, hdy + 21), col("violet", 4))
    else:
        cv.r(hdx - 6, my2, hdx + 5, my2, VOIDE)
        dot(cv, hdx - 7, my2 - 1, VOIDE); dot(cv, hdx + 6, my2 - 1, VOIDE)
        for xx in (hdx - 5, hdx + 4):
            cv.r(xx, my2 + 1, xx, my2 + 3, col("plaster", 5))
            dot(cv, xx, my2 + 4, col("plaster", 3))
        tl = 4 + (1 if f == "b" else 0)
        line(cv, (hdx, my2 + 1), (hdx, my2 + tl), col("violet", 3))
        dot(cv, hdx - 1, my2 + tl + 1, col("violet", 4)); dot(cv, hdx + 1, my2 + tl + 1, col("violet", 4))
    cv.outline(OL)
    # drifting moon-dust, added after the outline so the motes stay clean
    for (mx, my_) in ((6, 40), (73, 36), (10, 28), (68, 46), (4, 52), (76, 30), (12, 12), (66, 14)):
        dot(cv, mx, my_, col("ice", 5)); dot(cv, mx, my_ + 1, col("ice", 3)) if (mx + my_) % 2 else None
        dot(cv, mx - 1, my_, col("ice", 2)) if (mx * my_) % 3 == 0 else None
    return cv


def serpent():
    c = [serpent_frame(f) for f in "abwh"]
    c[3].tint(.62, col("void", 0))
    return c


# =========================================================================== SUNKING (undead sun pharaoh)
BAND = [col("plaster", i) for i in range(6)]
BANDL = [col("sand", i) for i in range(6)]


def wraps(cv, m, k=5, c0=None, c1=None, a=1):
    """Diagonal bandage seams over mask m."""
    c0 = c0 or BAND[1]
    c1 = c1 or BAND[5]
    inner = erode(m, 1)
    for (x, y) in inner:
        v = (x * a + y * 2) % k
        if v == 0:
            cv.p(x, y, c0)
        elif v == 1:
            cv.p(x, y, c1)


def streamer(cv, pts, w0, w1, base=3, sway_c=None):
    m = thick(pts, w0, w1)
    paint(cv, m, BAND, base, 1, edge=BAND[0], deep=False)
    wraps(cv, m, 6, BAND[2], BAND[5])
    return m


def robe_poly(ph, sw=1.0):
    """Outline of the floating bandage robe: shoulders -> waist -> ragged flared hem."""
    pts = [(25, 44), (55, 44), (56, 52), (53, 60)]
    # right side flare down to the hem with tatters
    hem = []
    n = 9
    for i in range(n + 1):
        t = i / n
        x = 53 + 7 * t
        y = 60 + 17 * t + (3 if i % 2 else 0) * (1 if t > .1 else 0) + math.sin(ph + i) * 1.2
        hem.append((x, y))
    right = [(53 + 6 * math.sin(t * 1.6), 60 + t * 12) for t in (0, .3, .6, 1.0)]
    out = [(25, 44), (55, 44), (56, 52), (54, 60), (60, 70), (63, 74 + math.sin(ph) * 1.2)]
    # ragged bottom edge, right to left
    xs = [63, 58, 53, 48, 44, 40, 36, 32, 27, 22, 17]
    for i, x in enumerate(xs[1:]):
        y = 77 + (2 if i % 2 else -2) + math.sin(ph + i * 1.3) * 1.3
        out.append((x, min(79, y)))
    out += [(17, 74 + math.sin(ph + 2) * 1.2), (26, 60), (24, 52)]
    return out


def sunking_frame(f):
    cv = Cv(80, 80)
    atk = f == "w"
    ph = {"a": 0.0, "b": 1.8, "w": 0.9, "h": 0.0}[f]
    bob = 1 if f == "b" else 0
    lean = {"a": 0, "b": 0, "w": 0, "h": -2}[f]
    hx = 40 + lean
    hy = 25 + bob
    sw = lambda k, a=2.4: math.sin(ph + k) * a
    # ------------------------------------------------ the sun disc behind the head: rays, rim, fiery inside
    sx, sy = hx, hy - 1
    nr = 16
    rays = set()
    for k in range(nr):
        a = k * 2 * math.pi / nr + (0.05 if f != "b" else 0.18)
        ln = 31 if k % 2 == 0 else 27
        if atk:
            ln += 3 if k % 2 == 0 else 2
        rays |= polym([(sx + math.cos(a - .10) * 20, sy + math.sin(a - .10) * 20), (sx + math.cos(a + .10) * 20, sy + math.sin(a + .10) * 20),
                       (sx + math.cos(a) * ln, sy + math.sin(a) * ln)])
    rays = {p for p in rays if p[1] >= 0}
    paint(cv, rays, GOLD, 4, 1, edge=col("gold", 1), hi=True)
    DR = 21
    disc_m = {p for p in ell(sx, sy, DR, DR) if p[1] >= 0}
    paint(cv, disc_m, GOLD, 4, 2, edge=col("gold", 1), deep=True)
    for (r_, c) in ((DR - 3.2, col("fire", 5)), (DR - 5.5, col("fire", 4)), (DR - 8.5, col("fire", 3)), (DR - 11.0, col("fire", 2))):
        for p in ell(sx, sy, r_, r_):
            if p[1] >= 0:
                cv.p(p[0], p[1], c)
    for p in ell(sx, sy, DR - 2.2, DR - 2.2) - ell(sx, sy, DR - 3.2, DR - 3.2):
        if p[1] >= 0:
            cv.p(p[0], p[1], col("gold", 2))
    # ------------------------------------------------ loose ribbons of bandage, behind the robe
    rib = [
        [(26, 66), (16 + sw(0), 70), (9 + sw(1), 66), (5 + sw(2), 58)],
        [(54, 68), (64 + sw(2), 72), (72 + sw(3), 68), (75 + sw(4), 60)],
        [(28, 74), (18 + sw(3), 78), (10 + sw(4), 76)],
    ]
    for k, pts in enumerate(rib):
        m = thick(pts, 2.6, 1.2)
        paint(cv, m, BAND, 3, 1, edge=BAND[0], deep=False)
        wraps(cv, m, 6, BAND[2], BAND[5])
    # ------------------------------------------------ the robe
    robe = polym(robe_poly(ph))
    paint(cv, robe, BAND, 4, 2, edge=BAND[0], deep=True)
    # vertical drape folds and horizontal wrap bands
    for x in (29, 34, 46, 51, 56):
        for y in range(54, 77):
            if (x + (y - 54) // 5 * 2, y) in erode(robe, 1) and (y // 3) % 3 != 0:
                cv.p(x + (y - 54) // 5, y, BAND[2] if x < 40 else BAND[1])
    for y in (49, 53, 57):
        for x in range(26, 55):
            if (x, y) in erode(robe, 1) and (x + y) % 3:
                cv.p(x, y, BAND[2] if (x + y) % 2 else BAND[4])
    # ember glow peeking through tears at the hem
    for (x, y) in ((24, 70), (36, 75), (48, 74), (58, 69), (42, 79)):
        if (x, y) in robe:
            dot(cv, x, y, col("fire", 3))
    # royal tabard: red cloth with gold trim and a sun badge
    tab = polym([(34, 47), (46, 47), (47, 62), (44, 68), (40, 65), (36, 68), (33, 62)])
    paint(cv, tab, "red", 3, 1, edge=col("red", 0), deep=True)
    cv.r(34, 47, 46, 48, col("gold", 3)); cv.r(34, 47, 46, 47, col("gold", 4))
    for y in range(49, 64):
        dot(cv, 34 + (y - 49) * .05, y, col("gold", 2)) if False else None
    paint(cv, ell(40, 55, 3.4, 3.4), GOLD, 4, 1, edge=col("gold", 0))
    disc(cv, 40, 55, 1.4, col("fire", 4)); dot(cv, 40, 55, col("fire", 5))
    for k in range(8):
        a = k * math.pi / 4
        dot(cv, 40 + math.cos(a) * 5, 55 + math.sin(a) * 5, col("gold", 4))
    # ------------------------------------------------ torso / shoulders (bandaged)
    tor = ell(40, 46, 16, 9.5)
    paint(cv, tor, BAND, 4, 2, edge=BAND[0], deep=True)
    wraps(cv, tor, 7, BAND[2], BAND[5], a=-1)
    # ------------------------------------------------ the staff in the near (left) hand, with a sun finial
    stx = 11 + lean
    shaft = thick([(stx, 9), (stx, 79)], 1.5)
    paint(cv, shaft, "wood", 3, 0, hi=False)
    for y in range(18, 78, 9):
        cv.r(stx - 2, y, stx + 1, y, col("gold", 4))
        dot(cv, stx - 2, y + 1, col("gold", 2))
    fy = 8
    ring = ell(stx, fy, 6.4, 6.4) - ell(stx, fy, 3.8, 3.8)
    paint(cv, ring, GOLD, 4, 1, edge=col("gold", 0))
    disc(cv, stx, fy, 2.5, col("fire", 4)); dot(cv, stx, fy, col("fire", 5)); dot(cv, stx - 1, fy - 1, col("plaster", 5))
    for sgn in (-1, 1):
        horn = thick([(stx + sgn * 5, fy - 3), (stx + sgn * 8, fy - 6), (stx + sgn * 6, fy - 9)], 1.5, .6)
        paint(cv, {p for p in horn if p[1] >= 0}, GOLD, 4, 0, hi=False)
    cv.r(stx - 1, fy + 6, stx + 1, fy + 8, col("gold", 3))
    # ------------------------------------------------ arms: thick, bandaged, gold bracers
    def arm(pts, r0, r1):
        m = thick(pts, r0, r1)
        paint(cv, m, BAND, 4, 1, edge=BAND[0], deep=True)
        wraps(cv, m, 6, BAND[2], BAND[5])
        return m
    arm([(28 + lean, 44), (19 + lean, 51), (stx + 1, 50)], 4.8, 3.6)
    cv.r(int(stx) + 4, 48, int(stx) + 5, 52, col("gold", 3)); cv.r(int(stx) + 4, 48, int(stx) + 4, 52, col("gold", 4))
    paint(cv, ell(stx + .5, 50.5, 3.4, 3.4), BAND, 3, 1, edge=BAND[0])
    if atk:
        pts, hand = [(52, 44), (63, 38), (66, 27)], (66, 24)
    else:
        pts, hand = [(52, 44), (64, 46), (68, 37 + bob)], (68, 34 + bob)
    arm(pts, 4.8, 3.6)
    cv.r(int(pts[-1][0]) - 3, int(pts[-1][1]) - 5, int(pts[-1][0]) + 3, int(pts[-1][1]) - 4, col("gold", 3))
    paint(cv, ell(hand[0], hand[1] + 1, 3.6, 3.4), BAND, 3, 1, edge=BAND[0])
    for k, a in enumerate((-1.0, -.45, .1, .6)):
        ang = -math.pi / 2 + a - .15
        ln = 6 if k in (1, 2) else 4.6
        fm = thick([(hand[0], hand[1]), (hand[0] + math.cos(ang) * ln, hand[1] + math.sin(ang) * ln)], 1.2, .7)
        paint(cv, fm, BAND, 3, 0, hi=False)
    if atk:
        for (r_, c) in ((7.0, col("fire", 1)), (5.8, col("fire", 2)), (4.6, col("fire", 3)), (3.3, col("fire", 4)), (1.8, col("fire", 5))):
            disc(cv, hand[0] - 1, hand[1] - 10, r_, c)
        for (dx, dy_) in ((-9, -13), (8, -11), (0, -19), (-7, -3), (9, -5), (-3, -7)):
            dot(cv, hand[0] + dx, hand[1] + dy_, col("fire", 4))
    else:
        for (dx, dy_) in ((1, -8), (-2, -11), (3, -13)):
            dot(cv, hand[0] + dx, hand[1] + dy_, col("fire", 4) if dy_ > -12 else col("fire", 3))
    # ------------------------------------------------ the broad collar: concentric bead arcs
    collar = {p for p in ell(40, 36, 19, 12.5) if p[1] >= 33}
    paint(cv, collar, GOLD, 3, 1, edge=col("gold", 0), deep=False)
    arcs = [(18.0, 11.5, col("teal", 3)), (15.6, 9.5, col("red", 3)), (13.2, 7.6, col("gold", 5)), (10.8, 5.8, col("teal", 4))]
    for (rx, ry, c) in arcs:
        for t in range(0, 181, 5):
            x = 40 + math.cos(math.radians(t)) * rx
            y = 36 + math.sin(math.radians(t)) * ry
            if (x, y) and cv.g(int(x), int(y))[3]:
                cv.p(int(x), int(y), c if t % 10 else col("gold", 4))
    for (dx, dy_) in ((-13, 3), (13, 3), (0, 9)):
        dot(cv, 40 + dx, 36 + dy_, col("plaster", 5))
    # ------------------------------------------------ the nemes headcloth + golden mask
    nem = polym([(hx - 12, hy - 7), (hx + 12, hy - 7), (hx + 16, hy + 8), (hx + 15, hy + 14), (hx + 8, hy + 14), (hx + 8, hy + 3), (hx - 8, hy + 3), (hx - 8, hy + 14), (hx - 15, hy + 14), (hx - 16, hy + 8)])
    nem |= ell(hx, hy - 4, 12, 8)
    paint(cv, nem, GOLD, 3, 1, edge=col("gold", 0), deep=True)
    # blue/gold stripes
    for (x, y) in erode(nem, 1):
        if (y + (1 if x > hx else 0)) % 4 in (0, 1) and (abs(x - hx) > 7 or y < hy - 1):
            cv.p(x, y, col("indigo", 3) if (y % 4 == 0) else col("indigo", 2))
    # face mask
    face = ell(hx, hy + 1, 7.2, 9.6) | polym([(hx - 5, hy + 7), (hx + 5, hy + 7), (hx + 3, hy + 11), (hx - 3, hy + 11)])
    paint(cv, face, GOLD, 4, 1, edge=col("gold", 0), deep=True)
    cv.r(hx - 4, hy - 7, hx + 3, hy - 7, col("gold", 5))
    # eyes: kohl-rimmed sockets with burning cores
    for sgn in (-1, 1):
        ex = hx + sgn * 3.6
        ey = hy + 0
        for p in ell(ex, ey, 3.2, 2.5):
            cv.p(p[0], p[1], col("void", 0))
        for p in ell(ex, ey + .2, 2.4, 1.6):
            cv.p(p[0], p[1], col("fire", 3))
        cv.p(int(ex), int(ey), col("fire", 5)); cv.p(int(ex) - (1 if sgn > 0 else 0), int(ey), col("fire", 5))
        # kohl wing
        for k in range(1, 4):
            dot(cv, ex + sgn * (2 + k), ey + 1 - (1 if k > 1 else 0), col("indigo", 1))
        line(cv, (ex - sgn * 3, ey - 3), (ex + sgn * 3, ey - 2.4), col("gold", 1))           # brow
    # nose, mouth, cracks
    cv.r(hx - 1, hy + 2, hx, hy + 4, col("gold", 2)); dot(cv, hx - 1, hy + 2, col("gold", 5))
    cv.r(hx - 3, hy + 7, hx + 2, hy + 7, col("gold", 1))
    dot(cv, hx - 4, hy + 6, col("gold", 1)); dot(cv, hx + 3, hy + 6, col("gold", 1))
    for (x, y) in ((hx + 3, hy - 6), (hx + 4, hy - 5), (hx + 4, hy - 4), (hx + 5, hy - 3)):
        cv.p(int(x), int(y), col("gold", 0))
    # uraeus on the brow
    dot(cv, hx, hy - 8, col("red", 3)); dot(cv, hx, hy - 9, col("red", 4)); dot(cv, hx - 1, hy - 8, col("gold", 4)); dot(cv, hx + 1, hy - 8, col("gold", 4))
    # false beard: braided, teal tipped
    beard = thick([(hx, hy + 11), (hx + 1, hy + 18), (hx, hy + 22)], 2.2, 1.5)
    paint(cv, beard, "indigo", 3, 0, hi=False, edge=col("indigo", 0))
    for y in range(hy + 12, hy + 22, 2):
        line(cv, (hx - 1, y), (hx + 1, y + 1), col("indigo", 4))
    cv.r(hx - 1, hy + 21, hx + 1, hy + 22, col("teal", 4))
    cv.outline(OL)
    return cv


def sunking():
    c = [sunking_frame(f) for f in "abwh"]
    c[3].tint(.62, col("void", 0))
    return c
