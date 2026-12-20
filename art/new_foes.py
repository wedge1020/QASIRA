"""New small (24x24) and big (40x40) enemies for the second actor atlas, facing LEFT.
Same layout as enemies_small / enemies_big: frames a, b (idle), w (attack), h (hurt, tinted white); small rows add mirrored A/B."""
import math
from pixlib import *
from enemies_small import mirror_row
from enemies_big import part, dot


def line(cv, a, b, c):
    n = int(max(abs(b[0] - a[0]), abs(b[1] - a[1]))) or 1
    for i in range(n + 1):
        t = i / n
        cv.p(int(round(a[0] + (b[0] - a[0]) * t)), int(round(a[1] + (b[1] - a[1]) * t)), c)


# =============================================================================== TOAD
def toad_frame(f):
    cv = Cv(24, 24)
    G = "green"
    E = col("green", 0)
    sq = 1 if f == "b" else 0                 # breathing: a bit flatter and wider
    lunge = {"a": 0, "b": 0, "w": -1, "h": 1}[f]
    by = 15.5 + sq * .6
    # hind leg (far, behind body)
    far = thick([(16.5, 17.5), (19.5, 21), (14, 22.2)], 2.1, 1.5)
    paint(cv, far, G, 2, 1, edge=E)
    # body
    body = {p for p in ell(13 + lunge * .5, by, 9.6 + sq * .5, 6.0 - sq * .5) if p[1] <= 21}
    paint(cv, body, G, 3, 2, edge=E, deep=True)
    # pale belly
    belly = {p for p in ell(11 + lunge * .5, 20, 7.0, 2.2) if p[1] >= 18 and p in body}
    for p in belly:
        cv.p(p[0], p[1], col("green", 5) if p[1] == 18 else col("green", 4))
    # violet warts with a lit corner
    for (x, y) in ((11, 12), (14, 11), (17, 13), (13, 15), (19, 15), (16, 16)):
        x += lunge
        for (dx, dy, k) in ((0, 0, 3), (1, 0, 2), (0, 1, 2), (1, 1, 2)):
            if (x + dx, y + dy) in body:
                cv.p(x + dx, y + dy, col("violet", k))
        if (x, y) in body:
            cv.p(x, y, col("violet", 4))
    # throat sac / head
    head = ell(7.5 + lunge, 14.2 - (1 if f == "w" else 0), 5.6, 4.2)
    paint(cv, head, G, 3, 1, edge=E)
    if f == "w":
        sac = ell(6 + lunge, 18, 3.6, 2.2)
        paint(cv, sac, "violet", 3, 1, edge=col("violet", 0))
    elif f == "b":
        sac = ell(6.5, 18.2, 3.4, 2.4)
        paint(cv, sac, "violet", 3, 1, edge=col("violet", 0))
        cv.p(5, 17, col("violet", 4))
    else:
        sac = ell(6.5, 17.8, 3.0, 1.6)
        paint(cv, sac, "violet", 3, 1, edge=col("violet", 0))
    # bulging eyes
    ey = 10.2 + (0 if f != "w" else -1)
    for (ex, r, c) in ((11.2 + lunge, 2.4, 2), (7.2 + lunge, 2.8, 3)):
        paint(cv, ell(ex, ey, r, r), G, c, 1, edge=E)
        for p in ell(ex - .2, ey + .1, r - 1.1, r - 1.1):
            cv.p(p[0], p[1], col("gold", 4) if f != "h" else col("gold", 3))
        cv.p(int(ex) - 1, int(ey) - 1, col("gold", 5))
        cv.r(int(ex), int(ey), int(ex), int(ey) + 1, col("void", 0))
    # mouth
    my = int(15.4 - (1 if f == "w" else 0))
    if f == "w":
        cv.r(2 + lunge, my, 9, my + 3, col("red", 1))
        cv.r(3 + lunge, my + 1, 9, my + 2, col("red", 3))
        cv.p(3 + lunge, my, col("plaster", 5)); cv.p(6, my, col("plaster", 5))
        # tongue lashing out to the left
        line(cv, (3, my + 2), (0, my + 2), col("red", 4))
        cv.p(0, my + 1, col("red", 5)); cv.p(0, my + 3, col("red", 3))
    else:
        cv.r(2 + lunge, my, 9, my, col("green", 0))
        cv.p(2 + lunge, my - 1, col("green", 0)); cv.p(1 + lunge, my - 1, col("green", 0))
        cv.p(8, my + 1, col("green", 1))
    # nostril
    cv.p(3 + lunge, 13, col("green", 0))
    # front leg and toes, hind leg
    fl = thick([(9, 19), (7, 21.5)], 1.6)
    paint(cv, fl, G, 3, 1, edge=E)
    for x in (3, 5, 7):
        cv.p(x, 22, col("green", 3)); cv.p(x, 23, col("green", 1))
    hind = ell(16.8, 18.3, 4.4, 3.4)
    paint(cv, hind, G, 3, 1, edge=E, deep=True)
    foot = thick([(15, 21.5), (9.5, 22)], 1.1, .8)
    paint(cv, foot, G, 3, 0, hi=False)
    for x in (10, 12, 14):
        cv.p(x, 23, col("green", 1))
    cv.outline(OL)
    return cv


