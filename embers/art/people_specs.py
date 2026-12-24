"""The eleven people of Qasira: colour specs and body decorations for the shared skeleton."""
from pixlib import *
from people import SKIN, person_cell


def T(n, a, b, c):
    return (col(n, a), col(n, b), col(n, c))


def hline(cv, x0, x1, y, c):
    for x in range(x0, x1 + 1):
        cv.p(x, y, c)


# ------------------------------------------------------------------ decorations (after torso fill)
def deco_rafi(cv, s, d, x0, x1, top, bot):
    red, redd, redl = col("red", 3), col("red", 2), col("red", 4)
    hline(cv, x0, x1, bot - 2, redl if False else red)
    hline(cv, x0, x1, bot - 1, redd)
    if d == "down":
        cv.r(x1 - 1, bot, x1, bot + 2, red)
        cv.p(x1, bot + 2, redd)
        cv.p(x0 + 2, bot - 2, col("gold", 4)); cv.p(x0 + 3, bot - 2, col("gold", 3))
        cv.p(7, top + 1, s["skin"][1]); cv.p(8, top + 1, s["skin"][1])
    elif d == "up":
        cv.r(x1 - 2, bot - 1, x1 - 1, bot + 2, red)
    else:
        cv.r(x1 - 1, bot - 1, x1 + 1, bot, red)
        cv.r(x1, bot + 1, x1 + 1, bot + 3, redd)
        cv.p(5, top + 1, s["skin"][1])


def deco_noor(cv, s, d, x0, x1, top, bot):
    g, gl = col("gold", 3), col("gold", 4)
    hline(cv, x0, x1, top + 1, g)
    if d == "down":
        cv.r(7, top + 2, 8, bot, g)
        cv.p(7, top + 2, gl)
        hline(cv, x0, x1, bot - 1, col("gold", 2))
        hline(cv, x0, x1, bot, g)
    elif d == "up":
        hline(cv, x0, x1, bot - 1, col("gold", 2))
        hline(cv, x0, x1, bot, g)
    else:
        hline(cv, x0, x1, bot - 1, col("gold", 2))
        hline(cv, x0, x1, bot, g)


def deco_elder(cv, s, d, x0, x1, top, bot):
    hline(cv, x0, x1, bot - 1, col("teal", 1))
    hline(cv, x0, x1, bot, col("gold", 3) if d != "up" else col("teal", 1))
    if d == "down":
        cv.r(7, top + 2, 8, bot - 2, col("teal", 4))


def deco_keeper(cv, s, d, x0, x1, top, bot):
    ap = [col("plaster", 5), col("plaster", 3), col("plaster", 4)]
    if d == "down":
        cv.r(x0 + 1, top + 2, x1 - 1, bot, ap[0])
        hline(cv, x0 + 1, x1 - 1, bot, ap[1])
        cv.p(x0 + 1, top + 1, ap[0]); cv.p(x1 - 1, top + 1, ap[0])
        cv.r(x1 - 1, top + 2, x1 - 1, bot - 1, ap[2])
    elif d == "up":
        hline(cv, x0 + 1, x1 - 1, bot - 1, ap[0])
        cv.p(8, bot - 1, ap[2]); cv.p(7, bot, ap[0]); cv.p(8, bot, ap[0])
    else:
        cv.r(x0, top + 2, x0 + 2, bot, ap[0])
        hline(cv, x0, x0 + 2, bot, ap[1])


def deco_merch(cv, s, d, x0, x1, top, bot):
    gd = col("gold", 3)
    hline(cv, x0, x1, bot - 2, gd)
    hline(cv, x0, x1, bot - 1, col("gold", 2))
    if d == "down":
        cv.r(7, top + 1, 8, bot - 3, gd)
        cv.p(7, bot - 2, col("gold", 5)); cv.p(8, bot - 2, col("gold", 4))


def deco_master(cv, s, d, x0, x1, top, bot):
    cv.r(x0, top + 1, x1, top + 1, col("violet", 4))
    hline(cv, x0, x1, bot - 1, col("gold", 3))
    if d == "down":
        cv.r(7, top + 2, 7, bot - 2, col("gold", 4))
        cv.p(8, top + 3, col("gold", 4)); cv.p(8, top + 5 - 0, col("gold", 4)) if top + 5 < bot - 1 else None
        cv.p(7, bot - 1, col("gold", 5))


