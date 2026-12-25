#!/usr/bin/env python3
# compose.py -- writes kindling.tone, the music of "Kindling of Qasira: Before the Lamp" (V32SYNTH).
#
#   python3 compose.py            writes kindling.tone next to this file
#   python3 compose.py --lint     also checks the melodies against the chords
#
# The band and the tools are band.py, QASIRA's compose.py as it was. New here: title, workshop, hearths, naming, cellar, zero
# and kingsman; for chapter two skirmish (fights under the sky), scuffle (fights indoors), road and nonight; for chapter three ironroot, gallery, whisper and stumps. Two of them know something: `title` is the theme of the Great Lamp (QASIRA's finale) in the major, by one
# player, who stops in the middle because the rest of it has not been thought of yet; `kingsman` is the hymn of the buried
# palace, nine hundred years younger. `naming`, Tik's, is the tune of the town's windows, slowly, over his ticking.
import os
from band import *
import band

HERE = os.path.dirname(os.path.abspath(__file__))
GM = {7, 9, 11, 0, 2, 4, 6}; CM = {0, 2, 4, 5, 7, 9, 11}; AMH = {9, 11, 0, 2, 4, 5, 8}; EM = {4, 6, 7, 9, 11, 0, 3}


def low(pr, v, a='1 - - - 5 - - -', b='1 - - - 5 - - -'):
    return bass(pr, [a, b], 12, 'bass', v=v)


def song_title():
    """D major, 72: harp and one flute; half the theme, a breath, the half again with a second voice, and no ending"""
    S = Song('title', 72)
    half, ch = cut(band.major(band.THEME), 0, 4 * BAR), Prog('D D G A7')
    har = lambda pr, v: arp(pr, ['0 2 3 4 5 4 3 2', '0 2 3 5 4 5 3 2'], 12, 'harp', 43, v=v, g=1.0)
    sect(S, Prog('D G'), c4=har(Prog('D G'), swell(0, 2 * BAR, 5, 9)), c6=voice(chime_line(Prog('D G')), 'chime', 4))
    sect(S, ch, c1=voice(half, 'flute', 12), c3=pad(ch, 1, 'strings', 50, 66, 6), c4=har(ch, 9), c5=low(ch, 5), c6=voice(chime_line(ch), 'chime', 3))
    p = Prog('Bm G Em A7')
    m = bars("o5 d2 f+4 d4 | o4 b2. r4 | o5 e4. d8 o4 b4 g4 | o4 a2. r4", 4)
    sect(S, p, c1=voice(m, 'piano2', 11), c3=pad(p, 1, 'choir', 50, 66, 6), c4=har(p, 8), c5=low(p, 5), c6=voice(chime_line(p), 'chime', 3))
    sect(S, ch, c1=voice(half, 'piano2', 12), c2=voice(harm(half, DM, -2, ch), 'flute', 7), c3=pad(ch, 1, 'strings', 50, 66, 7), c4=har(ch, 9), c5=low(ch, 6),
         c6=voice(chime_line(ch), 'chime', 4))
    e = Prog('G A7 A7*2')
    sect(S, e, c1=cat(voice(bars("o5 d2 o4 b2 | o5 e1", 2), 'flute', 10), rests(2 * BAR)), c3=pad(e, 1, 'choir', 50, 66, swell(0, 4 * BAR, 7, 2)),
         c4=cat(cut(har(e, 8), 0, 2 * BAR), cut(har(e, 5), 2 * BAR, 3 * BAR), rests(BAR)))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


WS_A = ("o4 g8 r8 o5 c8 r8 e4 d8 c8 | o4 a4 o5 c8 e8 e4 c4 | o5 f4 e8 f8 a4 f4 | o5 d4. e8 d4 o4 b4 | "
        "o4 g8 r8 o5 c8 r8 e4 g8 e8 | o5 a4 g8 e8 c4 e4 | o5 d4 f4 g8 f8 d8 o4 b8 | o5 c2. r4")
WS_B = ("o5 a4. g8 f4 c4 | o5 g4. e8 c2 | o5 f4 a8 f8 d4 f4 | o5 e4 c+4 o4 a2 | "
        "o5 d4 f4 a4. f8 | o5 g4 b8 g8 d4 g4 | o5 e4 g8 e8 c4 e4 | o5 d2 g4 r4")