def toad():
    c = [toad_frame(f) for f in "abwh"]
    c[3].tint(.75, col("green", 0))
    return mirror_row(c)


# =============================================================================== SCARAB
def scarab_frame(f):
    cv = Cv(24, 24)
    E = col("indigo", 0)
    dy = 1 if f == "b" else 0
    open_ = f == "w"
    # legs: three on the near side, alternating pose
    phase = 0 if f in ("a", "h") else 1
    for i, x in enumerate((8, 12, 16)):
        k = (i + phase) % 2
        leg = [(x, 16 + dy), (x - 2 + 3 * k, 19), (x - 4 + 5 * k, 22)]
        paint(cv, thick(leg, .75), "indigo", 1, 0, hi=False)
        cv.p(int(leg[2][0]), 22, col("gold", 3))
    # far legs, darker and shorter
    for x in (10, 14, 18):
        cv.p(x, 18 + dy, col("indigo", 0)); cv.p(x - 1, 19, col("indigo", 0)); cv.p(x - 2, 20, col("indigo", 0))
    # wing cases (shell), a dome
    shell = {p for p in ell(14, 12.5 + dy, 8.6, 6.8) if p[1] <= 17 + dy}
    if open_:
        # shell lifted at the back; transparent wings fan out behind
        wing = polym([(15, 9), (22, 4), (23, 10), (19, 12)])
        paint(cv, wing, "ice", 4, 1, edge=col("ice", 1))
        line(cv, (15, 8), (22, 3), col("ice", 2)); line(cv, (16, 9), (22, 7), col("ice", 2))
        shell = {p for p in ell(13, 12.5, 8.2, 6.4) if p[1] <= 17}
        shell = {(x + (1 if y < 11 else 0), y - (2 if x > 14 else 0)) for x, y in shell}
    paint(cv, shell, "indigo", 3, 2, edge=E, deep=True)
    # gold trim along the shell's lower edge and centre seam
    for (x, y) in sorted(shell):
        if (x, y + 1) not in shell and y > 12:
            cv.p(x, y, col("gold", 3))
    seam_x = 15
    for y in range(6 + dy, 17 + dy):
        if (seam_x, y) in shell:
            cv.p(seam_x, y, col("gold", 2) if y % 2 else col("gold", 3))
    # blue gleam and gold flecks
    for (x, y) in ((10, 8), (11, 7), (12, 7), (10, 9)):
        cv.p(x, y + dy, col("ice", 4) if (x, y) != (10, 9) else col("indigo", 5))
    for (x, y) in ((18, 10), (12, 12), (20, 13), (9, 13)):
        cv.p(x, y + dy, col("gold", 4))
    # pronotum + head with horn
    pro = ell(7, 12.5 + dy, 3.6, 4.4)
    paint(cv, pro, "gold", 3, 1, edge=col("gold", 1))
    cv.p(6, 10 + dy, col("gold", 5)); cv.p(7, 10 + dy, col("gold", 4))
    head = ell(3.8, 14.2 + dy, 2.8, 2.6)
    paint(cv, head, "gold", 3, 1, edge=col("gold", 1))
    horn = thick([(3.2, 13 + dy), (1.5, 11 + dy), (1.2, 8 + dy - (1 if f == "w" else 0))], 1.1, .5)
    paint(cv, horn, "gold", 4, 0, hi=False)
    cv.p(3, 14 + dy, col("red", 4)); cv.p(2, 14 + dy, col("red", 3))        # eye
    # mandibles
    if f == "w":
        cv.p(1, 16 + dy, col("gold", 2)); cv.p(1, 17 + dy, col("gold", 2)); cv.p(2, 17 + dy, col("gold", 4))
    else:
        cv.p(2, 16 + dy, col("gold", 2)); cv.p(1, 16 + dy, col("gold", 2))
    # antenna
    cv.p(5, 12 + dy, col("gold", 1)); cv.p(5, 11 + dy, col("gold", 2)); cv.p(6, 9 + dy, col("gold", 3)) if False else None
    cv.outline(OL)
    return cv


def scarab():
    c = [scarab_frame(f) for f in "abwh"]
    c[3].tint(.75, col("indigo", 0))
    return mirror_row(c)