def deco_guard(cv, s, d, x0, x1, top, bot):
    st = col("stone", 3)
    if d == "down":
        cv.r(x0 + 1, top + 1, x1 - 1, bot, col("red", 3))
        cv.r(x1 - 1, top + 1, x1 - 1, bot, col("red", 2))
        cv.r(x0 + 1, top + 1, x0 + 1, bot, col("red", 4))
        cv.r(x0, top + 1, x0, bot, st)
        cv.r(x1, top + 1, x1, bot, col("stone", 2))
        cv.p(7, top + 3, col("gold", 4)); cv.p(8, top + 3, col("gold", 3)); cv.p(7, top + 4, col("gold", 3)); cv.p(8, top + 4, col("gold", 2))
        hline(cv, x0, x1, bot - 1, col("wood", 1))
        cv.p(8, bot - 1, col("gold", 4))
    elif d == "up":
        hline(cv, x0, x1, bot - 1, col("wood", 1))
        cv.r(x0, top + 1, x0, bot - 2, st)
    else:
        hline(cv, x0, x1, bot - 1, col("wood", 1))
        cv.r(x1 - 1, top + 1, x1, bot - 2, col("red", 2))


def deco_kid(cv, s, d, x0, x1, top, bot):
    hline(cv, x0, x1, bot, col("wood", 2))
    if d == "down":
        cv.p(7, bot - 1, col("gold", 5))


def deco_lady(cv, s, d, x0, x1, top, bot):
    hline(cv, x0, x1, bot - 1, col("teal", 3))
    hline(cv, x0, x1, bot, col("teal", 2))
    hline(cv, x0, x1, top + 1, col("sand", 4))
    if d == "down":
        cv.p(7, top + 2, col("sand", 3)); cv.p(8, top + 2, col("sand", 3))


def deco_seer(cv, s, d, x0, x1, top, bot):
    if d == "down":
        cv.r(7, top + 2, 8, bot, col("violet", 1))
        cv.p(7, top + 3, col("gold", 4)); cv.p(8, top + 5, col("gold", 4))
    hline(cv, x0, x1, bot, col("violet", 1))


