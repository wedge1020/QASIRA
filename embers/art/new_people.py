"""Four new people of Qasira (IBIS, IDRIS, SAMIRA, FISHER): hair maps, decorations and specs for the shared skeleton in people.py."""
from pixlib import *
import people
from people import SKIN, HAIR, person_cell
from people_specs import T, hline, spec


# ------------------------------------------------------------------ hat / hair maps (added to the shared HAIR table)
# IBIS: wide straw hat with a teal band, grey wisps below the brim (14 wide, dx -2)
HAIR["strawhat"] = {
    "down": (-2, 0, ["....hHHHHh....",
                     "...hHaAaAaHd..",
                     "..hHHHHHHHHHd.",
                     "hHhHhHHhHhHHHd",
                     ".dddddddddddd.",
                     "..w........w..",
                     "..w........w..",
                     "..w........w.."]),
    "up": (-2, 0, ["....hHHHHh....",
                   "...hHaAaAaHd..",
                   "..hHHHHHHHHHd.",
                   "hHhHhHHhHhHHHd",
                   ".dddddddddddd.",
                   "..wwwwwwwwww..",
                   "..wwwwwwwwwd..",
                   "...wwwwwwwd..."]),
    "left": (-1, 0, ["....hHHHHh...",
                     "...hHaAaAaHd.",
                     "..hHHHHHHHHHd",
                     "hHhHhHHhHhHHd",
                     "dddddddddddd.",
                     ".....wwwwww..",
                     ".....wwwwwwd.",
                     "......wwwwd.."]),
}

# IDRIS: tall pointed star cap + spectacles (rows start 4 above the face, dy -4)
HAIR["starcap"] = {
    "down": (0, -4, ["....hH....",
                     "...hHHd...",
                     "..hHaHHd..",
                     "..hHHHHHd.",
                     ".hHHHHaHHd",
                     "hHaHHHHHHd",
                     "hHHHHHaHHd",
                     "bbbbbbbbbb",
                     "w........w",
                     "wg.gggg.g.",
                     "wg.g..g.g.",
                     "w.........",
                     "..wwwwwwww",
                     "..wwwwwwwd",
                     "...wwwwwd.",
                     "....wwd..."]),
    "up": (0, -4, ["....hH....",
                   "...hHHd...",
                   "..hHaHHd..",
                   "..hHHHHHd.",
                   ".hHHHHaHHd",
                   "hHaHHHHHHd",
                   "hHHHHHaHHd",
                   "bbbbbbbbbb",
                   "wwwwwwwwwd",
                   "wwwwwwwwwd",
                   "wwwwwwwwdd",
                   ".wwwwwwdd."]),
    "left": (0, -4, ["....hH....",
                     "...hHHd...",
                     "..hHaHHd..",
                     "..hHHHHHd.",
                     ".hHHHHaHHd",
                     "hHaHHHHHHd",
                     "hHHHHHaHHd",
                     "bbbbbbbbbb",
                     ".........w",
                     ".g.gggg..w",
                     ".g.g.....w",
                     ".........w",
                     ".wwww.wwww",
                     "..wwwwwwwd",
                     "...wwwwwd.",
                     "....wwd..."]),
}

# SAMIRA: ghost lampwright, braid over the shoulder
HAIR["gbraid"] = {
    "down": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "HHHHH.HHHd",
                    "HHH....HHd",
                    "HH......Hd",
                    "HH......Hd",
                    "HH......Hd",
                    "bB.......d",
                    "Bb........",
                    "bB........",
                    "Bb........",
                    "bB........",
                    "Bb........",
                    ".gg......."]),
    "up": (0, 0, ["..HHHHHH..",
                  ".HhhHHHHH.",
                  "HhHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHBbHHHd",
                  "HHHHbBHHHd",
                  "HHHHBbHHHd",
                  ".HHHbBHHd.",
                  "...ddBbd..",
                  "....bB....",
                  "....Bb....",
                  "....bB....",
                  ".....gg..."]),
    "left": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "HHHHHHHHHd",
                    "HH.HHHHHHd",
                    "....HHHHHd",
                    "....HHHHHdb",
                    "....HHHHHBb",
                    ".....HHHdbB",
                    "......ddBb.",
                    ".......bB..",
                    ".......Bb..",
                    ".......bB..",
                    "........gg."]),
}