# =============================================================================== VULTURE
def wing_poly(root, tip, back, nf=4, depth=2.6, bulge=2.0):
    """Broad feathered wing: leading edge root->tip (bowed), trailing edge with finger tips."""
    mx, my = (root[0] + tip[0]) / 2, (root[1] + tip[1]) / 2
    dx, dy = tip[0] - root[0], tip[1] - root[1]
    ln = math.hypot(dx, dy) or 1
    nx, ny = -dy / ln, dx / ln
    # bow the leading edge away from the 'back' point
    sgn = -1 if ((back[0] - root[0]) * nx + (back[1] - root[1]) * ny) > 0 else 1
    ctrl = (mx + nx * bulge * sgn, my + ny * bulge * sgn)
    pts = bez(root, ctrl, tip, 8)
    tx, ty = tip[0] - back[0], tip[1] - back[1]
    tl = math.hypot(tx, ty) or 1
    px_, py_ = -ty / tl, tx / tl
    if (px_ * (root[0] - tip[0]) + py_ * (root[1] - tip[1])) < 0:
        px_, py_ = -px_, -py_
    for i in range(1, nf + 1):
        t = i / nf
        base = (tip[0] + (back[0] - tip[0]) * t, tip[1] + (back[1] - tip[1]) * t)
        pts.append((base[0] + px_ * depth * (1 - .5 * t) * .0 + (base[0] - root[0]) * 0, base[1]))
        if i < nf:
            mid = (tip[0] + (back[0] - tip[0]) * (t + .5 / nf), tip[1] + (back[1] - tip[1]) * (t + .5 / nf))
            pts.append((mid[0] + px_ * -depth, mid[1] + py_ * -depth))
    return polym(pts)


def vulture_frame(f):
    cv = Cv(24, 24)
    FE = "wood"
    bob = 1 if f == "b" else 0
    sy = 11 + bob
    # wings as feathered fans: (far wing, near wing) polygons per frame
    if f in ("a", "h"):
        far = [(13, 10), (16, 5), (19, 1), (20, 4), (22, 3), (21, 7), (23, 9), (21, 12), (17, 12)]
        near = [(9, 11), (6, 7), (3, 3), (4, 1), (5, 4), (7, 0), (8, 4), (10, 1), (11, 5), (13, 6), (13, 11)]
    elif f == "b":
        far = [(13, 12), (17, 13), (22, 16), (23, 20), (21, 19), (20, 22), (18, 19), (16, 21), (15, 17)]
        near = [(10, 12), (6, 13), (2, 17), (2, 21), (4, 19), (5, 23), (8, 19), (10, 22), (11, 18), (13, 15)]
    else:
        far = [(14, 9), (18, 4), (22, 1), (23, 4), (21, 5), (23, 8), (19, 9)]
        near = [(12, 10), (17, 8), (23, 6), (23, 9), (21, 10), (23, 12), (19, 13), (20, 16), (16, 14), (14, 13)]
    for pts, shade, hi in ((far, 2, 4), (near, 3, 5)):
        poly = polym(pts)
        paint(cv, poly, FE, shade, 1, edge=col(FE, 0), deep=False)
        # rib lines and pale coverts
        r0 = pts[0]
        for q in pts[2::2]:
            line(cv, (r0[0] + (q[0] - r0[0]) * .35, r0[1] + (q[1] - r0[1]) * .35), (r0[0] + (q[0] - r0[0]) * .8, r0[1] + (q[1] - r0[1]) * .8), col(FE, 1))
        q = pts[2]
        line(cv, (r0[0] + (q[0] - r0[0]) * .3, r0[1] + (q[1] - r0[1]) * .3), (r0[0] + (q[0] - r0[0]) * .6, r0[1] + (q[1] - r0[1]) * .6), col(FE, hi))
    # body: hunched, dark feathers, tail
    body = ell(12.5, 14 + bob, 4.4, 4.6)
    paint(cv, body, FE, 3, 1, edge=col(FE, 0), deep=True)
    tail = polym([(13, 16 + bob), (19, 20 + bob), (20, 22), (15, 22), (11, 19)])
    paint(cv, tail, FE, 2, 1, edge=col(FE, 0))
    for x in (15, 17):
        cv.p(x, 21, col(FE, 1))
    # white ruff
    ruff = ell(8.4, 11.8 + bob, 3.6, 2.7)
    paint(cv, ruff, "plaster", 5, 1, edge=col("plaster", 2))
    cv.p(10, 13 + bob, col("plaster", 3)); cv.p(11, 12 + bob, col("plaster", 3)); cv.p(7, 13 + bob, col("plaster", 3))
    # bald head with a hooked beak
    hy = 8.6 + bob + (1 if f == "w" else 0)
    head = ell(5.4, hy, 2.9, 2.7)
    paint(cv, head, "skin", 2, 1, edge=col("skin", 0))
    cv.p(5, int(hy) - 1, col("skin", 4)); cv.p(4, int(hy) - 1, col("skin", 3))
    cv.p(7, int(hy) + 1, col("red", 3)); cv.p(7, int(hy) + 2, col("red", 2))
    cv.r(2, int(hy), 3, int(hy), col("gold", 4)); cv.r(1, int(hy) + 1, 2, int(hy) + 1, col("gold", 3))
    cv.p(1, int(hy) + 2, col("gold", 2))
    if f == "w":
        cv.p(0, int(hy) + 2, col("gold", 2)); cv.r(2, int(hy) + 2, 3, int(hy) + 2, col("red", 4)); cv.r(1, int(hy) + 3, 2, int(hy) + 3, col("gold", 2))
    cv.p(5, int(hy), col("void", 0))
    cv.p(4, int(hy) - 1, col("gold", 5)) if False else None
    # talons
    if f == "w":
        for (x, y) in ((8, 18), (6, 19), (4, 20), (9, 19), (7, 21), (5, 22)):
            cv.p(x, y, col("gold", 3))
        cv.p(5, 20, col("gold", 4)); cv.p(3, 21, col("gold", 4))
        line(cv, (10, 17), (7, 20), col(FE, 1))
    else:
        cv.r(10, 18 + bob, 10, 20 + bob, col("gold", 2)); cv.r(14, 18 + bob, 14, 20 + bob, col("gold", 2))
        for x in (9, 11, 13, 15):
            cv.p(x, 21 + bob, col("gold", 3))
    cv.outline(OL)
    return cv


