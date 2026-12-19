"""Mock-up scenes composed from the atlas, for visual review only."""
from pxkit import *

W, H = 20, 12


class BCv(Cv):
    def paste(self, o, x, y):
        self.im.alpha_composite(o.im, (x, y)) if x >= 0 and y >= 0 else self.im.paste(o.im, (x, y), o.im)
        self.p = self.im.load()


class Scene:
    def __init__(self, atlas, place, w=W, h=H):
        self.atlas, self.place = atlas, place
        self.cv = BCv(w * 16, h * 16, (0, 0, 0, 255))
        self.w, self.h = w, h
        self.objs = []      # (sortkey, cv, x, y)

    def t(self, name, dx=0, dy=0, w=1, h=1):
        c, r, bw, bh, fn = self.place[name]
        return self.atlas.sub((c + dx) * 16, (r + dy) * 16, 16 * w, 16 * h)

    def ground(self, name, x, y, dx=0, dy=0):
        self.cv.paste(self.t(name, dx, dy), x * 16, y * 16)

    def obj(self, name, x, y, dx=0, dy=0, w=1, h=1, sort=None, ox=0, oy=0):
        self.objs.append(((y + h) if sort is None else sort, self.t(name, dx, dy, w, h), x * 16 + ox, y * 16 + oy))

    def block(self, name, x, y, w, h, sort=None):
        self.obj(name, x, y, 0, 0, w, h, sort)

    def auto(self, name, grid, ch):
        for y, row in enumerate(grid):
            for x, v in enumerate(row):
                if v != ch:
                    continue
                def same(xx, yy):
                    if not (0 <= yy < len(grid) and 0 <= xx < len(grid[0])):
                        return True
                    return grid[yy][xx] == ch
                m = (1 if same(x, y - 1) else 0) | (2 if same(x + 1, y) else 0) | (4 if same(x, y + 1) else 0) | (8 if same(x - 1, y) else 0)
                self.ground(name, x, y, m)

    def flush(self):
        for k, c, x, y in sorted(self.objs, key=lambda o: o[0]):
            self.cv.paste(c, x, y)
        self.objs = []
        return self.cv


def sandfill(s, w=W, h=H):
    for y in range(h):
        for x in range(w):
            v = 0 if (x * 7 + y * 13) % 5 else (1 + (x + y) % 3)
            s.ground("SAND", x, y, v)


def street(atlas, place):
    s = Scene(atlas, place)
    sandfill(s)
    g = ["." * 20 for _ in range(12)]
    pv = [list(r) for r in g]
    for y in range(12):
        for x in range(20):
            if 7 <= y <= 11 and not (y == 7 and (x < 2 or x > 17)):
                pv[y][x] = "P"
    for x in range(8, 12):
        for y in range(4, 8):
            pv[y][x] = "P"
    pv = ["".join(r) for r in pv]
    s.auto("PAVE_A", pv, "P")
    # building A (5 wide): roof, wall, door, windows, awning, sign
    def house(bx, by, rname, awn, sign, dpos=2, apos=1):
        for i, p in enumerate((0, 1, 1, 1, 2)):
            s.ground(rname, bx + i, by, p, 0)
            s.ground(rname, bx + i, by + 1, p, 1)
            s.ground("WALL", bx + i, by + 2, p, 0)
            s.ground("WALL", bx + i, by + 3, p, 1)
        for wx in (1, 2, 3):
            if wx != dpos:
                s.ground("WIN", bx + wx, by + 2)
        s.cv.paste(s.t("DOOR", 0, 0, 1, 2), (bx + dpos) * 16, (by + 2) * 16)
        if awn:
            for i, p in enumerate((0, 1, 2)):
                s.cv.paste(s.t(awn, p, 0), (bx + apos + i) * 16, (by + 3) * 16 - 4)
        s.cv.paste(s.t(sign), (bx) * 16 + 4, (by + 2) * 16 + 10) if False else None
        s.cv.paste(s.t(sign), (bx) * 16 + 8, (by + 3) * 16 - 12)
    house(1, 2, "ROOF", None, "SIGN_INN")
    s.cv.paste(s.t("BANNER", 0, 0, 1, 2), 0 * 16 + 0, 4 * 16 - 8)
    house(12, 2, "ROOF2", "AWN2", "SIGN_SHOP", dpos=3, apos=0)
    s.cv.paste(s.t("DOME", 0, 0, 4, 3), 12 * 16 + 8, 1 * 16 - 8 + 0)
    s.obj("LANTERN_L", 7, 5, 0, 0, 1, 2)
    s.obj("LANTERN", 11, 5, 0, 0, 1, 2)
    s.block("FOUNT", 8, 8, 3, 3)
    s.block("STALL", 2, 8, 3, 2)
    s.block("STALL2", 14, 8, 3, 2)
    s.block("PALM", 5, 4, 3, 3, sort=7.5)
    s.block("PALM", 17, 3, 3, 3, sort=6.5)
    for n, x, y in (("POT", 6, 7), ("BARREL", 7, 7), ("CRATE", 12, 7), ("SACK", 13, 7)):
        s.obj(n, x, y)
    s.block("FENCE", 0, 11, 3, 1)
    s.block("WELL", 17, 9, 2, 2)
    s.block("CAMEL", 5, 10, 2, 2)
    s.block("GLAMP", 8, 0, 3, 4, sort=3.5)
    return s.flush()


