#!/usr/bin/env python3
"""Embers of Qasira: builds gfx/actors2.png (second sprite atlas) and src/SpriteIndex2.cs (class S2).

Atlas drawn at 1x (512x512), saved 2x (1024x1024). All constants are SCREEN pixels (already doubled).
Cells are packed edge to edge, left to right, rows top to bottom.
Run:  python3 art/make_sprites2.py      (contact sheets go to /tmp/qasira-art2)
"""
import os
import sys

HERE = os.path.dirname(os.path.abspath(__file__))
sys.path.insert(0, HERE)
from PIL import Image
from pixlib import Cv
import enemies_big
import new_people
import new_foes
import new_bosses
import new_portraits
import new_items

ROOT = os.path.dirname(HERE)
SHEETS = "/tmp/qasira-art2"
os.makedirs(SHEETS, exist_ok=True)
os.makedirs(os.path.join(ROOT, "gfx"), exist_ok=True)
os.makedirs(os.path.join(ROOT, "src"), exist_ok=True)

IDX = []


def const(name, value):
    IDX.append((name, int(value)))


def put(atlas, cv, x, y):
    atlas.im.paste(cv.im, (x, y))          # cells never overlap; keeps exact RGBA incl. translucency


def build():
    A = Cv(512, 512)
    const("ATLAS_W", 1024); const("ATLAS_H", 1024)

    # ---- PEOPLE: 20 x 4 cells of 16x24
    X, Y, W, H = 0, 0, 16, 24
    const("PEOPLE_X", X * 2); const("PEOPLE_Y", Y * 2); const("PEOPLE_W", W * 2); const("PEOPLE_H", H * 2)
    const("PEOPLE_COLS", 20); const("PEOPLE_ROWS", len(new_people.ORDER)); const("PEOPLE_CELLS", 20)
    for k, n in enumerate(["DOWN", "DOWN_A", "DOWN_B", "UP", "UP_A", "UP_B", "LEFT", "LEFT_A", "LEFT_B", "RIGHT", "RIGHT_A", "RIGHT_B",
                           "ATK_DOWN", "ATK_UP", "ATK_LEFT", "ATK_RIGHT", "CAST", "HURT", "KO", "CHEER"]):
        const("PC_" + n, k)
    for r, name in enumerate(new_people.ORDER):
        const("P_" + name, r)
        for c, cell in enumerate(new_people.person_row(name)):
            put(A, cell, X + c * W, Y + r * H)
    people_end = Y + len(new_people.ORDER) * H

    # ---- SMALL: 6 x 5 cells of 24x24
    X, Y, W, H = 320, 0, 24, 24
    const("SMALL_X", X * 2); const("SMALL_Y", Y * 2); const("SMALL_W", W * 2); const("SMALL_H", H * 2)
    const("SMALL_COLS", 6); const("SMALL_ROWS", len(new_foes.SMALL_ORDER)); const("SMALL_CELLS", 6)
    for k, n in enumerate(["A", "B", "ATK", "HURT", "RA", "RB"]):
        const("SC_" + n, k)
    for r, name in enumerate(new_foes.SMALL_ORDER):
        const("E_" + name, r)
        for c, cell in enumerate(new_foes.small_row(name)):
            put(A, cell, X + c * W, Y + r * H)

    # ---- BIG: 4 x 2 cells of 40x40
    X, Y, W, H = 0, 96, 40, 40
    const("BIG_X", X * 2); const("BIG_Y", Y * 2); const("BIG_W", W * 2); const("BIG_H", H * 2)
    const("BIG_COLS", 4); const("BIG_ROWS", len(new_foes.BIG_ORDER)); const("BIG_CELLS", 4)
    for k, n in enumerate(["IDLE_A", "IDLE_B", "ATK", "HURT"]):
        const("BC_" + n, k)
    for r, name in enumerate(new_foes.BIG_ORDER):
        const("B_" + name, r)
        for c, cell in enumerate(new_foes.big_row(name)):
            put(A, cell, X + c * W, Y + r * H)

    # ---- BEATEN: Zahir after his battle, 2 x 1 cells of 40x40
    X, Y, W, H = 160, 96, 40, 40
    const("BEATEN_X", X * 2); const("BEATEN_Y", Y * 2)
    for c, f in enumerate("sz"):
        put(A, enemies_big.bandit_frame(f), X + c * W, Y)

    # ---- BOSS: 4 x 3 cells of 80x80
    X, Y, W, H = 0, 176, 80, 80
    const("BOSS_X", X * 2); const("BOSS_Y", Y * 2); const("BOSS_W", W * 2); const("BOSS_H", H * 2)
    const("BOSS_COLS", 4); const("BOSS_ROWS", 3); const("BOSS_CELLS", 4)
    for k, n in enumerate(["IDLE_A", "IDLE_B", "ATK", "HURT"]):
        const("OC_" + n, k)
    for r, (name, fn) in enumerate([("ORRERY", new_bosses.orrery), ("SERPENT", new_bosses.serpent), ("SUNKING", new_bosses.sunking)]):
        const("O_" + name, r)
        for c, cell in enumerate(fn()):
            put(A, cell, X + c * W, Y + r * H)

    # ---- PORT: 4 x 1 portraits of 48x48 (night backdrop, opaque)
    X, Y, W, H = 320, 128, 48, 48
    const("PORT_X", X * 2); const("PORT_Y", Y * 2); const("PORT_W", W * 2); const("PORT_H", H * 2)
    const("PORT_COLS", 4); const("PORT_ROWS", 1)
    for i, (name, fn) in enumerate(new_portraits.PORTRAITS):
        const("PORT_" + name, i)
        put(A, fn(), X + i * W, Y)

    # ---- TOOL: 12 x 1 icons of 16x16
    X, Y, W, H = 320, 184, 16, 16
    const("TOOL_X", X * 2); const("TOOL_Y", Y * 2); const("TOOL_W", W * 2); const("TOOL_H", H * 2)
    const("TOOL_COLS", 12); const("TOOL_ROWS", 1)
    for i, (name, fn) in enumerate(new_items.ITEMS):
        const("TOOL_" + name, i)
        put(A, fn(), X + i * W, Y)

    # ---- ICON: 8 x 1 bag icons of 8x8
    X, Y, W, H = 320, 204, 8, 8
    const("ICON_X", X * 2); const("ICON_Y", Y * 2); const("ICON_W", W * 2); const("ICON_H", H * 2)
    const("ICON_COLS", 8); const("ICON_ROWS", 1)
    for i, name in enumerate(new_items.ICONS):
        const("ICON_" + name, i)
        put(A, new_items.icon(name), X + i * W, Y)

    # ---- BTN: 2 cells (normal, pressed) of 16x16
    X, Y, W, H = 320, 216, 16, 16
    const("BTN_X", X * 2); const("BTN_Y", Y * 2); const("BTN_W", W * 2); const("BTN_H", H * 2)
    const("BTN_COLS", 2); const("BTN_ROWS", 1); const("BTN_UP", 0); const("BTN_DOWN", 1)
    put(A, new_items.button(False), X, Y)
    put(A, new_items.button(True), X + W, Y)
    return A