def vulture():
    c = [vulture_frame(f) for f in "abwh"]
    c[3].tint(.75, col("void", 0))
    return mirror_row(c)


# =============================================================================== IMP
def imp_frame(f):
    cv = Cv(24, 24)
    I = "indigo"
    E = col("void", 0)
    dy = 1 if f == "b" else 0
    lunge = {"a": 0, "b": 0, "w": -3, "h": 2}[f]
    # tail with a barb, curling behind
    tail = bez((17, 17), (24, 19), (22, 9 + (3 if f == "b" else 0)), 14)
    paint(cv, thick(tail, 1.3, .7), I, 2, 0, hi=False)
    tx, ty = tail[-1]
    paint(cv, polym([(tx - 2, ty), (tx + 2, ty), (tx + 0, ty - 4)]), I, 3, 0, hi=False)
    # legs
    paint(cv, thick([(11, 18), (9 + lunge * .3, 21.5)], 1.7, 1.2), I, 2, 1, edge=E)
    paint(cv, thick([(15, 18), (16 + lunge * .3, 21.5)], 1.7, 1.2), I, 2, 1, edge=E)
    for x in (7 + int(lunge * .3), 8 + int(lunge * .3), 9 + int(lunge * .3)):
        cv.p(x, 22, col("indigo", 3))
    for x in (15 + int(lunge * .3), 16 + int(lunge * .3), 17 + int(lunge * .3)):
        cv.p(x, 22, col("indigo", 3))
    # tiny bat wings on the back
    wl = polym([(14 + lunge * .3, 11 + dy), (19, 3 + (1 if f == "b" else 0)), (20, 8), (22, 7), (20, 13)])
    paint(cv, wl, "violet", 1, 1, edge=col("violet", 0))
    # torso + belly
    tor = ell(13 + lunge * .5, 15 + dy, 4.6, 4.6)
    paint(cv, tor, I, 2, 2, edge=E, deep=True)
    for (x, y) in ((11, 16), (12, 17), (13, 17)):
        cv.p(x + int(lunge * .5), y + dy, col("indigo", 3))
    # arms with claws
    if f == "w":
        arm = [(10, 13), (6, 12), (2, 14)]
    elif f == "h":
        arm = [(10 + lunge, 13), (12, 12), (14, 10)]
    else:
        arm = [(10, 13 + dy), (7, 15 + dy), (5, 15 + dy)]
    paint(cv, thick(arm, 1.4, 1.1), I, 3, 1, edge=E)
    hx, hy = arm[-1]
    for k in (-1, 0, 1):
        cv.p(int(hx) - 2, int(hy) + k, col("plaster", 4))
    # head: big and round, with horns and long ears
    hx0, hy0 = 9 + lunge, 8 + dy
    for (ox, oy, tx2, ty2) in ((-3, -3, -5, -7), (3, -3, 4, -7)):
        paint(cv, polym([(hx0 + ox - 1, hy0 + oy + 1), (hx0 + ox + 1, hy0 + oy + 1), (hx0 + tx2, hy0 + ty2)]), "stone", 3, 0, hi=False)
    ear = polym([(hx0 + 3, hy0 - 1), (hx0 + 9, hy0 - 4), (hx0 + 4, hy0 + 2)])
    paint(cv, ear, I, 2, 1, edge=E)
    head = ell(hx0, hy0, 5.4, 4.8)
    paint(cv, head, I, 3, 1, edge=E, deep=True)
    # orange eyes (glow) and a toothy grin
    for ex in (hx0 - 3, hx0 + 1):
        cv.r(ex, int(hy0) - 1, ex + 1, int(hy0), col("fire", 3))
        cv.p(ex, int(hy0) - 1, col("fire", 5))
        cv.p(ex + 1, int(hy0) - 2, E) if f != "h" else None
    gy = int(hy0) + 2
    if f == "w":
        cv.r(hx0 - 4, gy, hx0 + 2, gy + 2, E)
        cv.r(hx0 - 3, gy + 1, hx0 + 1, gy + 1, col("red", 3))
        for x in (hx0 - 4, hx0 - 2, hx0 + 0, hx0 + 2):
            cv.p(x, gy, col("plaster", 5))
    else:
        cv.r(hx0 - 4, gy, hx0 + 1, gy, E)
        for x in (hx0 - 3, hx0 - 1, hx0 + 1):
            cv.p(x, gy + 1, col("plaster", 5))
    cv.outline(col("void", 0))
    return cv


def imp():
    c = [imp_frame(f) for f in "abwh"]
    c[3].tint(.7, col("void", 0))
    return mirror_row(c)


