"""People sprites of Embers of Qasira: 16x24 cells, built from a shared skeleton
(legs per step frame, torso, arms, head with hair/hat map) and per-person specs."""
from pixlib import *

R = ramp
OLC = OL
SKIN = {"a": (col("skin", 3), col("skin", 2), col("skin", 4)),
        "b": (col("skin", 4), col("skin", 3), col("skin", 5)),
        "c": (col("skin", 2), col("skin", 1), col("skin", 3))}

# ------------------------------------------------------------------ face maps (10x10)
FACE = {
    "down": ["..SSSSSS..",
             ".SSSSSSSS.",
             "SSSSSSSSSt",
             "SSSSSSSSSt",
             "SSSSSSSSSt",
             "SSESSSSESt",
             "SSESSSSESt",
             "SBSSSSSSBt",
             ".SSSMMSSt.",
             "..tSSSSt.."],
    "up": ["..SSSSSS..",
           ".SSSSSSSS.",
           "SSSSSSSSSt",
           "SSSSSSSSSt",
           "SSSSSSSSSt",
           "SSSSSSSSSt",
           "SSSSSSSSSt",
           "SSSSSSSSSt",
           ".SSSSSSSt.",
           "..tSSSSt.."],
    "left": ["..SSSSSS..",
             ".SSSSSSSS.",
             "SSSSSSSSSt",
             "SSSSSSSSSt",
             ".SSSSSSSSt",
             ".SESSSSSSt",
             "SSESSSSSSt",
             ".SBSSSSSSt",
             ".SMSSSSSt.",
             "..tSSSSt.."],
}

# ------------------------------------------------------------------ hair / hat maps: (dx, dy, rows)
HAIR = {}

