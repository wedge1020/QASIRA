#!/usr/bin/env python3
"""Embers of Qasira: builds gfx/actors.png, gfx/ui.png and src/SpriteIndex.cs (+ contact sheets in /tmp/claude-art).

Atlases are drawn at 1x and saved 2x (nearest). SpriteIndex.cs holds SCREEN pixels (already doubled).
Run:  python3 art/make_sprites.py
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from PIL import Image
from pixlib import Cv
import people_specs
import enemies_small
import enemies_big
import boss
import ui_fx
import ui_items
import ui_portraits
import logo

ROOT = os.path.dirname(HERE)
SHEETS = "/tmp/claude-art"
os.makedirs(SHEETS, exist_ok=True)
os.makedirs(os.path.join(ROOT, "gfx"), exist_ok=True)
os.makedirs(os.path.join(ROOT, "src"), exist_ok=True)

IDX = []          # (name, value, comment)


def const(name, value):
    IDX.append((name, int(value)))


def put(atlas, cv, x, y):
    atlas.im.alpha_composite(cv.im, (x, y)) if False else atlas.im.paste(cv.im, (x, y), cv.im)


# ============================================================================ actors atlas
def build_actors():
    A = Cv(512, 512)
    PX, PY, PW, PH = 0, 0, 16, 24
    SX, SY, SW, SH = 320, 0, 24, 24
    BX, BY, BW, BH = 320, 168, 40, 40
    OX, OY, OW, OH = 0, 264, 80, 80
    const("ACTORS_W", 1024); const("ACTORS_H", 1024)
    const("PEOPLE_X", PX * 2); const("PEOPLE_Y", PY * 2); const("PEOPLE_W", PW * 2); const("PEOPLE_H", PH * 2)
    const("PEOPLE_CELLS", 20)
    for k, n in enumerate(["DOWN", "DOWN_A", "DOWN_B", "UP", "UP_A", "UP_B", "LEFT", "LEFT_A", "LEFT_B", "RIGHT", "RIGHT_A", "RIGHT_B",
                           "ATK_DOWN", "ATK_UP", "ATK_LEFT", "ATK_RIGHT", "CAST", "HURT", "KO", "CHEER"]):
        const("PC_" + n, k)
    for r, name in enumerate(people_specs.ORDER):
        const("P_" + name, r)
        const(name + "_X", PX * 2)
        const(name + "_Y", (PY + r * PH) * 2)
        for c, cell in enumerate(people_specs.person_row(name)):
            put(A, cell, PX + c * PW, PY + r * PH)
    const("SMALL_X", SX * 2); const("SMALL_Y", SY * 2); const("SMALL_W", SW * 2); const("SMALL_H", SH * 2); const("SMALL_CELLS", 6)
    for k, n in enumerate(["A", "B", "ATK", "HURT", "RA", "RB"]):
        const("SC_" + n, k)
    for r, name in enumerate(enemies_small.SMALL_ORDER):
        const("E_" + name, r)
        const(name + "_X", SX * 2); const(name + "_Y", (SY + r * SH) * 2)
        for c, cell in enumerate(enemies_small.small_row(name)):
            put(A, cell, SX + c * SW, SY + r * SH)
    const("BIG_X", BX * 2); const("BIG_Y", BY * 2); const("BIG_W", BW * 2); const("BIG_H", BH * 2); const("BIG_CELLS", 4)
    for k, n in enumerate(["IDLE_A", "IDLE_B", "ATK", "HURT"]):
        const("BC_" + n, k)
    for r, name in enumerate(enemies_big.BIG_ORDER):
        const("B_" + name, r)
        const(name + "_X", BX * 2); const(name + "_Y", (BY + r * BH) * 2)
        for c, cell in enumerate(enemies_big.big_row(name)):
            put(A, cell, BX + c * BW, BY + r * BH)
    const("BOSS_X", OX * 2); const("BOSS_Y", OY * 2); const("BOSS_W", OW * 2); const("BOSS_H", OH * 2); const("BOSS_CELLS", 4)
    const("SHADE_X", OX * 2); const("SHADE_Y", OY * 2)
    for c, cell in enumerate(boss.boss()):
        put(A, cell, OX + c * OW, OY)
    return A


# ============================================================================ ui atlas
def build_ui():
    U = Cv(256, 256)
    const("UI_W", 512); const("UI_H", 512)
    # portraits
    const("PORT_X", 0); const("PORT_Y", 0); const("PORT_W", 96); const("PORT_H", 96)
    for i, (name, fn) in enumerate(ui_portraits.PORTRAITS):
        x, y = (i % 4) * 48, (i // 4) * 48
        put(U, fn(), x, y)
        const("PORT_" + name + "_X", x * 2); const("PORT_" + name + "_Y", y * 2)
    # logo
    L = logo.logo()
    put(U, L, 0, 96)
    const("LOGO_X", 0); const("LOGO_Y", 96 * 2); const("LOGO_W", 192 * 2); const("LOGO_H", 48 * 2)
    # fx
    fxpos = {"SLASH": (0, 144), "BOLT": (72, 144), "GUARDFX": (120, 144), "FIRE": (0, 168), "ICE": (96, 168),
             "SPARK": (0, 192), "HEAL": (96, 192), "SMOKE": (0, 216)}
    const("FX_W", 48); const("FX_H", 48)
    for name, (x, y) in fxpos.items():
        frames = ui_fx.FX[name]
        for k, f in enumerate(frames):
            put(U, f, x + k * 24, y)
        const(name + "_X", x * 2); const(name + "_Y", y * 2); const(name + "_W", 48); const(name + "_H", 48)
        const(name + "_N", len(frames))
    # furniture
    def item(name, cv, x, y, n=1, wpx=None, hpx=None):
        put(U, cv, x, y)
        const(name + "_X", x * 2); const(name + "_Y", y * 2)
        const(name + "_W", (wpx or cv.w) * 2); const(name + "_H", (hpx or cv.h) * 2)
        if n > 1:
            const(name + "_N", n)
    item("WINDOW", ui_items.window(), 192, 0)
    const("WINDOW_CORNER", 16)
    item("HAND", ui_items.hand(), 216, 0)
    item("ARROW", ui_items.arrow(), 232, 0)
    item("HEART", ui_items.heart(), 248, 0)
    item("BIGSHADOW", ui_items.soft_shadow(40, 16), 192, 24)
    item("SHADOW", ui_items.soft_shadow(16, 8), 232, 24)
    item("ORB", ui_items.orb(), 248, 24)
    c0, c1 = ui_items.coin(0), ui_items.coin(1)
    put(U, c0, 192, 40); put(U, c1, 200, 40)
    const("COIN_X", 192 * 2); const("COIN_Y", 40 * 2); const("COIN_W", 16); const("COIN_H", 16); const("COIN_N", 2)
    item("WHITE", ui_items.white(), 208, 40)
    const("ICON_W", 16); const("ICON_H", 16)
    for k, name in enumerate(ui_items.ICONS):
        put(U, ui_items.icon(name), 192 + k * 8, 48)
        const("ICON_" + name + "_X", (192 + k * 8) * 2); const("ICON_" + name + "_Y", 48 * 2)
    for k, name in enumerate(["EXCL", "QUES", "HEART", "DOTS"]):
        put(U, ui_items.balloon(name), 192 + k * 16, 56)
        const("EMO_" + name + "_X", (192 + k * 16) * 2); const("EMO_" + name + "_Y", 56 * 2)
        const("EMO_" + name + "_W", 32); const("EMO_" + name + "_H", 32)
    for k in range(2):
        put(U, ui_items.ember(k), 192 + k * 16, 72)
    const("EMBER_X", 192 * 2); const("EMBER_Y", 72 * 2); const("EMBER_W", 32); const("EMBER_H", 32); const("EMBER_N", 2)
    return U


def save2x(cv, path):
    cv.im.resize((cv.w * 2, cv.h * 2), Image.NEAREST).save(path)


def write_cs(path):
    lines = ["// Generated by art/make_sprites.py -- do not edit by hand. Values are SCREEN pixels (atlas drawn at 1x, saved 2x).",
             "namespace Qasira", "{", "    public static class S", "    {"]
    seen = set()
    for name, v in IDX:
        if name in seen:
            raise SystemExit("duplicate constant " + name)
        seen.add(name)
        lines.append("        public const int %s = %d;" % (name, v))
    lines += ["    }", "}", ""]
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines))


# ============================================================================ contact sheets
def sheets(A, U):
    bg = (222, 176, 118, 255)
    # actors, people crop at 4x
    def crop(atlas, box, scale, name, background=bg):
        c = atlas.im.crop(box)
        out = Image.new("RGBA", c.size, background)
        out.alpha_composite(c)
        out.resize((c.size[0] * scale, c.size[1] * scale), Image.NEAREST).save(os.path.join(SHEETS, name))
    crop(A, (0, 0, 320, 264), 4, "sheet_people.png")
    crop(A, (320, 0, 512, 290), 4, "sheet_enemies.png")
    crop(A, (0, 264, 320, 344), 3, "sheet_boss.png")
    crop(U, (0, 0, 256, 144), 4, "sheet_ui_a.png", (60, 60, 70, 255))
    crop(U, (0, 144, 256, 256), 4, "sheet_ui_b.png", (60, 60, 70, 255))
    # mock-up scene
    W, H, S = 240, 120, 4
    scene = Image.new("RGBA", (W, H), bg)
    sandy = Image.new("RGBA", (W, H), (222, 176, 118, 255))
    for y in range(0, H, 2):
        for x in range(0, W):
            if (x * 7 + y * 13) % 29 == 0:
                scene.putpixel((x, y), (206, 160, 106, 255))
    def cell(atlas, x, y, w, h):
        return atlas.im.crop((x, y, x + w, y + h))
    def shadow(x, y, big=False):
        s = cell(U, 192, 24, 40, 16) if big else cell(U, 232, 24, 16, 8)
        scene.alpha_composite(s, (x, y))
    # party: Rafi, Noor, Tik facing right (cell 9 = RIGHT stand), feet y=base
    party = [("RAFI", 0, 70, 78), ("NOOR", 1, 48, 96), ("TIK", 2, 28, 76)]
    for name, row, x, fy in party:
        shadow(x - 0, fy - 4)
        scene.alpha_composite(cell(A, 9 * 16, row * 24, 16, 24), (x, fy - 23))
    # enemies facing left
    shadow(142, 82, True)
    scene.alpha_composite(cell(A, 320 + 0, 264 - 264 + 168 + 0, 40, 40), (146, 50))      # BANDIT idle
    shadow(190, 100)
    scene.alpha_composite(cell(A, 320 + 24 * 2, 4 * 24, 24, 24), (188, 82))              # JACKAL attack/windup
    # HUD bits
    scene.alpha_composite(cell(U, 192, 0, 24, 24), (4, 4))
    scene.alpha_composite(cell(U, 216, 0, 16, 16), (30, 8))
    scene.alpha_composite(cell(U, 0, 0, 48, 48), (180, 4))
    scene.alpha_composite(cell(U, 0, 144, 24, 24), (122, 62))
    scene.alpha_composite(cell(U, 96, 192, 24, 24), (64, 40))
    scene.alpha_composite(cell(U, 192, 56, 16, 16), (74, 52))
    scene.resize((W * S, H * S), Image.NEAREST).save(os.path.join(SHEETS, "mockup.png"))
    # logo on dark
    lg = Image.new("RGBA", (192, 48), (28, 22, 60, 255))
    lg.alpha_composite(cell(U, 0, 96, 192, 48))
    lg.resize((192 * 4, 48 * 4), Image.NEAREST).save(os.path.join(SHEETS, "sheet_logo.png"))


def main():
    A = build_actors()
    U = build_ui()
    save2x(A, os.path.join(ROOT, "gfx", "actors.png"))
    save2x(U, os.path.join(ROOT, "gfx", "ui.png"))
    write_cs(os.path.join(ROOT, "src", "SpriteIndex.cs"))
    sheets(A, U)
    print("ok: %d constants" % len(IDX))


if __name__ == "__main__":
    main()