def dunes(atlas, place):
    s = Scene(atlas, place)
    sandfill(s)
    # plateau (cliff) top-left, oasis right-bottom
    cl = ["." * 20 for _ in range(12)]
    cl = [list(r) for r in cl]
    for y in range(1, 4):
        for x in range(1, 9):
            cl[y][x] = "C"
    cl = ["".join(r) for r in cl]
    s.auto("CLIFF_A", cl, "C")
    for i, p in enumerate((0, 1, 1, 1, 1, 1, 1, 2)):
        s.ground("CLIFF_F", 1 + i, 4, p, 0)
        s.ground("CLIFF_F", 1 + i, 5, p, 1)
    gr = [list("." * 20) for _ in range(12)]
    for y in range(6, 12):
        for x in range(11, 20):
            gr[y][x] = "G"
    for y in range(8, 11):
        for x in range(13, 17):
            gr[y][x] = "W"
    gg = ["".join(r) for r in gr]
    gset = ["".join("G" if c in "GW" else "." for c in r) for r in gg]
    ww = ["".join("W" if c == "W" else "." for c in r) for r in gg]
    s.auto("GRASS_A", gset, "G")
    for y in range(12):
        for x in range(20):
            if ww[y][x] == "W":
                pass
    # water drawn over the grass
    for y, row in enumerate(ww):
        for x, c in enumerate(row):
            if c == "W":
                def same(xx, yy):
                    return 0 <= yy < 12 and 0 <= xx < 20 and ww[yy][xx] == "W"
                m = (1 if same(x, y - 1) else 0) | (2 if same(x + 1, y) else 0) | (4 if same(x, y + 1) else 0) | (8 if same(x - 1, y) else 0)
                s.ground("WATER_A", x, y, m)
    s.ground("BRIDGE_H", 14, 9, 0) if False else None
    s.obj("BRIDGE_H", 14, 9)
    s.block("PALM", 11, 5, 3, 3)
    s.block("PALM", 17, 5, 3, 3, sort=7)
    s.obj("REEDS", 13, 7); s.obj("REEDS", 16, 7); s.obj("BUSH", 12, 10); s.obj("FLOWER", 17, 11); s.obj("FLOWER", 18, 10)
    s.obj("CACTUS", 2, 7, 0, 0, 1, 2); s.obj("CACTUS", 9, 9, 0, 0, 1, 2)
    s.block("ROCK2", 4, 8, 2, 2); s.obj("ROCK", 7, 7); s.obj("ROCK", 1, 10)
    s.block("BONES", 6, 10, 2, 1); s.obj("COLUMN", 8, 6, 0, 0, 1, 2)
    s.block("RUIN", 10, 0, 3, 3)
    s.obj("CAVE", 15, 3); s.block("TENT", 16, 1, 3, 2)
    s.block("CAMEL", 4, 6, 2, 2, sort=8.9)
    s.obj("BRAZ_L", 18, 4) if False else None
    return s.flush()