def song_workshop():
    """C major, 112: a song for busy hands; the anvil answers on the off beat"""
    S = Song('workshop', 112)
    pI, pA, pB = Prog('C F C G'), Prog('C Am F G C Am Dm.G C'), Prog('F C Dm A7 Dm G C G7')
    hA, hB = bars(WS_A, 8), bars(WS_B, 8)
    oom = lambda pr, v: bass(pr, ['1 . . . 5 . . .', '1 . . . 5 . 3 .'], 12, 'bassb', v=v, g=0.6)
    pah = lambda pr, v: arp(pr, '. 1 . 2 . 1 . 2', 12, 'pluck', 55, v=v, g=0.6)
    hit = [('tick', '....x.......x.x.', 7), ('tock', '..............x.', 5)]
    br = [('shaker', 'x.x.x.x.x.x.x.x.', 4), ('rim', '........x.......', 5)]
    sect(S, pI, c4=pah(pI, 8), c5=oom(pI, 8), c7=perc(4, hit), c8=rests(pI.len))
    for lead, second in (('clarinet', None), ('flute', 'clarinet')):
        sect(S, pA, c1=voice(hA, lead, 12), c2=voice(harm(hA, CM, -2, pA), second, 7) if second else rests(pA.len), c3=pad(pA, 1, 'strings', 52, 67, 5),
             c4=pah(pA, 8), c5=oom(pA, 8), c7=perc(8, hit), c8=perc(8, br))
        sect(S, pB, c1=voice(hB, 'piano2', 12), c2=voice(harm(hB, CM, -2, pB), 'horn', 6), c3=pad(pB, 1, 'strings', 52, 67, 6),
             c4=pah(pB, 8), c5=oom(pB, 8), c7=perc(8, hit), c8=perc(8, br))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


HE_A = ("o5 d4 o4 b8 o5 d8 g4. f+8 | o5 e4 g8 e8 c4 o4 g4 | o4 b4 o5 d8 e8 d4 o4 b4 | o4 a2 o5 d2 | "
        "o5 e4 g8 f+8 e4 o4 b4 | o5 c4. d8 e4 g4 | o5 f+4 e8 d8 o4 a4 o5 c4 | o4 b2. r4")
HE_B = ("o5 g2 e4 b4 | o5 b4. a8 f+2 | o5 e4 g4 o6 c4 o5 g4 | o5 g2 d2 | "
        "o5 c4 e8 a8 a4 g8 e8 | o5 g4. f+8 e2 | o5 e4 c8 e8 g4 e4 | o5 f+2 a4 r4")
HE_AC, HE_BC = 'G C G D Em C D G', 'Em Bm C G Am Em C D'


def song_hearths():
    """G major, 92: the small town; each time round another instrument has the tune, as every window has its own lamp"""
    S = Song('hearths', 92)
    pA, pB = Prog(HE_AC), Prog(HE_BC)
    hA, hB = bars(HE_A, 8), bars(HE_B, 8)
    har = lambda pr, v: arp(pr, ['0 2 3 2 4 2 3 2', '0 2 3 2 5 2 3 2'], 12, 'harp', 43, v=v, g=0.9)
    dr = [('dum', 'x.....x...x.....', 6), ('shaker', '....x.......x...', 4)]
    pI = Prog('G C')
    sect(S, pI, c4=har(pI, 8), c5=low(pI, 6))
    for a, b, v in (('flute', 'oboe', 12), ('mallet', 'clarinet', 12), ('piano2', 'flute', 12)):
        sect(S, pA, c1=voice(hA, a, v), c2=voice(harm(hA, GM, -2, pA), 'clarinet', 5) if a == 'piano2' else rests(pA.len),
             c3=pad(pA, 1, 'strings', 50, 66, 6), c4=har(pA, 8), c5=low(pA, 7), c8=perc(8, dr))
        sect(S, pB, c1=voice(hB, b, v - 1), c3=pad(pB, 1, 'choir', 50, 66, 6), c4=har(pB, 8), c5=low(pB, 7), c8=perc(8, dr))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


def song_naming():
    """G major, 63: the tune of the windows, slowly, on an epiano, and a small steady ticking under it"""
    S = Song('naming', 63)
    pI, pA = Prog('G C'), Prog(HE_AC)
    hA = bars(HE_A, 8)
    tk = [('tick', 'x.......x.......', 6), ('tock', '....x.......x...', 6)]
    lul = lambda pr, v: arp(pr, '0 2 3 4 3 2 3 2', 12, 'lull', 43, v=v, g=1.0)
    sect(S, pI, c4=lul(pI, 5), c7=perc(2, tk))
    sect(S, pA, c1=voice(hA, 'piano2', 11), c4=lul(pA, 5), c5=low(pA, 4, '1 - - - - - - -', '1 - - - - - - -'), c7=perc(8, tk))
    sect(S, pA, c1=voice(hA, 'flute', 10), c2=voice(harm(hA, GM, -2, pA), 'piano2', 6), c3=pad(pA, 1, 'strings', 50, 66, 6), c4=lul(pA, 5),
         c5=low(pA, 5, '1 - - - - - - -', '1 - - - - - - -'), c7=perc(8, tk))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