HAIR["band"] = {  # Rafi: short hair, headband
    "down": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "AaaaaaaaaD",
                    "H........H",
                    "H........H"]),
    "up": (0, 0, ["..HHHHHH..",
                  ".HhhHHHHH.",
                  "HhHHHHHHHd",
                  "AaaaaaaaaD",
                  "HHHHaHHHHd",
                  "HHHHaHaHHd",
                  "HHHHHaHaHd",
                  "HHHHHHHHdd",
                  ".HHHHHHdd.",
                  "..dddddd.."]),
    "left": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "AaaaaaaaaDaa",
                    "....HHHHHdaa",
                    "....HHHHHd.a",
                    "....HHHHdd..",
                    "....HHHdd...",
                    ".....dddd..."]),
}
HAIR["braid"] = {  # Noor: long hair, circlet
    "down": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HaaaGaaaaH",
                    "HHHHH.HHHd",
                    "HHH....HHd",
                    "HH......Hd",
                    "HH......Hd",
                    "H........d",
                    "H........d"]),
    "up": (0, 0, ["..HHHHHH..",
                  ".HhhHHHHH.",
                  "HaaaaaaaaH",
                  "HHhHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHdd",
                  "HHHHHHHHdd",
                  ".dHHHHHdd."]),
    "left": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HaaGaaaaaH",
                    "HHHHHHHHHd",
                    "HH.HHHHHHd",
                    "....HHHHHd",
                    "....HHHHHd",
                    "....HHHHdd",
                    "....HHHHdd",
                    ".....ddd.."]),
}
HAIR["bald"] = {  # Elder: bald, white beard and brows
    "down": (0, 0, ["..........",
                    "..lll.....",
                    ".ll.......",
                    "..........",
                    "w.ww..ww.w",
                    "w........w",
                    "w........w",
                    "..wwwwww..",
                    ".wwwwwwww.",
                    "..wwwwwwg.",
                    "..wwwwwwg.",
                    "...wwwwg..",
                    "....wwg..."]),
    "up": (0, 0, ["..........",
                  "..lll.....",
                  ".ll.......",
                  "..........",
                  "w........w",
                  "ww......ww",
                  "ww......ww",
                  "w........w"]),
    "left": (0, 0, ["..........",
                    "..lll.....",
                    ".ll.......",
                    "..........",
                    ".ww.....ww",
                    ".........w",
                    ".........w",
                    ".wwwwwwwwg",
                    ".wwwwwwwg.",
                    "..wwwwwg..",
                    "..wwwwwg..",
                    "...wwwg...",
                    "....wg...."]),
}
HAIR["scarf"] = {  # Keeper, Lady
    "down": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "HHHHHHHHHd",
                    "HHd....dHd",
                    "Hd......dH",
                    "Hd......dH",
                    "Hd......dH",
                    "Hd......dd",
                    ".Hd....dd.",
                    ".HHd..dHd."]),
    "up": (0, 0, ["..HHHHHH..",
                  ".HhhHHHHH.",
                  "HhHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHhHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHdd",
                  "HHHHHHHHdd",
                  ".HHHHHHdd.",
                  ".HHdddHHd.",
                  "..HH..HH.."]),
    "left": (0, 0, ["..HHHHHH..",
                    ".HhhHHHHH.",
                    "HhHHHHHHHd",
                    "HHHHHHHHHd",
                    "HHHHHHHHHd",
                    ".HHHHHHHHd",
                    "..dHHHHHHd",
                    "...HHHHHHd",
                    "...HHHHHdd",
                    "...HHHHdd.",
                    "....HHHdd."]),
}
HAIR["turban"] = {  # Merchant (12 wide, dx -1)
    "down": (-1, 0, ["...hhHHHh...",
                     "..hhHHHHHH..",
                     ".hHHHaGaHHd.",
                     "hHdHHHHHdHHd",
                     "hHHdddddHHHd",
                     "",
                     "",
                     ".m........m.",
                     "..mmm..mmm..",
                     "...mmmmmm..."]),
    "up": (-1, 0, ["...hhHHHh...",
                   "..hhHHHHHH..",
                   ".hHHHHHHHHd.",
                   "hHdHHHHHdHHd",
                   "hHHdHHHdHHHd",
                   ".dHHHHHHHHd.",
                   ".HdHHHHHdHd.",
                   "..dddddddd.."]),
    "left": (-1, 0, ["...hhHHHh...",
                     "..hhHHHHHH..",
                     ".hHHaGaHHHd.",
                     "hHdHHHHHdHHd",
                     "hHHdddddHHHd",
                     ".dHHHHHHHHd.",
                     "..HHHHHHHHd.",
                     "..HHHHHHHdd."]),
}
HAIR["cap"] = {  # Guard: steel cap + cloth
    "down": (0, 0, ["..hhHHHH..",
                    ".hhHHHHHd.",
                    "hHHHHHHHHd",
                    "bbbbbbbbbb",
                    "cc..nn..cc",
                    "cc..nn..cc",
                    "cd..nn..dc",
                    "c........c"]),
    "up": (0, 0, ["..hhHHHH..",
                  ".hhHHHHHd.",
                  "hHHHHHHHHd",
                  "bbbbbbbbbb",
                  "cccccccccc",
                  "cccccccccd",
                  "cccccccccd",
                  "ccccccccdd",
                  ".cccccccd.",
                  "..dddddd.."]),
    "left": (0, 0, ["..hhHHHH..",
                    ".hhHHHHHd.",
                    "hHHHHHHHHd",
                    "bbbbbbbbbb",
                    "nn..cccccd",
                    "n...cccccd",
                    "....cccccd",
                    "....cccccd",
                    ".....ccdd."]),
}
HAIR["bun"] = {  # Master: grey hair, round high bun with a gold tie
    "down": (0, -2, ["...hHHd...",
                     "..hHHHHd..",
                     "..HaaaaH..",
                     ".HhhHHHHH.",
                     "HhHHHHHHHd",
                     "HHHHHHHHHd",
                     "HH.HH.HHHd",
                     "HH......Hd",
                     "H........H",
                     "H........H"]),
    "up": (0, -2, ["...hHHd...",
                   "..hHHHHd..",
                   "..HaaaaH..",
                   ".HhhHHHHH.",
                   "HhHHHHHHHd",
                   "HHHHHHHHHd",
                   "HHHHHHHHHd",
                   "HHHHHHHHHd",
                   "HHHHHHHHdd",
                   "HHHHHHHHdd",
                   ".HHHHHHdd.",
                   "..dddddd.."]),
    "left": (0, -2, ["...hHHd...",
                     "..hHHHHd..",
                     "..HaaaaH..",
                     ".HhhHHHHH.",
                     "HhHHHHHHHd",
                     "HHHHHHHHHd",
                     "HH.HHHHHHd",
                     ".....HHHHd",
                     ".....HHHHd",
                     "......HHdd"]),
}
HAIR["messy"] = {  # Kid
    "down": (0, 0, ["..H.HHH...",
                    ".HhhHHHHHH",
                    "HhHHHHHHHd",
                    "HHHHHHHHHd",
                    "HH.HH.HHHd",
                    "H........H"]),
    "up": (0, 0, ["..H.HHH...",
                  ".HhhHHHHHH",
                  "HhHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHHd",
                  "HHHHHHHHdd",
                  "HHHHHHHHdd",
                  ".HHHHHHdd."]),
    "left": (0, 0, ["..H.HHH...",
                    ".HhhHHHHHH",
                    "HhHHHHHHHd",
                    "HHHHHHHHHd",
                    "HH.HHHHHHd",
                    "....HHHHHd",
                    "....HHHHdd",
                    ".....HHdd."]),
}
HAIR["hood"] = {  # Seer: hood over a void face (12 wide, dx -1)
    "down": (-1, 0, ["....HHHH....",
                     "..hhHHHHHH..",
                     ".hHHHHHHHHd.",
                     ".hHHdddddHd.",
                     "hHHd......Hd".replace("......", "......"),
                     "hHd........d",
                     "hHd........d",
                     "hHd........d",
                     "hHHd......Hd",
                     ".HHHd....HHd",
                     "..HHHHHHHHd."]),
    "up": (-1, 0, ["....HHHH....",
                   "..hhHHHHHH..",
                   ".hHHHHHHHHd.",
                   "hHHHHHHHHHHd",
                   "hHHHHHdHHHHd",
                   "hHHHHHdHHHHd",
                   "hHHHHHdHHHHd",
                   "hHHHHHdHHHHd",
                   ".HHHHHdHHHd.",
                   ".HHHHHHHHHd.",
                   "..dddddddd.."]),
    "left": (-1, 0, ["....HHHH....",
                     "..hhHHHHHH..",
                     ".hHHHHHHHHd.",
                     ".hHdddHHHHHd",
                     "hHd...HHHHHd",
                     "hd....HHHHHd",
                     "hd....HHHHHd",
                     "hHd...HHHHdd",
                     ".HHd..HHHdd.",
                     "..HHHHHHHdd.",
                     "...dddddd..."]),
}