# ------------------------------------------------------------------ decorations
def deco_ibis(cv, s, d, x0, x1, top, bot):
    g = col("green", 3); gl = col("green", 4); gd = col("green", 2)
    # shawl: collar V over the shoulders, fringe along the lower edge
    hline(cv, x0, x1, top + 1, gl)
    hline(cv, x0, x1, top + 2, g)
    if d == "down":
        cv.r(x0, top + 3, x0 + 1, bot, gd)
        cv.r(x1 - 1, top + 3, x1, bot, gd)
        for x in range(x0 + 1, x1):
            if (x - x0) % 2 == 1:
                cv.p(x, bot, col("teal", 5))
        cv.p(7, top + 3, col("plaster", 5)); cv.p(8, top + 3, col("plaster", 4))   # shell clasp
    elif d == "up":
        hline(cv, x0, x1, top + 3, g)
        hline(cv, x0, x1, top + 4, gd)
        for x in range(x0, x1 + 1):
            if (x - x0) % 2 == 0:
                cv.p(x, bot, col("teal", 5))
    else:
        hline(cv, x0, x1, top + 3, g)
        cv.r(x0 + 2, top + 4, x1, bot, gd)
        for x in range(x0 + 2, x1 + 1):
            if x % 2 == 0:
                cv.p(x, bot, col("teal", 5))


def deco_idris(cv, s, d, x0, x1, top, bot):
    cv.r(x0, top, x1, top, col("indigo", 4))              # collar
    if d == "down":
        cv.r(7, top + 1, 8, bot, col("indigo", 1))
        for y in (top + 2, top + 4):
            cv.p(7, y, col("gold", 4)); cv.p(8, y, col("gold", 3))
        hline(cv, x0, x1, bot, col("gold", 3))
        # small star on the chest
        cv.p(4, top + 2, col("gold", 5)); cv.p(11, top + 3, col("gold", 4))
    elif d == "up":
        hline(cv, x0, x1, bot, col("gold", 3))
        cv.p(7, top + 2, col("gold", 5)); cv.p(8, top + 3, col("gold", 4)); cv.p(6, top + 4, col("gold", 4))
    else:
        hline(cv, x0, x1, bot, col("gold", 3))
        cv.p(x1 - 1, top + 3, col("gold", 5)); cv.p(x0 + 3, top + 2, col("gold", 4))


def deco_samira(cv, s, d, x0, x1, top, bot):
    ap = [col("wood", 4), col("wood", 3), col("wood", 5)]
    cv.r(x0, top, x1, top, col("ice", 5))
    if d == "down":
        cv.r(x0 + 1, top + 2, x1 - 1, bot, ap[0])
        cv.r(x1 - 1, top + 2, x1 - 1, bot, ap[1])
        hline(cv, x0 + 1, x1 - 1, bot, ap[1])
        cv.r(x0 + 1, top + 1, x0 + 1, top + 1, ap[2]); cv.p(x1 - 1, top + 1, ap[2])
        cv.p(7, top + 3, col("gold", 5)); cv.p(8, top + 3, col("gold", 4))  # lamp-brass buckle
    elif d == "up":
        hline(cv, x0, x1, bot - 1, ap[1])
        cv.p(7, bot, ap[0]); cv.p(8, bot, ap[0])
    else:
        cv.r(x0, top + 2, x0 + 3, bot, ap[0])
        hline(cv, x0, x0 + 3, bot, ap[1])


def deco_fisher(cv, s, d, x0, x1, top, bot):
    rope = col("wood", 5); ropd = col("wood", 3)
    if d == "down":
        cv.r(7, top, 8, top, s["skin"][1])
        hline(cv, x0, x1, bot - 1, rope)
        hline(cv, x0, x1, bot, ropd)
        cv.p(x0 + 1, bot, rope); cv.p(x1 - 1, bot + 1, ropd); cv.p(x1 - 1, bot + 2, ropd)
        # net stitch
        for (x, y) in ((x0 + 1, top + 2), (x0 + 3, top + 3), (x1 - 1, top + 2)):
            cv.p(x, y, col("sand", 5))
    elif d == "up":
        hline(cv, x0, x1, bot - 1, rope)
        hline(cv, x0, x1, bot, ropd)
        cv.r(x1 - 2, bot + 1, x1 - 1, bot + 2, ropd)
    else:
        hline(cv, x0, x1, bot - 1, rope)
        hline(cv, x0, x1, bot, ropd)
        cv.r(x1 - 1, bot + 1, x1, bot + 2, ropd)