# =============================================================================== SPIDER (clockwork)
def spider_frame(f):
    cv = Cv(24, 24)
    B = "gold"
    E = col("gold", 0)
    dy = 1 if f == "b" else 0
    walk = 0 if f in ("a", "h") else 1
    # legs are added after the outline as thin dark-brass strokes (see below)
    # abdomen: brass dome with riveted bands
    ab = ell(15.5, 11.5 + dy, 6.6, 5.2)
    paint(cv, ab, B, 3, 2, edge=E, deep=True)
    for x in range(9, 23):
        if (x, 11 + dy) in ab:
            cv.p(x, 11 + dy, col("gold", 1))
        if (x, 14 + dy) in ab:
            cv.p(x, 14 + dy, col("gold", 2))
    for (x, y) in ((11, 8), (19, 9), (12, 13), (20, 13)):
        cv.p(x, y + dy, col("gold", 5))
    # cogwheel on the back
    gx, gy = 15.5, 7.2 + dy
    for k in range(8):
        a = k * math.pi / 4 + (0.4 if f != "b" else 0.0)
        cv.p(int(gx + math.cos(a) * 3.6), int(gy + math.sin(a) * 3.6), col("gold", 4))
    for p in ell(gx, gy, 2.6, 2.6):
        cv.p(p[0], p[1], col("gold", 2))
    for p in ell(gx, gy, 1.2, 1.2):
        cv.p(p[0], p[1], col("teal", 4))
    # winding key
    cv.r(20, 3 + dy, 20, 6 + dy, col("teal", 3)); cv.r(19, 2 + dy, 21, 3 + dy, col("teal", 4)); cv.p(19, 2 + dy, col("teal", 5))
    # head with red lens eyes and fangs
    head = ell(8.0, 12 + dy, 3.8, 3.4)
    paint(cv, head, B, 4, 1, edge=E)
    cv.r(5, 10 + dy, 6, 11 + dy, col("red", 3)); cv.p(5, 10 + dy, col("fire", 5))
    cv.r(8, 10 + dy, 9, 11 + dy, col("red", 2)); cv.p(8, 10 + dy, col("fire", 4))
    if f == "w":
        cv.r(4, 13, 5, 16, col("plaster", 5)); cv.r(7, 14, 8, 16, col("plaster", 4))
        cv.r(5, 13, 8, 13, col("void", 0))
    else:
        cv.p(5, 14 + dy, col("plaster", 5)); cv.p(5, 15 + dy, col("plaster", 4)); cv.p(7, 15 + dy, col("plaster", 4))
    cv.outline(OL)
    # eight jointed legs, 1px dark brass with bright knees, drawn behind the body
    leg_c = col("gold", 1)
    far = [((11, 11), (7, 4), (6, 21)), ((13, 11), (12, 3), (11, 21)), ((17, 11), (18, 3), (17, 21)), ((19, 11), (23, 5), (21, 21))]
    near = [((10, 12), (2, 5), (0, 21)), ((11, 14), (4, 10), (3, 22)), ((19, 14), (22, 10), (19, 23)), ((20, 12), (23, 7), (23, 22))]
    if f == "w":
        near[0] = ((10, 12), (3, 2), (0, 8)); near[1] = ((11, 14), (5, 5), (0, 12))
    pix = {}
    for k, grp in ((0, far), (1, near)):
        for i, (at, kn, ft) in enumerate(grp):
            ph = (i + walk + k) % 2
            at = (at[0], at[1] + dy)
            kn = (kn[0], kn[1] - ph)
            ft = (ft[0] + (1 if ph else 0), ft[1] - (1 if ph and f != "w" else 0))
            for (p, q) in ((at, kn), (kn, ft)):
                n = int(max(abs(q[0] - p[0]), abs(q[1] - p[1]))) or 1
                for j in range(n + 1):
                    t = j / n
                    pix[(int(round(p[0] + (q[0] - p[0]) * t)), int(round(p[1] + (q[1] - p[1]) * t)))] = (col("gold", 0) if k == 0 else col("gold", 2))
            pix[(int(kn[0]), int(kn[1]))] = col("gold", 4) if k else col("gold", 1)
            pix[(int(ft[0]), int(ft[1]))] = col("gold", 4) if k else col("gold", 1)
    for (x, y), c in pix.items():
        if not cv.g(x, y)[3]:
            cv.p(x, y, c)
    return cv


def spider():
    c = [spider_frame(f) for f in "abwh"]
    c[3].tint(.75, col("gold", 0))
    return mirror_row(c)


# =============================================================================== SENTRY (brass clockwork guardian)
def cog(cv, cx, cy, r, teeth, c_body, c_tooth, c_hole, phase=0.0):
    for k in range(teeth):
        a = k * 2 * math.pi / teeth + phase
        for rr in (r + .6, r + 1.4):
            dot(cv, cx + math.cos(a) * rr, cy + math.sin(a) * rr, c_tooth)
    for p in ell(cx, cy, r, r):
        cv.p(p[0], p[1], c_body)
    for p in ell(cx, cy, max(1.0, r * .42), max(1.0, r * .42)):
        cv.p(p[0], p[1], c_hole)


