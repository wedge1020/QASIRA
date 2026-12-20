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
random.seed(seed); out = []; t = 5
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
    start=-DDEBUGSTART; [ "$name" = bot ] && start=
    "$V32CS" src/*.cs --alloc=gc --exceptions $OPT $start "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY tools/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
    "$V32SIM" -r -q --fast --max-frames="$frames" --seed=7 --input="$input" --console "$o.v32" >"$o.txt" 2>"$o.err" </dev/null
    if grep -q "Unhandled\|is walled in\|cannot be reached\|no way to\|in a wall" "$o.txt" "$o.err" ||
        { [ -n "$want" ] && ! grep -q "$want" "$o.txt"; }; then
        echo "FAIL $name"; grep . "$o.txt" | head -12; fail=1
    else echo "ok   $name"; fi
    rm -f "$o.v32" "$o.vbin" "$o.asm"
}

# an exception nobody catches must be seen by this very script
rm -f tests/out/crash.txt
scene crash 60 "" "no area called" -DT_CRASH >/dev/null; grep -q "Unhandled.*no area called" tests/out/crash.txt 2>/dev/null && { fail=0; echo "ok   crash"; } || { echo "FAIL crash"; fail=1; }
# one press opens a talk, one shows it all, one ends it: and it stays ended
scene talk 300 "A@40-42,A@80-82,A@120-122" "talks 1, over" -DT_TALK
# a lost battle ends at the inn, rested, a quarter of the gold poorer
scene fall 3000 "UP@5-60,$(mash a 2500 1)" "inn gold 75 hp 62" -DT_FALL
# every map, chest, foe and door can be reached, with the tools in the order the game gives them
scene world 20000 "" "the world is whole" -DT_WORLD
# Bot.cs plays the whole game with the pad, from the title to the ending (some minutes)
scene bot 200000 "" "the ending was reached" -DT_BOT -DT_AUTO
# the last battle, the way home and the ending, by a player who tries every tech
scene boss 16000 "UP@5-60,$(mash a 15500 1)" "the ending was reached" -DT_BOSS -DT_AUTO
# a monkey at the pad
for s in TOWN DUNES CISTERN DEEP SHOP CANYON TOWER VILLAGE SHRINE PALACE THRONE; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_$s
done
for s in TOWN DUNES SHOP VILLAGE; do
    scene "spanish_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_SPANISH
done
scene spanish_boss 16000 "UP@5-60,$(mash a 15500 2)" "the ending was reached" -DT_BOSS -DT_AUTO -DT_SPANISH
[ $fail = 0 ] && echo "all played"
exit $fail
