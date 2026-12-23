#!/bin/sh
# chapterwalks.sh -- writes src/ChapterWalks.cs: for each chapter of src/Chapters.cs, what Solver.Walk opens
# on the maps played through before it (chests, locks, gates, keys left), so that a chapter starts at once.
# Run it after changing a map, a chest, a lock or the chapters; the test "chapters" (tests/play.sh) says
# when it is needed. V32CS, V32SIM, PYTHON: as in tests/play.sh. It builds with the new act (-DACT2), whose
# chapters come last, so that the table serves both cartridges.
cd "$(dirname "$0")/.." || exit 1
V32CS=${V32CS:-v32cs}; V32SIM=${V32SIM:-v32sim}; PY=${PYTHON:-python3}
n=$(grep -c 'new Chapter {' src/Chapters.cs)
mkdir -p tests/out
out=tests/out/chapterwalks.txt
: >"$out"
i=0
while [ $i -lt "$n" ]; do
    ch=; [ $i -gt 0 ] && ch=-DT_CH$i
    o=tests/out/walk$i
    "$V32CS" src/*.cs --alloc=gc --exceptions -DDEBUGSTART -DACT2 -DT_CHAPTER -DT_CHWALK $ch -o "$o.vbin" --rom-xml="$o.xml" --no-build-scripts >"$o.log" 2>&1 &&
        $PY tools/pack.py "$o.xml" "$o.v32" gfx music >>"$o.log" || { echo "chapter $i: the build failed"; cat "$o.log"; exit 1; }
    "$V32SIM" -r -q --fast --max-frames=4000 --console "$o.v32" >"$o.txt" 2>&1 </dev/null
    grep -q "walk $i ends" "$o.txt" || { echo "chapter $i: no walk"; cat "$o.txt"; exit 1; }
    sed -n "/walk $i begins/,/walk $i ends/p" "$o.txt" | sed '1d;$d' | sed 's/ *$//' | sed 's/^/            /' >>"$out"
    rm -f "$o.v32" "$o.vbin"
    i=$((i + 1))
done
{
    sed -n '1,/public static readonly int\[\] Table = {/p' src/ChapterWalks.cs
    cat "$out"
    sed -n '/^        };/,$p' src/ChapterWalks.cs
} >src/ChapterWalks.cs.new && mv src/ChapterWalks.cs.new src/ChapterWalks.cs
echo "wrote src/ChapterWalks.cs ($n chapters)"