def sentry_frame(f):
    cv = Cv(40, 40)
    E = col("gold", 0)
    up = 1 if f == "b" else 0
    lean = {"a": 0, "b": 0, "w": -3, "h": 3}[f]
    dy = up
    BR = "gold"
    # --- legs: piston thighs, shins, plated feet
    for (hx, kx, ax, sh) in ((16, 14, 12.5 + lean * .3, 2), (24, 26, 27.5 - lean * .3, 3)):
        leg = thick([(hx + lean * .4, 26), (kx, 31), (ax, 35.5)], 4.6, 3.2)
        part(cv, leg, BR, sh, 2, edge=E)
        dot(cv, kx - 1, 30, col("gold", 5)); dot(cv, kx, 30, col("gold", 4))
        cv.r(int(ax) - 3, 33, int(ax) + 3, 33, col("teal", 2))              # verdigris cuff
    for (bx, by) in ((11.5 + lean * .3, 37), (28.5 - lean * .3, 37)):
        foot = ell(bx, by, 5.0, 2.7)
        part(cv, foot, BR, 3, 1, edge=E)
        cv.r(int(bx) - 4, int(by) - 1, int(bx) + 0, int(by) - 1, col("gold", 5))
    hips = ell(20 + lean * .5, 25.5, 8.6, 4.4)
    part(cv, hips, BR, 2, 2, edge=E)
    for x in range(int(13 + lean * .5), int(27 + lean * .5), 3):
        dot(cv, x, 25, col("gold", 1))
    # --- far arm
    farm = thick([(28 + lean, 15 + dy), (32 + lean * .6, 20 + dy), (29 + lean * .5, 25 + dy)], 2.8, 2.4)
    part(cv, farm, BR, 2, 1, edge=E)
    part(cv, ell(29 + lean * .5, 26.5 + dy, 2.6, 2.4), BR, 3, 1, edge=E)
    # --- torso: barrel chest with a riveted plate seam and a cog window
    tor = ell(20 + lean * .7, 17.5 + dy, 9.4, 8.6)
    part(cv, tor, BR, 3, 2, edge=E, deep=True)
    cv.r(int(11 + lean * .7), int(22 + dy), int(29 + lean * .7), int(22 + dy), col("gold", 1))
    for x in range(int(13 + lean * .7), int(28 + lean * .7), 3):
        dot(cv, x, 23 + dy, col("gold", 5))
    ccx, ccy = 19.5 + lean * .7, 16.5 + dy
    for p in ell(ccx, ccy, 5.4, 5.4):
        cv.p(p[0], p[1], col("void", 1))
    cog(cv, ccx, ccy, 3.4, 8, col("gold", 3), col("gold", 4), col("teal", 4), phase=(0.3 if f != "b" else 0.0))
    dot(cv, ccx, ccy, col("teal", 5))
    # --- shoulders
    part(cv, ell(30 + lean * .8, 13.5 + dy, 5.4, 4.6), BR, 3, 2, edge=E, deep=True)
    # --- head: closed helm with a red plume and a glowing visor slit
    hx, hy = 19.5 + lean, 8 + dy + (1 if f == "h" else 0)
    plume = thick([(hx + 2, hy - 5), (hx + 6, hy - 8), (hx + 11, hy - 5)], 1.8, 0.9)
    part(cv, plume, "red", 3, 1, edge=col("red", 0))
    head = ell(hx, hy, 5.8, 5.2)
    part(cv, head, BR, 4, 1, edge=E)
    cv.r(int(hx) - 5, int(hy) - 3, int(hx) + 5, int(hy) - 3, col("gold", 2))           # helm brow band
    cv.r(int(hx) - 5, int(hy) - 1, int(hx) + 1, int(hy) + 0, col("void", 0))           # visor slit
    cv.r(int(hx) - 4, int(hy) - 1, int(hx) - 1, int(hy) - 1, col("fire", 4))
    cv.r(int(hx) - 4, int(hy), int(hx) - 2, int(hy), col("fire", 3))
    cv.r(int(hx) - 3, int(hy) + 2, int(hx) + 2, int(hy) + 2, col("gold", 1))           # grille
    for x in range(int(hx) - 3, int(hx) + 3, 2):
        dot(cv, x, int(hy) + 3, col("gold", 1))
    cv.p(int(hx) + 4, int(hy) - 1, col("teal", 3)); cv.p(int(hx) + 4, int(hy) + 1, col("teal", 3))
    # --- near arm + halberd
    shaft_w = 1.5
    if f == "w":
        sh, el, hand = (13 + lean * .6, 15 + dy), (8, 20 + dy), (5, 22 + dy)
        butt, tip = (29, 27), (1, 19)
    elif f == "h":
        sh, el, hand = (13 + lean * .6, 15 + dy), (11, 21 + dy), (10, 25 + dy)
        butt, tip = (14, 41), (6, 0)
    else:
        sh, el, hand = (13 + lean * .6, 15 + dy), (8, 20 + dy), (8, 24 + dy)
        butt, tip = (9, 41), (9, 0)
    ax_, ay_ = tip[0] - butt[0], tip[1] - butt[1]
    ln = math.hypot(ax_, ay_)
    ux, uy = ax_ / ln, ay_ / ln
    nx, ny = -uy, ux
    # shaft (wood) with brass rings
    P = lambda t, o=0.0: (tip[0] - ux * t + nx * o, tip[1] - uy * t + ny * o)
    shaft = thick([butt, P(9)], 1.7, 1.7)
    part(cv, shaft, "wood", 4, 1, edge=col("wood", 0))
    for t in (11, 18, 27):
        px_, py_ = P(t)
        for p in ell(px_, py_, 1.8, 1.8):
            cv.p(p[0], p[1], col("gold", 4))
        dot(cv, px_, py_, col("gold", 5))
    # blade: leaf spike + flared axe head, in iron
    sgn = -1
    spike = polym([P(9, 1.7), P(9, -1.7), P(0, .3), P(0, -.3)]) | polym([P(9, 1.7), P(9, -1.7), P(1.0, 0)])
    part(cv, spike, "stone", 4, 0, hi=False, edge=col("stone", 1))
    aw = polym([P(3, 1.0 * sgn), P(1.5, 8.5 * sgn), P(10, 9.5 * sgn), P(13, 1.0 * sgn)])
    part(cv, aw, "stone", 4, 1, edge=col("stone", 1))
    for k in range(3):
        dot(cv, *P(5 + k * 1.6, (6.2 - k * .4) * sgn), col("stone", 5))
    cv.r(0, 0, 0, 0, CLEAR)
    cv.p(int(P(9, 0)[0]), int(P(9, 0)[1]), col("gold", 4))
    arm = thick([sh, el, hand], 3.2, 2.6)
    part(cv, arm, BR, 3, 1, edge=E)
    cv.r(int(el[0]) - 2, int(el[1]) - 2, int(el[0]) + 2, int(el[1]) - 2, col("teal", 2))
    part(cv, ell(hand[0], hand[1] + .5, 2.8, 2.6), BR, 4, 1, edge=E)
    cv.outline(OL)
    return cv


