#!/bin/sh
# play.sh -- plays test scenes of the game in v32sim (src/Debug.cs has the scenes) and checks what is
# on the text screen at the end. V32CS, V32CC, V32AS, V32SIM: the tools. OPT=-O3 tests that build.
# SCENES="talk fall" plays only those.
cd "$(dirname "$0")/.." || exit 1
V32CS=${V32CS:-v32cs}; V32SIM=${V32SIM:-v32sim}; PY=${PYTHON:-python3}
mkdir -p tests/out
fail=0

mash() { $PY -c "
import random, sys
kind, frames, seed = sys.argv[1], int(sys.argv[2]), int(sys.argv[3])
random.seed(seed); out = []; t = int(sys.argv[4]) if len(sys.argv) > 4 else 5
while t < frames:
    if kind == 'a': b, n, gap = 'A', 2, 38
    else:
        b = random.choice(['UP', 'DOWN', 'LEFT', 'RIGHT'] * 3 + ['A'] * 8 + ['X'] * 2 + ['B', 'START'])
        n, gap = (random.randint(5, 60), 2) if len(b) > 1 and b != 'START' else (2, random.randint(2, 12))
    out.append('%s@%d-%d' % (b, t, t + n)); t += n + gap
print(','.join(out))" "$@"; }

# scene NAME FRAMES INPUT WANT [-D...]: the text screen must have WANT, and never an exception
scene() {
    name=$1; frames=$2; input=$3; want=$4; shift 4
    case " ${SCENES:-$name} " in *" $name "*) ;; *) return ;; esac
    o=tests/out/$name
    start=-DDEBUGSTART; case $name in bot|menu*|vignette*) start= ;; esac
    "$V32CS" src/*.cs --alloc=gc --exceptions $OPT $start "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY tools/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
    "$V32SIM" -r -q --fast --max-frames="$frames" --seed=7 --input="$input" $SIMARGS --console "$o.v32" >"$o.txt" 2>"$o.err" </dev/null
    if grep -q "Unhandled\|is walled in\|cannot be reached\|no way to\|in a wall" "$o.txt" "$o.err" ||
        { [ -n "$want" ] && ! grep -q "$want" "$o.txt"; }; then
        echo "FAIL $name"; grep . "$o.txt" | head -12; fail=1
    else echo "ok   $name"; fi
    rm -f "$o.v32" "$o.vbin" "$o.asm"
}

# kscene NAME FRAMES COMMANDS WANT [-D...]: the same, typed on a v32kbd on gamepad port 3 (Keys.cs) by v32sim
# commands (COMMANDS: separated by ';'), and then the text screen must have WANT
kscene() {
    name=$1; frames=$2; cmds=$3; want=$4; shift 4
    case " ${SCENES:-$name} " in *" $name "*) ;; *) return ;; esac
    o=tests/out/$name
    "$V32CS" src/*.cs --alloc=gc --exceptions $OPT -DDEBUGSTART "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY tools/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
    { echo "$cmds" | tr ';' '\n'; echo "run $frames"; echo console; echo quit; } |
        "$V32SIM" --batch --fast --seed=7 "$o.v32" >"$o.txt" 2>"$o.err"
    if grep -q "Unhandled" "$o.txt" "$o.err" || ! grep -q "$want" "$o.txt"; then
        echo "FAIL $name"; grep . "$o.txt" | tail -12; fail=1
    else echo "ok   $name"; fi
    rm -f "$o.v32" "$o.vbin" "$o.asm"
}

# an exception nobody catches must be seen by this very script
rm -f tests/out/crash.txt
case " ${SCENES:-crash} " in *" crash "*)
scene crash 60 "" "no area called" -DT_CRASH >/dev/null; grep -q "Unhandled.*no area called" tests/out/crash.txt 2>/dev/null && { fail=0; echo "ok   crash"; } || { echo "FAIL crash"; fail=1; };;
esac
# one press opens a talk, one shows it all, one ends it: and it stays ended
scene talk 300 "A@40-42,A@80-82,A@120-122" "talks 1, over" -DT_TALK
# the same by keyboard: Z, Space and Enter are the pad's A
kscene keys 200 "kbd attach 2;run 40;kbd key z;run 40;kbd key space;run 40;kbd key enter" "talks 1, over" -DT_TALK
# a level-up heals on Easy; on Normal and Hard the damage and the spent MP stay
scene levelup 100 "" "missing hp/mp: Easy 0/0 Normal 10/2 Hard 10/2" -DT_LEVELUP
# who fell in a battle won gets up on Easy; on Normal and Hard only Rafi does, with 1 HP
scene getup 100 "" "fallen, hp after a battle won: Easy 20,14 Normal 1,0 Hard 1,0" -DT_GETUP
# a lost battle ends at the inn, rested, a quarter of the gold poorer
scene fall 3000 "UP@5-60,$(mash a 2500 1)" "inn gold 75 hp 62" -DT_FALL
# every map, chest, foe and door can be reached, with the tools in the order the game gives them
scene world 20000 "" "the world is whole" -DT_WORLD
# every chapter (Chapters.cs): the rest of the game can be played from it, the party stands where it can walk,
# and the field runs
scene chapters 60000 "" "all 9 chapters start" -DT_CHAPTERS
# the title's Chapters list, with the pad (make CHAPTERS=1): Chapters, the sixth, Normal
scene menu 600 "DOWN@60-62,DOWN@70-72,A@80-82,DOWN@100-102,DOWN@110-112,DOWN@120-122,DOWN@130-132,DOWN@140-142,A@160-162,A@190-192" "chapter 5 starts" -DCHAPTERS -DT_MENU
# the test player from a chapter to the ending: bot_ch1 ... bot_ch8 (by name in SCENES only; bot covers them)
for n in 1 2 3 4 5 6 7 8; do
    case " $SCENES " in *" bot_ch$n "*) scene "bot_ch$n" 200000 "" "the ending was reached" -DT_BOT -DT_AUTO -DT_CHAPTER -DT_CH$n;; esac
done
# the opening vignette, from the title's New Game: paged with A, in Spanish, and skipped with START
taps() { i=$1; out=; while [ $i -lt $2 ]; do out="$out,A@$i-$((i + 1))"; i=$((i + 30)); done; echo "${out#,}"; }
scene vignette 1500 "$(taps 60 1400)" "the vignette was told, 5 of 5 pages, in English" -DT_VIGNETTE
scene vignette_es 1500 "DOWN@40-41,DOWN@50-51,A@60-61,UP@70-71,UP@80-81,$(taps 100 1400)" "the vignette was told, 5 of 5 pages, in Spanish" -DT_VIGNETTE
scene vignette_skip 400 "A@60-61,A@100-101,START@200-201" "the vignette was told, 1 of 5 pages" -DT_VIGNETTE
# Bot.cs plays the whole game with the pad, from the title to the ending (some minutes)
scene bot 200000 "" "the ending was reached" -DT_BOT -DT_AUTO
# the last battle, the way home and the ending, by a player who tries every tech
scene boss 16000 "UP@5-60,$(mash a 15500 1)" "the ending was reached" -DT_BOSS -DT_AUTO
# a monkey at the pad
for s in TOWN DUNES CISTERN DEEP SHOP CANYON TOWER VILLAGE SHRINE PALACE THRONE; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_$s
done
# ... and at the start of each chapter (Chapters.cs)
for n in 1 2 3 4 5 6 7 8; do
    scene "monkey_ch$n" 12000 "$(mash monkey 12000 6)" "" -DT_CHAPTER -DT_CH$n
done
for s in TOWN DUNES SHOP VILLAGE; do
    scene "spanish_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_SPANISH
done
scene spanish_boss 16000 "UP@5-60,$(mash a 15500 2)" "the ending was reached" -DT_BOSS -DT_AUTO -DT_SPANISH

# ---- the new act (make ACT2=1, src/Act2.cs)
# every map, chest and foe, now with the wilds and the mine, up to the axe
scene act2_world 30000 "" "the world is whole" -DT_WORLD -DACT2
# the chapters, with the new act's two
scene act2_chapters 80000 "" "all 11 chapters start" -DT_CHAPTERS -DACT2
# Homecoming: the Lamp will not take the ember, Noor stays, Samira joins
scene act2_home 4000 "$(mash a 3800 1)" "homecoming: Rafi Tik Samira, Noor stays, the east road is open" -DT_HOMEACT2 -DACT2
# a save of the new act loads back as it was
# (on a blank memory card: "V32-MEMC" and 262144 words)
$PY -c "import sys; open(sys.argv[1], 'wb').write(b'V32-MEMC' + bytes(4 * 262144))" tests/out/blank.memc
SIMARGS="-M tests/out/blank.memc"
scene act2_save 200 "" "loaded: Rafi Tik Samira, 1234, iron True, axe False, es True, wilds" -DT_SAVE -DACT2
SIMARGS=""
# Bashir forges the axe from the star iron, and the act ends there for now
scene act2_forge 4000 "$(mash a 3800 1)" "the ending was reached" -DT_FORGE -DT_AUTO -DACT2
# the test player from the Shade to the axe and "to be continued"
scene act2_bot 120000 "" "the ending was reached" -DT_BOT -DT_AUTO -DT_CHAPTER -DT_CH8 -DACT2
for s in WILDS MINE MINE2; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_$s -DACT2
done
scene spanish_WILDS 12000 "$(mash monkey 12000 5)" "" -DT_WILDS -DT_SPANISH -DACT2
[ $fail = 0 ] && echo "all played"
exit $fail