def cistern(atlas, place):
    s = Scene(atlas, place)
    for y in range(12):
        for x in range(20):
            s.ground("VOID", x, y)
    fl = [list("#" * 20) for _ in range(12)]
    # room: wall tops row 1, faces row 2, floor rows 3-10
    wall = [["#"] * 20 for _ in range(12)]
    room = ["...................." if False else "#" * 20 for _ in range(12)]
    for y in range(1, 12):
        for x in range(1, 19):
            wall[y][x] = "."
    for y in range(1, 3):
        for x in range(1, 19):
            wall[y][x] = "#"
    for y in range(6, 8):
        for x in range(5, 7):
            pass
    wl = ["".join(r) for r in wall]
    for y in range(3, 12):
        for x in range(1, 19):
            s.ground("FLOOR", x, y, (x + y * 3) % 4 if (x * y) % 3 == 0 else 0)
    # wall tops: only where wall
    for y in range(0, 2):
        for x in range(0, 20):
            pass
    wt = ["".join("#" if (y < 2 or x in (0, 19)) else "." for x in range(20)) for y in range(12)]
    wt = [r if i < 2 else ("#" + "." * 18 + "#") for i, r in enumerate(wt)]
    wt[11] = "#" * 20
    # wall tops (mask same neighbours) on rows 0-1 and the side columns
    for y, row in enumerate(wt):
        for x, v in enumerate(row):
            if v != "#":
                continue
            def same(xx, yy):
                if not (0 <= yy < 12 and 0 <= xx < 20):
                    return True
                return wt[yy][xx] == "#"
            m = (1 if same(x, y - 1) else 0) | (2 if same(x + 1, y) else 0) | (4 if same(x, y + 1) else 0) | (8 if same(x - 1, y) else 0)
            if y == 1 or y == 0 or x in (0, 19) or y == 11:
                s.ground("DWALL_A", x, y, m)
    for x in range(1, 19):
        s.ground("DWALL_F", x, 2, {7: 3, 3: 2, 13: 1}.get(x, 0))
    s.obj("TORCH", 4, 2, 0, 0, 1, 1); s.obj("TORCH", 14, 2, 1, 0, 1, 1)
    s.obj("GATE", 9, 1, 0, 0, 1, 2) if False else None
    s.cv.paste(s.t("GATE", 0, 0, 1, 2), 9 * 16, 1 * 16)
    s.cv.paste(s.t("GATEO", 0, 0, 1, 2), 11 * 16, 1 * 16)
    # dark water pool
    pool = ["." * 20 for _ in range(12)]
    pool = [list(r) for r in pool]
    for y in range(6, 10):
        for x in range(12, 18):
            pool[y][x] = "D"
    pool = ["".join(r) for r in pool]
    s.auto("DWATER_A", pool, "D")
    s.block("RUNE", 5, 5, 3, 3)
    s.obj("PLATE", 3, 4); s.obj("PLATED", 3, 6)
    s.obj("PILLAR", 2, 8, 0, 0, 1, 2); s.obj("PILLAR", 9, 8, 0, 0, 1, 2)
    s.obj("BRAZ_L", 8, 4, 0, 0, 1, 1); s.obj("BRAZ", 10, 4)
    s.obj("CHEST", 16, 4); s.obj("CHESTO", 17, 4)
    s.obj("STAIRS_D", 1, 3) if False else None
    s.ground("STAIRS_D", 1, 10); s.ground("STAIRS_U", 18, 3)
    s.block("SARC", 13, 10, 2, 1)
    s.obj("CRACK", 8, 8); s.obj("RUBBLE", 11, 8); s.obj("SAVE", 6, 9, 0, 0, 1, 1)
    return s.flush()


def make(atlas, place):
    scenes = [street(atlas, place), dunes(atlas, place), cistern(atlas, place)]
    out = Image.new("RGBA", (W * 16, H * 16 * 3 + 8), (255, 0, 255, 255))
    for i, sc in enumerate(scenes):
        out.alpha_composite(sc.im, (0, i * (H * 16 + 4)))
        sc.im.resize((sc.w * 48, sc.h * 48), 0).save(f"/tmp/qasira-art/mock_{i}.png")
    out.resize((out.width * 2, out.height * 2), 0).save("/tmp/qasira-art/mockup.png")
