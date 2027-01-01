#!/bin/sh
# play.sh -- plays test scenes of the game in v32sim (src/Debug.cs has the scenes) and checks what is on the text screen at
# the end. V32CSHARP, V32CC, V32AS, V32SIM: the tools. OPT=-O3 tests that build. SCENES="world bot" plays only those.
cd "$(dirname "$0")/.." || exit 1
V32CSHARP=${V32CSHARP:-v32csharp}; V32SIM=${V32SIM:-v32sim}; PY=${PYTHON:-python3}
mkdir -p tests/out
fail=0

# scene NAME FRAMES INPUT WANT [-D...]: the text screen must have WANT, and never an exception
scene() {
    name=$1; frames=$2; input=$3; want=$4; shift 4
    case " ${SCENES:-$name} " in *" $name "*) ;; *) return ;; esac
    o=tests/out/$name
    $PY -c "import sys; open(sys.argv[1], 'wb').write(b'V32-MEMC' + bytes(4 * 262144))" "$o.memc"
    "$V32CSHARP" ../engine/*.cs src/*.cs --alloc=gc --exceptions $OPT "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY ../shared/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
    "$V32SIM" -r -q --fast --max-frames="$frames" --seed=7 --input="$input" -M "$o.memc" --console "$o.v32" >"$o.txt" 2>"$o.err" </dev/null
    if grep -q "Unhandled\|is walled in\|cannot be reached\|no way to\|in a wall\|STUCK" "$o.txt" "$o.err" || ! grep -q "$want" "$o.txt"; then
        echo "FAIL $name"; grep . "$o.txt" | tail -12; fail=1
    else echo "ok   $name"; fi
    rm -f "$o.v32" "$o.vbin" "$o.asm" "$o.memc"
}

case " ${SCENES:-texts} " in *" texts "*) $PY tests/textcheck.py >tests/out/texts.txt && echo "ok   texts" || { echo "FAIL texts"; cat tests/out/texts.txt; fail=1; };; esac
# every map, chest, foe and door can be reached, with the story in its order
scene world 60000 "" "the world is whole" -DDEBUGSTART -DT_WORLD
# the map page's look round (Floors.Watch) is spread over the frames: no frame pays for much of it, on any floor
scene look 200000 "" "looking round costs little" -DDEBUGSTART -DT_LOOK
# what is saved comes back, language and all
scene saved 300 "" "the save is whole" -DDEBUGSTART -DT_SAVED
# the four slots: each keeps its own story, a damaged one is told from the rest (../engine/Slots.cs)
scene slots 600 "" "damaged: 100 555 none 103, the fourth workshop 6 Easy 3:03:00" -DDEBUGSTART -DT_SLOTS
# their page, with the pad: a new story asks before it takes the place of another (No, then Yes); and Continue, the second slot
scene slotpage 900 "A@200-201,A@270-271,A@300-301,DOWN@320-321,A@340-341,RIGHT@360-361,A@380-381,A@440-441,A@480-481" "picked 3 now 3: 100 555 none 4321, 0 WAITs missed" -DDEBUGSTART -DT_SLOTPAGE -DT_WAITS
scene slottitle 600 "A@260-261,UP@300-301,A@330-331" "slot 2 goes on: 555 in workshop" -DDEBUGSTART -DT_SLOTTITLE
# through every door, and behind each the story is saved, loaded and goes on: no frame's work runs past its end (../engine/Waits.cs)
scene waits 16000 "" "no WAIT is missed" -DDEBUGSTART -DT_WAITS
# a long battle, with the menu open: the garbage collector comes, and holds no frame up (v32csharp 20261230-dev or later)
scene pause 9500 "A@200-201,A@240-241,DOWN@300-301,A@320-321,$($PY -c "print(','.join('DOWN@%d-%d' % (t, t + 1) for t in range(400, 9400, 25)))")" "^0 WAITs missed, garbage collected" -DDEBUGSTART -DT_PAUSE -DT_WAITS
# rest at every lantern, load, and go on: on the same spot, with room to walk, and nobody lying in wait (../engine/Checkpoint.cs)
scene rest 60000 "" "everybody goes on where they rested" -DDEBUGSTART -DT_REST
# a lost battle ends in the workshop, a third of the gold poorer
# who was down when the last battle ended is lying down in the next one
scene ko 3000 "" "the fallen lie" -DDEBUGSTART -DT_KO -DT_AUTO
# every battle, from every spot it can begin on: open ground for all, nobody off the screen, and found within a frame (../engine/Places.cs, Stage.cs)
scene places 60000 "" "everybody has a place" -DDEBUGSTART -DT_PLACES
# the time played goes on in the menus too: 900 frames, 700 of them in the pause menu
scene clock 1000 "START@200-202,LEFT@230-232" "played 0:00:15" -DDEBUGSTART -DT_TOWN -DT_CLOCK
scene fall 1500 "A@200-202,A@260-262,A@320-322" "workshop gold 60" -DDEBUGSTART -DT_FALL
# the rod's spark begins a battle with an ordinary pack on every difficulty, as in Embers
scene rod_packs 240 "" "by difficulty: 2 yes 1 yes 0 yes" -DDEBUGSTART -DT_ROD_PACKS
# a battle won on the stairs does not send the party up them, and back into the same battle
scene stairs 9000 "" "the stairs wait" -DDEBUGSTART -DT_STAIRS -DT_AUTO
# the test player, from the title to the credits; and again in Spanish and French, saving at every door
scene bot 400000 "" "the ending was reached" -DT_BOT -DT_AUTO
scene bot_es 400000 "" "saves, none failed" -DT_BOT -DT_AUTO -DT_SAVES -DT_SPANISH
scene bot_fr 400000 "" "saves, none failed" -DT_BOT -DT_AUTO -DT_SAVES -DT_FRENCH
exit $fail
