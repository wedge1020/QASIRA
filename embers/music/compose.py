#!/usr/bin/env python3
# compose.py -- writes qasira.tone, the whole soundtrack of "Embers of Qasira" (V32SYNTH).
#
#   python3 compose.py            writes qasira.tone next to this file
#   python3 compose.py --lint     also prints the melody/chord checks
#
# Melodies, chords, bass and drum patterns are DATA (the SONG_* functions below); the program voices them
# (lead instruments per section, harmonies, pads, arpeggios, fills) and checks the bar arithmetic, so every
# channel of a song has the same length. Deterministic: no random numbers, standard library only.
# The song `town` is music/town.mml, included as it is.
import os, re, sys

HERE = os.path.dirname(os.path.abspath(__file__))
PPQ = 24            # ticks to a quarter note
BAR = 96            # a 4/4 bar
NAMES = ['c', 'c+', 'd', 'd+', 'e', 'f', 'f+', 'g', 'g+', 'a', 'a+', 'b']
LETTER = {'c': 0, 'd': 2, 'e': 4, 'f': 5, 'g': 7, 'a': 9, 'b': 11}
LINT = '--lint' in sys.argv
LINTLOG = []


# ------------------------------------------------------------------------------------------ events
class Ev:
    __slots__ = ('t', 'd', 'p', 'v', 'i', 'g')

    def __init__(s, t, d, p, v=None, i=None, g=1.0):
        s.t, s.d, s.p, s.v, s.i, s.g = t, d, p, v, i, g

    def c(s, **kw):
        e = Ev(s.t, s.d, s.p, s.v, s.i, s.g)
        for k, x in kw.items():
            setattr(e, k, x)
        return e


class Seq(list):
    """events plus a length in ticks"""
    len = 0


def mel(src, o=4, l=8):
    """MML-like text -> Seq. o4 c = middle C; c+ c- sharps/flats; r rest; ^N lengthens; | ignored."""
    sq = Seq()
    t = 0
    dl = 96 // l
    for tok in re.findall(r"[<>|]|o\d|l\d+|\^\d+\.*|[a-gr][+\-#]?\d*\.*", src):
        if tok == '|':
            continue
        m = re.fullmatch(r'o(\d)', tok)
        if m:
            o = int(m.group(1)); continue
        if tok == '>':
            o += 1; continue
        if tok == '<':
            o -= 1; continue
        m = re.fullmatch(r'l(\d+)', tok)
        if m:
            dl = 96 // int(m.group(1)); continue
        m = re.fullmatch(r'\^(\d+)(\.*)', tok)
        if m:
            x = 96 // int(m.group(1)); h = x
            for _ in m.group(2):
                h //= 2; x += h
            if sq and sq[-1].t + sq[-1].d == t:
                sq[-1].d += x
            t += x
            continue
        m = re.fullmatch(r'([a-gr])([+\-#]?)(\d*)(\.*)', tok)
        if not m:
            raise ValueError('bad token ' + tok)
        n, acc, ln, dots = m.groups()
        d = 96 // int(ln) if ln else dl
        h = d
        for _ in dots:
            h //= 2; d += h
        if n != 'r':
            p = 12 * (o + 1) + LETTER[n] + (1 if acc in '+#' and acc else 0) - (1 if acc == '-' else 0)
            sq.append(Ev(t, d, p))
        t += d
    sq.len = t
    return sq


def bars(src, n, **kw):
    sq = mel(src, **kw)
    assert sq.len == n * BAR, 'melody has %d ticks, wanted %d bars: %s' % (sq.len, n, src[:60])
    return sq


def shift(sq, t):
    r = Seq(e.c(t=e.t + t) for e in sq)
    r.len = sq.len
    return r


def tr(sq, n):
    r = Seq(e.c(p=e.p + n) for e in sq)
    r.len = sq.len
    return r


def stretch(sq, f):
    r = Seq(e.c(t=e.t * f, d=e.d * f) for e in sq)
    r.len = sq.len * f
    return r


def voice(sq, inst=None, v=None, g=None, oct=0):
    r = Seq(e.c(i=inst if inst else e.i, v=v if v is not None else e.v,
                g=g if g is not None else e.g, p=e.p + 12 * oct) for e in sq)
    r.len = sq.len
    return r


def cut(sq, t0, t1):
    """events starting in [t0,t1), moved to start at 0"""
    r = Seq(e.c(t=e.t - t0) for e in sq if t0 <= e.t < t1)
    r.len = t1 - t0
    return r


def cat(*parts):
    r = Seq(); t = 0
    for q in parts:
        for e in q:
            r.append(e.c(t=e.t + t))
        t += q.len
    r.len = t
    return r


def scale_notes(pcs):
    return [p for p in range(24, 112) if p % 12 in pcs]


def harm(sq, pcs, steps, pr=None):
    """the same line `steps` scale steps away (negative: below), inside the scale `pcs`; with the chords `pr`
    a note on a strong beat moves a step (nearest first) until it is a chord tone"""
    sc = scale_notes(pcs)
    r = Seq()
    for e in sq:
        k = min(range(len(sc)), key=lambda j: (abs(sc[j] - e.p), j))
        j = k + steps
        if pr is not None and (e.t % 48 == 0 or e.d >= 36):
            c = pr.at(e.t)
            for dj in (0, 1, -1, 2, -2):
                if sc[j + dj] % 12 in c.pcs:
                    j += dj
                    break
        r.append(e.c(p=sc[max(0, min(len(sc) - 1, j))]))
    r.len = sq.len
    return r


# ------------------------------------------------------------------------------------------ chords
QUAL = {'': [0, 4, 7], 'm': [0, 3, 7], '7': [0, 4, 7, 10], 'm7': [0, 3, 7, 10], 'M7': [0, 4, 7, 11],
        'dim': [0, 3, 6], '7b9': [0, 4, 7, 10, 13], 'sus': [0, 5, 7], '5': [0, 7, 12], 'mM7': [0, 3, 7, 11],
        '6': [0, 4, 7, 9], 'm6': [0, 3, 7, 9], 'aug': [0, 4, 8], 'dim7': [0, 3, 6, 9], 'm7b5': [0, 3, 6, 10]}
ROOTS = {'C': 0, 'D': 2, 'E': 4, 'F': 5, 'G': 7, 'A': 9, 'B': 11}


class Chord:
    def __init__(s, name):
        m = re.fullmatch(r'([A-G])([#b]?)(.*)', name)
        s.name = name
        s.root = (ROOTS[m.group(1)] + (1 if m.group(2) == '#' else -1 if m.group(2) == 'b' else 0)) % 12
        s.ints = QUAL[m.group(3)]
        s.pcs = set((s.root + i) % 12 for i in s.ints)
        s.tension = set((s.root + i) % 12 for i in (2, 5, 9)) - s.pcs


class Prog:
    """segments (t, d, Chord) over n bars, from 'Dm Dm Gm A7' ('Dm.A7' = two to a bar, 'Dm*2' = twice)"""

    def __init__(s, src):
        s.seg = []
        t = 0
        for tok in src.split():
            n = 1
            if '*' in tok:
                tok, n = tok.split('*'); n = int(n)
            parts = tok.split('.')
            for _ in range(n):
                dd = BAR // len(parts)
                for pn in parts:
                    s.seg.append((t, dd, Chord(pn))); t += dd
        s.len = t

    def at(s, t):
        for a, d, c in s.seg:
            if a <= t < a + d:
                return c
        return s.seg[-1][2]

    def next_root(s, t):
        c = s.at(t)
        for a, d, c2 in s.seg:
            if a > t and c2.root != c.root:
                return c2.root
        return s.seg[0][2].root

    def __add__(s, o):
        r = Prog('')
        r.seg = list(s.seg) + [(a + s.len, d, c) for a, d, c in o.seg]
        r.len = s.len + o.len
        return r


def near(pc, ref, lo, hi):
    c = [p for p in range(lo, hi + 1) if p % 12 == pc % 12]
    if not c:
        return None
    return min(c, key=lambda p: (abs(p - ref), p))


def volf(v):
    return v if callable(v) else (lambda t, v=v: v)


def swell(t0, t1, v0, v1):
    return lambda t: int(round(v0 + (v1 - v0) * max(0, min(1, (t - t0) / float(max(1, t1 - t0))))))


def pad(pr, sel, inst, lo, hi, v=10, ref=None, merge=True):
    """one sustained voice: for every chord the chord tone `sel` (index into the chord, or ('i', interval)),
    in the octave nearest to the voice's last note (smooth voice leading); same pitch twice in a row is tied"""
    r = Seq(); r.len = pr.len
    ref = ref if ref is not None else (lo + hi) // 2
    vf = volf(v)
    for a, d, c in pr.seg:
        if isinstance(sel, tuple):
            pc = c.root + sel[1]
        else:
            pc = c.root + c.ints[sel % len(c.ints)]
        p = near(pc, ref, lo, hi)
        ref = p
        if merge and r and r[-1].p == p and r[-1].t + r[-1].d == a:
            r[-1].d += d
        else:
            r.append(Ev(a, d, p, vf(a), inst))
    return r