def sentry():
    c = [sentry_frame(f) for f in "abwh"]
    c[3].tint(.72, col("gold", 0))
    return c


# =============================================================================== CROC (crocodile warrior with a club)
def croc_frame(f):
    cv = Cv(40, 40)
    E = col("green", 0)
    G = "green"
    up = 1 if f == "b" else 0
    lean = {"a": 0, "b": 0, "w": -4, "h": 3}[f]
    dy = up + (1 if f == "w" else 0)
    # --- tail (behind)
    tail = thick(bez((25 + lean * .4, 27), (41, 28), (36, 37), 14), 4.6, 1.2)
    part(cv, tail, G, 2, 1, edge=E)
    for t in range(2, 14, 3):
        pass
    for (x, y) in sorted(tail):
        if (x * 3 + y) % 7 == 0 and (x, y) in erode(tail, 1):
            dot(cv, x, y, col("green", 1))
    # --- legs and feet
    for (hx, kx, ax, sh) in ((17, 14, 13.5 + lean * .3, 2), (24, 26.5, 27.5 - lean * .3, 3)):
        leg = thick([(hx + lean * .4, 26), (kx, 31), (ax, 35.5)], 4.6, 3.0)
        part(cv, leg, G, sh, 2, edge=E)
    for (bx, by) in ((11 + lean * .3, 37.4), (28 - lean * .3, 37.4)):
        foot = ell(bx, by, 5.0, 2.4)
        part(cv, foot, G, 3, 1, edge=E)
        for k in (-3, -1, 1):
            dot(cv, bx + k - 1, by + 1.5, col("plaster", 4))                     # claws
    # --- hips, loincloth
    hips = ell(20.5 + lean * .5, 25, 8.2, 4.8)
    part(cv, hips, G, 2, 2, edge=E)
    cloth = polym([(14 + lean * .5, 24 + dy), (28 + lean * .5, 24 + dy), (26 + lean * .5, 33), (22 + lean * .5, 31), (18 + lean * .5, 33)])
    part(cv, cloth, "red", 3, 1, edge=col("red", 0))
    cv.r(int(14 + lean * .5), int(24 + dy), int(28 + lean * .5), int(24 + dy), col("gold", 3))
    # --- far arm
    farm = thick([(28 + lean, 16 + dy), (31 + lean * .6, 21 + dy), (28 + lean * .5, 25 + dy)], 2.7, 2.3)
    part(cv, farm, G, 2, 1, edge=E)
    part(cv, ell(28 + lean * .5, 26 + dy, 2.4, 2.2), G, 2, 1, edge=E)
    # --- torso with pale belly and leather harness
    tor = ell(20.5 + lean * .7, 17.8 + dy, 8.8, 8.4)
    part(cv, tor, G, 3, 2, edge=E, deep=True)
    belly = {p for p in ell(16 + lean * .7, 19 + dy, 4.0, 7.2) if p in tor}
    for (x, y) in belly:
        cv.p(x, y, col("sand", 4) if (y + dy) % 3 else col("sand", 3))
    for (x, y) in sorted(tor):
        if x > 20 + lean * .7 and (x + y * 2) % 6 == 0:
            dot(cv, x, y, col("green", 1))
    strap = thick([(26 + lean * .7, 11 + dy), (14 + lean * .7, 24 + dy)], 1.5)
    part(cv, strap & dilate(tor, 0), "wood", 3, 0, hi=False)
    cv.r(int(18 + lean * .7), int(18 + dy), int(20 + lean * .7), int(19 + dy), col("gold", 4))
    # --- head: long snout pointing left
    hx, hy = 15 + lean, 8.6 + dy + (1 if f == "h" else 0)
    open_ = f == "w"
    crest = ell(hx + 6, hy - 2, 4.2, 3.6)
    part(cv, crest, G, 2, 1, edge=E)
    cr = ell(hx + 1.5, hy, 6.4, 5.0)
    part(cv, cr, G, 3, 1, edge=E)
    upper = thick([(hx - 2, hy - .5), (hx - 12, hy + (0 if not open_ else -2))], 3.4, 2.3)
    part(cv, upper, G, 3, 1, edge=E)
    jaw_y = hy + 3.2 + (2.6 if open_ else 0)
    lower = thick([(hx - 1, jaw_y), (hx - 11, jaw_y + (1.4 if open_ else 0))], 2.2, 1.4)
    part(cv, lower, G, 2, 1, edge=E)
    if open_:
        cv.r(int(hx) - 11, int(hy) + 1, int(hx) - 1, int(hy) + 3, col("red", 1))
        cv.r(int(hx) - 9, int(hy) + 2, int(hx) - 2, int(hy) + 2, col("red", 3))
    # teeth
    for k in range(5):
        tx = int(hx) - 10 + k * 2
        dot(cv, tx, int(hy) + (1.5 if not open_ else 1), col("plaster", 5))
        dot(cv, tx + 1, int(jaw_y) - 1, col("plaster", 5)) if open_ else None
    # eye ridge and yellow eye with slit pupil
    cv.r(int(hx) - 2, int(hy) - 4, int(hx) + 3, int(hy) - 4, col("green", 4))
    cv.r(int(hx) - 1, int(hy) - 3, int(hx) + 1, int(hy) - 2, col("gold", 4))
    cv.p(int(hx), int(hy) - 3, col("void", 0)); cv.p(int(hx), int(hy) - 2, col("void", 0))
    cv.p(int(hx) - 1, int(hy) - 3, col("gold", 5))
    cv.p(int(hx) - 11, int(hy) - 2, col("green", 0))                                          # nostril
    cv.p(int(hx) - 12, int(hy) - 2, col("green", 0))
    # --- near arm and club
    if f == "w":
        sh, el, hand = (14 + lean * .6, 16 + dy), (9, 21 + dy), (4, 26 + dy)
        ch = (2, 33)               # club head
        base = (hand[0] + 1, hand[1] - 1)
    elif f == "h":
        sh, el, hand = (14 + lean * .6, 16 + dy), (11, 21 + dy), (11, 17 + dy)
        ch = (6, 6)
        base = hand
    else:
        sh, el, hand = (14 + lean * .6, 16 + dy), (9, 21 + dy), (8, 17 + dy - up)
        ch = (5, 6 + up)
        base = hand
    handle = thick([base, (base[0] + (ch[0] - base[0]) * .6, base[1] + (ch[1] - base[1]) * .6)], 1.6, 1.8)
    part(cv, handle, "wood", 3, 0, hi=False)
    cb = ell(ch[0], ch[1], 4.2, 5.0) if f != "w" else ell(ch[0] + 1, ch[1], 4.4, 4.6)
    part(cv, cb, "wood", 3, 1, edge=col("wood", 0), deep=True)
    for (ox, oy) in ((-3, -2), (3, -3), (3, 2), (-2, 3), (0, -5), (1, 5)):
        dot(cv, ch[0] + ox, ch[1] + oy, col("stone", 5))
        dot(cv, ch[0] + ox + (1 if ox >= 0 else -1), ch[1] + oy, col("stone", 2))
    cv.r(int(ch[0]) - 2, int(ch[1]) - 1, int(ch[0]) + 2, int(ch[1]) - 1, col("wood", 4))
    arm = thick([sh, el, hand], 3.2, 2.6)
    part(cv, arm, G, 3, 1, edge=E)
    cv.r(int(el[0]) - 2, int(el[1]) + 1, int(el[0]) + 2, int(el[1]) + 2, col("gold", 3))     # armband
    part(cv, ell(hand[0], hand[1] + .5, 2.8, 2.6), G, 3, 1, edge=E)
    cv.outline(OL)
    return cv


def croc():
    c = [croc_frame(f) for f in "abwh"]
    c[3].tint(.72, col("green", 0))
    return c


BIG = {"SENTRY": sentry, "CROC": croc}
BIG_ORDER = ["SENTRY", "CROC"]


def big_row(name):
    return BIG[name]()


SMALL = {"TOAD": toad, "SCARAB": scarab, "VULTURE": vulture, "IMP": imp, "SPIDER": spider}
SMALL_ORDER = ["TOAD", "SCARAB", "VULTURE", "IMP", "SPIDER"]


def small_row(name):
    return SMALL[name]()