# ------------------------------------------------------------------ Tik: brass tortoise-knight
def tik_cell(spec, d, step, pose):
    cv = Cv(16, 24)
    G = lambda i: col("gold", i)
    brass = [G(1), G(2), G(3), G(4), G(5)]
    teal = col("teal", 4)
    tealh = col("teal", 5)
    bob = 1 if (pose == "walk" and step) else 0
    if pose == "cheer":
        bob = -1
    if pose == "ko":
        m = ["................",
             "................",
             "................",
             "................",
             "................",
             "................",
             "................",
             "...a..a.....a.a.",
             "...a..a.....a.a.",
             "..aabbaa...aabba",
             ".aaccccaaaaaccca",
             "aaccccccccccccca",
             "eeaddddddddddddd",
             ".eaaddddddddddd.",
             "..ddddddddddddd.",
             "...ddddddddddd.."]
        mp = {"a": G(2), "b": G(3), "c": G(4), "d": G(1), "e": col("plaster", 4)}
        cv.stamp(m, 0, 8, {**mp})
        cv.p(1, 20, OL)
        return cv
    ty = 12 + bob
    # legs (stubby)
    lyb = [22, 22]
    if pose == "walk" and step == 1:
        lyb = [22, 21]
    if pose == "walk" and step == 2:
        lyb = [21, 22]
    if d in ("down", "up"):
        for (x0, yb) in ((5, lyb[0]), (8, lyb[1])):
            paint(cv, rectm(x0, 18, x0 + 2, yb), brass_ramp(), 2, 1)
            cv.r(x0, yb - 1, x0 + 2, yb, col("teal", 2))
            cv.r(x0, yb - 1, x0, yb - 1, col("teal", 3))
    else:
        if step == 0:
            sets = [(6, 22), ]
        for (x0, yb) in ((9 if step == 1 else 4 if step == 2 else 8, 21 if step else 22), (4 if step == 1 else 9 if step == 2 else 5, 22 if step == 1 else 21 if step == 2 else 22)):
            paint(cv, rectm(x0, 18, x0 + 2, yb), brass_ramp(), 2, 1)
            cv.r(x0, yb - 1, x0 + 2, yb, col("teal", 2))
    shell = ell(8, 11 + bob, 7, 8)
    if d == "up":
        shell = ell(8, 11 + bob, 7, 8.5)
    if d == "left":
        shell = ell(10, 11 + bob, 6, 8)
    shell = {p for p in shell if p[1] <= 18 + bob}
    paint(cv, shell, brass_ramp(), 3, 2)
    # shell plates
    pl = G(1)
    cx = 8 if d != "left" else 10
    for (x, y) in [(cx - 3, 8 + bob), (cx + 3, 8 + bob), (cx, 12 + bob), (cx - 4, 13 + bob), (cx + 4, 13 + bob)]:
        pass
    for x in range(cx - 5, cx + 6):
        if (x, 9 + bob) in shell:
            cv.p(x, 9 + bob, G(2))
        if (x, 14 + bob) in shell:
            cv.p(x, 14 + bob, G(2))
    for y in range(4 + bob, 18 + bob):
        for x in (cx - 2, cx + 2):
            if (x, y) in shell and 9 + bob <= y <= 14 + bob:
                cv.p(x, y, G(2))
    if d == "up":
        for y in range(4 + bob, 9 + bob):
            if (cx, y) in shell:
                cv.p(cx, y, G(2))
        # winding key
        cv.r(7, 1 + bob, 8, 3 + bob, teal)
        cv.p(7, 2 + bob, col("void", 0)); cv.p(8, 2 + bob, col("void", 0))
        cv.p(7, 4 + bob, col("teal", 2)); cv.p(8, 4 + bob, col("teal", 2))
        cv.r(7, 0 + bob + 1, 8, 1 + bob, tealh)
    if d == "down":
        # head
        hd = ell(8, 9 + bob, 4.2, 4)
        paint(cv, hd, brass_ramp(), 3, 1)
        for ex in (6, 9):
            cv.r(ex - 1 + (0 if ex == 6 else 0), 8 + bob, ex, 9 + bob, teal)
            cv.p(ex - 1, 8 + bob, tealh)
            cv.p(ex, 9 + bob, col("teal", 2))
        cv.p(7, 11 + bob, G(1)); cv.p(8, 11 + bob, G(1))
        cv.r(6, 6 + bob, 9, 6 + bob, G(5))
        cv.p(8, 5 + bob, teal)
        # belly plate
        paint(cv, rectm(5, 13 + bob, 10, 17 + bob), [col("plaster", 1), col("plaster", 2), col("plaster", 3), col("plaster", 4), col("plaster", 5), col("plaster", 5)], 3, 1)
        cv.p(7, 15 + bob, teal); cv.p(8, 15 + bob, teal); cv.p(7, 14 + bob, tealh)
        # arms
        for (x, s, dy) in ((2, 0, 0), (12, 1, 0)):
            ay = 12 + bob + (1 if (pose == "walk" and ((step == 1) == (s == 0)) and step) else 0)
            if pose == "cast" or pose == "cheer":
                paint(cv, rectm(x, 5 + bob, x + 1, 12 + bob), brass_ramp(), 2, 1)
                cv.r(x, 4 + bob, x + 1, 5 + bob, col("teal", 3))
            elif pose == "attack" and s == 1:
                paint(cv, rectm(x, 12 + bob, x + 1, 18 + bob), brass_ramp(), 2, 1)
                cv.r(x, 18 + bob, x + 2, 19 + bob, col("teal", 3))
            else:
                paint(cv, rectm(x, ay, x + 1, ay + 4), brass_ramp(), 2, 1)
                cv.r(x, ay + 4, x + 1, ay + 4, col("teal", 3))
    elif d == "up":
        for (x, s) in ((2, 0), (12, 1)):
            if pose == "attack":
                paint(cv, rectm(x, 3 + bob, x + 1, 9 + bob), brass_ramp(), 2, 1) if s else None
            else:
                paint(cv, rectm(x, 12 + bob, x + 1, 16 + bob), brass_ramp(), 2, 1)
    else:
        hd = ell(5, 9 + bob, 4.4, 4)
        paint(cv, hd, brass_ramp(), 3, 1)
        cv.r(3, 8 + bob, 4, 9 + bob, teal); cv.p(3, 8 + bob, tealh); cv.p(4, 9 + bob, col("teal", 2))
        cv.p(1, 10 + bob, G(1)); cv.p(2, 10 + bob, G(1))
        cv.r(3, 5 + bob, 6, 5 + bob, G(5))
        paint(cv, rectm(5, 12 + bob, 9, 17 + bob), [col("plaster", 1), col("plaster", 2), col("plaster", 3), col("plaster", 4), col("plaster", 5), col("plaster", 5)], 3, 1)
        sw = {0: 0, 1: -1, 2: 1}[step] if pose == "walk" else 0
        if pose == "attack":
            paint(cv, rectm(0, 13 + bob, 6, 14 + bob), brass_ramp(), 2, 1)
            cv.r(0, 13 + bob, 1, 14 + bob, col("teal", 3))
        else:
            paint(cv, rectm(5 + sw, 12 + bob, 6 + sw, 16 + bob), brass_ramp(), 2, 1)
            cv.r(5 + sw, 16 + bob, 6 + sw, 16 + bob, col("teal", 3))
    if pose == "hurt" and d != "up":
        for ex in ((6, 9) if d == "down" else (3,)):
            cv.r(ex - 1, 8 + bob, ex, 9 + bob, G(3))
            cv.p(ex - 1, 8 + bob, OL); cv.p(ex, 9 + bob, OL)
    return cv