def arp(pr, pat, step, inst, base, v=9, g=0.9, accent=None):
    """pattern of chord-tone indices per bar ('0 1 2 3 2 1 2 1', '.' = rest, 4.. = next octave)"""
    r = Seq(); r.len = pr.len
    pats = [pat] if isinstance(pat, str) else pat
    vf = volf(v)
    for b in range(pr.len // BAR):
        toks = pats[b % len(pats)].split()
        assert len(toks) * step <= BAR
        for k, tk in enumerate(toks):
            if tk in '.r':
                continue
            t = b * BAR + k * step
            c = pr.at(t)
            ints = list(c.ints) if len(c.ints) >= 4 else list(c.ints[:3]) + [12]
            ix = int(tk)
            n = len(ints)
            rt = near(c.root, base + 6, base, base + 11)
            p = rt + ints[ix % n] + 12 * (ix // n)
            vv = vf(t)
            if accent and k % accent[0] == 0:
                vv = min(15, vv + accent[1])
            r.append(Ev(t, step, p, vv, inst, g))
    return r


def bass(pr, pats, step, inst, base=38, v=14, g=1.0, gh=None):
    """bass line from patterns; tokens per step: 1 root, 5 fifth, 8 octave, 3 third, 7 seventh, 4 fourth,
    a approach from below (next root - 1), b approach from above, '.' rest, '-' hold, x short root"""
    r = Seq(); r.len = pr.len
    if isinstance(pats, str):
        pats = [pats]
    vf = volf(v)
    for b in range(pr.len // BAR):
        toks = pats[b % len(pats)].split() if not isinstance(pats[b % len(pats)], list) else pats[b % len(pats)]
        assert len(toks) == BAR // step, 'bass pattern needs %d tokens: %s' % (BAR // step, toks)
        last = None
        for k, tk in enumerate(toks):
            t = b * BAR + k * step
            if tk == '.':
                last = None; continue
            if tk == '-':
                if last is not None:
                    last.d += step
                continue
            c = pr.at(t)
            rt = near(c.root, base + 5, base, base + 11)
            if tk in ('1', 'x'):
                p = rt
            elif tk == '5':
                p = rt + 7
            elif tk == '8':
                p = rt + 12
            elif tk == '3':
                p = rt + c.ints[1]
            elif tk == '7':
                p = rt + (c.ints[3] if len(c.ints) > 3 else 10)
            elif tk == '4':
                p = rt + 5
            elif tk == 'a':
                p = near(pr.next_root(t) , rt, base - 2, base + 13) - 1
            elif tk == 'b':
                p = near(pr.next_root(t), rt, base - 2, base + 13) + 1
            elif tk == 'L':
                p = rt - 12
            else:
                raise ValueError(tk)
            e = Ev(t, step, p, vf(t), inst, g if tk != 'x' else 0.5)
            r.append(e); last = e
    return r


def perc(nbars, tracks, fills=None, step=6, v=None):
    """drums on a 16th grid. tracks: [(inst, pattern(s), vol)] in order of priority (one channel plays one
    drum at a time); pattern: 16 chars x X o (normal, accent, ghost) . ; a list is cycled per bar.
    fills: {bar: tracks} replaces the bar"""
    r = Seq(); r.len = nbars * BAR
    n = BAR // step
    for b in range(nbars):
        tk = fills[b] if fills and b in fills else tracks
        for k in range(n):
            for inst, pats, vol in tk:
                pt = pats if isinstance(pats, str) else pats[b % len(pats)]
                ch = pt[k]
                if ch == '.':
                    continue
                vv = vol + (3 if ch == 'X' else -5 if ch == 'o' else 0)
                r.append(Ev(b * BAR + k * step, step, 60, max(2, min(15, vv)), inst, 1.0))
                break
    return r


# ------------------------------------------------------------------------------------------ channels
def lens(n):
    out = []
    for x, s in ((96, '1'), (72, '2.'), (48, '2'), (36, '4.'), (24, '4'), (18, '8.'), (16, '6'), (12, '8'),
                 (9, '16.'), (8, '12'), (6, '16'), (4, '24'), (3, '32'), (2, '48'), (1, '96')):
        while n >= x:
            out.append(s); n -= x
    return out


class Chan:
    def __init__(s):
        s.ev = []

    def put(s, t0, sq):
        for e in sq:
            s.ev.append(e.c(t=e.t + t0))

    def render(s, total, barlen=BAR):
        ev = sorted(s.ev, key=lambda e: e.t)
        out = []
        cur = 0
        inst = vol = octv = None
        for e in ev:
            assert e.t >= cur, 'overlap at tick %d (bar %d) pitch %d' % (e.t, e.t // BAR + 1, e.p)
            if e.t > cur:
                out.extend('r' + x for x in lens(e.t - cur))
                cur = e.t
            if barlen and cur % barlen == 0 and out:
                out.append('|')
            if e.i != inst:
                out.append('@' + e.i); inst = e.i
            vv = 15 if e.v is None else e.v
            if vv != vol:
                out.append('v%d' % vv); vol = vv
            o = e.p // 12 - 1
            if o != octv:
                out.append('o%d' % o); octv = o
            snd = e.d if e.g >= 1 else min(e.d, max(3, int(round(e.d * e.g / 3.0)) * 3))
            nm = NAMES[e.p % 12]
            ls = lens(snd)
            out.append(nm + ls[0])
            for x in ls[1:]:
                out.append('&' + nm + x)
            if snd < e.d:
                out.extend('r' + x for x in lens(e.d - snd))
            cur = e.t + e.d
        assert cur <= total, 'channel runs %d ticks, song is %d' % (cur, total)
        if total > cur:
            out.extend('r' + x for x in lens(total - cur))
        return out


class Song:
    def __init__(s, name, bpm, loop=True, total=None):
        s.name, s.bpm, s.loop, s.total = name, bpm, loop, total
        s.ch = {}
        s.t = 0
        s.chords = Prog('')

    def c(s, n):
        return s.ch.setdefault(n, Chan())

    def put(s, n, t0, sq):
        s.c(n).put(t0, sq)

    def text(s):
        total = s.total
        if total is None:
            total = s.t
        hdr = 'song %s%s tempo=%d' % (s.name, ' loop' if s.loop else '', s.bpm)
        lines = [hdr]
        for n in sorted(s.ch):
            toks = s.ch[n].render(total)
            line = '%d:' % n
            for tk in toks:
                if len(line) + len(tk) > 150 and tk != '|':
                    lines.append(line); line = '%d:' % n
                line += ' ' + tk
            lines.append(line)
        lines.append('end')
        return '\n'.join(lines) + '\n'

    def seconds(s):
        return (s.total or s.t) / 24.0 * 60.0 / s.bpm


def lint(song, label, sq, pr, t0=0, skip=()):
    """strong-beat notes (beats 1 and 3, or any long note) must be chord tones or the usual tensions"""
    bad = []
    for e in sq:
        tt = e.t
        strong = (tt % 48 == 0) or (e.d >= 36 and tt % 24 == 0)
        if not strong or e.d < 12:
            continue
        c = pr.at(tt)
        pc = e.p % 12
        if pc in c.pcs:
            continue
        kind = 'tension' if pc in c.tension else 'NONCHORD'
        if kind == 'NONCHORD':
            bad.append('bar %d beat %d %s over %s (%s)' % (tt // BAR + 1 + t0 // BAR, tt % BAR // 24 + 1,
                                                          NAMES[pc], c.name, kind))
    if bad:
        LINTLOG.append('%s %s: %s' % (song.name, label, '; '.join(bad)))


# ------------------------------------------------------------------------------------------ instruments
# The band (10 waves: sine noise triangle marimba epiano flute reed brass strings choir). The first block is the
# hullabahue band, unchanged, because the song `town` uses it.
INSTRUMENTS = """\
# ---- the band: soft waves in the middle of the keyboard ----------------------------------
# (these lines are the hullabahue band, the song town needs them as they are)
instrument horn     wave=brass    vol=0.34 adsr=3,10,0.7,8  vibrato=0.10,5,20
instrument clarinet wave=reed     vol=0.34 adsr=3,0,1,7     vibrato=0.10,5,18
instrument flute    wave=flute    vol=0.46 adsr=4,0,1,9     vibrato=0.14,5,16
instrument piano2   wave=epiano   vol=0.52 adsr=0,60,0.15,12
instrument mallet   wave=marimba  vol=0.52 adsr=0,26,0,10
instrument piano    wave=epiano   vol=0.24 adsr=0,50,0.25,10
instrument guitar   wave=triangle vol=0.26 adsr=0,24,0.1,8
instrument strings  wave=strings  vol=0.15 adsr=16,0,1,22   vibrato=0.06,4,24
instrument choir    wave=choir    vol=0.20 adsr=18,0,1,24   vibrato=0.08,4,20
instrument bass     wave=epiano   vol=0.78 adsr=0,40,0.55,5
instrument kick     wave=sine     vol=0.66 adsr=0,8,0,0 slide=-1.5 pitch=c3
instrument snare    wave=noise    vol=0.13 adsr=0,8,0,0 pitch=d6
instrument rim      wave=marimba  vol=0.22 adsr=0,4,0,0 pitch=g5
instrument tom      wave=sine     vol=0.34 adsr=0,10,0,0 slide=-0.6 pitch=g3
instrument hat      wave=noise    vol=0.045 adsr=0,3,0,0 pitch=f7
instrument shaker   wave=noise    vol=0.05 adsr=2,5,0,0 pitch=c7

# ---- more voices for Embers of Qasira ------------------------------------------------------
instrument pluck    wave=triangle vol=0.30 adsr=0,14,0.05,6
instrument harp     wave=triangle vol=0.30 adsr=0,30,0.12,10
instrument drop     wave=marimba  vol=0.40 adsr=0,12,0,4
instrument stab     wave=brass    vol=0.40 adsr=0,10,0.35,5
instrument fanfare  wave=brass    vol=0.38 adsr=2,8,0.75,8  vibrato=0.10,5,16
instrument reed     wave=reed     vol=0.36 adsr=3,0,1,8     vibrato=0.12,5,14
instrument oboe     wave=reed     vol=0.40 adsr=6,0,0.9,12  vibrato=0.20,5,24
instrument lull     wave=epiano   vol=0.50 adsr=0,44,0.22,12
instrument chime    wave=marimba  vol=0.50 adsr=0,30,0.1,16
instrument sub      wave=sine     vol=0.60 adsr=0,0,1,6
instrument bassb    wave=triangle vol=0.62 adsr=0,10,0.7,4
instrument rbass    wave=reed     vol=0.50 adsr=0,6,0.8,4
instrument swell    wave=strings  vol=0.16 adsr=40,0,1,30   vibrato=0.06,4,24
instrument tomlo    wave=sine     vol=0.50 adsr=0,12,0,0 slide=-0.5 pitch=d3
instrument tomhi    wave=sine     vol=0.40 adsr=0,9,0,0 slide=-0.5 pitch=a3
instrument dum      wave=sine     vol=0.62 adsr=0,10,0,0 slide=-0.8 pitch=g2
instrument timp     wave=sine     vol=0.70 adsr=0,18,0,0 slide=-0.4 pitch=d2
instrument clap     wave=noise    vol=0.12 adsr=0,6,0,0 pitch=a5
instrument crash    wave=noise    vol=0.08 adsr=0,50,0,0 pitch=a6

# ---- sound effects (soft and short, they sit over the music) -------------------------------
instrument blip     wave=marimba  vol=0.30 adsr=0,3,0,0
instrument tink     wave=marimba  vol=0.20 adsr=0,2,0,0
instrument bell     wave=marimba  vol=0.34 adsr=0,30,0.1,18
instrument swish    wave=noise    vol=0.16 adsr=0,7,0,2 slide=0.35
instrument thud     wave=sine     vol=0.55 adsr=0,6,0,0 slide=-1.4
instrument crack    wave=noise    vol=0.12 adsr=0,4,0,0
instrument whoosh   wave=noise    vol=0.28 adsr=8,20,0,4 slide=0.2
instrument ping     wave=flute    vol=0.30 adsr=0,10,0,6
instrument zap      wave=strings  vol=0.30 adsr=1,16,0,0 slide=-0.8
instrument shine    wave=flute    vol=0.32 adsr=0,12,0,6
instrument puff     wave=noise    vol=0.16 adsr=0,14,0,0 slide=-0.3
instrument creak    wave=reed     vol=0.28 adsr=2,14,0.3,4 slide=0.15
instrument growl    wave=reed     vol=0.45 adsr=6,40,0.6,12 vibrato=0.4,13 slide=-0.03
instrument rumble   wave=noise    vol=0.24 adsr=4,40,0.4,12
instrument rasp     wave=reed     vol=0.34 adsr=0,10,0.4,6
instrument glow     wave=strings  vol=0.22 adsr=20,0,1,20

# ---- voices of the later chapters (canyon wind, the clockwork of the tower) ----------------
instrument gust     wave=noise    vol=0.07 adsr=40,0,1,40 pitch=g5
instrument tick     wave=marimba  vol=0.36 adsr=0,2,0,0 pitch=e6
instrument tock     wave=marimba  vol=0.36 adsr=0,3,0,0 pitch=a5
"""

TITLE_THEME = ("o4 d4. e8 f4 a4 | a2. g8 f8 | g4. a8 b-4 > d4 < | > c+4. d8 e2 < | "
               "> f4. e8 d4 < b-4 | > d4. c8 < b-4 g4 | a8 b-8 > c+4 e4. d8 < | > d2. r4 <")

DH = {2, 4, 5, 7, 9, 10, 1}          # D harmonic minor
DM = {2, 4, 6, 7, 9, 11, 1}          # D major
FM = {5, 7, 9, 10, 0, 2, 4}          # F major


def sect(S, prog, **ch):
    """adds one section: every channel's Seq must be exactly as long as the chords"""
    for n, sq in ch.items():
        assert sq.len == prog.len, '%s section at tick %d channel %s: %d ticks, chords %d' % (
            S.name, S.t, n, sq.len, prog.len)
        S.put(int(n[1:]), S.t, sq)
    S.chords = S.chords + prog
    S.t += prog.len


def rests(n):
    r = Seq(); r.len = n
    return r


def song_title():
    S = Song('title', 84)
    th = bars(TITLE_THEME, 8)
    intro, themeA = Prog('Dm Dm Eb A7b9'), Prog('Dm Dm Gm A7b9 Bb Gm A7b9 Dm')
    outro = Prog('Eb A7b9')
    # intro: choir swells, the plucked triangle wanders, the flute hints at the motif
    sect(S, intro,
         c1=voice(cat(rests(3 * BAR), mel('r2 a4 b-4')), 'flute', 9),
         c3=pad(intro, 1, 'choir', 57, 72, swell(0, 4 * BAR, 5, 12)),
         c4=pad(intro, ('i', 7), 'choir', 48, 64, swell(0, 4 * BAR, 4, 10)),
         c5=arp(intro, '0 . 2 . 1 . 3 .', 12, 'guitar', 50, v=swell(0, 4 * BAR, 6, 10)),
         c6=bass(intro, '1 - - - - - - -', 12, 'bass', v=8),
         c7=voice(cat(mel('o5 d1'), mel('r1'), mel('o5 a1'), mel('r1')), 'chime', 6))
    # theme on the flute over the choir and the plucked triangle
    sect(S, themeA,
         c1=voice(th, 'flute', 12),
         c3=pad(themeA, 1, 'choir', 57, 72, 12),
         c4=pad(themeA, ('i', 7), 'choir', 48, 64, 10),
         c5=arp(themeA, '0 1 2 1 3 2 1 2', 12, 'guitar', 50, v=9),
         c6=bass(themeA, ['1 - - - 5 - - -'] * 3 + ['1 - - - 5 - 8 -'], 12, 'bass', v=9),
         c8=perc(8, [('tomlo', 'x.......x.......', 8), ('shaker', '..x...x...x...x.', 4)]))
    # again, fuller: harmony a third below, chimes, heartbeat
    sect(S, themeA,
         c1=voice(th, 'flute', 13),
         c2=voice(harm(th, DH, -2, themeA), 'clarinet', 8),
         c3=pad(themeA, 1, 'choir', 57, 72, 13),
         c4=pad(themeA, ('i', 7), 'choir', 48, 64, 11),
         c5=arp(themeA, '0 1 2 3 2 1 3 2', 12, 'guitar', 50, v=10),
         c6=bass(themeA, ['1 - - - 5 - - -', '1 - 5 - 8 - 5 -'] * 2, 12, 'bass', v=10),
         c7=chime_line(themeA),
         c8=perc(8, [('tomlo', 'x.......x.x.....', 9), ('shaker', 'x.x.x.x.x.x.x.x.', 4)]))
    # outro back to the beginning
    sect(S, outro,
         c1=voice(cat(mel('o4 g2. f4'), mel('e1')), 'flute', 9),
         c3=pad(outro, 1, 'choir', 57, 72, swell(0, 2 * BAR, 9, 4)),
         c4=pad(outro, ('i', 7), 'choir', 48, 64, swell(0, 2 * BAR, 8, 3)),
         c5=arp(outro, '0 1 2 3 2 1 . .', 12, 'guitar', 50, v=swell(0, 2 * BAR, 9, 5)),
         c6=bass(outro, '1 - - - - - - -', 12, 'bass', v=7))
    S.melodic = [(1, 'flute'), (2, 'harm')]
    return S


def chime_line(pr):
    """a chime on beat 1 of every bar, the chord's third or fifth (alternating)"""
    r = Seq(); r.len = pr.len
    for b in range(pr.len // BAR):
        c = pr.at(b * BAR)
        pc = c.root + c.ints[1 + b % 2]
        r.append(Ev(b * BAR, 48, near(pc, 79, 72, 83), 7, 'chime', 1.0))
    return r



def O(*parts):
    return ' | '.join(parts)


def groove(n, tracks_a, tracks_b, fill=None, fillb=None):
    """two drum channels"""
    fa = {n - 1: fill} if fill else None
    fb = {n - 1: fillb} if fillb else None
    return perc(n, tracks_a, fills=fa), perc(n, tracks_b, fills=fb)


# ------------------------------------------------------------------------------------------ dunes
# 120 bpm, D minor / F major. The hook turns the title motif (d e f a) into a syncopated riff.
DUNES_A = ("o4 d8 e8 f8 a4 g8 f8 e8 | o4 d4 f8 a8 o5 d4. c8 | o4 f4 b-8 o5 d8 f4. e8 | o5 e4. d8 c4 o4 g4 | "
           "o4 a8 a8 o5 d8 f4 e8 d8 c8 | o4 b-4. a8 g4 f8 g8 | o4 e8 f8 g8 a8 b-8 a8 g8 f8 | o4 e2. c+4")
DUNES_B = ("o4 f8 g8 a8 o5 c4 d8 c8 o4 a8 | o5 e4. d8 c4 o4 g4 | o4 a8 o5 d8 f4. e8 d8 c8 | o4 b-4 o5 d4 f2 | "
           "o4 f8 g8 a8 o5 c8 f4. e8 | o5 e4 d4 c4 o4 g4 | o4 b-4. a8 g4 f4 | o4 e4 g4 o5 c+4 e4")
DUNES_C = ("o3 a2 f2 | o3 a2 o4 d2 | o3 f2 d2 | o3 g2 e2 | o3 a2 f2 | o3 d2 b-2 | o3 c+2 e2 | o3 g2 e2")
DUNES_TAG = ("o4 d8 e8 f8 a4 g8 f8 e8 | o4 f4 b-8 o5 d8 f4 d4 | o4 e8 f8 g8 a8 b-8 a8 g8 f8 | o4 e4 r4 r2")


def song_dunes():
    S = Song('dunes', 120)
    pA, pB = Prog('Dm Dm Bb C Dm Gm A7b9 A7b9'), Prog('F C Dm Bb F C Gm A7b9')
    pI, pT = Prog('Dm Dm Bb A7b9'), Prog('Dm Bb A7b9 A7b9')
    hA, hB, cA, hT = bars(DUNES_A, 8), bars(DUNES_B, 8), bars(DUNES_C, 8), bars(DUNES_TAG, 4)
    hF = [('tomhi', 'x.x.x.x.xxxxxxxx', 10), ('dum', 'X...............', 12)]
    dumA = ['X.....x.X.....x.', 'X.....x.X..x..x.']
    tomA = [('dum', dumA, 12), ('tomhi', '..o...x...o.x...', 9), ('tomlo', '.......x.......x', 9)]
    rimA = [('rim', '....X.......X...', 7), ('shaker', 'x.o.x.o.x.o.x.o.', 6)]
    bsA = ['1 1 5 1 1 5 8 5', '1 1 5 1 5 1 5 8']

    def rhythm(p, n, last=True):
        d7, d8 = groove(n, tomA, rimA, hF if last else None, [('shaker', 'xxxxxxxxxxxxxxxx', 6)] if last else None)
        return d7, d8

    # intro: hand drums alone, then bass and plucks
    d7, d8 = groove(4, [('dum', dumA, 12), ('tomhi', '..o...x...o.x...', 9)], [('shaker', 'x.o.x.o.x.o.x.o.', 5)],
                    hF, [('shaker', 'xxxxxxxxxxxxxxxx', 6)])
    sect(S, pI,
         c1=voice(cat(rests(3 * BAR), mel('r2 o4 a8 b-8 > c+8 e8 <')), 'flute', 9),
         c4=arp(pI, '. . 0 . . . 2 .', 12, 'pluck', 55, v=7),
         c5=bass(pI, ['1 . . . 1 . 5 .', '1 . . . 1 . 5 .', '1 . . . 1 . 5 .', '1 . . . 1 a a a'], 12, 'bass', v=8, g=0.7),
         c6=arp(pI, '. 2 . 1 . 2 . 3', 12, 'mallet', 62, v=5),
         c7=d7, c8=d8)
    d7, d8 = rhythm(pA, 8)
    sect(S, pA,                                       # A: clarinet carries the hook
         c1=voice(hA, 'clarinet', 12),
         c3=pad(pA, 2, 'strings', 55, 70, 10),
         c4=arp(pA, '0 . 2 . 1 . 2 .', 12, 'pluck', 55, v=7),
         c5=bass(pA, bsA * 3 + ['1 1 5 1 1 a a a'], 12, 'bass', v=8, g=0.7),
         c6=arp(pA, '. 2 . 1 . 2 . 3', 12, 'mallet', 55, v=8),
         c7=d7, c8=d8)
    d7, d8 = rhythm(pB, 8)
    sect(S, pB,                                       # B: relative major, flute and a string harmony
         c1=voice(hB, 'flute', 12),
         c2=voice(harm(hB, FM, -2, pB), 'clarinet', 8),
         c3=pad(pB, 1, 'strings', 55, 70, 10),
         c4=arp(pB, '0 1 2 1 0 1 2 3', 12, 'pluck', 55, v=7),
         c5=bass(pB, bsA * 3 + ['1 1 5 1 1 a a a'], 12, 'bass', v=8, g=0.7),
         c6=arp(pB, '. 2 . 1 . 2 . 3', 12, 'mallet', 55, v=8),
         c7=d7, c8=d8)
    d7, d8 = rhythm(pA, 8)
    sect(S, pA,                                       # A again: brass, with a slow counter-line
         c1=voice(hA, 'fanfare', 11),
         c2=voice(cA, 'strings', 9),
         c3=pad(pA, 2, 'horn', 55, 70, 8),
         c4=arp(pA, '0 . 2 . 1 . 2 2', 12, 'pluck', 55, v=8),
         c5=bass(pA, ['1 1 5 1 1 5 8 5', '1 . 5 1 . 5 8 5'] * 3 + ['1 1 5 1 5 1 5 8', '1 1 5 1 1 a a a'], 12, 'bass', v=8, g=0.7),
         c6=arp(pA, '. 2 . 1 . 2 . 3', 12, 'mallet', 55, v=8),
         c7=d7, c8=d8)
    d7, d8 = rhythm(pB, 8)
    sect(S, pB,                                       # B again: flute over brass harmony, chimes
         c1=voice(hB, 'flute', 13),
         c2=voice(harm(hB, FM, -2, pB), 'fanfare', 8),
         c3=pad(pB, 1, 'strings', 55, 70, 11),
         c4=arp(pB, '0 1 2 1 0 1 2 3', 12, 'pluck', 55, v=8),
         c5=bass(pB, bsA * 3 + ['1 1 5 1 1 a a a'], 12, 'bass', v=8, g=0.7),
         c6=voice(shift(hB, 0), 'chime', 5),
         c7=d7, c8=d8)
    d7, d8 = groove(4, tomA, rimA, hF, [('shaker', 'xxxxxxxxxxxxxxxx', 6)])
    sect(S, pT,
         c1=voice(hT, 'fanfare', 11),
         c3=pad(pT, 2, 'strings', 55, 70, 10),
         c4=arp(pT, '0 . 2 . 1 . 2 .', 12, 'pluck', 55, v=7),
         c5=bass(pT, ['1 1 5 1 1 5 8 5', '1 1 5 1 5 1 5 8', '1 1 5 1 1 5 8 5', '1 . . . 1 . . .'], 12, 'bass', v=8, g=0.7),
         c6=arp(pT, '. 2 . 1 . 2 . 3', 12, 'mallet', 55, v=8),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'counter')]
    return S


# ------------------------------------------------------------------------------------------ cistern
# 60 bpm, E Phrygian, a drip in the dark.
CIS_B = ("o4 e2 a2 | o5 c2. o4 b4 | o4 a2 g2 | o4 f1 | o4 g2 f2 | o4 f2 d2 | o4 d+2 f+2 | o4 a4 f+4 d+2")
CIS_A = ("o4 b2. g4 | o4 f2 d2 | o5 c2 o4 a2 | o4 e1")


def drips(pr, pat, inst, base, v):
    return arp(pr, pat, 12, inst, base, v=v, g=1.0)


def song_cistern():
    S = Song('cistern', 60)
    pA = Prog('Em Em F F Em Bb F Em')
    pB = Prog('Am Am F F Em Bb B7 B7')
    pC = Prog('Em Em')
    mB = bars(CIS_B, 8)
    mA = cat(rests(4 * BAR), voice(bars(CIS_A, 4), 'reed', 12))
    dripA = ['0 . . 2 . . 1 .', '. 3 . . . 2 . .']
    echo = lambda pr, v: shift(arp(pr, '. . . . 0 . . 2', 12, 'drop', 76, v=v), 0)

    def common(pr, n, vd, vc, drum=True):
        d = {}
        d['c2'] = arp(pr, dripA, 12, 'drop', 69, v=vd, g=1.0)
        d['c3'] = pad(pr, ('i', 7), 'choir', 52, 66, vc)
        d['c4'] = pad(pr, ('i', 1), 'choir', 59, 71, max(2, vc - 3))
        d['c5'] = bass(pr, '1 - - - - - - -', 12, 'sub', base=28, v=5)
        return d

    sect(S, pA,
         c1=mA,
         c6=pluck_low(pA),
         c8=arp(pA, '. . . . . 2 . 0', 12, 'drop', 76, v=5, g=1.0),
         c7=perc(8, [('timp', ['X...............', '................'], 8)]),
         **common(pA, 8, 9, 11))
    sect(S, pB,
         c1=voice(mB, 'reed', 14),
         c6=pluck_low(pB),
         c8=arp(pB, '. . . 0 . . . 2', 12, 'drop', 76, v=5, g=1.0),
         c7=perc(8, [('timp', ['X...............', '................', 'X.......x.......', '................'], 8)]),
         **common(pB, 8, 9, 13))
    sect(S, pC,
         c1=voice(cat(mel('o4 e1'), mel('r1')), 'reed', 7),
         c6=rests(pC.len),
         c8=rests(pC.len),
         c7=rests(pC.len),
         c2=arp(pC, dripA, 12, 'drop', 69, v=swell(0, 2 * BAR, 7, 3), g=1.0),
         c3=pad(pC, ('i', 7), 'choir', 52, 66, swell(0, 2 * BAR, 8, 3)),
         c4=pad(pC, ('i', 1), 'choir', 59, 71, swell(0, 2 * BAR, 6, 2)),
         c5=bass(pC, '1 - - - - - - -', 12, 'sub', base=28, v=4))
    S.melodic = [(1, 'reed')]
    return S


def pluck_low(pr):
    """a plucked low note on beat 1 and 3 half of the bars"""
    r = Seq(); r.len = pr.len
    for b in range(pr.len // BAR):
        if b % 2 == 0:
            c = pr.at(b * BAR)
            r.append(Ev(b * BAR, 24, near(c.root, 40, 40, 51), 11, 'guitar', 1.0))
            r.append(Ev(b * BAR + 48, 24, near(c.root + 7, 47, 44, 55), 9, 'guitar', 1.0))
    return r


# ------------------------------------------------------------------------------------------ battle
# 150 bpm, C minor with G Phrygian dominant turns.
BAT_A = ("o5 c8 c8 e-8 g8 g4 f8 e-8 | o5 d4 c8 d8 e-4 c4 | o5 c8 c8 e-8 a-8 a-4 g8 f8 | o5 f8 f8 d8 f8 f4 d8 c8 | "
         "o5 c8 c8 e-8 g8 g4 a-8 g8 | o5 f8 e-8 c8 e-8 g4 f4 | o5 e-8 e-8 c8 e-8 a-4 g8 f8 | o5 d8 d8 f8 a-8 b4 g4")
BAT_B = ("o4 a-4. g8 f4 a-4 | o5 c4. d-8 c4 o4 a-4 | o5 e-4. d8 c4 o4 g4 | o4 g4 b-4 o5 c2 | "
         "o5 d-4. c8 o4 a-4 f4 | o4 b4 o5 d4 f4 a-4 | o5 g2 e-4 c4 | o4 b4 a-4 g2")
BAT_C = ("o5 d-4. c8 o4 a-4 f4 | o4 b8 b8 o5 d8 f8 a-4 f4 | o5 f4. d-8 o4 a-4 f4 | "
         "o4 g16 a-16 b16 o5 d16 f16 d16 o4 b16 a-16 g8 r8 g4")


def song_battle():
    S = Song('battle', 150)
    pA, pB, pC = Prog('Cm Cm Ab Bb Cm Cm Ab G7b9'), Prog('Fm Fm Cm Cm Db G7b9 Cm G7b9'), Prog('Db G7b9 Db G7b9')
    mA, mB, mC = bars(BAT_A, 8), bars(BAT_B, 8), bars(BAT_C, 4)
    kA = ['X.....x.x.x.....', 'X.....x...x.x...']
    sn = ['....X.......X...', '....X.......X..o']
    drk = [('kick', kA, 12), ('tom', '...........o.x.x', 9)]
    drs = [('snare', sn, 9), ('hat', 'x.x.x.x.x.x.x.x.', 6)]
    fl_k = [('tom', 'xxxxxxxxxxxxxxxx', 9)]
    fl_s = [('snare', 'x.x.x.x.xxxxxxxx', 9)]
    rf = ['1 . 1 1 . 1 . 5 . 1 1 . 5 . 1 .'.split(), '1 . 1 1 . 5 . 1 . 1 1 . 8 . 5 .'.split()]
    rfC = ['1 . 1 1 . 1 . 5 . 1 1 . 5 . a .'.split()]
    stabs = '. . . . 0 . . . . . 0 . . . . .'

    def sec(pr, n, lead, vl, k=0, extra=None, harmv=None, last='end'):
        d7, d8 = groove(n, drk, drs, fl_k, fl_s)
        d = {'c1': voice(lead, vl[0], vl[1]), 'c7': d7, 'c8': d8,
             'c5': bass(pr, rf * (n // 2), 6, 'rbass', v=11, g=0.8),
             'c6': arp(pr, '0 2 1 2 0 2 1 2 0 2 1 2 0 2 1 3', 6, 'pluck', 55, v=6, g=0.8)}
        d['c2'] = arp(pr, '. . . . 1 . . . . . . . . 1 . .', 6, 'stab', 55, v=9)
        d['c3'] = arp(pr, '. . . . 2 . . . . . . . . 2 . .', 6, 'stab', 55, v=9)
        d['c4'] = pad(pr, 1, 'strings', 52, 67, 10)
        if extra:
            d.update(extra)
        return d

    pc = lambda pr: pr
    fan = ('fanfare', 12)
    d = sec(pA, 8, mA, ('clarinet', 13)); sect(S, pA, **d)
    d = sec(pB, 8, mB, ('fanfare', 12)); d['c2'] = voice(harm(mB, {0, 2, 3, 5, 7, 8, 10}, -2, pB), 'horn', 8); d['c3'] = pad(pB, 2, 'horn', 52, 67, 6); sect(S, pB, **d)
    d = sec(pC, 4, mC, ('fanfare', 12)); d['c2'] = arp(pC, '1 . . 1 . . 1 .', 12, 'stab', 55, v=9); d['c3'] = arp(pC, '2 . . 2 . . 2 .', 12, 'stab', 55, v=9)
    d['c5'] = bass(pC, rfC * 4, 6, 'rbass', v=11, g=0.8); sect(S, pC, **d)
    d = sec(pA, 8, mA, ('fanfare', 12)); d['c2'] = voice(harm(mA, {0, 2, 3, 5, 7, 8, 10}, -2, pA), 'clarinet', 8); sect(S, pA, **d)
    d = sec(pB, 8, mB, ('flute', 13)); d['c2'] = voice(harm(mB, {0, 2, 3, 5, 7, 8, 10}, -2, pB), 'fanfare', 9); d['c3'] = pad(pB, 2, 'horn', 52, 67, 6); sect(S, pB, **d)
    d = sec(pC, 4, mC, ('fanfare', 12)); d['c2'] = arp(pC, '1 . . 1 . . 1 .', 12, 'stab', 55, v=9); d['c3'] = arp(pC, '2 . . 2 . . 2 .', 12, 'stab', 55, v=9)
    d['c5'] = bass(pC, rfC * 4, 6, 'rbass', v=11, g=0.8); sect(S, pC, **d)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S



def major(sq, tp=0):
    """the theme in the major: f -> f#, b-flat -> b, c -> c# (D minor to D major), then transposed by tp"""
    m = {5: 6, 10: 11, 0: 1}
    r = Seq(e.c(p=e.p - e.p % 12 + m.get(e.p % 12, e.p % 12) + tp) for e in sq)
    r.len = sq.len
    return r


THEME = bars(TITLE_THEME, 8)
THEME_CH = 'Dm Dm Gm A7b9 Bb Gm A7b9 Dm'
THEME_MAJ_CH = 'D D G A7 Bm G A7 D'


# ------------------------------------------------------------------------------------------ boss
# 160 bpm, D Phrygian dominant. Ostinato in 3+3+2 eighths, a chromatic bass, the theme in augmentation.
BOSS_A = ("o4 d4. d4. e-4 | o4 f4. f4. g4 | o4 g4. g4. b-4 | o4 b-4. b-4. g4 | "
          "o5 d4. d4. e-4 | o5 f4. e-4. d4 | o4 e4. e4. f4 | o4 c+4. e4. a4")
BOSS_B = ("o4 a2. f4 | o5 c+2. e4 | o5 d2. c4 | o4 b2 o5 d2 | o4 b-2. a4 | o4 g2 e2 | o4 c+2 e2 | o4 a1")
BOSS_BASS_B = ("o2 d4. d4. c+4 | o2 c+4. c+4. c4 | o2 c4. c4. o1 b4 | o1 b4. b4. b-4 | "
               "o1 b-4. b-4. a4 | o1 a4. a4. a4 | o1 a4. a4. a4 | o1 a4. a4. o2 d4")


def ost(pr, inst, base, v, pat='0 . . 0 . . 2 .', acc=3):
    return arp(pr, pat, 12, inst, base, v=v, g=0.8, accent=(3, acc))


def song_boss():
    S = Song('boss', 160)
    pI, pA = Prog('Dm Dm Eb A7b9'), Prog('Dm Dm Eb Eb Dm Dm A7b9 A7b9')
    pB = Prog('Dm A7b9 Dm7 Bdim Bb A7b9 A7b9 A7b9')
    pT = Prog('Dm*2 Dm*2 Gm*2 A7b9*2 Bb*2 Gm*2 A7b9*2 Dm*2')
    mA, mB, bB = bars(BOSS_A, 8), bars(BOSS_B, 8), bars(BOSS_BASS_B, 8)
    th2 = stretch(THEME, 2)
    kk = ['X.....x.....X...', 'X.....x.....X.x.']
    sn = ['....X.......X...', '....X.......X.xx']
    dk = [('kick', kk, 13), ('timp', '..............x.', 8)]
    ds = [('snare', sn, 10), ('hat', 'x.x.x.x.x.x.x.x.', 6)]
    fk = [('timp', 'x.x.x.x.x.x.xxxx', 11)]
    fs = [('snare', 'x.x.x.x.xxxxxxxx', 10)]
    bs = ['1 . . 1 . . b .']
    # intro: ostinato wakes up
    d7, d8 = groove(4, dk, ds, fk, fs)
    sect(S, pI,
         c3=pad(pI, ('i', 7), 'choir', 50, 64, swell(0, 4 * BAR, 5, 13)),
         c4=pad(pI, ('i', 1), 'choir', 57, 69, swell(0, 4 * BAR, 4, 10)),
         c5=bass(pI, ['1 . . 1 . . 1 .', '1 . . 1 . . 1 .', 'x . . x . . b .', '1 . . 1 . . a .'], 12, 'rbass', v=11, g=0.8),
         c6=ost(pI, 'stab', 50, 7),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, ds, fk, fs)
    sect(S, pA,
         c1=voice(mA, 'fanfare', 12),
         c2=voice(harm(mA, DH, -2, pA), 'clarinet', 8),
         c3=pad(pA, ('i', 7), 'choir', 50, 64, 12),
         c4=pad(pA, ('i', 1), 'choir', 57, 69, 9),
         c5=bass(pA, bs * 7 + ['1 . . 1 . . a a'], 12, 'rbass', v=11, g=0.8),
         c6=ost(pA, 'stab', 50, 8),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, ds, fk, fs)
    sect(S, pB,                                         # chromatic bass walks down to the dominant
         c1=voice(mB, 'oboe', 12),
         c2=voice(harm(mB, DH, -2, pB), 'choir', 12),
         c3=pad(pB, 1, 'strings', 50, 64, 8),
         c4=pad(pB, 2, 'choir', 57, 69, 7),
         c5=voice(bB, 'rbass', 11),
         c6=ost(pB, 'stab', 50, 7),
         c7=d7, c8=d8)
    # second half: the main theme at half speed over the ostinato
    d7, d8 = groove(16, dk, ds, fk, fs)
    sect(S, pT,
         c1=voice(th2, 'fanfare', 13),
         c2=voice(harm(th2, DH, -2, pT), 'horn', 9),
         c3=pad(pT, ('i', 7), 'choir', 50, 64, 14),
         c4=pad(pT, 1, 'strings', 55, 69, 11),
         c5=bass(pT, bs * 15 + ['1 . . 1 . . a a'], 12, 'rbass', v=11, g=0.8),
         c6=ost(pT, 'stab', 50, 8),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, ds, fk, fs)
    sect(S, pA,
         c1=voice(mA, 'flute', 13),
         c2=voice(harm(mA, DH, -2, pA), 'fanfare', 9),
         c3=pad(pA, ('i', 7), 'choir', 50, 64, 13),
         c4=pad(pA, ('i', 1), 'choir', 57, 69, 10),
         c5=bass(pA, bs * 7 + ['1 . . 1 . . a a'], 12, 'rbass', v=11, g=0.8),
         c6=ost(pA, 'stab', 50, 8),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ inn
def song_inn():
    S = Song('inn', 60)
    th = major(THEME, 3)                                # F major
    pr = Prog('F F Bb C7 Dm Bb C7 F')
    pt = Prog('Bb F')
    tag = mel('o4 d4 f4 b-4 o5 d4 | o5 c2. o4 a4')
    first, second = cut(th, 0, 4 * BAR), cut(th, 4 * BAR, 8 * BAR)
    sect(S, pr,
         c1=cat(voice(first, 'piano2', 11), voice(second, 'piano2', 10)),
         c2=cat(rests(4 * BAR), voice(second, 'flute', 9)),
         c3=pad(pr, 1, 'strings', 53, 69, 8),
         c4=arp(pr, '0 2 1 2 0 2 1 2', 12, 'lull', 53, v=5, g=1.0),
         c5=bass(pr, '1 - - - 5 - - -', 12, 'bass', v=5),
         c6=voice(chime_line(pr), 'chime', 4))
    sect(S, pt,
         c1=voice(tag, 'piano2', 9),
         c2=rests(pt.len),
         c3=pad(pt, 1, 'strings', 53, 69, swell(0, 2 * BAR, 5, 3)),
         c4=arp(pt, '0 2 1 2 0 2 1 2', 12, 'lull', 53, v=swell(0, 2 * BAR, 6, 4), g=1.0),
         c5=bass(pt, '1 - - - 5 - - -', 12, 'bass', v=6),
         c6=rests(pt.len))
    S.melodic = [(1, 'lead'), (2, 'flute')]
    return S


# ------------------------------------------------------------------------------------------ finale
FIN_INTRO = "o4 d4 e4 f+4 a4 | o5 d2. r4 | o4 g4 b4 o5 d2 | o4 e4 a4 o5 c+2"
FIN_CODA = "o4 g4 b4 o5 d4 g4 | o4 e4 a4 o5 c+4 e4 | o5 d1 | r1"


def song_finale():
    S = Song('finale', 100)
    th = major(THEME)
    pI = Prog('D D G A7')
    pT = Prog(THEME_MAJ_CH)
    pC = Prog('G A7 D D')
    kt = ['X.....x.....X...', 'X.....x...x.X...']
    sn = ['....X.......X...', '....X.......X..x']
    dk = [('timp', kt, 12), ('tomhi', '...........o.o..', 8)]
    ds = [('snare', sn, 8), ('hat', 'x.x.x.x.x.x.x.x.', 5)]
    fk = [('timp', 'x.x.x.x.x.x.xxxx', 10)]
    fs = [('snare', 'x.x.x.x.xxxxxxxx', 9)]
    sect(S, pI,
         c1=voice(bars(FIN_INTRO, 4), 'fanfare', 12),
         c2=voice(harm(bars(FIN_INTRO, 4), DM, -2), 'horn', 8),
         c3=pad(pI, 1, 'strings', 53, 69, swell(0, 4 * BAR, 6, 11)),
         c4=pad(pI, 2, 'strings', 48, 64, swell(0, 4 * BAR, 6, 10)),
         c5=bass(pI, '1 - - - 5 - - -', 12, 'bass', v=8),
         c6=arp(pI, '0 1 2 3 2 1 2 3', 12, 'harp', 50, v=7),
         c7=perc(4, [('timp', ['X...............', 'x...x...x...x...'], 11)]),
         c8=perc(4, [('crash', ['X...............', '................'], 8)]))
    d7, d8 = groove(8, dk, ds, fk, fs)
    sect(S, pT,                                          # the theme, in the major, on the flute
         c1=voice(th, 'flute', 13),
         c2=voice(harm(th, DM, -2, pT), 'oboe', 8),
         c3=pad(pT, 1, 'strings', 53, 69, 11),
         c4=pad(pT, ('i', 7), 'choir', 48, 64, 8),
         c5=bass(pT, ['1 - 5 - 8 - 5 -', '1 - - - 5 - - -'] * 4, 12, 'bass', v=8),
         c6=arp(pT, '0 1 2 3 2 1 2 3', 12, 'harp', 50, v=8),
         c7=perc(8, [('timp', ['X...............', '............x...'], 10)]),
         c8=perc(8, [('shaker', 'x.o.x.o.x.o.x.o.', 5)]))
    d7, d8 = groove(8, dk, ds, fk, fs)
    sect(S, pT,                                          # full: brass lead, flute above, drums
         c1=voice(th, 'fanfare', 13),
         c2=voice(th, 'flute', 8),
         c3=pad(pT, 1, 'strings', 53, 69, 11),
         c4=pad(pT, ('i', 7), 'choir', 48, 64, 9),
         c5=bass(pT, ['1 . 5 1 . 5 8 5', '1 1 5 1 5 1 5 8'] * 4, 12, 'bass', v=9, g=0.8),
         c6=arp(pT, '0 1 2 3 4 3 2 1', 12, 'harp', 50, v=8),
         c7=d7, c8=d8)
    sect(S, pC,
         c1=voice(bars(FIN_CODA, 4), 'fanfare', 12),
         c2=voice(harm(bars(FIN_CODA, 4), DM, -2), 'horn', 8),
         c3=pad(pC, 1, 'strings', 53, 69, swell(0, 4 * BAR, 11, 6)),
         c4=pad(pC, ('i', 7), 'choir', 48, 64, swell(0, 4 * BAR, 9, 4)),
         c5=bass(pC, ['1 - - - 5 - - -', '1 - - - 5 - - -', '1 - - - - - - -', '1 - - - - - - -'], 12, 'bass', v=8),
         c6=arp(pC, '0 1 2 3 2 1 2 3', 12, 'harp', 50, v=swell(0, 4 * BAR, 8, 3)),
         c7=perc(4, [('timp', ['X...............', '................', 'X...............', '................'], 11)]),
         c8=perc(4, [('crash', ['X...............', '................'], 8)]))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S



# ------------------------------------------------------------------------------------------ jingles
def one(p, inst, v, d, t=0):
    sq = Seq(); sq.append(Ev(t, d, p, v, inst)); sq.len = t + d
    return sq


def jingle(name, bpm, total, **ch):
    S = Song(name, bpm, loop=False, total=total)
    for n, sq in ch.items():
        assert sq.len <= total, '%s channel %s is %d ticks of %d' % (name, n, sq.len, total)
        S.put(int(n[1:]), 0, sq)
    return S


def whole(pr, sel, inst, lo, hi, v, total):
    """a held chord tone for the whole jingle"""
    sq = pad(pr, sel, inst, lo, hi, v)
    for e in sq:
        e.d = total - e.t
    sq.len = total
    return sq


def song_victory():
    pr = Prog('D G.A7 D')
    ld = bars("o4 d8 f+8 a8 o5 d8 f+4 d4 | o4 g8 b8 o5 d4 o4 e8 a8 o5 c+4 | o5 d1", 3)
    return jingle('victory', 132, 288,
                  c1=voice(ld, 'fanfare', 13),
                  c2=voice(harm(ld, DM, -2, pr), 'horn', 9),
                  c3=pad(pr, 1, 'strings', 53, 69, 9),
                  c4=pad(pr, 0, 'bass', 38, 50, 11),
                  c5=perc(3, [('timp', ['x...x...x.x.x...', 'x...x...x...x...', 'X...............'], 11)]),
                  c6=perc(3, [('crash', ['................', '................', 'X...............'], 8)]),
                  c7=voice(cat(rests(2 * BAR), mel('o5 d16 f+16 a16 o6 d16 f+16 a16 d4. r4')), 'chime', 5))


def song_levelup():
    pr = Prog('D')
    return jingle('levelup', 120, 96,
                  c1=voice(mel('o4 d16 f+16 a16 o5 d16 f+16 a16 a2 r8'), 'chime', 11),
                  c2=voice(mel('o3 d4 a4 o4 d2'), 'strings', 8),
                  c3=voice(mel('o2 d1'), 'bass', 9))


def song_rest():
    pr = Prog('F')
    return jingle('rest', 60, 96,
                  c1=voice(mel('o4 f4 g4 a2'), 'flute', 8),
                  c2=arp(pr, '0 1 2 1 2 1 0 .', 12, 'lull', 53, v=swell(0, 96, 7, 3), g=1.0),
                  c3=whole(pr, 1, 'strings', 53, 69, 6, 96),
                  c4=whole(pr, 0, 'bass', 38, 50, 6, 96))


def song_gameover():
    pr = Prog('Dm Dm')
    return jingle('gameover', 76, 192,
                  c1=voice(bars("o4 a4. g8 f4 d4 | o4 e4 f4 d2", 2), 'oboe', 11),
                  c2=voice(bars("o3 a2 f2 | o3 e2 f2", 2), 'strings', 9),
                  c3=whole(pr, ('i', 7), 'choir', 50, 64, 9, 192),
                  c4=whole(pr, 0, 'sub', 26, 38, 11, 192),
                  c5=cat(one(60, 'timp', 12, 24), rests(72), one(60, 'timp', 11, 24)))


def song_join():
    p = Prog('D'); p.seg = [(0, 144, Chord('D'))]; p.len = 144
    ld = mel('o4 d8 e8 f+8 a4 o5 d2. r8')
    return jingle('join', 120, 144,
                  c1=voice(ld, 'flute', 12),
                  c2=voice(harm(ld, DM, -2, p), 'horn', 8),
                  c3=whole(p, 1, 'strings', 53, 69, 8, 144),
                  c4=whole(p, 0, 'bass', 38, 50, 10, 144),
                  c5=cat(one(60, 'timp', 11, 24), rests(48), one(60, 'timp', 10, 24)),
                  c6=voice(mel('o3 d16 a16 o4 d16 f+16 a16 o5 d16 f+16 a16 d16 f+16 a16', l=16), 'harp', 8))


def song_treasure():
    return jingle('treasure', 120, 84,
                  c1=voice(mel('o4 f+16 a16 o5 d16 f+16 a16 o6 d4.'), 'chime', 10),
                  c2=voice(mel('o4 a4. o5 d2'), 'flute', 7),
                  c3=voice(mel('o3 d2.'), 'bass', 8))



# ------------------------------------------------------------------------------------------ chapters 2 and 3
AP = {9, 10, 1, 2, 4, 5, 7}          # A Phrygian dominant
AH = {9, 11, 0, 2, 4, 5, 8}          # A harmonic minor
BM = {11, 1, 2, 4, 6, 7, 9}          # B minor / D major
CH = {0, 2, 3, 5, 7, 8, 11}          # C harmonic minor
CP = {0, 1, 4, 5, 7, 8, 10}          # C Phrygian dominant
EP = {4, 5, 8, 9, 11, 0, 2}          # E Phrygian dominant


def wind(n, v=4, notes=(72, 67)):
    """gusts of noise, one for every two bars (the pitch only changes the colour)"""
    r = Seq(); r.len = n * BAR
    for k in range(0, n, 2):
        r.append(Ev(k * BAR, min(2, n - k) * BAR - 6, notes[(k // 2) % len(notes)], v, 'gust', 1.0))
    return r


# ------------------------------------------------------------------------------------------ canyon
# 108 bpm, A minor with A Phrygian dominant in B. Flute and reed, hand drums, a walking bass, wind.
CAN_A = ("o4 a4 o5 c4 e4. d8 | o5 c4 o4 b4 a2 | o4 g4 b4 o5 d4. c8 | o4 a4. g8 f2 | "
         "o5 e4. e8 a4 g8 e8 | o5 f4 e4 d2 | o5 b4. a8 g+4 b4 | o5 e4 o4 b4 o5 e2")
CAN_B = ("o5 e4. c+8 e4 a4 | o5 f4. d8 b-4 a4 | o5 e4 a4 o6 c+2 | o6 c+4 o5 b4 a4 e4 | "
         "o5 d4. e8 f4 a4 | o5 g4. a8 b-4 o6 d4 | o6 c4 o5 b-4 f2 | o5 e4. f8 e4 c+4")
CAN_T = "o5 e4. e8 a4 g8 e8 | o5 f4 e4 d2 | o5 b4. a8 g+4 b4 | o5 a1"


def song_canyon():
    S = Song('canyon', 108)
    pI, pA, pB, pT = Prog('Am Am F E7'), Prog('Am Am G F Am Dm E7 E7'), Prog('A Bb A A Dm Gm Bb A'), Prog('Am Dm E7 Am')
    hA, hB, hI, hT = bars(CAN_A, 8), bars(CAN_B, 8), bars("o5 c2 a2 | o5 g+2 b2", 2), bars(CAN_T, 4)
    dk = [('dum', 'X...x.x.X...x...', 12), ('tomlo', '.......o.......o', 8)]
    dr = [('rim', '..x...x.....x.x.', 7), ('shaker', 'x.x.x.x.x.x.x.x.', 5)]
    fk = [('tomhi', 'x.x.x.x.xxxxxxxx', 10), ('dum', 'X...............', 12)]
    fr = [('shaker', 'xxxxxxxxxxxxxxxx', 6)]
    bsA = ['1 3 5 3', '1 5 8 a', '1 3 5 a', '1 3 5 a', '1 3 5 3', '1 5 3 a', '1 3 5 3', '1 5 7 a']
    bsB = ['1 5 3 5', '1 5 8 a', '1 3 5 3', '1 5 3 a', '1 3 5 3', '1 5 3 a', '1 5 3 5', '1 5 8 a']
    walk = lambda pr, p, v=9: bass(pr, p, 24, 'bass', v=v, g=0.85)
    pluck = lambda pr, p, v=7: arp(pr, p, 12, 'pluck', 55, v=v)
    # intro: hand drums and wind, a bass appears, the flute hints at the tune
    d7, d8 = groove(4, [('dum', 'X...x.x.X...x...', 11)], [('shaker', 'x.x.x.x.x.x.x.x.', 4)], fk, fr)
    sect(S, pI,
         c1=voice(cat(rests(2 * BAR), hI), 'flute', 9),
         c3=pad(pI, 2, 'swell', 55, 70, swell(0, 4 * BAR, 4, 9)),
         c4=pluck(pI, '. . 0 . . . 2 .', 6),
         c5=walk(pI, ['1 . . .', '1 . 5 .', '1 3 5 3', '1 5 3 a'], 8),
         c6=wind(4, 5),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, dr, fk, fr)
    sect(S, pA,                                          # A: the flute, the walking bass, strings in the wind
         c1=voice(hA, 'flute', 13),
         c3=pad(pA, 1, 'strings', 55, 70, 9),
         c4=pluck(pA, ['0 . 2 . 1 . 2 .', '0 . 2 . 1 . 2 1']),
         c5=walk(pA, bsA),
         c6=wind(8, 4),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, dr, fk, fr)
    sect(S, pB,                                          # B: Phrygian dominant, the oboe, a flute above
         c1=voice(hB, 'oboe', 12),
         c2=voice(harm(hB, AP, 2, pB), 'flute', 8),
         c3=pad(pB, 1, 'strings', 55, 70, 10),
         c4=pluck(pB, '0 1 2 1 0 1 2 3', 8),
         c5=walk(pB, bsB),
         c6=wind(8, 3),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, dr, fk, fr)
    sect(S, pA,                                          # A again: reed, harmony a third below
         c1=voice(hA, 'reed', 13),
         c2=voice(harm(hA, AH, -2, pA), 'flute', 9),
         c3=pad(pA, 1, 'horn', 55, 70, 8),
         c4=pluck(pA, ['0 . 2 . 1 . 2 .', '0 . 2 . 1 . 2 1'], 8),
         c5=walk(pA, bsA),
         c6=voice(hA, 'chime', 4),
         c7=d7, c8=d8)
    d7, d8 = groove(8, dk, dr, fk, fr)
    sect(S, pB,                                          # B again: the flute leads, the oboe below
         c1=voice(hB, 'flute', 13),
         c2=voice(harm(hB, AP, -2, pB), 'oboe', 9),
         c3=pad(pB, 1, 'strings', 55, 70, 11),
         c4=pluck(pB, '0 1 2 1 0 1 2 3', 8),
         c5=walk(pB, bsB),
         c6=wind(8, 4),
         c7=d7, c8=d8)
    d7, d8 = groove(4, dk, dr, fk, fr)
    sect(S, pT,
         c1=voice(hT, 'reed', 13),
         c2=voice(harm(hT, AH, -2, pT), 'flute', 9),
         c3=pad(pT, 1, 'strings', 55, 70, 9),
         c4=pluck(pT, '0 . 2 . 1 . 2 .', 7),
         c5=walk(pT, ['1 3 5 3', '1 3 5 3', '1 5 7 a', '1 . 5 .']),
         c6=wind(4, 4),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ marsh
# 72 bpm, every bar is 12/8 (four beats of three triplet eighths): F major, B in D dorian.
# Marimba arpeggios, flute, water drops.
MAR_A = ("o5 c2 a12 g12 a12 f4 | o5 e4. d8 c2 | o5 d2 f12 a12 f12 d4 | o5 d4. c8 o4 b-2 | "
         "o5 c2 a12 b-12 a12 g4 | o5 g4. e8 c2 | o5 d4 g4 b-4 a12 g12 f12 | o5 e2. c4")
MAR_B = ("o5 a2 f12 a12 f12 d4 | o5 g4 b12 a12 g12 d2 | o5 f4 a4 o6 d4. c8 | o6 c4 o5 g4 e2 | "
         "o5 f4 a4 o6 c2 | o5 e4 g4 o6 c4 e4 | o6 d2 o5 b12 a12 g12 b4 | o5 a2 g12 f12 e12 f4")
MAR_I = "o5 c4 e4 g4 e4 | o5 a4 g4 f2"


def song_marsh():
    S = Song('marsh', 72)
    pI, pA, pB = Prog('F C'), Prog('F C Dm Bb F C Gm C'), Prog('Dm G Dm C F C G Dm')
    hA, hB, hI = bars(MAR_A, 8), bars(MAR_B, 8), bars(MAR_I, 2)
    mal = lambda pr, p, v=7: arp(pr, p, 8, 'mallet', 55, v=v, g=0.9)
    pa = ['0 1 2 3 2 1 0 1 2 3 2 1', '0 2 1 2 3 2 1 2 0 2 1 2']
    drops = lambda pr, v=5: arp(pr, ['. . . . . 2 . . . . 3 .', '. . 3 . . . . . 2 . . .'], 8, 'drop', 67, v=v, g=1.0)
    bl = lambda pr, p, v=8: bass(pr, p, 8, 'bass', v=v, g=0.9)
    bp = ['1 - - 5 - - 8 - - 5 - -', '1 - - 5 - - 3 - - 5 - -']

    def drums(n, vol=8, vs=5):
        return (perc(n, [('tomlo', 'X.....x.....', vol)], step=8),
                perc(n, [('shaker', 'x.ox.ox.ox.o', vs)], step=8))

    d7, d8 = drums(2, 6, 3)
    sect(S, pI,                                          # intro: water drops and the marimba
         c1=voice(hI, 'flute', 9),
         c3=pad(pI, 1, 'strings', 53, 69, swell(0, 2 * BAR, 3, 8)),
         c4=mal(pI, pa, 6),
         c5=bl(pI, bp, 6),
         c6=drops(pI, 5),
         c7=d7, c8=d8)
    d7, d8 = drums(8)
    sect(S, pA,                                          # A: the flute sings over the marimba
         c1=voice(hA, 'flute', 12),
         c3=pad(pA, 1, 'strings', 53, 69, 8),
         c4=mal(pA, pa),
         c5=bl(pA, bp),
         c6=drops(pA, 5),
         c7=d7, c8=d8)
    d7, d8 = drums(8)
    sect(S, pB,                                          # B: dorian, higher, a clarinet beneath
         c1=voice(hB, 'flute', 13),
         c2=voice(harm(hB, FM, -2, pB), 'clarinet', 7),
         c3=pad(pB, 1, 'strings', 53, 69, 9),
         c4=mal(pB, pa, 8),
         c5=bl(pB, bp),
         c6=voice(hB, 'chime', 4),
         c7=d7, c8=d8)
    d7, d8 = drums(8)
    sect(S, pA,                                          # A again, with the harmony and an epiano
         c1=voice(hA, 'flute', 13),
         c2=voice(harm(hA, FM, -2, pA), 'clarinet', 8),
         c3=pad(pA, 1, 'strings', 53, 69, 9),
         c4=arp(pA, pa, 8, 'lull', 53, v=5, g=1.0),
         c5=bl(pA, bp),
         c6=mal(pA, ['. . . 2 . . . 1 . . . 2', '. . . 1 . . . 2 . . . 1'], 5),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ tower
# 92 bpm, B minor, a clock that never stops: tick and tock, a sixteenth-note epiano ostinato, bells.
TOW_A = ("o5 f+4 d8 f+8 b4 a8 f+8 | o5 g4 f+8 d8 b4 d4 | o5 e4 c+8 e8 a4 g+8 a8 | o5 c+4 o4 a4 f+2 | "
         "o5 f+4 d8 f+8 b4 o6 d4 | o6 d4 c+8 o5 b8 g4 f+4 | o5 e4 g4 b4 g8 e8 | o5 c+4 e4 a+2")
TOW_B = ("o5 a4 f+8 a8 o6 d4 c+8 o5 b8 | o5 a4 o6 c+4 e2 | o6 d4. b8 g4 b4 | o6 f+4 d4 o5 a2 | "
         "o5 b4 d8 f+8 b4 o6 d4 | o6 g4 f+8 d8 b4 d4 | o5 a4 o6 c+4 e4 c+4 | o5 a+4 c+4 f+2")


def song_tower():
    S = Song('tower', 92)
    pI = Prog('Bm Bm GM7 F#7')
    pA = Prog('Bm GM7 A F#m Bm GM7 Em F#7')
    pB = Prog('D A GM7 D Bm GM7 A F#7')
    hA, hB = bars(TOW_A, 8), bars(TOW_B, 8)
    hI = bars("o5 b2 a2 | o5 c+4 e4 a+2", 2)
    osc = lambda pr, v, p='0 1 2 1 0 1 2 1 0 1 2 1 0 1 2 3': arp(pr, p, 6, 'lull', 50, v=v, g=0.7)
    ticks = [('tick', 'x...x...x...x...', 8), ('tock', '..x...x...x...x.', 8)]
    low = [('dum', 'X.......x.......', 8)]
    bs = ['1 . 1 . 5 . 1 .', '1 . 1 . 5 . 8 .']
    bb = lambda pr, v=8: bass(pr, bs, 12, 'bass', v=v, g=0.6)
    d7, d8 = perc(4, ticks), perc(4, [('dum', ['X...............', '................'], 5)])
    sect(S, pI,                                          # intro: only the clock, then the ostinato
         c1=voice(cat(rests(2 * BAR), hI), 'piano2', 8),
         c3=pad(pI, 1, 'choir', 50, 66, swell(0, 4 * BAR, 3, 7)),
         c4=cat(rests(BAR), cut(osc(pI, swell(0, 4 * BAR, 2, 8)), BAR, 4 * BAR)),
         c5=cat(rests(2 * BAR), cut(bb(pI, 6), 2 * BAR, 4 * BAR)),
         c6=voice(chime_line(pI), 'chime', 4),
         c7=d7, c8=d8)
    d7, d8 = perc(8, ticks), perc(8, low)
    sect(S, pA,                                          # A: piano melody over the clockwork
         c1=voice(hA, 'piano2', 12),
         c3=pad(pA, 1, 'choir', 50, 66, 6),
         c4=osc(pA, 6),
         c5=bb(pA),
         c6=voice(chime_line(pA), 'chime', 5),
         c7=d7, c8=d8)
    d7, d8 = perc(8, ticks), perc(8, low)
    sect(S, pB,                                          # B: the bells take over, the key brightens to D
         c1=voice(hB, 'chime', 13),
         c2=voice(harm(hB, BM, -2, pB), 'oboe', 7),
         c3=pad(pB, 1, 'strings', 50, 66, 8),
         c4=osc(pB, 6, '0 2 1 2 0 2 1 2 0 2 1 2 0 2 1 3'),
         c5=bb(pB, 9),
         c6=voice(chime_line(pB), 'chime', 5),
         c7=d7, c8=d8)
    d7, d8 = perc(8, ticks), perc(8, low + [('shaker', 'x.x.x.x.x.x.x.x.', 4)])
    sect(S, pA,                                          # A again: piano with a flute an octave above
         c1=voice(hA, 'piano2', 12),
         c2=voice(hA, 'flute', 6, oct=1),
         c3=pad(pA, 1, 'choir', 50, 66, 7),
         c4=osc(pA, 6),
         c5=bb(pA, 9),
         c6=voice(chime_line(pA), 'chime', 5),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ palace
# 72 bpm, C harmonic minor, B section in C Phrygian dominant. Choir, timpani, a low reed.
PAL_A = ("o4 g2 o5 c2 | o5 e-4. d8 c2 | o5 f4 a-4 c4 e-4 | o4 b2 o5 d2 | "
         "o5 e-2 c4 a-4 | o5 c2 a-4 f4 | o4 b4 o5 d4 f4 d4 | o5 c1")
PAL_B = ("o5 e2 g4 e4 | o5 d-2 f4 a-4 | o5 g2. e4 | o5 c2 e4 d-4 | "
         "o5 c2. a-4 | o5 a-2 f4 d-4 | o5 g2 b-4 g4 | o5 e2 c2")
PAL_C = "o5 e-2 c2 | o5 c2 a-2 | o4 b2 o5 d2 | o5 c1"


def song_palace():
    S = Song('palace', 72)
    pI, pA = Prog('Cm Cm Fm G7'), Prog('Cm Cm Fm G7 Ab Fm G7 Cm')
    pB, pC = Prog('C Db C C Fm Db C7 C'), Prog('Cm Fm G7 Cm')
    hA, hB, hC = bars(PAL_A, 8), bars(PAL_B, 8), bars(PAL_C, 4)
    hI = bars("o4 f2 a-2 | o4 b1", 2)
    th = lambda: [('timp', ['X...............', '................', 'x.......x.......', '................'], 10)]
    cr = lambda: [('crash', ['X...............', '................'], 6)]
    bsl = lambda pr, v=9: bass(pr, '1 - - - - - - -', 12, 'sub', base=28, v=v)
    bsp = lambda pr, v=6: bass(pr, '1 - - - - - 5 -', 12, 'bass', base=36, v=v, g=0.9)
    sect(S, pI,                                          # intro: the heartbeat of the buried hall
         c1=voice(cat(rests(2 * BAR), hI), 'oboe', 9),
         c3=pad(pI, 1, 'choir', 53, 67, swell(0, 4 * BAR, 4, 10)),
         c4=pad(pI, ('i', 7), 'choir', 46, 62, swell(0, 4 * BAR, 4, 9)),
         c5=bsl(pI, 8),
         c6=arp(pI, '0 . . . 2 . . .', 12, 'harp', 50, v=swell(0, 4 * BAR, 4, 7)),
         c7=perc(4, th()), c8=perc(4, cr()))
    sect(S, pA,                                          # A: a hymn on the reed, the choir beneath
         c1=voice(hA, 'reed', 13),
         c2=voice(harm(hA, CH, -2, pA), 'strings', 8),
         c3=pad(pA, 1, 'choir', 53, 67, 11),
         c4=pad(pA, ('i', 7), 'choir', 46, 62, 9),
         c5=bsl(pA),
         c6=arp(pA, '0 . 1 . 2 . 1 .', 12, 'harp', 50, v=6),
         c7=perc(8, th()), c8=perc(8, [('dum', ['................', 'x.......x.......'], 7)]))
    sect(S, pB,                                          # B: the sun king's march in the Phrygian dominant
         c1=voice(hB, 'oboe', 13),
         c2=voice(harm(hB, CP, -2, pB), 'horn', 9),
         c3=pad(pB, 1, 'choir', 53, 67, 13),
         c4=pad(pB, ('i', 7), 'strings', 46, 62, 9),
         c5=bsl(pB, 10),
         c6=bsp(pB),
         c7=perc(8, [('timp', ['X.......x.......', 'X.......x...x...'], 11), ('tomlo', '..........x.x...', 7)]),
         c8=perc(8, [('crash', ['X...............', '................'], 6), ('dum', '........x.......', 8)]))
    sect(S, pC,                                          # coda: the hymn again, fading into the dark
         c1=voice(hC, 'fanfare', 12),
         c2=voice(harm(hC, CH, -2, pC), 'horn', 8),
         c3=pad(pC, 1, 'choir', 53, 67, swell(0, 4 * BAR, 12, 7)),
         c4=pad(pC, ('i', 7), 'choir', 46, 62, swell(0, 4 * BAR, 10, 5)),
         c5=bsl(pC),
         c6=arp(pC, '0 . 1 . 2 . 1 .', 12, 'harp', 50, v=swell(0, 4 * BAR, 6, 3)),
         c7=perc(4, [('timp', ['X...............', '................', 'x.......x.......', '................'], 10)]),
         c8=perc(4, cr()))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ guardian
# 152 bpm, E Phrygian dominant. A relentless sixteenth-note gallop, four on the floor, a call and answer
# between three voices (fanfare, oboe, flute: the three guardians).
GUA_A = ("o4 e8 e8 g+8 b8 o5 e4 d8 c8 | o4 b8 o5 e8 f8 e8 g+4. e8 | o5 f8 f8 a8 o6 c8 o5 a4 f4 | o5 e4 d8 c8 o4 b4 g+4 | "
         "o5 a8 a8 c8 e8 a4 g8 e8 | o5 f8 f8 a8 c8 o6 f4 e8 c8 | o5 d8 d8 f8 a8 o6 d4 c8 o5 a8 | o5 b4. g+8 e2")
GUA_B = ("o5 e4. e8 a4 o6 c4 | o6 c4. c8 o5 a4 f4 | o5 f4. f8 a4 o6 d4 | o6 e2. d8 c8 | "
         "o5 a4. a8 o6 c4 e4 | o6 f4. e8 c4 o5 a4 | o5 g+4 b4 o6 e4 b4 | o6 e4 d8 c8 o5 b2")
GUA_T = "o5 e8 e8 g+8 b8 o6 e4 d8 c8 | o5 b8 o6 e8 f8 e8 g+4. e8 | o6 f8 f8 a8 o6 c8 o5 a4 f4 | o5 b8 b8 g+8 b8 o6 e2"


def song_guardian():
    S = Song('guardian', 152)
    pI, pA, pB = Prog('E E F E'), Prog('E E F E Am F Dm E'), Prog('Am F Dm E Am F E E')
    pT = Prog('E E F E')
    hA, hB = bars(GUA_A, 8), bars(GUA_B, 8)
    hT = bars("o5 e8 e8 g+8 b8 o6 e4 d8 c8 | o5 b8 o6 e8 f8 e8 g+4. e8 | o6 f8 f8 a8 c8 o5 a4 f4 | "
              "o5 b8 b8 g+8 b8 o6 e2", 4)
    kk = [('kick', ['X...X...X...X...', 'X...X...X...X.x.'], 12), ('timp', '......x.......x.', 8)]
    sn = [('snare', ['....X.......X...', '....X.......X.xx'], 10), ('hat', 'xoxoxoxoxoxoxoxo', 6)]
    fk = [('timp', 'x.x.x.x.xxxxxxxx', 11)]
    fs = [('snare', 'x.x.x.x.xxxxxxxx', 10)]
    gal = ['1 1 8 1 1 1 8 1 1 1 8 1 1 5 8 a', '1 1 8 1 1 1 8 1 1 1 8 1 5 1 5 a']
    gl = lambda pr, v=9: bass(pr, gal, 6, 'rbass', v=v, g=0.7)
    ost = lambda pr, v=6: arp(pr, '0 . 2 . 1 . 2 . 0 . 2 . 1 . 2 3', 6, 'pluck', 55, v=v, g=0.8)
    d7, d8 = groove(4, kk, sn, fk, fs)
    sect(S, pI,                                          # intro: the gallop and the stabs
         c1=voice(cat(rests(2 * BAR), cut(hA, 2 * BAR, 4 * BAR)), 'oboe', 9),
         c3=pad(pI, ('i', 7), 'choir', 52, 66, swell(0, 4 * BAR, 6, 12)),
         c4=pad(pI, 1, 'strings', 56, 70, swell(0, 4 * BAR, 4, 9)),
         c5=gl(pI, 9), c6=ost(pI, 5),
         c7=d7, c8=d8)
    d7, d8 = groove(8, kk, sn, fk, fs)
    sect(S, pA,                                          # A: the first guardian, brass
         c1=voice(hA, 'fanfare', 12),
         c2=voice(harm(hA, EP, -2, pA), 'horn', 8),
         c3=pad(pA, ('i', 7), 'choir', 52, 66, 11),
         c4=pad(pA, 1, 'strings', 56, 70, 9),
         c5=gl(pA), c6=ost(pA),
         c7=d7, c8=d8)
    d7, d8 = groove(8, kk, sn, fk, fs)
    sect(S, pB,                                          # B: the second answers, high on the oboe
         c1=voice(hB, 'oboe', 13),
         c2=voice(harm(hB, EP, -2, pB), 'fanfare', 9),
         c3=pad(pB, ('i', 7), 'choir', 52, 66, 12),
         c4=pad(pB, 1, 'strings', 56, 70, 9),
         c5=gl(pB), c6=ost(pB, 7),
         c7=d7, c8=d8)
    d7, d8 = groove(8, kk, sn, fk, fs)
    sect(S, pA,                                          # A: the third, on the flute, over all of them
         c1=voice(hA, 'flute', 13),
         c2=voice(harm(hA, EP, -2, pA), 'oboe', 8),
         c3=pad(pA, ('i', 7), 'choir', 52, 66, 10),
         c4=pad(pA, 1, 'strings', 56, 70, 9),
         c5=gl(pA), c6=ost(pA, 7),
         c7=d7, c8=d8)
    d7, d8 = groove(8, kk, sn, fk, fs)
    sect(S, pB,                                          # B: all three together
         c1=voice(hB, 'fanfare', 12),
         c2=voice(hB, 'flute', 8, oct=1),
         c3=pad(pB, ('i', 7), 'choir', 52, 66, 13),
         c4=pad(pB, 1, 'horn', 56, 70, 8),
         c5=gl(pB), c6=ost(pB, 8),
         c7=d7, c8=d8)
    d7, d8 = groove(4, kk, sn, fk, fs)
    sect(S, pT,
         c1=voice(hT, 'fanfare', 12),
         c2=voice(harm(hT, EP, -2, pT), 'horn', 8),
         c3=pad(pT, ('i', 7), 'choir', 52, 66, 12),
         c4=pad(pT, 1, 'strings', 56, 70, 9),
         c5=gl(pT), c6=ost(pT, 7),
         c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ two more jingles
def song_tool():
    """3 s at 120 bpm: a bright D major fanfare, the motif's rise in the last notes"""
    ld = mel("o4 d16 f+16 a16 o5 d4 f+8 a8 o6 d2. r16")
    p = Prog('D')
    return jingle('tool', 120, 144,
                  c1=voice(ld, 'fanfare', 13),
                  c2=voice(harm(ld, DM, -2, p), 'horn', 8),
                  c3=voice(mel("o4 f+2 a2 o5 d2"), 'strings', 9),
                  c4=voice(mel("o2 d4 o3 a4 o2 d4 o3 a4 o3 d2"), 'bass', 10),
                  c5=cat(one(60, 'timp', 12, 24), rests(48), one(60, 'timp', 11, 24), rests(24), one(60, 'timp', 12, 24)),
                  c6=cat(rests(66), voice(mel("o6 d16 f+16 a16 o7 d4."), 'chime', 7)),
                  c7=cat(rests(66), one(60, 'crash', 7, 6)))


def song_seal():
    """5 s at 72 bpm: a slow C minor cadence on brass and choir, ending in C major"""
    return jingle('seal', 72, 144,
                  c1=voice(mel("o4 g4 o5 c4 e-4 d4 c2"), 'fanfare', 12),
                  c2=voice(mel("o4 e-2 e-4 d4 e2"), 'choir', 10),
                  c3=voice(mel("o4 g2 c4 b4 g2"), 'choir', 9),
                  c4=voice(mel("o2 c2 a-4 g4 c2"), 'sub', 11),
                  c5=cat(one(60, 'timp', 12, 24), rests(72), one(60, 'timp', 11, 48)),
                  c6=cat(rests(96), one(60, 'crash', 7, 24)),
                  c7=cat(rests(96), voice(mel("o6 c2"), 'chime', 5)),
                  c8=voice(mel("o3 c1 ^2"), 'swell', 7))



# ------------------------------------------------------------------------------------------ effects
SFX = [
    ('cursor',   ['@blip o5 l32 a']),
    ('confirm',  ['@blip o5 l32 a >e8']),
    ('cancel',   ['@blip o5 l32 e <a8']),
    ('buzz',     ['@rasp o3 l16 e- r32 e-']),
    ('text',     ['@tink o5 l48 g']),
    ('slash',    ['@swish o5 l16 c', '@crack o6 l32 e r32']),
    ('hit',      ['@thud o3 l16 c', '@crack o5 l32 g']),
    ('crit',     ['@thud o3 l8 c', '@crack o5 l16 g', 'r32 @bell o5 l32 a >e8']),
    ('hurt',     ['@thud o2 l8 g', '@rasp o3 l32 d- c8']),
    ('bolt',     ['@zap o6 l8 g', '@crack o6 l32 c r32 c r16 c']),
    ('fire',     ['@whoosh o4 l4 c', '@crack o6 l32 g r16 e r32 g r16 c']),
    ('ice',      ['@ping o6 l32 e a >c+ e8', 'r16 @bell o6 l32 b >e8']),
    ('spark',    ['@ping v15 o6 l64 g >c e g c e8']),
    ('heal',     ['@shine o5 l16 c e g >c8', 'r16 @bell v8 o6 l16 e g8']),
    ('guard',    ['@thud o3 l16 g', '@bell v9 o5 l32 g >c8']),
    ('poof',     ['@puff o4 l8 c', '@thud o3 l16 d']),
    ('coin',     ['@blip o5 l32 b >e8']),
    ('chest',    ['@creak o3 l8 e', 'r8 @bell o5 l16 g >c e g8']),
    ('door',     ['@thud o2 l8 g', '@whoosh o4 l8 c']),
    ('switchon', ['@tink o4 l32 c', 'r32 @shine o4 l16 e a >e8']),
    ('light',    ['@shine o4 l8 d f+ a >d4', '@glow o3 l4 d a', '@whoosh o5 l4 c']),
    ('step',     ['@thud o3 l32 e r32 e']),
    ('ready',    ['@tink v9 o6 l32 e a']),
    ('save',     ['@bell o5 l16 e a >e a8']),
    ('roar',     ['@growl o2 l2 c', '@rumble o3 l2 c', '@thud o2 l8 c']),
    ('run',      ['@crack v15 o5 l32 c r16 c r16 c r16 c r16 c']),
    ('push',     ['@rumble o3 l8 c l16 d', '@thud o2 l16 g r8 l32 g']),
    ('smash',    ['@thud o2 l8 c', '@crack o6 l32 g r32 e r16 c r32 g r16 e', '@rumble o4 l8 e']),
    ('burn',     ['@whoosh o4 l4 e', '@crack o6 l32 g r16 c r32 e r16 g r32 c r16 e r32 g r16 c', 'r8 @glow v8 o3 l8 e']),
    ('splash',   ['@whoosh o5 l16 c l8 e', '@puff o4 l8 c', 'r16 @drop o5 l32 g e >c <g8']),
    ('unlock',   ['@tink v15 o6 l32 c r32 e r16 c r32 e', 'r8 @thud o3 l32 g r16 g', 'r4 @bell o5 l16 e >c8']),
    ('secret',   ['@shine o5 l32 c e g >c e g >c8', 'r32 @bell v8 o6 l32 c e g8']),
    ('fail',     ['@ping o5 l16 a- e-8', '@thud o3 l8 c']),
]


def sfx_text():
    out = []
    for name, lines in SFX:
        out.append('sfx %s' % name)
        for i, l in enumerate(lines):
            out.append('%d: %s' % (i + 1, l))
        out.append('end')
    return '\n'.join(out) + '\n'


# ------------------------------------------------------------------------------------------ output
# ------------------------------------------------------------------------------------------ qamar
# 66 bpm, E minor with a bright sixth now and then, the middle in G: a town that has never seen a morning. A harp, a flute, and
# much air between the notes.
QAM_A = ("o4 b2 o5 e4. f+8 | o5 g2 e2 | o5 d4. e8 d4 o4 b4 | o5 d2. r4 | "
         "o4 b2 o5 e4. g8 | o5 b2 g4 e4 | o5 c4. d8 e4 c4 | o4 b2. r4")
QAM_B = ("o5 d2 g4. a8 | o5 b2 a4 g4 | o5 e4. f+8 g4 e4 | o5 e2 d+2 | "
         "o5 c4. e8 a4 g4 | o5 f+2 d2 | o5 g4 f+4 e4 b4 | o5 e1")


def song_qamar():
    S = Song('qamar', 66)
    pI = Prog('Em C')
    pA = Prog('Em C G D Em Em Am B7')
    pB = Prog('G G C B7 Am D Em.B7 Em')
    hA, hB = bars(QAM_A, 8), bars(QAM_B, 8)
    harp = lambda pr, v: arp(pr, ['0 2 3 4 5 4 3 2', '0 2 3 5 4 3 2 3'], 12, 'harp', 40, v=v, g=1.0)
    low = lambda pr, v: bass(pr, '1 - - - 5 - - -', 12, 'bass', v=v)
    sect(S, pI, c4=harp(pI, swell(0, 2 * BAR, 6, 9)), c5=rests(pI.len), c6=voice(chime_line(pI), 'chime', 4))
    sect(S, pA,
         c1=voice(hA, 'flute', 11),
         c3=pad(pA, 1, 'strings', 50, 66, 7),
         c4=harp(pA, 9), c5=low(pA, 6), c6=voice(chime_line(pA), 'chime', 4))
    sect(S, pB,
         c1=voice(hB, 'oboe', 10),
         c2=voice(harm(hB, {4, 6, 7, 9, 11, 0, 2}, -2, pB), 'flute', 6),
         c3=pad(pB, 1, 'choir', 50, 66, 7),
         c4=harp(pB, 9), c5=low(pB, 7), c6=voice(chime_line(pB), 'chime', 5))
    sect(S, pA,
         c1=voice(hA, 'piano2', 12),
         c2=voice(hA, 'flute', 5, oct=1),
         c3=pad(pA, 1, 'strings', 50, 66, 6),
         c4=harp(pA, 8), c5=low(pA, 6), c6=voice(chime_line(pA), 'chime', 4))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ loom
# 88 bpm, D minor: over and under, two marimba hands that never rest, the shuttle knocking from side to side, and over it a tune
# that somebody hummed at work.
LOM_A = ("o4 a2 o5 d4 f4 | o5 e4. d8 o4 a2 | o4 b-4 o5 d4 g4 f4 | o5 e1 | "
         "o4 a2 o5 d4 f4 | o5 a4. g8 f2 | o5 g4 f4 e4 c+4 | o5 d1")
LOM_B = ("o5 f2 a4. g8 | o5 e2 c2 | o5 d4. e8 f4 g4 | o5 a2. r4 | "
         "o5 b-4. a8 g4 f4 | o5 e4 f4 g2 | o5 f4 e4 d4 o4 a4 | o4 a2 o5 c+2")


def song_loom():
    S = Song('loom', 88)
    pI = Prog('Dm Dm Gm A7')
    pA = Prog('Dm Am Gm A7 Dm Dm A7 Dm')
    pB = Prog('F C Bb F Gm C Dm A7')
    hA, hB = bars(LOM_A, 8), bars(LOM_B, 8)
    hand = lambda pr, v: arp(pr, ['0 3 1 3 2 3 1 3 0 3 1 3 2 3 1 3', '3 0 3 1 3 2 3 1 3 0 3 1 3 2 3 1'], 6, 'drop', 50, v=v, g=0.7, accent=(4, 2))
    foot = lambda pr, v: bass(pr, ['1 . . 1 5 . . .', '1 . . 1 5 . 8 .'], 12, 'bassb', v=v, g=0.6)
    knock = [('tick', 'x.......x.......', 7), ('tock', '....x.......x...', 7)]
    sect(S, pI, c4=hand(pI, swell(0, 4 * BAR, 4, 7)), c5=cat(rests(2 * BAR), cut(foot(pI, 6), 2 * BAR, 4 * BAR)), c7=perc(4, knock))
    for lead, up, v in (('oboe', None, 11), ('piano2', 'flute', 11)):
        sect(S, pA,
             c1=voice(hA, lead, v),
             c2=voice(hA, up, 5, oct=1) if up else rests(pA.len),
             c3=pad(pA, 1, 'choir', 48, 64, 6),
             c4=hand(pA, 7), c5=foot(pA, 7), c7=perc(8, knock))
        sect(S, pB,
             c1=voice(hB, 'flute' if up is None else 'oboe', 11),
             c2=rests(pB.len) if up is None else voice(harm(hB, {2, 4, 5, 7, 9, 10, 0}, -2, pB), 'flute', 6),
             c3=pad(pB, 1, 'strings', 50, 66, 7),
             c4=hand(pB, 7), c5=foot(pB, 8), c7=perc(8, knock + [('shaker', 'x.x.x.x.x.x.x.x.', 3)]))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ marsa
# 76 bpm, A dorian, C major in B: a hauling song with nobody left to haul. The harp rocks like a boat at its rope.
MAR_A = ("o4 a4. b8 o5 c4 e4 | o5 d4. c8 o4 b2 | o4 g4. a8 b4 o5 d4 | o5 e2. r4 | "
         "o5 e4. d8 c4 o4 a4 | o4 b4 o5 d4 f+4. e8 | o5 e4 d4 o4 b4 g4 | o4 a1")
MAR_B = ("o5 g4. e8 c4 e4 | o5 g2 a4 g4 | o5 f+4. d8 o4 a4 o5 d4 | o5 e2. r4 | "
         "o5 c4. d8 e4 g4 | o5 a4 g4 e2 | o5 d4 e4 f+4 d4 | o5 e2 o4 b2")


def song_marsa():
    S = Song('marsa', 76)
    pI = Prog('Am D')
    pA = Prog('Am G G Em Am Bm G Am')
    pB = Prog('C C D Em C Am D E')
    hA, hB = bars(MAR_A, 8), bars(MAR_B, 8)
    rock = lambda pr, v: arp(pr, ['0 2 4 2 3 2 4 2', '0 2 4 5 4 2 3 2'], 12, 'harp', 45, v=v, g=1.0)
    low = lambda pr, v: bass(pr, '1 - - 5 - - 1 -', 12, 'bass', v=v)
    rope = [('tock', 'x.....x...x.....', 5), ('shaker', '....x.......x...', 3)]
    sect(S, pI, c4=rock(pI, swell(0, 2 * BAR, 5, 9)), c5=rests(pI.len), c7=perc(2, rope))
    for lead, up in (('reed', None), ('flute', 'oboe')):
        sect(S, pA,
             c1=voice(hA, lead, 11),
             c2=voice(harm(hA, {9, 11, 0, 2, 4, 6, 7}, -2, pA), up, 6) if up else rests(pA.len),
             c3=pad(pA, 1, 'strings', 50, 66, 6),
             c4=rock(pA, 8), c5=low(pA, 7), c7=perc(8, rope))
        sect(S, pB,
             c1=voice(hB, 'oboe' if up is None else 'piano2', 11),
             c2=rests(pB.len) if up is None else voice(hB, 'flute', 5, oct=1),
             c3=pad(pB, 1, 'choir', 50, 66, 6),
             c4=rock(pB, 8), c5=low(pB, 8), c7=perc(8, rope))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# ------------------------------------------------------------------------------------------ deep
# 52 bpm, C minor: under the Salt. Choir like a tide a long way off, drops, and something very large calling, twice a verse.
DEP_A = ("o4 c1 | o4 g2. f8 e-8 | o4 d1 | r1 | o4 e-1 | o4 b-2. a-4 | o4 g1 | r1")
DEP_B = ("r2 o5 c2 | o5 e-2. d4 | o5 c2 o4 a-2 | o4 b2. r4 | r2 o5 c2 | o5 f2. e-4 | o5 d2 o4 b2 | o5 c1")


def song_deep():
    S = Song('deep', 52)
    pA = Prog('Cm Cm G G Eb Bb G G')
    pB = Prog('Ab Ab Fm G Ab Fm G Cm')
    hA, hB = bars(DEP_A, 8), bars(DEP_B, 8)
    drop = lambda pr, v: drips(pr, ['0 . . 3 . . 2 .', '. 4 . . . 1 . .', '. . 5 . . . . 2'], 'drop', 63, v)
    low = lambda pr, v: bass(pr, '1 - - - - - - -', 12, 'bass', v=v)
    for turn in (0, 1):
        sect(S, pA,
             c1=voice(hA, 'choir', 11),
             c2=rests(pA.len) if turn == 0 else voice(hA, 'strings', 6, oct=1),
             c3=pad(pA, 1, 'strings', 43, 58, 6),
             c4=drop(pA, 7), c5=low(pA, 9), c6=wind(8, 3))
        sect(S, pB,
             c1=voice(hB, 'flute' if turn == 0 else 'oboe', 9),
             c2=rests(pB.len),
             c3=pad(pB, 1, 'choir', 46, 62, 6),
             c4=drop(pB, 6), c5=low(pB, 9), c6=wind(8, 3))
    S.melodic = [(1, 'lead')]
    return S


def build():
    songs = [song_title(), song_dunes(), song_cistern(), song_battle(), song_boss(), song_inn(), song_finale(),
             song_victory(), song_levelup(), song_rest(), song_gameover(), song_join(), song_treasure(),
             song_canyon(), song_marsh(), song_tower(), song_palace(), song_guardian(), song_tool(), song_seal(),
             song_qamar(), song_loom(), song_marsa(), song_deep()]
    return songs


DESC = {
    'marsa': 'A dorian, 76 bpm: a hauling song over a rocking harp',
    'deep': 'C minor, 52 bpm: a far choir, drops, and something very large calling',
    'qamar': 'E minor, the middle in G, 66 bpm: harp and flute, a town without a morning',
    'loom': 'D minor, 88 bpm: two marimba hands over and under, a knocking shuttle, a tune hummed at work',
    'title': 'D Phrygian dominant / D minor, 84 bpm: flute theme over choir and plucked triangle',
    'dunes': 'D minor, B section F major, 120 bpm: travelling song, hand drums',
    'cistern': 'E Phrygian, 60 bpm: dungeon, drips, sub bass, dissonant choir',
    'battle': 'C minor with G Phrygian dominant turns, 150 bpm',
    'boss': 'D Phrygian dominant, 160 bpm: 3+3+2 ostinato, chromatic bass, the theme in augmentation',
    'inn': 'F major, 60 bpm: lullaby of the theme, epiano and flute',
    'finale': 'D major, 100 bpm: the theme in the major, full and proud',
    'canyon': 'A minor / A Phrygian dominant, 108 bpm: flute and reed, hand drums, walking bass, wind',
    'marsh': 'F major / D dorian, 72 bpm in 12/8: marimba arpeggios, flute, water drops',
    'tower': 'B minor, 92 bpm: ticking clockwork ostinato, epiano and bells',
    'palace': 'C harmonic minor / Phrygian dominant, 72 bpm: choir, timpani, reed',
    'guardian': 'E Phrygian dominant, 152 bpm: sixteenth gallop, four on the floor, three voices',
    'tool': 'D major fanfare, 3 s', 'seal': 'C minor to C major, solemn fanfare, 5 s',
    'victory': 'D major fanfare', 'levelup': 'D major arpeggio', 'rest': 'F major, sleeping at the inn',
    'gameover': 'D minor, falling', 'join': 'D major, the motif rising', 'treasure': 'D major sparkle',
}


def main():
    songs = build()
    out = ['# qasira.tone -- music and sound effects of "Embers of Qasira" (V32SYNTH, format 1).',
           '# GENERATED by compose.py from melodies, chords and patterns; do not edit by hand, edit compose.py',
           '# (the song `town` comes from town.mml, which compose.py includes unchanged).', '',
           INSTRUMENTS, '# ---- sound effects ----', sfx_text(), '# ---- songs ----',
           open(os.path.join(HERE, 'town.mml')).read()]
    for s in songs:
        out.append('# %s: %s, %.1f s%s' % (s.name, DESC[s.name], s.seconds(), '' if s.loop else ' (no loop)'))
        out.append(s.text())
    text = '\n'.join(out)
    open(os.path.join(HERE, 'qasira.tone'), 'w').write(text)
    if LINT:
        for s in songs:
            for n, lab in getattr(s, 'melodic', []):
                lint(s, lab, s.ch[n].ev, s.chords)
        print('\n'.join(LINTLOG) or 'lint clean')
    for s in songs:
        print('%-9s %6.1f s' % (s.name, s.seconds()))


if __name__ == '__main__':
    main()
