#!/bin/sh
# play.sh -- plays test scenes of the game in v32sim (src/Debug.cs has the scenes) and checks what is
# on the text screen at the end. V32CSHARP, V32CC, V32AS, V32SIM: the tools. OPT=-O3 tests that build.
# SCENES="talk fall" plays only those.
cd "$(dirname "$0")/.." || exit 1
V32CSHARP=${V32CSHARP:-v32csharp}; V32SIM=${V32SIM:-v32sim}; PY=${PYTHON:-python3}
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
    start=-DDEBUGSTART; case $name in bot|bot_saves|menu*|vignette*) start= ;; esac
    "$V32CSHARP" ../engine/*.cs src/*.cs --alloc=gc --exceptions $OPT $start "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY ../shared/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
    "$V32SIM" -r -q --fast --max-frames="$frames" --seed=7 --input="$input" $SIMARGS --console "$o.v32" >"$o.txt" 2>"$o.err" </dev/null
    if grep -q "Unhandled\|is walled in\|cannot be reached\|no way to\|in a wall\|ends beside\|never fought" "$o.txt" "$o.err" ||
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
    "$V32CSHARP" ../engine/*.cs src/*.cs --alloc=gc --exceptions $OPT -DDEBUGSTART "$@" -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY ../shared/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "FAIL $name (build)"; cat "$o.log"; fail=1; return; }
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
# who was down when the last battle ended is lying down in the next one
scene ko 3000 "" "the fallen lie" -DT_KO -DT_AUTO
# every battle, from every spot it can begin on: open ground for all, nobody off the screen, and found within a frame (../engine/Places.cs, Stage.cs)
scene places 60000 "" "everybody has a place" -DT_PLACES
# help goes before the blows that the foes have waiting (Battle.Line), but not on Hard
scene line 300 "" "help first: Easy yes, Normal yes, Hard no" -DT_LINE
# a lost battle ends at the inn, rested, a quarter of the gold poorer
# the time played goes on in the menus too: 900 frames, 700 of them in the pause menu
scene clock 1000 "START@200-202,LEFT@230-232" "played 0:00:15" -DT_TOWN -DT_CLOCK
scene fall 3000 "UP@5-60,$(mash a 2500 1)" "inn gold 75 hp 62" -DT_FALL
# every map, chest, foe and door can be reached, with the tools in the order the game gives them
scene world 60000 "" "the world is whole" -DT_WORLD
# the four hall bosses wait for the party to cross their open gate
scene boss_gates 240 "" "all four bosses wake inside their halls" -DT_BOSS_GATES
scene boss_rod 240 "X@25-26" "the rod did not wake the Shade" -DT_BOSS_ROD
# (but it begins a battle with an ordinary pack, on every difficulty, and with Zahir)
scene boss_rod_packs 240 "" "by difficulty: 2 yes 1 yes 0 yes" -DT_BOSS_ROD_PACKS
# Samira has something to say to Yusuf in his shop, once
scene yusuf 100 "" "steps of the talk: 3 7 3" -DT_YUSUF
scene boss_sword 3600 "$(mash a 3500 1)" "dialogue before combat" -DT_BOSS_SWORD
scene warden_sword 3600 "$(mash a 3500 1)" "dialogue before combat" -DT_BOSS_SWORD -DT_SWORD_WARDEN
scene goad_sword 3600 "$(mash a 3500 1)" "dialogue before combat" -DT_BOSS_SWORD -DT_SWORD_GOAD
# the map page's look round (Floors.Watch) is spread over the frames: no frame pays for much of it, on any floor
scene look 200000 "" "looking round costs little" -DT_LOOK
# every chapter (Chapters.cs): the rest of the game can be played from it, the party stands where it can walk,
# and the field runs
scene chapters 120000 "" "all 21 chapters start" -DT_CHAPTERS
# the title's Chapters list, with the pad: the code that opens it (and START, which picks nothing just then), Chapters, the sixth, Normal
scene menu 600 "UP@40-41,UP@44-45,DOWN@48-49,DOWN@52-53,LEFT@56-57,RIGHT@60-61,LEFT@64-65,RIGHT@68-69,B@72-73,A@76-77,START@80-81,A@90-92,DOWN@100-102,DOWN@110-112,DOWN@120-122,DOWN@130-132,DOWN@140-142,A@160-162,A@190-192" "chapter 5 starts" -DT_MENU
# the test player from a chapter to the end: bot_ch1 ... bot_ch20 (by name in SCENES only; bot covers them)
for n in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20; do
    case " $SCENES " in *" bot_ch$n "*) scene "bot_ch$n" 320000 "" "the ending was reached" -DT_BOT -DT_AUTO -DT_CHAPTER -DT_CH$n;; esac
done
# the opening vignette, from the title's New Game: paged with A, in Spanish, and skipped with START
taps() { i=$1; out=; while [ $i -lt $2 ]; do out="$out,A@$i-$((i + 1))"; i=$((i + 30)); done; echo "${out#,}"; }
scene vignette 1500 "$(taps 60 1400)" "the vignette was told, 5 of 5 pages, in English" -DT_VIGNETTE
scene vignette_es 1500 "DOWN@40-41,DOWN@44-45,A@55-56,UP@62-63,UP@66-67,$(taps 100 1400)" "the vignette was told, 5 of 5 pages, in Spanish" -DT_VIGNETTE
scene vignette_fr 1500 "DOWN@40-41,DOWN@44-45,LEFT@55-56,UP@62-63,UP@66-67,$(taps 100 1400)" "the vignette was told, 5 of 5 pages, in French" -DT_VIGNETTE
scene vignette_skip 400 "A@60-61,A@100-101,START@200-201" "the vignette was told, 1 of 5 pages" -DT_VIGNETTE
# Bot.cs plays the whole game with the pad, from the title to the ending (some minutes)
scene bot 400000 "" "the ending was reached" -DT_BOT -DT_AUTO
# the same, saving at every door on a memory card (by name in SCENES only)
case " $SCENES " in *" bot_saves "*)
    $PY -I "${MKCART:-../../v32csharp/tests/mkcart.py}" --blank-card tests/out/saves.memc; SIMARGS="-M tests/out/saves.memc"
    scene bot_saves 400000 "" "saves, none failed" -DT_BOT -DT_AUTO -DT_SAVES; SIMARGS="";;
esac
# the Shade, the way home and Homecoming, by a player who tries every tech
scene boss 16000 "UP@5-60,$(mash a 15500 1)" "homecoming: Rafi Tik, Noor stays" -DT_BOSS -DT_AUTO -DT_HOMEACT2
# a monkey at the pad
for s in TOWN DUNES CISTERN DEEP SHOP CANYON TOWER VILLAGE SHRINE PALACE THRONE; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_$s
done
# ... and at the start of each chapter (Chapters.cs)
for n in 1 2 3 4 5 6 7 8 9 10 11 12 13 14 15 16 17 18 19 20; do
    scene "monkey_ch$n" 12000 "$(mash monkey 12000 6)" "" -DT_CHAPTER -DT_CH$n
done
for s in TOWN DUNES SHOP VILLAGE; do
    scene "spanish_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_SPANISH
done
for s in TOWN DUNES SHOP VILLAGE; do
    scene "french_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_FRENCH
done
# the cast bows, all of them, by itself, and the credits begin; in French, whose names are the longest
scene cast 30000 "" "the cast has bowed: 87 of 87" -DT_CAST -DT_FRENCH
scene spanish_boss 16000 "UP@5-60,$(mash a 15500 2)" "homecoming: Rafi Tik, Noor stays" -DT_BOSS -DT_AUTO -DT_HOMEACT2 -DT_SPANISH

# ---- the second act (src/Act2.cs)
# every text fits its windows, in every language, and none leaves a scrap for the next one; names and words fit their places
case " ${SCENES:-texts} " in *" texts "*)
$PY tests/textcheck.py >tests/out/texts.txt && echo "ok   texts" || { echo "FAIL texts"; cat tests/out/texts.txt; fail=1; };;
esac
# Homecoming: the Lamp will not take the ember, Noor stays, and Samira must be woken
scene act2_home 4000 "$(mash a 3800 1)" "homecoming: Rafi Tik, Noor stays, next Wake Samira" -DT_HOMEACT2
# her grave: she wakes and joins
scene act2_wake 4000 "$(mash a 3800 1)" "awake: Rafi Tik Samira, next Bashir" -DT_GRAVES -DT_WAKE
# a plate: a foot holds the gate up only while it is there; a stone keeps it open
scene act2_plate 400 "UP@20-36,RIGHT@60-76,DOWN@90-130,LEFT@140-156,UP@170-300" "plate: up down and a stone keeps it open" -DT_PLATE
# a save loads back as it was, with what the map page shows
# (on a blank memory card: "V32-MEMC" and 262144 words)
$PY -c "import sys; open(sys.argv[1], 'wb').write(b'V32-MEMC' + bytes(4 * 262144))" tests/out/blank.memc
SIMARGS="-M tests/out/blank.memc"
scene act2_save 200 "" "loaded: Rafi Tik Samira, 1234, iron True, axe False, language 1, wilds, map kept" -DT_SAVE
scene sea_save 200 "" "loaded: Rafi Samira Shade, True, True, keys 1, rests True, inn4" -DT_SAVESEA
# rest at every lantern and inn, on every difficulty, load, and go on: on the same spot, with room to walk (../engine/Checkpoint.cs)
scene rest 200000 "" "everybody goes on where they rested" -DT_REST
scene act2_save_fr 200 "" "axe False, language 2, wilds, map kept" -DT_SAVE -DT_FRENCH
# the four slots: each keeps its own story, a damaged one is told from the rest (../engine/Slots.cs)
scene slots 600 "" "damaged: 100 555 none 103, the fourth inn 6 Easy 3:03:00" -DT_SLOTS
# their page, with the pad: a new story asks before it takes the place of another (No, then Yes); and Continue, the second slot
scene slotpage 900 "A@200-201,A@270-271,A@300-301,DOWN@320-321,A@340-341,RIGHT@360-361,A@380-381,A@440-441,A@480-481" "picked 3 now 3: 100 555 none 4321, 0 WAITs missed" -DT_SLOTPAGE -DT_WAITS
scene slottitle 600 "A@260-261,UP@300-301,A@330-331" "slot 2 goes on: 555 in inn" -DT_SLOTTITLE
# through every door, and behind each the story is saved, loaded and goes on: no frame's work runs past its end (../engine/Waits.cs)
scene waits 16000 "" "no WAIT is missed" -DT_WAITS
# a long battle, with the list of techs open: the garbage collector comes, and holds no frame up (v32csharp 20261230-dev or later)
scene pause 9500 "A@200-201,A@240-241,DOWN@300-301,A@320-321,$($PY -c "print(','.join('DOWN@%d-%d' % (t, t + 1) for t in range(400, 9400, 25)))")" "^0 WAITs missed, garbage collected" -DT_PAUSE -DT_WAITS
SIMARGS=""
# the branch, cut with the axe; and the labyrinths' own maps
scene branch 4000 "$(mash a 3800 1)" "the branch is cut: True, in the marsh" -DT_BRANCH
# ... and not before the Old Root has fought: the heartwood on the way in is only cut down
scene rootgate 12000 "$($PY -c "print(','.join('A@%d-%d,UP@%d-%d' % (t, t + 1, t + 3, t + 24) for t in range(30, 11900, 30)))")" "yields, the branch is cut: False" -DT_BRANCH -DT_ROOTGATE -DT_AUTO
scene floors 3500 "" "19 floors are drawn" -DT_FLOORS
# without a card the player is told so; and the seer has a new fortune after every step of the story
scene nocard 200 "" "There is no memory card" -DT_NOCARD
scene seer 200 "" "27 fortunes" -DT_SEER
# the heartwood is home, and the way goes on to Qamar
scene act2_kindling 4000 "$(mash a 3800 1)" "the kindling is home, next The wick is woven in Qamar" -DT_KINDLING -DT_AUTO
# the wick: spun at the three spools in their order; and home with it
scene spin 3000 "X@20-22,DOWN@60-95,LEFT@100-190,X@200-202,UP@215-262,LEFT@268-285,X@295-297,$(taps 340 2900)" "the wick is spun: True, next Take the wick home" -DT_SPIN
# a battle beside the stairs down from Halim's room does not send the party back up them
scene stairs 6000 "" "end on the stairs: 0 of 6" -DT_STAIRS -DT_AUTO
scene wickhome 5000 "$(mash a 4800 1)" "the wick is home, next The oil. Ask the Shade" -DT_WICKHOME -DT_AUTO
# the oil (src/Sea.cs): the Shade in his lamp; Tik stays and the Shade takes his place; the goads are put out; and the ending
scene sea_lamp 6000 "UP@20-60,$(mash a 5800 70)" "in his lamp, next East over the Salt" -DT_SEA -DT_SHADELAMP
scene sea_tik 6000 "DOWN@20-60,$(mash a 5800 70)" "Tik stays: Rafi Samira Shade level 22" -DT_SEA -DT_TIKSTAYS
scene sea_behind 600 "" "from before One, 0 tiles elsewhere" -DT_SEA -DT_BEHINDSTAIR
scene sea_calm 9000 "$(mash a 8800 1)" "up again, the oil True, next Take the tear home" -DT_SEA -DT_SEABED -DT_CALM -DT_AUTO
for l in ENGLISH SPANISH FRENCH; do
    scene "sea_end_$l" 9000 "UP@20-70,$(mash a 8800 80)" "the ending was reached" -DT_SEA -DT_OILHOME -DT_AUTO -DT_$l
done
for s in WHITE SIEGE MARSA STAIR BLACK SEABED; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_SEA -DT_$s
done
for s in GRAVES WILDS HILLS MINEDOOR MINE MINE3 MINE2 WOOD HEART ROOT SALT QAMAR LOOM LOOM2 VEIL; do
    scene "monkey_$s" 12000 "$(mash monkey 12000 3)" "" -DT_$s
done
for s in GRAVES WILDS WOOD QAMAR LOOM2; do
    scene "spanish_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_SPANISH
    scene "french_$s" 12000 "$(mash monkey 12000 5)" "" -DT_$s -DT_FRENCH
done
[ $fail = 0 ] && echo "all played"
exit $fail
