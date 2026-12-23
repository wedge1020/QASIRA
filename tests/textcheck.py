#!/usr/bin/env python3
"""textcheck.py -- lays out every text of src/*.cs the way Dialog.cs does, in both languages, and says which
ones need a second window that holds only a little, or have a sentence cut in two.
    python3 tests/textcheck.py [-v]      -v: every text of two pages or more, page by page
It reads the source, so texts put together at run time ($"...") are not looked at. Exit 1: something to rework."""
import glob, os, re, sys

ROWS, ROOM, FACE, WIDE = 4, 4, 47, 56
STR = r'"((?:[^"\\]|\\.)*)"'
here = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "src")


def lay(text, width):
    out = []
    for para in text.split("\n"):
        at = 0
        while True:
            w = width - ROOM if len(out) == ROWS - 1 else width
            if len(para) - at <= w:
                break
            cut = at + w
            while cut > at and para[cut] != " ":
                cut -= 1
            if cut == at:
                cut = at + w
            out.append(para[at:cut])
            at = cut
            while at < len(para) and para[at] == " ":
                at += 1
        out.append(para[at:])
    return out


def sentences(text):
    cuts, i = [0], 0
    while i < len(text):
        end = len(text)
        for j in range(i, len(text)):
            if text[j] == "\n":
                end = j + 1
                break
            if text[j] != " " or j == i:
                continue
            k = j - 1
            if text[k] == '"' and k > i:
                k -= 1
            if text[k] in ".!?":
                end = j + 1
                break
        cuts.append(end)
        i = end
    return cuts


def pages(text, width):
    """(the pages, was a sentence cut?)"""
    if len(lay(text, width)) <= ROWS:
        return [lay(text, width)], False
    cuts = sentences(text)
    n, at, begin = len(cuts) - 1, 0, []
    piece = lambda a, b: text[cuts[a]:cuts[b]].rstrip()
    fits = lambda a, b: len(lay(piece(a, b), width)) <= ROWS
    while at < n:
        begin.append(at)
        to = at + 1
        while to < n and fits(at, to + 1):
            to += 1
        at = to
    while len(begin) > 1 and begin[-1] - 1 > begin[-2]:
        b = begin[-1]
        prev, tail, moved = cuts[b] - cuts[begin[-2]], len(text) - cuts[b], cuts[b] - cuts[b - 1]
        if tail + moved > prev - moved + 40 or not fits(b - 1, n):
            break
        begin[-1] = b - 1
    out, broken = [], False
    for p, b in enumerate(begin):
        ls = lay(piece(b, begin[p + 1] if p + 1 < len(begin) else n), width)
        broken |= len(ls) > ROWS
        out += [ls[i:i + ROWS] for i in range(0, len(ls), ROWS)]
    return out, broken


def main():
    verbose, bad, seen, two = "-v" in sys.argv, 0, 0, 0
    for path in sorted(glob.glob(os.path.join(here, "*.cs"))):
        name = os.path.basename(path)
        for no, line in enumerate(re.sub(r",\n\s+(?=[\"])", ", ", open(path, encoding="utf-8").read()).split("\n"), 1):
            if "yield return" not in line and ".Text = " not in line and "LockedText" not in line and "OneLine" not in line and "Tell(" not in line:
                continue
            m = re.search(r"yield return (\w+)\(", line)
            wide = ".Text" in line or "LockedText" in line or "OneLine" in line or ", -1, " in line or "BASHIR" in line or (m and m.group(1) in ("Tell", "Bashir", "Ember")) or "Dialog.Tell" in line or "Tell(" in line
            for s in re.findall(STR, line):
                text = s.replace("\\n", "\n").replace('\\"', '"').replace("\\\\", "\\")
                if len(text) < 60:
                    continue
                seen += 1
                ps, broken = pages(text, WIDE if wide else FACE)
                if len(ps) == 1:
                    continue
                two += 1
                short = min(sum(len(l) for l in p) for p in ps)
                wrong = broken or short < 45
                if wrong or verbose:
                    print("%s: %s" % (name, "a sentence is cut" if broken else "a window with little in it" if wrong else "%d pages" % len(ps)))
                    for p in ps:
                        print("    | " + "\n    | ".join(p) + "\n    --")
                bad += wrong
    print("%d texts, %d of two windows or more, %d to rework" % (seen, two, bad))
    return bad > 0


if __name__ == "__main__":
    sys.exit(main())