# ------------------------------------------------------------------ specs
P = {}
P["IBIS"] = spec("IBIS", skin=SKIN["a"], style="strawhat", kind="robe", th=6, lh=5, hem=col("sand", 2),
                 hc=dict(H=col("gold", 3), h=col("gold", 4), d=col("gold", 1), a=col("teal", 3), A=col("teal", 4), w=col("stone", 5)),
                 body=T("green", 3, 2, 4), sleeve=(col("green", 3), col("green", 2), col("green", 4)),
                 pants=T("wood", 3, 2, 4), boots=(col("wood", 1), col("wood", 0), col("wood", 2)), deco=deco_ibis)
P["IDRIS"] = spec("IDRIS", skin=SKIN["b"], style="starcap", kind="robe", th=6, lh=4, hem=col("gold", 3),
                  hc=dict(H=col("indigo", 3), h=col("indigo", 4), d=col("indigo", 1), a=col("gold", 5), g=col("gold", 4), b=col("indigo", 1),
                          w=col("plaster", 5), G=col("ice", 5)),
                  body=T("indigo", 3, 2, 4), sleeve=(col("indigo", 3), col("indigo", 2), col("gold", 3)),
                  pants=T("indigo", 3, 2, 4), boots=(col("wood", 2), col("wood", 0), col("wood", 3)), deco=deco_idris)
GSK = (col("ice", 5), col("ice", 4), col("plaster", 5))
P["SAMIRA"] = spec("SAMIRA", skin=GSK, style="gbraid", kind="robe", hem=col("ice", 3),
                   hc=dict(H=col("ice", 3), h=col("ice", 5), d=col("ice", 1), b=col("ice", 4), B=col("ice", 2), g=col("gold", 4)),
                   body=T("ice", 5, 4, 3), sleeve=(col("ice", 5), col("ice", 4), col("ice", 5)),
                   pants=T("ice", 5, 4, 3), boots=(col("ice", 3), col("ice", 2), col("ice", 4)), deco=deco_samira)
P["FISHER"] = spec("FISHER", skin=SKIN["a"], style="band",
                   hc=dict(H=col("wood", 1), h=col("wood", 3), d=col("wood", 0), a=col("plaster", 4), A=col("plaster", 5), D=col("plaster", 2)),
                   body=T("plaster", 4, 3, 5), sleeve=(SKIN["a"][0], SKIN["a"][1], None),
                   pants=T("teal", 3, 2, 1), boots=(SKIN["a"][0], SKIN["a"][1], SKIN["a"][2]), deco=deco_fisher)

ORDER = ["IBIS", "IDRIS", "SAMIRA", "FISHER"]


def ghostify(cv):
    """Pale, see-through look: soft indigo rim, faded lower body."""
    out = cv.copy()
    m = cv.mask()
    rim = (80, 90, 170, 215)
    for (x, y) in m:
        c = cv.px[x, y]
        edge = any((x + dx, y + dy) not in m for dx, dy in N4)
        if edge:
            c = rim
        a = 224
        if y >= 17:
            a = [224, 196, 170, 140, 104, 70, 40][min(6, y - 17)]
            if y >= 19 and (x + y) % 2 == 0:
                a = int(a * .55)
        out.px[x, y] = (c[0], c[1], c[2], a if c[3] else 0)
    return out


def person_row(name):
    s = P[name]
    cells = []
    for d in ("down", "up", "left", "right"):
        for st in (0, 1, 2):
            cells.append(person_cell(s, d, st, "walk"))
    for d in ("down", "up", "left", "right"):
        cells.append(person_cell(s, d, 0, "attack"))
    for pose in ("cast", "hurt", "ko", "cheer"):
        cells.append(person_cell(s, "down", 0, pose))
    if name == "SAMIRA":
        cells = [ghostify(c) for c in cells]
    return cells
