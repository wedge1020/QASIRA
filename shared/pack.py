#!/usr/bin/env python3
"""pack.py GAME.xml OUT.v32 DIR... -- makes the cartridge without the stock tools.

GAME.xml is the ROM definition v32csharp writes (--rom-xml); its .vbin is beside it. For each
NAME.vtex and NAME.vsnd in it, NAME.png or NAME.wav is looked for in the DIRs and converted. Needs
Python 3 only (Pillow when it is there makes the PNGs faster). `make packrom` uses the real
tools instead and gives the same cartridge."""
import os, struct, sys, wave, zlib
import xml.etree.ElementTree as ET

def png(path):
    try:
        from PIL import Image
        im = Image.open(path).convert("RGBA")
        return im.width, im.height, im.tobytes()
    except ImportError:
        pass
    data, pos, idat = open(path, "rb").read(), 8, b""
    while pos < len(data):
        n, kind = struct.unpack(">I4s", data[pos:pos + 8])
        body = data[pos + 8:pos + 8 + n]
        pos += 12 + n
        if kind == b"IHDR":
            w, h, depth, ctype = struct.unpack(">IIBB", body[:10])
            if depth != 8 or ctype not in (2, 6) or body[12]:
                sys.exit("%s: only 8-bit RGB or RGBA without interlacing" % path)
        elif kind == b"IDAT":
            idat += body
    ch = 4 if ctype == 6 else 3
    raw, stride, prev, out = zlib.decompress(idat), w * ch, bytearray(w * ch), bytearray()
    for y in range(h):
        f, line = raw[y * (stride + 1)], bytearray(raw[y * (stride + 1) + 1:(y + 1) * (stride + 1)])
        for i in range(stride):
            a, b, c = line[i - ch] if i >= ch else 0, prev[i], prev[i - ch] if i >= ch else 0
            if f == 4:
                p = a + b - c
                q = min((abs(p - a), 0, a), (abs(p - b), 1, b), (abs(p - c), 2, c))[2]
            else:
                q = (0, a, b, (a + b) // 2)[f]
            line[i] = line[i] + q & 255
        prev = line
        out += line if ch == 4 else b"".join(bytes(line[k:k + 3]) + b"\xff" for k in range(0, stride, 3))
    return w, h, bytes(out)

def wav(path):
    w = wave.open(path, "rb")
    if w.getsampwidth() != 2 or w.getframerate() != 44100:
        sys.exit("%s: sounds are 16-bit at 44100 Hz" % path)
    n, fr = w.getnframes(), w.readframes(w.getnframes())
    if w.getnchannels() == 1:
        fr = b"".join(fr[2 * i:2 * i + 2] * 2 for i in range(n))
    return b"V32-VSND" + struct.pack("<I", n) + fr

def main():
    if len(sys.argv) < 3:
        sys.exit(__doc__)
    xml, out, dirs = sys.argv[1], sys.argv[2], sys.argv[3:] or ["."]
    def find(name, ext):
        base = os.path.splitext(os.path.basename(name))[0] + ext
        for d in dirs:
            if os.path.isfile(os.path.join(d, base)):
                return os.path.join(d, base)
        sys.exit("pack.py: %s is in none of: %s" % (base, " ".join(dirs)))
    root = ET.parse(xml).getroot()
    rom = root.find("rom")
    vbin = open(os.path.join(os.path.dirname(xml), root.find("binary").get("path")), "rb").read()
    tex, snd = [], []
    for t in root.iter("texture"):
        w, h, px = png(find(t.get("path"), ".png"))
        tex.append(b"V32-VTEX" + struct.pack("<II", w, h) + px)
    for s in root.iter("sound"):
        snd.append(wav(find(s.get("path"), ".wav")))
    major, _, minor = (rom.get("version") or "1.0").partition(".")
    v, a = b"".join(tex), b"".join(snd)
    head = b"V32-CART" + struct.pack("<II", 1, 0) + rom.get("title").encode("latin-1", "replace")[:63].ljust(64, b"\0")
    head += struct.pack("<IIII", int(major), int(minor or 0), len(tex), len(snd))
    head += struct.pack("<IIIIII", 128, len(vbin), 128 + len(vbin), len(v), 128 + len(vbin) + len(v), len(a))
    head = head.ljust(128, b"\0")
    with open(out, "wb") as f:
        f.write(head + vbin + v + a)
    print("%s: %d KB (program %d KB, %d textures %d KB, %d sounds %d KB)" %
          (out, (128 + len(vbin) + len(v) + len(a)) // 1024, len(vbin) // 1024, len(tex), len(v) // 1024, len(snd), len(a) // 1024))

main()
