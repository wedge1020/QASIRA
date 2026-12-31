#!/usr/bin/env python3
"""textcheck.py -- lays out every text of src/*.cs and ../engine/*.cs the way Dialog.cs does, in every language, and says which
ones need a second window that holds only a little, or have a sentence cut in two. Then the names and words that
have a place of a fixed width (techs, items, gear, tools, foes, hints, the cast).
    python3 tests/textcheck.py [-v]      -v: every text of two pages or more, page by page
It reads the source, so texts put together at run time ($"...") are not looked at. Exit 1: something to rework."""
import glob, os, re, sys

ROWS, ROOM, FACE, WIDE = 4, 4, 47, 56
STR = r'"((?:[^"\\]|\\.)*)"'
here = os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "src")
engine = os.path.join(here, "..", "..", "engine")


def gap(s, i):
    """May a line end at the space at i? As Lang.Gap: not before French punctuation, nor after an opening quote."""
    return s[i] == " " and not (i > 0 and s[i - 1] == "«") and (i + 1 >= len(s) or s[i + 1] not in "!?:;»")


def lay(text, width):
    out = []
    for para in text.split("\n"):
        at = 0
        while True:
            w = width - ROOM if len(out) == ROWS - 1 else width
            if len(para) - at <= w:
                break
            cut = at + w
            while cut > at and not gap(para, cut):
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
            if not gap(text, j) or j == i:
                continue
            k = j - 1
            if text[k] == '"' and k > i:
                k -= 1
            elif text[k] == "»" and k > i + 1:
                k -= 2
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


def source(*names):
    """The text of a class: where its shared half is in ../engine, name both files."""
    return "\n".join(open(os.path.join(here if os.path.exists(os.path.join(here, n)) else engine, n), encoding="utf-8").read() for n in names)


def rows(name, text):
    """The strings of a table `name = { { ... }, ... }`, a list for each row."""
    body = re.search(r"\b%s = \{\n?(.*?)\n? *\};" % name, text, re.S).group(1)
    return [re.findall(STR, r) for r in re.findall(r"\{((?:[^{}\"]|%s)*)\}" % STR.replace("(", "(?:", 1).replace("(?:(?:", "(?:(?:"), body, re.S)]


def lines(text, width):
    """How many lines PauseMenu.Help and the cast make of it."""
    n = 1
    while len(text) > width:
        cut = width
        while cut > 0 and not gap(text, cut):
            cut -= 1
        if cut == 0:
            return 99
        text, n = text[cut + 1:], n + 1
    return n


def places():
    """What does not fit its place on a menu page or in the cast."""
    bad = []

    def fit(what, text, most):
        if len(text) > most:
            bad.append("%s: %d letters, room for %d: %s" % (what, len(text), most, text))

    def fill(what, text, width, most):
        if lines(text, width) > most:
            bad.append("%s: %d lines, room for %d: %s" % (what, lines(text, width), most, text))

    # the BIOS font has the letters of Latin-1, and not the rest of cp1252: no long dash, no oe in one letter
    for path in sorted(glob.glob(os.path.join(here, "*.cs")) + glob.glob(os.path.join(engine, "*.cs"))):
        for t in re.findall(STR, open(path, encoding="utf-8").read()):
            if any(ord(c) > 255 or 127 <= ord(c) < 161 for c in t):
                bad.append("%s: a letter that the font has not got: %s" % (os.path.basename(path), t))
    party, quest = source("Party.cs", "Heroes.cs"), source("Quest.cs")
    for lang in ("En", "Es", "Fr"):
        techs = re.findall(r"[{ ]%s = %s" % (lang, STR), party)
        helps = re.findall(r"Help%s = %s" % (lang, STR), party)
        if len(techs) != len(re.findall(r"new Tech \{", party)) or len(helps) != len(techs):
            bad.append("techs: %d names and %d helps in %s" % (len(techs), len(helps), lang))
        for t in techs:
            fit("tech", t, 13)
        for t in helps:
            fit("tech help", t, 42)
    for table, most in (("names", 15), ("weapons", 19), ("armors", 19), ("weaponWords", 48)):
        got = rows(table, party)
        if len({len(r) for r in got}) != 1 or len(got) % 3:
            bad.append("%s: %s in a row" % (table, [len(r) for r in got]))
        for r in got:
            for t in r:
                fit(table, t, most)
    soup = re.findall(STR, re.search(r"soup = \{(.*?)\};", party).group(1))
    for r, end in zip(rows("help", party), soup):
        for i, t in enumerate(r):
            fill("item help", t + " " + end if i == 5 else t, 24, 4)        # Item.Soup: Items.Help puts the two together
    for r in rows("toolNames", quest):
        for t in r:
            fit("tool", t, 21)
    for r in rows("toolHelp", quest):
        for t in r:
            fill("tool help", t, 30, 6)
    hint = quest[quest.index("string Hint()"):]
    hint = hint[:hint.index("\n        }\n")]
    for t in re.findall(STR, hint):
        fill("hint", t, 57, 2)
    for m in re.finditer(r"new FoeInfo\(%s, %s, %s," % (STR, STR, STR), source("People.cs", "Folk.cs")):
        for t in m.groups():
            fit("foe", t, 24)
    cast, width = source("Cast.cs"), 0
    for line in cast.split("\n"):
        m = re.search(r"CastRole\[\] (\w+) = \{", line)
        if m:
            width = {"Heroes": 46, "Friends": 19, "Foes": 19, "Guardians": 28}[m.group(1)]
            words = m.group(1) in ("Heroes", "Guardians")
        if line == "        };":
            width = 0
        if not width:
            continue
        texts = re.findall(STR, line)
        if "new CastRole(" in line and "FoeKind" not in line:
            for t in texts[:3]:
                fit("cast, name", t, 19)
            texts = texts[3:]
        for t in texts:
            fill("cast", t, width, 3)
    return bad


def main():
    verbose, bad, seen, two = "-v" in sys.argv, 0, 0, 0
    for path in sorted(glob.glob(os.path.join(here, "*.cs")) + glob.glob(os.path.join(engine, "*.cs"))):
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
    tight = places()
    print("\n".join(tight + ["%d that do not fit their place" % len(tight)]))
    return bad > 0 or len(tight) > 0


if __name__ == "__main__":
    sys.exit(main())