CE_A = ("o5 c2 o4 b4 a4 | o4 e2. r4 | o4 a2 o5 c4 o4 a4 | o4 g+2 b2 | o5 c2 e4 c4 | o5 d2 f4 d4 | o5 e4 d4 o4 b4 g+4 | o4 a1")
CE_B = ("o5 c2. a4 | o5 g2 e2 | o5 f4 e4 d4 o4 a4 | o5 c2 o4 a2 | o5 f2 e4 c4 | o5 d2 o4 a2 | o4 b2 o5 e2 | o4 g+2. r4")


def song_cellar():
    """A minor, 69: water, a slow bass, and something little that falls a half step and tries again"""
    S = Song('cellar', 69)
    pI, pA, pB = Prog('Am Am F E'), Prog('Am Am F E Am Dm E Am'), Prog('F C Dm Am F Dm E E')
    hA, hB = bars(CE_A, 8), bars(CE_B, 8)
    drip = lambda pr, v: arp(pr, ['. . 3 . . . . 4', '. . . . 2 . . .', '. 4 . . . . 3 .', '. . . 5 . . . .'], 12, 'drop', 57, v=v, g=0.5)
    lo = lambda pr, v: bass(pr, '1 - - - - - - -', 12, 'sub', base=33, v=v)
    small = lambda n, v: cat(*[cat(rests(48), voice(mel('o6 c12 o5 b6 r4'), 'ping', v), rests(0), rests(2 * BAR - 48 - 48)) for _ in range(n // 2)])
    sect(S, pI, c3=pad(pI, 1, 'choir', 48, 64, swell(0, 4 * BAR, 3, 7)), c5=lo(pI, 8), c6=drip(pI, 7), c7=small(4, 5))
    sect(S, pA, c1=voice(hA, 'oboe', 10), c3=pad(pA, 1, 'choir', 48, 64, 6), c5=lo(pA, 9), c6=drip(pA, 7), c7=rests(pA.len))
    sect(S, pB, c1=voice(hB, 'flute', 10), c2=voice(harm(hB, AMH, -2, pB), 'clarinet', 5), c3=pad(pB, 1, 'strings', 48, 64, 7), c5=lo(pB, 9), c6=drip(pB, 6), c7=rests(pB.len))
    sect(S, pA, c1=voice(hA, 'piano2', 11), c3=pad(pA, 1, 'choir', 48, 64, 7), c4=pad(pA, ('i', 7), 'choir', 43, 58, 5), c5=lo(pA, 9), c6=drip(pA, 7), c7=small(8, 4))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


ZE_A = ("o4 e4 e8 g8 b4 b8 a8 | o4 g4 e4 e2 | o5 c4 c8 e8 g4 e4 | o4 b4. o5 c8 o4 b4 f+4 | "
        "o4 e4 e8 g8 b4 o5 e4 | o5 e4 c8 o4 a8 o5 c4 e4 | o5 d+4 f+8 d+8 o4 b4 a4 | o5 e2. r4")
ZE_B = ("o5 a4. g8 e4 c4 | o5 g4. f+8 e2 | o5 e4 g8 e8 c4 g4 | o5 d2 b4 d4 | "
        "o5 a4 o6 c8 o5 a8 e4 a4 | o5 b4. g8 e4 g4 | o5 f4 a4 o6 c4 o5 a4 | o5 b2 d+2")


def song_zero():
    """E minor, 126: a big thing walking, a hammer on two and four; it is not angry, it is on duty"""
    S = Song('zero', 126)
    pI, pA, pB = Prog('Em Em C B7'), Prog('Em Em C B7 Em Am B7 Em'), Prog('Am Em C G Am Em F B7')
    hA, hB = bars(ZE_A, 8), bars(ZE_B, 8)
    st = lambda pr, v: bass(pr, ['1 . 1 1 . 1 8 .', '1 . 1 1 5 . 5 a'], 12, 'rbass', v=v, g=0.7)
    os_ = lambda pr, v: arp(pr, '0 1 2 1 3 1 2 1 0 1 2 1 3 1 2 1', 6, 'pluck', 52, v=v, g=0.6, accent=(4, 3))
    k = [('timp', ['X.......X.......', 'X.......X...x...'], 12), ('kick', '......x.......x.', 8)]
    h = [('snare', '....X.......X...', 10), ('tock', '..x...x...x...x.', 6)]
    sect(S, pI, c3=pad(pI, 1, 'choir', 52, 67, swell(0, 4 * BAR, 4, 9)), c5=st(pI, 9), c6=os_(pI, 5), c7=perc(4, k), c8=perc(4, h))
    for lead in ('fanfare', 'oboe'):
        sect(S, pA, c1=voice(hA, lead, 12), c2=voice(hA, 'horn', 8, oct=-1) if lead == 'fanfare' else voice(harm(hA, EM, -2, pA), 'horn', 8),
             c3=pad(pA, 1, 'choir', 52, 67, 9), c5=st(pA, 9), c6=os_(pA, 6), c7=perc(8, k), c8=perc(8, h))
        sect(S, pB, c1=voice(hB, 'oboe' if lead == 'fanfare' else 'fanfare', 12), c2=voice(harm(hB, EM, -2, pB), 'horn', 7), c3=pad(pB, 1, 'strings', 54, 69, 9),
             c5=st(pB, 9), c6=os_(pB, 6), c7=perc(8, k), c8=perc(8, h))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


def song_kingsman():
    """C minor, 88: the hymn of the buried palace, while the palace still has windows: plucked, polite, a little too neat"""
    S = Song('kingsman', 88)
    pI, pA = Prog('Cm G7'), Prog('Cm Cm Fm G7 Ab Fm G7 Cm')
    hA = bars(band.PAL_A, 8)
    pl = lambda pr, v: arp(pr, '0 . 2 . 1 . 2 .', 12, 'pluck', 50, v=v, g=0.6)
    dr = [('rim', 'x...x...x...x.x.', 5), ('dum', 'x.......x.......', 7)]
    sect(S, pI, c4=pl(pI, 9), c5=low(pI, 7), c7=perc(2, dr))
    sect(S, pA, c1=voice(hA, 'harp', 14), c4=pl(pA, 7), c5=low(pA, 7), c7=perc(8, dr))
    sect(S, pA, c1=voice(hA, 'fanfare', 9), c2=voice(harm(hA, band.CH, -2, pA), 'clarinet', 7), c3=pad(pA, 1, 'strings', 53, 67, 7), c4=pl(pA, 7), c5=low(pA, 7), c7=perc(8, dr))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


SK_A = ("o5 d4 d8 e8 f4 a4 | o5 g4. f8 e4 c4 | o5 d4 f8 a8 o6 d4 c8 o5 a8 | o5 b4 a8 g8 d2 | "
        "o5 a4 a8 o6 c8 o5 a4 f4 | o5 a4. g8 f4 a4 | o5 g4 e8 g8 o6 c4 o5 g4 | o5 a2 c+4 e4")
SK_B = ("o5 d4 f4 b-4 a8 f8 | o5 a4. g8 f4 c4 | o5 g4 b-8 a8 g4 d4 | o5 f4. e8 d2 | "
        "o5 b-4 a8 g8 f4 d4 | o5 g4 e8 g8 o6 c4 e4 | o6 c+4 o5 a8 o6 c+8 e4 c+4 | o5 a2 r2")


def song_skirmish():
    """D dorian, 140: a fight under the sky; hand drums in threes against the beat, and a flute that rather enjoys it"""
    S = Song('skirmish', 140)
    pI, pA, pB = Prog('Dm C Dm A7'), Prog('Dm C Dm G Dm F C A7'), Prog('Bb F Gm Dm Bb C A7 A7')
    hA, hB = bars(SK_A, 8), bars(SK_B, 8)
    gal = lambda pr, v: bass(pr, ['1 . . 1 . . 5 .', '1 . . 1 . . 8 a'], 12, 'bassb', v=v, g=0.7)
    plk = lambda pr, v: arp(pr, '0 2 1 0 2 1 0 2 1 0 2 1 0 2 3 2', 6, 'pluck', 52, v=v, g=0.6, accent=(3, 3))
    h = [('dum', 'X.....X.....X...', 12), ('tomhi', '...x..  .x..x.x.'.replace(' ', '.'), 8)]
    k = [('snare', ['....x.......x...', '....x.......x.xx'], 8), ('shaker', 'xoxoxoxoxoxoxoxo', 6)]
    fk, fs = [('dum', 'X..x..X..x..X.X.', 12)], [('tomhi', '.xx.xx.xx.xx.x.x', 9)]
    d7, d8 = groove(4, h, k, fk, fs)
    sect(S, pI, c3=pad(pI, 1, 'strings', 54, 69, swell(0, 4 * BAR, 5, 9)), c5=gal(pI, 9), c6=plk(pI, 6), c7=d7, c8=d8)
    for a, b in (('flute', 'reed'), ('reed', 'fanfare')):
        d7, d8 = groove(8, h, k, fk, fs)
        sect(S, pA, c1=voice(hA, a, 13), c2=voice(harm(hA, {2, 4, 5, 7, 9, 11, 0}, -2, pA), 'clarinet', 7), c3=pad(pA, 1, 'strings', 54, 69, 7), c5=gal(pA, 9), c6=plk(pA, 6), c7=d7, c8=d8)
        d7, d8 = groove(8, h, k, fk, fs)
        sect(S, pB, c1=voice(hB, b, 12), c2=voice(harm(hB, {2, 4, 5, 7, 9, 10, 0}, -2, pB), 'horn', 7), c3=pad(pB, 1, 'strings', 54, 69, 8), c5=gal(pB, 9), c6=plk(pB, 6), c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


SC_A = ("o4 g8 b-8 o5 d8 r8 o4 b-8 o5 d8 g4 | o5 f+8 g8 d8 r8 o4 b-4 g4 | o4 b-8 o5 e-8 g8 r8 e-4 o4 b-4 | o4 a8 o5 d8 f+8 r8 a4 f+4 | "
        "o5 g8 f+8 g8 r8 d4 o4 b-4 | o5 c8 e-8 g8 r8 e-4 c4 | o5 d8 c8 o4 a8 r8 f+4 a4 | o4 g2. r4")
SC_B = ("o5 g4. f8 e-4 b-4 | o5 b-4. a8 f4 d4 | o5 e-4 g8 e-8 c4 g4 | o5 d2 o4 b-2 | "
        "o5 g4 b-8 g8 e-4 g4 | o5 a4 o6 c8 o5 a8 f4 a4 | o5 f+4 a8 f+8 d4 f+4 | o5 a2. r4")


def song_scuffle():
    """G minor, 126: a fight indoors, on tiptoe, among things that break; bassoon steps, a marimba, a rim"""
    S = Song('scuffle', 126)
    pI, pA, pB = Prog('Gm Gm Eb D7'), Prog('Gm Gm Eb D7 Gm Cm D7 Gm'), Prog('Eb Bb Cm Gm Eb F D7 D7')
    hA, hB = bars(SC_A, 8), bars(SC_B, 8)
    tip = lambda pr, v: bass(pr, ['1 . 5 . 1 . 5 a', '1 . 5 . 8 . 5 3'], 12, 'rbass', v=v, g=0.45)
    mar = lambda pr, v: arp(pr, '. . 1 . . 2 . . . . 1 . 2 . 3 .', 6, 'drop', 55, v=v, g=0.5)
    r = [('rim', '....X.......X..x', 9), ('tick', 'x.x...x.x.x...x.', 6)]
    b = [('dum', ['X.........x.....', 'X.........x...x.'], 11), ('hat', '..x...x...x...x.', 7)]
    fb = [('tomlo', 'x..x..x..x..x.x.', 9)]
    d7, d8 = groove(4, r, b, None, fb)
    sect(S, pI, c5=tip(pI, 9), c6=mar(pI, 8), c7=d7, c8=d8)
    for a, c in (('clarinet', 'oboe'), ('mallet', 'fanfare')):
        d7, d8 = groove(8, r, b, None, fb)
        sect(S, pA, c1=voice(hA, a, 13, g=0.8), c2=rests(pA.len) if a == 'clarinet' else voice(hA, 'clarinet', 7, oct=-1), c3=pad(pA, 1, 'strings', 53, 67, 5), c5=tip(pA, 9), c6=mar(pA, 7), c7=d7, c8=d8)
        d7, d8 = groove(8, r, b, None, fb)
        sect(S, pB, c1=voice(hB, c, 12), c2=voice(harm(hB, {7, 9, 10, 0, 2, 3, 5}, -2, pB), 'horn', 7), c3=pad(pB, 1, 'strings', 53, 67, 8), c5=tip(pB, 9), c6=mar(pB, 7), c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


RO_A = ("o5 c+4. d8 e4 a4 | o5 e4 c+8 e8 c+4 o4 a4 | o5 d4. e8 f+4 a4 | o5 e2 c+2 | "
        "o5 f+4. e8 c+4 f+4 | o5 a4 f+8 a8 f+4 d4 | o5 e4 g+8 e8 o4 b4 o5 e4 | o5 c+2. r4")
RO_B = ("o5 f+4 a4 o6 d4 o5 a4 | o5 a4. g+8 e2 | o5 f+4 d8 f+8 b4 f+4 | o5 a2 f+2 | "
        "o5 a4 f+8 a8 o6 d4 o5 a4 | o5 a4 e8 a8 o6 c+4 o5 a4 | o5 b4 f+8 b8 o6 d4 o5 b4 | o5 b2. r4")


def song_road():
    """A major, 104: the King's road, swept twice a day; four people in a good mood on their way to dinner"""
    S = Song('road', 104)
    pI, pA, pB = Prog('A D'), Prog('A A D A F#m D E A'), Prog('D A Bm F#m D A Bm E')
    hA, hB = bars(RO_A, 8), bars(RO_B, 8)
    AMJ = {9, 11, 1, 2, 4, 6, 8}
    wal = lambda pr, v: bass(pr, ['1 . 5 . 3 . 5 .', '1 . 5 . 8 . 5 a'], 12, 'bassb', v=v, g=0.7)
    gt = lambda pr, v: arp(pr, '. 1 2 1 . 1 2 3', 12, 'harp', 50, v=v, g=0.7)
    d = [('dum', 'x.......x.......', 8), ('rim', '....x.......x.x.', 5)]
    e = [('shaker', 'x.xxx.xxx.xxx.xx', 4)]
    sect(S, pI, c4=gt(pI, 9), c5=wal(pI, 8), c7=perc(2, d), c8=perc(2, e))
    for a, b in (('flute', 'horn'), ('oboe', 'flute')):
        sect(S, pA, c1=voice(hA, a, 12), c2=voice(harm(hA, AMJ, -2, pA), 'clarinet', 6) if a == 'oboe' else rests(pA.len), c3=pad(pA, 1, 'strings', 52, 67, 5), c4=gt(pA, 8), c5=wal(pA, 8), c7=perc(8, d), c8=perc(8, e))
        sect(S, pB, c1=voice(hB, b, 12), c2=voice(harm(hB, AMJ, -2, pB), 'clarinet', 6), c3=pad(pB, 1, 'strings', 52, 67, 7), c4=gt(pB, 8), c5=wal(pB, 8), c7=perc(8, d), c8=perc(8, e))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


def song_nonight():
    """B minor, 164: the clock of the Star Tower with the night taken out of it, going round without a rest"""
    S = Song('nonight', 164)
    pI, pA, pB = Prog('Bm Bm GM7 F#7'), Prog('Bm GM7 A F#m Bm GM7 Em F#7'), Prog('D A GM7 D Bm GM7 A F#7')
    hA, hB = bars(band.TOW_A, 8), bars(band.TOW_B, 8)
    osc = lambda pr, v: arp(pr, '0 1 2 1 3 1 2 1 0 1 2 1 3 2 1 2', 6, 'lull', 50, v=v, g=0.6, accent=(4, 3))
    run = lambda pr, v: bass(pr, ['1 1 8 1 5 1 8 1', '1 1 8 1 5 1 5 a'], 12, 'rbass', v=v, g=0.7)
    k = [('kick', 'X...X...X...X...', 12), ('tick', '..x...x...x...x.', 10)]
    h = [('snare', ['....X.......X...', '....X.......X.xx'], 9), ('tock', 'x.x.x.x.x.x.x.x.', 6)]
    fk, fs = [('timp', 'x.x.x.x.xxxxxxxx', 11)], [('snare', 'x.x.x.x.xxxxxxxx', 9)]
    d7, d8 = groove(4, k, h, fk, fs)
    sect(S, pI, c3=pad(pI, 1, 'choir', 50, 66, swell(0, 4 * BAR, 4, 10)), c5=run(pI, 8), c6=osc(pI, 7), c7=d7, c8=d8)
    for a, b in (('fanfare', 'chime'), ('oboe', 'fanfare')):
        d7, d8 = groove(8, k, h, fk, fs)
        sect(S, pA, c1=voice(hA, a, 12), c2=voice(harm(hA, band.BM, -2, pA), 'horn', 8), c3=pad(pA, 1, 'choir', 50, 66, 9), c5=run(pA, 8), c6=osc(pA, 7), c7=d7, c8=d8)
        d7, d8 = groove(8, k, h, fk, fs)
        sect(S, pB, c1=voice(hB, b, 12), c2=voice(harm(hB, band.BM, -2, pB), 'oboe', 8), c3=pad(pB, 1, 'strings', 52, 68, 9), c5=run(pB, 8), c6=osc(pB, 7), c7=d7, c8=d8)
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# chapter three. The miners' song: half a line, and half a line back; the smith up on the hill keeps time with it
MI_CALL = "o4 a4 o5 c8 d8 e4 d4 | o5 c8 o4 a8 g4 a2"
IR_A = ("o4 a4 o5 c8 d8 e4 d4 | o5 c8 o4 a8 g4 a2 | o5 c4 e8 g8 a4 g4 | o5 e8 d8 c4 d2 | "
        "o5 f4 e8 f8 a4 f4 | o5 e4 c8 d8 e2 | o5 d4 f8 d8 o4 b4 g4 | o4 a2. r4")
IR_B = ("o5 a4 g8 e8 c4 e4 | o5 f4. e8 c2 | o5 g4 e8 d8 o4 b4 o5 d4 | o5 e2 c2 | "
        "o5 a4 g8 e8 c4 e4 | o5 f4 a8 g8 f4 c4 | o5 b4 a8 g8 d4 g4 | o5 a2. r4")


def song_ironroot():
    """A minor, 96: up a hill with a hammer going at the top of it, and somebody singing under one's feet"""
    S = Song('ironroot', 96)
    pI, pA, pB = Prog('Am G'), Prog('Am G C G F C G Am'), Prog('Am F G C Am F G Am')
    hA, hB = bars(IR_A, 8), bars(IR_B, 8)
    st = lambda pr, v: bass(pr, ['1 . . 5 1 . 5 .', '1 . . 5 8 . 5 a'], 12, 'bassb', v=v, g=0.7)
    gt = lambda pr, v: arp(pr, '0 . 2 1 . 2 3 .', 12, 'harp', 45, v=v, g=0.8)
    d = [('dum', 'x.....x.x.......', 9), ('shaker', '..x.x...x.x.x.x.', 4)]
    a = [('rim', '....x.......x...', 6), ('tock', '....x.......x.x.', 7)]
    sect(S, pI, c4=gt(pI, 8), c5=st(pI, 8), c7=perc(2, d), c8=perc(2, a))
    for l1, l2 in (('reed', 'horn'), ('oboe', 'flute')):
        sect(S, pA, c1=voice(hA, l1, 12), c3=pad(pA, 1, 'strings', 50, 66, 6), c4=gt(pA, 7), c5=st(pA, 8), c7=perc(8, d), c8=perc(8, a))
        sect(S, pB, c1=voice(hB, l2, 12), c2=voice(harm(hB, CM, -2, pB), 'clarinet', 6), c3=pad(pB, 1, 'choir', 50, 66, 7), c4=gt(pB, 7), c5=st(pB, 8), c7=perc(8, d), c8=perc(8, a))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


def song_gallery():
    """A minor, 84: the same song down in the mine: one voice calls half a line, three answer from further off; the pump keeps time"""
    S = Song('gallery', 84)
    pC, pR, pB = Prog('Am G'), Prog('F C G Am'), Prog('Dm Am F E Dm Am E Am')
    call = bars(MI_CALL, 2)
    ans = bars("o5 f4 e8 f8 a4 f4 | o5 e4 c8 d8 e2 | o5 d4 f8 d8 o4 b4 g4 | o4 a2. r4", 4)
    hB = bars("o5 d2 f4 a4 | o5 e2. r4 | o5 c4 f4 a4 f4 | o5 e2 o4 b2 | o5 d4 f4 a4. g8 | o5 e2 c4 e4 | o4 b4 o5 d4 e4 g+4 | o4 a2. r4", 8)
    pump = lambda n: perc(n, [('dum', 'X.......x.......', 9), ('timp', '........x.......', 5)])
    drip = lambda pr, v: arp(pr, ['. . . 4 . . . .', '. 3 . . . . 5 .'], 12, 'drop', 57, v=v, g=0.5)
    lo = lambda pr, v: bass(pr, '1 - - - 5 - - -', 12, 'sub', base=33, v=v)
    sect(S, pC, c5=lo(pC, 8), c6=drip(pC, 7), c7=pump(2))
    for lead in ('horn', 'reed'):
        for _ in range(2):
            sect(S, pC, c1=voice(call, lead, 11), c3=rests(pC.len), c5=lo(pC, 8), c6=drip(pC, 6), c7=pump(2))
            sect(S, pR, c1=voice(ans, 'oboe', 8), c2=voice(harm(ans, CM, -2, pR), 'clarinet', 6), c3=voice(ans, 'horn', 5, oct=-1), c5=lo(pR, 8), c6=drip(pR, 6), c7=pump(4))
        sect(S, pB, c1=voice(hB, 'flute', 10), c2=rests(pB.len), c3=pad(pB, 1, 'choir', 48, 64, 6), c5=lo(pB, 8), c6=drip(pB, 6), c7=pump(8))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


# the wood: an open tune that always comes to rest where it said it would. After the cutting it is the same tune, with bars gone out of it
WH_A = ("o5 c4 g4 f+4 d4 | o5 e2 c2 | o5 d4 f+4 a4 f+4 | o5 g2. r4 | o5 e4 g4 b4 g4 | o5 a4. g8 e2 | o5 d4 e4 f+4 a4 | o5 g2 c2")
WH_B = ("o5 e4 b4 a4 g4 | o5 f+2 d2 | o5 c4 e4 g4 e4 | o5 d2. r4 | o5 e4 g4 o6 c4 o5 b4 | o5 a2 f+2 | o5 g4 e4 d4 f+4 | o5 e2 c2")
WHC_A, WHC_B = 'C C D G Em Am D C', 'Em D C G C D Em C'


def song_whisper():
    """C lydian, 76: the Whisperwood while it is still honest: a flute, a harp, leaves; every phrase ends where it said it would"""
    S = Song('whisper', 76)
    pI, pA, pB = Prog('C D'), Prog(WHC_A), Prog(WHC_B)
    hA, hB = bars(WH_A, 8), bars(WH_B, 8)
    LY = {0, 2, 4, 6, 7, 9, 11}
    har = lambda pr, v: arp(pr, ['0 2 4 3 5 3 4 2', '0 2 3 4 5 4 3 2'], 12, 'harp', 48, v=v, g=1.0)
    lv = [('shaker', ['x...x.x...x.x...', '..x...x.x...x.x.'], 3)]
    sect(S, pI, c4=har(pI, 7), c5=low(pI, 5), c6=voice(chime_line(pI), 'chime', 4), c8=perc(2, lv))
    for a, b in (('flute', 'clarinet'), ('piano2', 'flute')):
        sect(S, pA, c1=voice(hA, a, 11), c3=pad(pA, 1, 'choir', 52, 67, 6), c4=har(pA, 7), c5=low(pA, 5), c6=voice(chime_line(pA), 'chime', 3), c8=perc(8, lv))
        sect(S, pB, c1=voice(hB, b, 11), c2=voice(harm(hB, LY, -2, pB), 'horn', 5), c3=pad(pB, 1, 'strings', 52, 67, 6), c4=har(pB, 7), c5=low(pB, 5), c6=voice(chime_line(pB), 'chime', 3), c8=perc(8, lv))
    S.melodic = [(1, 'lead'), (2, 'harm')]
    return S


def song_stumps():
    """C, then not: the wood's tune with every other bar cut out, and a voice a half step off that says it is the same"""
    S = Song('stumps', 60)
    pA, pB = Prog(WHC_A), Prog(WHC_B)
    hA, hB = bars(WH_A, 8), bars(WH_B, 8)
    holes = lambda h, v, i: cat(*[voice(cut(h, k * BAR, (k + 1) * BAR), i, v) if k % 2 == 0 else rests(BAR) for k in range(8)])
    wrong = lambda v: cat(*[cat(rests(3 * BAR), cat(rests(BAR // 2), voice(mel(m), 'ping', v))) for m in ('o6 c+4 c4', 'o5 b4 b-4')])
    lo = lambda pr, v: bass(pr, '1 - - - - - - -', 12, 'sub', base=33, v=v)
    for h, p, i in ((hA, pA, 'flute'), (hB, pB, 'clarinet')):
        sect(S, p, c1=holes(h, 9, i), c3=pad(p, 1, 'choir', 48, 62, 4), c5=lo(p, 7), c6=wrong(4))
    S.melodic = []
    return S


NEW = [song_title, song_workshop, song_hearths, song_naming, song_cellar, song_zero, song_kingsman, song_skirmish, song_scuffle, song_road, song_nonight, song_ironroot, song_gallery, song_whisper, song_stumps]
SHARED = [band.song_dunes, band.song_tower, band.song_inn, band.song_victory, band.song_levelup, band.song_rest, band.song_gameover, band.song_join, band.song_treasure, band.song_tool]
MORE_SFX = """sfx ticks
1: @tink v15 o6 l32 e
end
sfx settle
1: @thud o2 l4 c
2: @puff o3 l4 c
3: r8 @creak v7 o2 l4 g
end
"""


def main():
    songs = [f() for f in NEW] + [f() for f in SHARED]
    out = ['# kindling.tone -- music and sound effects of "Kindling of Qasira: Before the Lamp" (V32SYNTH, format 1).',
           '# GENERATED by compose.py; do not edit by hand.', '', band.INSTRUMENTS, '# ---- sound effects ----', band.sfx_text(), MORE_SFX, '# ---- songs ----']
    for f, s in zip(NEW + SHARED, songs):
        out.append('# %s: %s, %.1f s%s' % (s.name, (f.__doc__ or 'as in QASIRA').split('\n')[0], s.seconds(), '' if s.loop else ' (no loop)'))
        out.append(s.text())
    open(os.path.join(HERE, 'kindling.tone'), 'w').write('\n'.join(out))
    if LINT:
        for s in songs[:len(NEW)]:
            for n, lab in s.melodic:
                if n in s.ch: lint(s, lab, s.ch[n].ev, s.chords)
        print('\n'.join(band.LINTLOG) or 'lint clean')
    for s in songs: print('%-9s %6.1f s' % (s.name, s.seconds()))


main()
