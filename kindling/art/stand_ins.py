#!/usr/bin/env python3
"""stand_ins.py -- makes the prequel's stand-in pictures out of QASIRA's, by changing colours and cutting pieces.
    python3 art/stand_ins.py QASIRA/gfx OUT
Writes cast.png (the people of nine hundred years ago), ui.png (the logo), title.png and prologue.png into OUT.
Nothing here is run by make, and it refuses to write into gfx/ over a picture that is there: once a picture in gfx/
has been drawn by hand it is safe. OUT is obj/art by default; copy what you want from there."""
import os, sys
from PIL import Image, ImageDraw, ImageFont

SRC = sys.argv[1] if len(sys.argv) > 1 else "../embers/gfx"
OUT = sys.argv[2] if len(sys.argv) > 2 else "obj/art"
os.makedirs(OUT, exist_ok=True)

def hexc(s): return tuple(int(s[i:i + 2], 16) for i in (0, 2, 4))
def load(n): return Image.open(os.path.join(SRC, n)).convert("RGBA")
def save(im, n):
    p = os.path.join(OUT, n)
    if os.path.abspath(OUT).endswith("/gfx") and os.path.exists(p): sys.exit("%s is there already: not drawn over" % p)
    im.save(p); print("wrote", p)

def swap(im, table):
    t = {hexc(a): hexc(b) for a, b in table.items()}
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, b, a = px[x, y]
            if a: px[x, y] = t.get((r, g, b), (r, g, b)) + (255,)
            else: px[x, y] = (0, 0, 0, 0)
    return im

a, b, u = load("actors.png"), load("actors2.png"), load("ui.png")
row = lambda im, y: im.crop((0, y, 640, y + 48))

SAMIRA = {"5a8bb5": "7a4030", "253956": "3c1c26", "346b89": "b8704c", "8dc8e2": "e8a878", "9c775d": "c85a3c", "645056": "84303c", "caa987": "f4c874"}
YUNUS = {"754832": "54342c", "392626": "2c1a20", "b87847": "c07c4c", "e2a33e": "4c9c74", "ffe8bf": "ffe8bf"}
DALILA = {"dfab3e": "c4502c", "a66d24": "7c2c24", "fff0cd": "b88454", "36604a": "3c4874", "7b9f62": "6078ac", "9b665b": "74483c", "4a2d24": "3a2028"}
OMAR = {"f3b939": "5c9ca4", "ffe98e": "a8dcd8", "a63a47": "7c6c4c", "752637": "54442c", "e16d61": "a8946c"}
HERALD = {"9199aa": "e8b84c", "575c78": "9c6428", "333245": "4c2434", "d1d7d9": "fff0b4", "c74a4d": "7444a4", "892c42": "442c70"}
ONE = {"f4b632": "6cac94", "cf841c": "447c74", "92531e": "34545c", "432716": "20303c", "23867d": "c07c44", "22565e": "84502c", "ffe99b": "c4f0d4"}
KING = {"fff3d8": "9c5c38", "d9c9b0": "7c4428", "9f99ae": "5c3024", "20848a": "b42c44", "20515e": "74203c", "6bc19b": "f4c04c"}
SAHAR = None                             # row 6 of actors.png, her clothes the colour of the sky (night, below)
ZARA = {"dfab3e": "d8d4d8", "a66d24": "9490a4"}          # an old neighbour, in the innkeeper's shape

cast = Image.new("RGBA", (1024, 512), (0, 0, 0, 0))
for i, (im, y, t) in enumerate(((b, 96, SAMIRA), (a, 384, YUNUS), (a, 192, DALILA), (a, 240, OMAR), (a, 336, HERALD), (a, 96, ONE), (a, 192, ZARA), (a, 144, KING), (a, 288, {}))):
    cast.paste(swap(row(im, y), t), (0, i * 48))