def brass_ramp():
    return [col("gold", 0), col("gold", 1), col("gold", 2), col("gold", 3), col("gold", 4), col("gold", 5)]


# ------------------------------------------------------------------ specs
def spec(name, **kw):
    base = dict(name=name, lh=6, th=7, hh=10, tw=6, kind="pants", sleeve_w=2, cuff=None)
    base.update(kw)
    return base


P = {}
P["RAFI"] = spec("RAFI", skin=SKIN["a"], style="band",
                 hc=dict(H=col("void", 3), h=col("void", 5), d=col("void", 1), a=col("red", 3), A=col("red", 4), D=col("red", 2)),
                 body=T("plaster", 4, 2, 5), sleeve=(col("plaster", 4), col("plaster", 3), col("red", 3)),
                 pants=T("teal", 3, 2, 1), boots=(col("wood", 2), col("wood", 0), col("wood", 4)), deco=deco_rafi)
P["NOOR"] = spec("NOOR", skin=SKIN["b"], style="braid", braid=True, kind="robe", hem=col("gold", 3),
                 hc=dict(H=col("violet", 1), h=col("violet", 3), d=col("violet", 0), a=col("gold", 3), G=col("teal", 5)),
                 body=T("indigo", 3, 2, 4), sleeve=(col("indigo", 3), col("indigo", 2), col("gold", 3)),
                 pants=T("indigo", 3, 2, 4), boots=(col("gold", 2), col("gold", 1), col("gold", 3)), deco=deco_noor)
P["ELDER"] = spec("ELDER", skin=SKIN["b"], style="bald", kind="robe", hem=col("gold", 3),
                  hc=dict(w=col("plaster", 5), g=col("stone", 4), H=col("plaster", 5), h=col("plaster", 5), d=col("stone", 4)),
                  body=T("teal", 3, 2, 4), sleeve=(col("teal", 3), col("teal", 2), col("teal", 1)),
                  pants=T("teal", 3, 2, 4), boots=(col("wood", 2), col("wood", 0), col("wood", 3)), deco=deco_elder)
P["KEEPER"] = spec("KEEPER", skin=SKIN["a"], style="scarf", kind="robe", tw=8, hem=col("green", 2),
                   hc=dict(H=col("gold", 3), h=col("gold", 5), d=col("gold", 2)),
                   body=T("green", 3, 2, 4), sleeve=(col("green", 3), col("green", 2), col("plaster", 5)),
                   pants=T("green", 3, 2, 4), boots=(col("wood", 2), col("wood", 0), col("wood", 3)), deco=deco_keeper)