def write_cs(path):
    lines = ["// Generated by art/make_sprites2.py -- do not edit by hand. Values are SCREEN pixels (atlas drawn at 1x, saved 2x) for gfx/actors2.png.",
             "// Blocks: cells are packed edge to edge, left to right, rows top to bottom; cell k of a block is at (X + (k % COLS) * W, Y + (k / COLS) * H).",
             "namespace Qasira", "{", "    public static class S2", "    {"]
    seen = set()
    for name, v in IDX:
        if name in seen:
            raise SystemExit("duplicate constant " + name)
        seen.add(name)
        lines.append("        public const int %s = %d;" % (name, v))
    lines += ["    }", "}", ""]
    with open(path, "w", encoding="utf-8", newline="\n") as f:
        f.write("\n".join(lines))


def sheets(A):
    def crop(box, scale, name, bgc):
        c = A.im.crop(box)
        out = Image.new("RGBA", c.size, bgc)
        out.alpha_composite(c)
        out.resize((c.size[0] * scale, c.size[1] * scale), Image.NEAREST).save(os.path.join(SHEETS, name))
    for tag, bgc in (("blue", (100, 90, 170, 255)), ("sand", (222, 176, 118, 255))):
        crop((0, 0, 320, 96), 4, "people_%s.png" % tag, bgc)
        crop((320, 0, 464, 120), 6, "small_%s.png" % tag, bgc)
        crop((0, 96, 160, 176), 6, "big_%s.png" % tag, bgc)
        for r, n in enumerate(["orrery", "serpent", "sunking"]):
            crop((0, 176 + r * 80, 320, 256 + r * 80), 5, "boss_%s_%s.png" % (n, tag), bgc)
        crop((320, 128, 512, 232), 6, "ui_%s.png" % tag, bgc)
    crop((0, 0, 512, 512), 2, "atlas_blue.png", (100, 90, 170, 255))


def main():
    A = build()
    A.im.resize((1024, 1024), Image.NEAREST).save(os.path.join(ROOT, "gfx", "actors2.png"))
    write_cs(os.path.join(ROOT, "src", "SpriteIndex2.cs"))
    sheets(A)
    print("ok: %d constants" % len(IDX))


if __name__ == "__main__":
    main()
