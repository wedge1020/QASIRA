#!/bin/sh
# makemap.sh -- draws gfx/map.png, the picture of the map page (src/Atlas.cs), from the game's own maps: builds a
# cartridge that shows them one after the other, takes its screens in v32sim, and makes the sheet of them
# (tools/makemap.py). Run it after changing an open map (the list is Atlas.Maps). V32CSHARP, V32SIM, PYTHON: as in
# tests/play.sh. Everything in gfx/map.png is made here, so a picture of the author's own would be overwritten.
cd "$(dirname "$0")/.." || exit 1
V32CSHARP=${V32CSHARP:-v32csharp}; V32SIM=${V32SIM:-v32sim}; PY=${PYTHON:-python3}
o=tests/out/map
rm -rf "$o"; mkdir -p "$o"
[ -f gfx/map.png ] || $PY -c "from PIL import Image; Image.new('RGBA', (512, 440)).save('gfx/map.png')"
"$V32CSHARP" ../engine/*.cs src/*.cs --alloc=gc --exceptions -DDEBUGSTART -DT_ATLAS -o "$o/map.vbin" --rom-xml="$o/map.xml" --no-build-scripts >"$o/log" 2>&1 &&
    $PY ../shared/pack.py "$o/map.xml" "$o/map.v32" gfx music >>"$o/log" || { echo "the build failed"; cat "$o/log"; exit 1; }
"$V32SIM" -r -q --max-frames=900 --screenshot-at=3-900 --screenshot-file="$o/shot-%05d.png" --console "$o/map.v32" >"$o/txt" 2>&1 </dev/null
grep -q "all the maps are drawn" "$o/txt" || { cat "$o/txt"; exit 1; }
# a screen is whole when its last line says which one it is (Atlas.Sheets)
$PY - "$o" <<'P'
import glob, os, sys
from PIL import Image
o = sys.argv[1]
for f in sorted(glob.glob(o + "/shot-*.png")):
    r, g, b = Image.open(f).convert("RGB").getpixel((320, 356))
    if (g, b) == (255, 255): os.replace(f, o + "/%02d.png" % (r // 4 - 1))
    else: os.remove(f)
P
$PY tools/makemap.py "$o" gfx/map.png