P["MERCH"] = spec("MERCH", skin=SKIN["a"], style="turban", kind="robe", tw=8, hem=col("gold", 3),
                  hc=dict(H=col("gold", 3), h=col("gold", 5), d=col("gold", 1), a=col("gold", 5), G=col("red", 4), m=col("void", 1)),
                  body=T("red", 3, 2, 4), sleeve=(col("red", 3), col("red", 2), col("gold", 3)),
                  pants=T("red", 3, 2, 4), boots=(col("gold", 3), col("gold", 1), col("gold", 4)), deco=deco_merch)
P["MASTER"] = spec("MASTER", skin=SKIN["b"], style="bun", kind="robe", th=6, lh=5, hem=col("gold", 3),
                   hc=dict(H=col("stone", 4), h=col("stone", 5), d=col("stone", 3), a=col("gold", 3)),
                   body=T("violet", 2, 1, 3), sleeve=(col("violet", 2), col("violet", 1), col("gold", 3)),
                   pants=T("violet", 2, 1, 3), boots=(col("void", 2), col("void", 0), col("void", 3)), deco=deco_master)
P["GUARD"] = spec("GUARD", skin=SKIN["a"], style="cap",
                  hc=dict(H=col("stone", 4), h=col("stone", 5), d=col("stone", 3), b=col("stone", 2), n=col("stone", 3), c=col("plaster", 4)),
                  body=T("stone", 3, 2, 4), sleeve=(col("stone", 3), col("stone", 2), col("wood", 2)),
                  pants=T("stone", 1, 0, 2), boots=(col("wood", 1), col("wood", 0), col("wood", 2)), deco=deco_guard)
P["KID"] = spec("KID", skin=SKIN["a"], style="messy", kid=True, hh=9, th=5, lh=3,
                hc=dict(H=col("wood", 3), h=col("wood", 5), d=col("wood", 1)),
                body=T("gold", 4, 3, 5), sleeve=(col("gold", 4), col("gold", 3), None),
                pants=T("wood", 2, 1, 3), boots=(SKIN["a"][0], SKIN["a"][1], SKIN["a"][2]), deco=deco_kid)
P["LADY"] = spec("LADY", skin=SKIN["a"], style="scarf", kind="robe", hem=col("sand", 4),
                 hc=dict(H=col("teal", 3), h=col("teal", 5), d=col("teal", 1)),
                 body=T("terra", 3, 2, 4), sleeve=(col("terra", 3), col("terra", 2), col("sand", 4)),
                 pants=T("terra", 3, 2, 4), boots=(col("wood", 2), col("wood", 0), col("wood", 3)), deco=deco_lady)
P["SEER"] = spec("SEER", skin=SKIN["c"], style="hood", kind="robe", void_face=True, hem=col("gold", 3),
                 hc=dict(H=col("violet", 2), h=col("violet", 4), d=col("violet", 0)),
                 body=T("violet", 2, 1, 3), sleeve=(col("violet", 2), col("violet", 1), col("gold", 3)),
                 pants=T("violet", 2, 1, 3), boots=(col("violet", 1), col("violet", 0), col("violet", 2)), deco=deco_seer)
P["TIK"] = spec("TIK", skin=SKIN["a"], custom=tik_cell)

ORDER = ["RAFI", "NOOR", "TIK", "ELDER", "KEEPER", "MERCH", "MASTER", "GUARD", "KID", "LADY", "SEER"]


def person_row(name):
    """20 cells (16x24 each) for one person, in the atlas order."""
    s = P[name]
    cells = []
    for d in ("down", "up", "left", "right"):
        for st in (0, 1, 2):
            cells.append(person_cell(s, d, st, "walk"))
    for d in ("down", "up", "left", "right"):
        cells.append(person_cell(s, d, 0, "attack"))
    for pose in ("cast", "hurt", "ko", "cheer"):
        cells.append(person_cell(s, "down", 0, pose))
    return cells