def night(im):
    """purples and reds turn to a deep blue"""
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            q, g, bb, al = px[x, y]
            if al and bb > g + 12 and q > g + 12 and max(q, g, bb) > 50: px[x, y] = (g, (g + bb) // 2, min(255, bb + 40), al)
    return im
def crown(im, w):
    """a gold band on the bald top of each head"""
    px = im.load()
    for c in range(0, im.width, w):
        tops = [y for y in range(im.height) if any(px[x, y][3] and sum(px[x, y][:3]) > 60 and px[x, y][:3] != (22, 27, 58) for x in range(c + w // 4, min(c + w * 3 // 4, im.width)))]
        if not tops: continue
        t, k = tops[0], w // 32 * 2
        for y in range(max(0, t - k), t + k * 2):
            xs = [x for x in range(c, c + w) if px[x, t + k * 2 - 1][3] and sum(px[x, t + k * 2 - 1][:3]) > 60 and px[x, t + k * 2 - 1][:3] != (22, 27, 58)]
            for x in xs:
                if y >= t or (x - xs[0]) // k % 2 == 0: px[x, y] = (244, 192, 76, 255) if y < t + k else (188, 120, 44, 255)
    return im
def kings(im):
    """the same band on his portrait, drawn small and doubled"""
    c = Image.new("RGBA", (48, 48)); d = ImageDraw.Draw(c)
    d.polygon(((13, 10), (13, 1), (18, 5), (23, 0), (24, 0), (29, 5), (34, 1), (34, 10)), fill=(244, 192, 76, 255), outline=(28, 14, 24, 255))
    d.rectangle((14, 8, 33, 9), fill=(188, 120, 44, 255)); d.rectangle((23, 5, 24, 6), fill=(200, 56, 64, 255))
    im.alpha_composite(c.resize((96, 96), 0)); return im
cast.paste(crown(cast.crop((0, 336, 576, 384)), 32), (0, 336))
cast.paste(night(cast.crop((0, 384, 640, 432))), (0, 384))

SAM_P = {"82a4d8": "7a4030", "c3eef1": "f0b488", "274c65": "3c1c26", "85624e": "c85a3c", "5e5e9d": "5c2c2c", "83d2d7": "d48c64", "449db3": "a85c44", "c6a787": "f4c874", "247e91": "4c7c54"}
def hue(im, f):
    px = im.load()
    for y in range(im.height):
        for x in range(im.width):
            r, g, bb, al = px[x, y]
            px[x, y] = f(r, g, bb) + (al,)
    return im
YUN_P = {"361e40": "1c2a44", "514367": "6a4230", "727493": "94603c", "161b3a": "2c1a20", "f26850": "6cb484", "be3343": "3c8460", "7b1c2a": "24504a"}      # brown hair, a green scarf
port = lambda im, x, y: im.crop((x, y, x + 96, y + 96))
faces = [swap(port(b, 832, 256), SAM_P), swap(port(u, 0, 0), YUN_P), port(u, 0, 96), port(u, 96, 96), port(u, 192, 0),
         kings(swap(port(u, 288, 0), {"fff3d8": "9c5c38", "d3c5b7": "7c4428", "9b91ab": "5c3024", "278f92": "b42c44", "205366": "74203c", "161b3a": "3a1c2c"})),
         night(port(u, 192, 96))]
def dal(r, g, bl):
    if r > 200 and g > 150 and bl < 110: return (212, 92, 48)
    if r > 140 and 90 < g < 160 and bl < 60: return (140, 44, 36)
    if g > r and g > bl: return (g * 2 // 3, g * 3 // 4, min(255, g + 40))
    return (r, g, bl)
def oma(r, g, bl):
    if r > 180 and g > 140 and bl < 130: return (bl + 40, g - 20, g)
    if r > 120 and 80 < g < 150 and bl < 70 and g > bl * 2: return (60, 110, 124)
    if r > 100 and g < 80 and bl < 100: return (r * 3 // 4, r * 5 // 8, r * 2 // 5)
    return (r, g, bl)
def one(r, g, bl):
    if r > g > bl and r > 60: return (g * 2 // 3, min(255, g + 10), (g + r) // 3 + 10)
    if g > r and bl > r: return (g, bl * 2 // 3, r + 20)
    return (r, g, bl)
hue(faces[2], dal); hue(faces[3], oma); hue(faces[4], one)
for i, f in enumerate(faces): cast.paste(f, (640 + i % 4 * 96, i // 4 * 96))
# Samira in her bed (the workshop's bed tile, her head on the pillow, asleep), and what stands on Dalila's bench
tiles = load("tiles.png")
bed = tiles.crop((414 % 32 * 32, 414 // 32 * 32, 414 % 32 * 32 + 32, 414 // 32 * 32 + 64))
head = cast.crop((0, 0, 32, 24))
hp = head.load()
for y in range(24):
    for x in range(32):
        if hp[x, y][3] and 12 <= y < 22 and 8 <= x < 24 and sum(hp[x, y][:3]) < 60: hp[x, y] = (hexc("b8704c") if y >= 18 else hexc("e8a878")) + (255,)
bed.alpha_composite(head, (0, 6))
quilt = tiles.crop((414 % 32 * 32, 414 // 32 * 32 + 28, 414 % 32 * 32 + 32, 414 // 32 * 32 + 64))
bed.paste(quilt, (0, 28))
cast.paste(bed, (640, 192))
g = Image.new("RGBA", (24, 12)); d = ImageDraw.Draw(g)
for x, w, h, c in ((1, 4, 7, "58b8b0"), (7, 3, 9, "d88c4c"), (12, 5, 5, "9c78c8"), (19, 4, 8, "6cc48c")):
    d.rectangle((x, 11 - h, x + w - 1, 10), fill=hexc(c) + (255,), outline=(28, 14, 24, 255))
    if w > 3: d.point((x + 1, 11 - h + 2), fill=(255, 255, 255, 255))
cast.paste(g.resize((48, 24), 0), (680, 192))
save(cast, "cast.png")

# the logo, in the place of the old one (S.LOGO: 352 x 96 at 24, 192): drawn small and doubled
FONT = "/usr/share/texmf/fonts/opentype/public/tex-gyre/texgyrebonum-bold.otf"
def words(s, size, top, bottom):
    f = ImageFont.truetype(FONT, size)
    x0, y0, x1, y1 = f.getbbox(s)
    w, h = x1 - x0 + 6, y1 - y0 + 6
    m = Image.new("1", (w, h)); ImageDraw.Draw(m).text((3 - x0, 3 - y0), s, font=f, fill=1)
    im, mp = Image.new("RGBA", (w, h)), m.load(); px = im.load()
    for y in range(h):
        for x in range(w):
            if mp[x, y]:
                k = y * 4 // h / 3
                px[x, y] = tuple(int(p + (q - p) * k) for p, q in zip(top, bottom)) + (255,)
            elif any(0 <= x + i < w and 0 <= y + j < h and mp[x + i, y + j] for i in (-1, 0, 1) for j in (-1, 0, 1, -2)): px[x, y] = (28, 14, 24, 255)
    return im
def logo():
    """QASIRA as the author lettered it for Embers, with this game's words over and under it"""
    import re
    s = open(os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "engine", "SpriteIndex.cs")).read()
    X, Y, W, H = (int(re.search(r"LOGO_%s = (\d+)" % k, s).group(1)) for k in "XYWH")
    old = u.crop((X, Y, X + W, Y + H)).resize((W // 2, H // 2), 0)
    u.paste((0, 0, 0, 0), (X, Y, X + W, Y + H))
    im = Image.new("RGBA", (W // 2, H // 2))
    p = words("KINDLING OF", 13, (255, 232, 160), (226, 130, 66))
    q = words("BEFORE THE LAMP", 8, (255, 236, 176), (236, 176, 104))
    name = old.crop((0, NAME[0], W // 2, NAME[1]))
    top = p.height - 3
    im.alpha_composite(p, ((im.width - p.width) // 2, 0))
    im.alpha_composite(name, (0, top))
    tail = old.crop((36, NAME[1], 52, NAME[1] + 2))         # the tail of the Q, which hangs lower
    im.alpha_composite(tail, (36, top + name.height))
    for x in range(tail.width):                             # and an outline under it (the old one runs into the rule)
        if tail.getpixel((x, 1))[3]:
            im.putpixel((36 + x, top + name.height + 2), (0, 0, 0, 255))
    im.alpha_composite(q, ((im.width - q.width) // 2, im.height - q.height))
    u.alpha_composite(im.resize((W, H), 0), (X, Y))
NAME = (13, 38)                          # the rows of that word in the old logo, at half size
logo()
save(u, "ui.png")

def no_tower(im, x0, x1, y0, y1, frm):
    """the tower between x0 and x1 is not built yet: sky from beside it (the column frm, mirrored)"""
    px = im.load()
    for y in range(y0, y1):
        for x in range(x0, x1): px[x, y] = px[frm - (x - x0), y]
    return im
save(no_tower(load("title.png"), 296, 346, 112, 200, 294), "title.png")
st = load("story.png")
pro = Image.new("RGBA", (960, 360))
pro.paste(st.crop((0, 0, 320, 180)), (0, 0))                                                    # every house its own flame
pro.paste(st.crop((160, 85, 320, 175)).resize((320, 180), 0), (320, 0))                          # nearer, by the fire
pro.paste(st.crop((0, 180, 320, 360)), (640, 0))                                                # a lampwright's hand
pro.paste(no_tower(st.crop((320, 180, 640, 360)), 147, 175, 45, 110, 145), (0, 180))             # the King's house, and no tower
save(pro, "prologue.png")
