#!/usr/bin/env python3
"""makemap.py SHOTS OUT -- puts gfx/map.png together: an empty sheet, the land drawn on it, and the marks.

SHOTS is a folder with the screens that src/Atlas.cs draws of every open map (tools/makemap.sh takes them):
16 pixels a tile, 40 by 22 tiles a screen. Here each tile becomes 2 by 2 pixels of a drawing on parchment.
The marks (20 by 20 each, below) are stand-ins until the author draws his own; see MARKS. Marks that are in the
picture already stay as they are: only the land is drawn again."""
import os, random, re, sys
from PIL import Image, ImageFilter

W, H, TILE = 480, 220, 2                    # the sheet: 240 by 110 tiles
here = os.path.dirname(os.path.abspath(__file__))

PAL = {".": None, "k": (52, 34, 40), "w": (255, 246, 220), "g": (240, 184, 72), "o": (206, 120, 48), "r": (196, 60, 62),
       "b": (92, 122, 168), "t": (58, 148, 142), "d": (104, 74, 62), "s": (150, 140, 146), "l": (206, 198, 196), "n": (72, 126, 76), "N": (112, 170, 92), "f": (214, 160, 116)}
# 10 by 10 art pixels, doubled
MARKS = [
    # town: a dome
    ["....kk....", "...kggk...", "..kttttk..", ".kttttttk.", ".kttttttk.", ".kggggggk.", ".kwwkkwwk.", ".kwwkkwwk.", ".kkkkkkkk.", ".........."],
    # a way in: an arch
    ["..........", "..kkkkkk..", ".kllllllk.", ".klkkkkslk", ".klkkkkslk", ".klkkkkslk", ".klkkkkslk", ".klkkkkslk", ".kkkkkkkkk", ".........."],
    # a camp: a tent
    ["....kk....", "....kr....", "...krrk...", "...krrk...", "..krrrrk..", "..krkkrk..", ".krrkkrrk.", ".krrkkrrk.", ".kkkkkkkk.", ".........."],
    # a graveyard: a stone
    ["..........", "...kkkk...", "..kllllk..", ".klkkkklk.", ".kllllslk.", ".klkkkslk.", ".kllllslk.", ".kllllslk.", ".kkkkkkkk.", ".........."],
    # a forge: a hammer
    ["..........", ".kkkkkkk..", ".kllllsk..", ".kllllsk..", ".kkkddkk..", "...kddk...", "...kddk...", "...kddk...", "...kkkk...", ".........."],
    # a wood: a tree
    ["...kkkk...", "..kNNnnk..", ".kNNnnnnk.", ".kNnnnnnk.", ".knnnnnnk.", "..kknnkk..", "...kddk...", "...kddk...", "...kkkk...", ".........."],
    # where the story goes: a star
    ["....kk....", "...kwgk...", "kkkkwgkkkk", "kwwwggggok", ".kwggggok.", "..kggggk..", ".kggkkgok.", ".kgkk.kok.", ".kkk...kk.", ".........."],
    # not seen yet: a question mark
    ["..kkkkkk..", ".kwwwwwwk.", ".kwkkkwwk.", ".kkk.kwwk.", "...kkwwk..", "...kwwk...", "...kkkk...", "...kwwk...", "...kwwk...", "...kkkk..."],
    # the party: Rafi's head
    ["..kkkkkk..", ".kkkkkkkk.", ".krrrrrrkr", ".kkkkfkkkr", ".kfkffkfk.", ".kffffffk.", "..kffffk..", "...kkkk...", "..........", ".........."],
    # an errand: a small coin
    ["..........", "...kkkk...", "..kggggk..", ".kgwggook.", ".kgwggook.", ".kggggook.", "..kgoook..", "...kkkk...", "..........", ".........."],
]


def atlas():
    """The maps' names, places and sizes, from src/Atlas.cs."""
    src = open(os.path.join(here, "..", "src", "Atlas.cs"), encoding="utf-8").read()
    names = re.search(r"string\[\] Maps = \{([^}]*)\}", src).group(1).replace('"', "").replace(" ", "").split(",")
    nums = lambda key: [int(v) for v in re.search(r"\b%s = \{([^}]*)\}" % key, src).group(1).split(",")]
    return list(zip(names, nums("X"), nums("Y"), nums("MW"), nums("MH")))


def parchment():
    rnd = random.Random(5)
    im = Image.new("RGB", (W // 2, H // 2))
    noise = Image.new("L", (W // 16 + 2, H // 16 + 2))
    noise.putdata([rnd.randint(0, 255) for _ in range(noise.width * noise.height)])
    noise = noise.resize(im.size, Image.BICUBIC)
    for y in range(im.height):
        for x in range(im.width):
            edge = min(x, y, im.width - 1 - x, im.height - 1 - y)
            v = noise.getpixel((x, y)) / 255 * 10 - 5 + rnd.randint(-2, 2) - max(0, 8 - edge) * 5
            v = int(v / 4) * 4
            im.putpixel((x, y), (int(196 + v), int(166 + v), int(124 + v)))
    return im.resize((W, H), Image.NEAREST)


def land(shots, sheet):
    out, at = sheet.copy(), 0
    for name, x, y, w, h in atlas():
        big = Image.new("RGB", (w * 16, h * 16))
        for py in range((h + 21) // 22):
            for px in range((w + 39) // 40):
                big.paste(Image.open(os.path.join(shots, "%02d.png" % at)).convert("RGB").crop((0, 0, 640, 352)), (px * 640, py * 352))
                at += 1
        small = big.resize((w * TILE, h * TILE), Image.BOX)
        # an ink drawing on the same parchment: the map's light and shade, and some of its colour
        paper = sheet.crop((x * TILE, y * TILE, (x + w) * TILE, (y + h) * TILE))
        p, q = small.load(), paper.load()
        for j in range(small.height):
            for i in range(small.width):
                r, g, b = p[i, j]
                k = (r * 3 + g * 5 + b * 2) / 10 / 190
                k = min(1.12, 0.34 + 0.72 * k)
                base = q[i, j]
                p[i, j] = tuple(int(min(255, (0.50 * v * 1.0 + 0.50 * c * 1.05) * (0.45 + 0.6 * k))) for v, c in zip((r, g, b), base))
        out.paste(small, (x * TILE, y * TILE))
    return out


def main():
    shots, path = sys.argv[1], sys.argv[2]
    sheet = parchment()
    im = Image.new("RGBA", (512, 440), (0, 0, 0, 0))
    im.paste(sheet, (0, 0))
    im.paste(land(shots, sheet), (0, H))
    old = Image.open(path).convert("RGBA") if os.path.exists(path) else None
    if old is not None and old.size == im.size:
        im.paste(old.crop((W, 0, W + 32, H * 2)), (W, 0))
        im.save(path)
        print("wrote " + path + " (the land; the marks as they were)")
        return
    for n, rows in enumerate(MARKS):
        for y, row in enumerate(rows):
            assert len(row) == 10, (n, row)
            for x, c in enumerate(row):
                if PAL[c]:
                    im.paste(PAL[c] + (255,), (W + x * 2, n * 20 + y * 2, W + x * 2 + 2, n * 20 + y * 2 + 2))
    im.save(path)
    print("wrote " + path)


if __name__ == "__main__":
    main()