# ------------------------------------------------------------------ helpers
def head(cv, spec, d, hx, hy):
    cm = dict(spec["hc"])
    sk = spec["skin"]
    cm.update({"S": sk[0], "t": sk[1], "l": sk[2], "E": OLC, "M": col("skin", 1), "B": lerp(sk[0], col("red", 4), .45)})
    void = spec.get("void_face")
    if void:
        cm.update({"S": col("void", 0), "t": col("void", 0), "l": col("void", 1), "E": col("void", 0), "B": col("void", 0),
                   "M": col("void", 0)})
    rows = FACE[d]
    hdx, hdy, hrows = HAIR[spec["style"]][d]
    if spec.get("kid"):               # drop one hair/skin row: big head, short body
        rows = rows[:3] + rows[4:]
        hrows = hrows[:3] + hrows[4:]
    cv.stamp(rows, hx, hy, cm)
    cv.stamp(hrows, hx + hdx, hy + hdy, cm)
    if spec.get("braid"):
        bx, by, n = {"down": (hx + 1, hy + 9, 7), "up": (hx + 4, hy + 8, 9), "left": (hx + 7, hy + 6, 9)}[d]
        for k in range(n):
            c = col("violet", 3) if (k // 2) % 2 == 0 else col("violet", 2)
            o = k % 2
            cv.p(bx + o, by + k, c); cv.p(bx + o + 1, by + k, col("violet", 1) if k % 2 else c)
        cv.r(bx, by + n, bx + 1, by + n, col("gold", 4))
        cv.p(bx, by + n + 1, col("violet", 2)); cv.p(bx + 1, by + n + 1, col("violet", 1))
    if void and d != "up":
        for ex in ([3, 6] if d == "down" else [2]):
            cv.p(hx + ex, hy + 5, col("gold", 5))
            cv.p(hx + ex, hy + 6, col("gold", 4))


def legs(cv, spec, d, step, ty_bottom):
    """Leg/skirt drawing; step 0 stand, 1 step A, 2 step B."""
    lh = spec["lh"]
    top = 23 - lh
    pa, pb, pc = spec["pants"]
    boot = spec["boots"]
    if spec["kind"] == "robe":
        sk_a, sk_b, sk_c = spec["pants"]
        hem = 21 - 1 - (0 if lh >= 6 else 0)
        swing = {0: 0, 1: -1, 2: 1}[step]
        for y in range(top, hem + 1):
            f = y - top
            wl = 4 - (1 if f >= 2 else 0) - (1 if f >= 4 else 0)
            x0, x1 = 4 + 0 - (f >= 2) - (f >= 3), 11 + (f >= 2) + (f >= 3)
            if d in ("left", "right"):
                x0, x1 = 5 - (f >= 2) - (f >= 3) + (swing if f >= 3 else 0), 10 + (f >= 3) + (swing if f >= 3 else 0)
            if d == "left":
                pass
            for x in range(x0, x1 + 1):
                c = sk_a
                if x <= x0 + 0:
                    c = sk_c
                elif x >= x1 - 1:
                    c = sk_b
                cv.p(x, y, c)
        trim = spec.get("hem")
        if trim:
            for x in range(3, 13):
                if cv.g(x, hem)[3]:
                    cv.p(x, hem, trim)
        # shoes peeking
        if d in ("down", "up"):
            fl, fr = (22, 22)
            if step == 1:
                fl, fr = 22, 21
            if step == 2:
                fl, fr = 21, 22
            for (x0, x1, yb) in ((5, 7, fl), (8, 10, fr)):
                for y in range(hem + 1, yb + 1):
                    for x in range(x0, x1 + 1):
                        cv.p(x, y, boot[0] if y == yb else boot[1])
        else:
            if step == 0:
                sh = [(6, 9, 22)]
            elif step == 1:
                sh = [(4, 7, 22), (9, 11, 21)]
            else:
                sh = [(9, 12, 22), (4, 6, 21)]
            for (x0, x1, yb) in sh:
                for y in range(hem + 1, yb + 1):
                    for x in range(x0 + swing * 0, x1 + 1):
                        cv.p(x, y, boot[0] if y == yb else boot[1])
        return
    cut = max(2, lh // 3)                  # boot height
    def column(x0, x1, y0, y1, dark=False):
        for y in range(y0, y1 + 1):
            for x in range(x0, x1 + 1):
                if y > y1 - cut + (1 if lh < 5 else 0) - (0):
                    c = boot[0] if (x != x0 or x1 - x0 < 1) else boot[2]
                    if y == y1:
                        c = boot[1]
                else:
                    c = pb if dark else pa
                    if x == x0:
                        c = pa if not dark else pb
                    if x == x1 and not dark and x1 - x0 >= 2:
                        c = pb
                cv.p(x, y, c)
    if d in ("down", "up"):
        lyb = 22 - (1 if step == 1 else 0)
        ryb = 22 - (1 if step == 2 else 0)
        column(5, 7, top, lyb)
        column(8, 10, top, ryb, dark=False)
        cv.r(7, top + 2, 7, lyb - 1, pc)
        cv.r(8, top + 2, 8, ryb - 1, pc)
    else:
        if step == 0:
            column(6, 9, top, 22)
            cv.r(9, top + 2, 9, 22 - cut, pc)
        elif step == 1:
            column(9, 11, top, 21, dark=True)      # back leg raised
            column(4, 6, top, 22)
        else:
            column(9, 11, top, 22, dark=True)
            column(4, 6, top, 21)


def torso(cv, spec, d, ty, bob):
    th, tw = spec["th"], spec["tw"]
    x0 = 8 - tw // 2
    x1 = x0 + tw - 1
    a, b, c = spec["body"]
    top = ty
    bot = ty + th - 1
    if d in ("left", "right"):
        x0, x1 = 5 if tw == 6 else 4, 10 if tw == 6 else 11
    for y in range(top, bot + 1):
        for x in range(x0, x1 + 1):
            col_ = a
            if x == x0:
                col_ = c
            elif x >= x1 - 1 and tw >= 6:
                col_ = b
            elif x == x1:
                col_ = b
            cv.p(x, y, col_)
    spec["deco"](cv, spec, d, x0, x1, top, bot)
    return x0, x1


def arms(cv, spec, d, ty, step, pose):
    th = spec["th"]
    sl, sh_, sc = spec["sleeve"]
    skin = spec["skin"]
    hand_rows = 2 if th >= 7 else 1
    alen = th - 2
    tw = spec["tw"]
    xl = 8 - tw // 2 - 2
    xr = 8 + tw // 2
    wide = spec.get("sleeve_w", 2)
    if d in ("down", "up"):
        dyl = {0: 0, 1: -1, 2: 1}[step]
        dyr = -dyl
        if pose == "attack" and d == "down":
            for x0, dy in ((xl, 0), (xr, 0)):
                pass
            # left arm normal, right arm thrust forward-down
            _arm(cv, xl, ty + 1, alen, hand_rows, sl, sh_, sc, skin, wide, 0, False)
            cv.r(xr, ty + 1, xr + 1, ty + 3, sl)
            cv.r(xr + 1, ty + 4, xr + 2, ty + 5, skin[0])
            cv.r(xr + 1, ty + 6, xr + 2, ty + 7, skin[0])
            cv.p(xr + 2, ty + 7, skin[1])
            return
        if pose == "attack" and d == "up":
            _arm(cv, xl, ty + 1, alen, hand_rows, sl, sh_, sc, skin, wide, 0, False)
            cv.r(xr, ty - 5, xr + 1, ty + 1, sl)
            cv.r(xr, ty - 7, xr + 1, ty - 5, skin[0])
            return
        if pose == "cast":
            for (x, s) in ((xl - 1, -1), (xr + 1, 1)):
                cv.r(x, ty - 2, x + 1, ty + 2, sl)
                cv.r(x, ty - 4, x + 1, ty - 2, skin[0])
                cv.p(x, ty + 3, sh_)
                cv.p(x + 1, ty + 3, sl)
            return
        if pose == "cheer":
            for x in (xl, xr):
                cv.r(x, ty - 4, x + 1, ty + 2, sl)
                cv.r(x, ty - 6, x + 1, ty - 4, skin[0])
                cv.p(x + (0 if x == xl else 1), ty - 7, skin[0])
            return
        if pose == "hurt":
            _arm(cv, xl - 1, ty + 2, alen, hand_rows, sl, sh_, sc, skin, wide, 0, False)
            _arm(cv, xr + 1, ty + 2, alen, hand_rows, sl, sh_, sc, skin, wide, 0, True)
            return
        _arm(cv, xl, ty + 1 + dyl, alen, hand_rows, sl, sh_, sc, skin, wide, 0, False)
        _arm(cv, xr, ty + 1 + dyr, alen, hand_rows, sl, sh_, sc, skin, wide, 0, True)
        return
    # side view, facing left
    fwd = {0: 0, 1: -2, 2: 2}[step]
    if pose == "attack":
        cv.r(1, ty + 2, 6, ty + 3, sl)
        cv.r(0, ty + 2, 1, ty + 3, skin[0])
        cv.r(0, ty + 1, 0, ty + 1, skin[1])
        return
    if pose == "cast":
        cv.r(4, ty - 2, 5, ty + 3, sl)
        cv.r(4, ty - 4, 5, ty - 2, skin[0])
        cv.r(10, ty - 2, 11, ty + 3, sh_)
        cv.r(10, ty - 4, 11, ty - 2, skin[1])
        return
    if pose == "cheer":
        cv.r(5, ty - 4, 6, ty + 2, sl)
        cv.r(5, ty - 6, 6, ty - 4, skin[0])
        return
    if pose == "hurt":
        _arm(cv, 9, ty + 2, alen, hand_rows, sl, sh_, sc, skin, 2, 0, True)
        return
    # far arm first is drawn by caller (behind torso)
    _arm(cv, 7 + fwd, ty + 1 + (0 if step == 0 else -1 if fwd < 0 else 0), alen, hand_rows, sl, sh_, sc, skin, 2, 0, False)


def far_arm(cv, spec, d, ty, step):
    if d not in ("left", "right") or step == 0:
        return
    th = spec["th"]
    sl, sh_, sc = spec["sleeve"]
    hand_rows = 2 if th >= 7 else 1
    fwd = {1: 2, 2: -2}[step]
    _arm(cv, 7 + fwd, ty + 1, th - 2, hand_rows, sh_, sh_, sh_, (spec["skin"][1],) * 3, 2, 0, True)


def _arm(cv, x, y, alen, hand_rows, sl, sh_, sc, skin, w, dx, shade):
    """Sleeve (2 columns: lit / shaded) ending in hand rows; sc = optional cuff colour."""
    for j in range(alen):
        for i in range(w):
            if j >= alen - hand_rows:
                c = skin[1] if (shade or i == w - 1) else skin[0]
            else:
                c = sl if (i == 0 and not shade) else sh_
                if sc and j == alen - hand_rows - 1:
                    c = sc
            cv.p(x + dx + i, y + j, c)


def person_raw(spec, d, step=0, pose="walk", rot=False):
    cv = Cv(16, 24)
    if spec.get("custom"):
        return spec["custom"](spec, d, step, pose)
    lh, th, hh = spec["lh"], spec["th"], spec["hh"]
    if pose == "ko":
        lh, th = 2, 5
    top = 23 - lh - th
    bob = 1 if (pose == "walk" and step) else 0
    if pose == "cheer":
        bob = -1
    s2 = dict(spec, lh=lh, th=th)
    dd = d
    if pose in ("cast", "hurt", "cheer", "ko"):
        dd = "down"
    if pose == "ko":
        dd = "down"
    ty = top + bob
    hy = ty - hh + 1
    if pose == "hurt":
        hy += 1
        ty += 0
    legs(cv, s2, dd, 0 if pose != "walk" else step, 0)
    if pose == "cheer":
        # jump: feet up one pixel
        pass
    far_arm(cv, s2, dd, ty, step if pose == "walk" else 0)
    torso(cv, s2, dd, ty, bob)
    arms(cv, s2, dd, ty, step if pose == "walk" else 0, pose)
    hx = 3 + (1 if pose == "hurt" else 0)
    if pose == "hurt":
        hx -= 2
    head(cv, s2, dd, hx, hy)
    if pose == "hurt":
        # squeezed-shut > < eyes
        ey = hy + 5
        for ex in (hx + 2, hx + 7):
            cv.p(ex, ey, OLC)
            cv.p(ex, ey + 1, OLC)
        if not spec.get("void_face"):
            cv.p(hx + 4, hy + 8, OLC)
            cv.p(hx + 5, hy + 8, OLC)
    if pose == "cheer" and dd == "down" and not spec.get("void_face"):
        hy_ = hy
        cv.p(hx + 4, hy_ + 8, OLC)
        cv.p(hx + 5, hy_ + 8, OLC)
        cv.p(hx + 3, hy_ + 7, OLC)
        cv.p(hx + 6, hy_ + 7, OLC)
    return cv


def person_cell(spec, d, step=0, pose="walk"):
    """Final 16x24 cell, outlined. d in down/up/left/right."""
    if spec.get("custom"):
        if d == "right":
            return spec["custom"](spec, "left", step, pose).flipped().outline()
        return spec["custom"](spec, d, step, pose).outline()
    if pose == "ko":
        base = person_raw(spec, "down", 0, "ko")
        # lie down: rotate and keep it inside the lower half
        sub = base.im.crop((0, 4, 16, 24)).rotate(90, expand=True)
        out = Cv(16, 24)
        out.im.paste(sub, (0, 24 - sub.size[1] - 1), sub)
        out.px = out.im.load()
        # trim empty
        return out.outline()
    if d == "right":
        cv = person_raw(spec, "left", step, pose).flipped()
    else:
        cv = person_raw(spec, d, step, pose)
    return cv.outline()
