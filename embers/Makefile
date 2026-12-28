# Embers of Qasira -- builds the cartridge bin/EMBERSofQASIRA.v32
#
#   make            translate, compile, assemble and pack (v32csharp, v32cc, v32opt, v32as, python3),
#                   and that one compressed, bin/EMBERSofQASIRA.v32z, for v32emu, when v32pack is there (it comes with v32sim)
#   make OPT=       the same without v32opt, and without the .v32z (OPT=-O2, -Os: its other levels); it rebuilds by itself
#   make tools      say which tools a build uses, and their versions
#   make packrom    pack with the stock packrom, and png2vircon / wav2vircon or MEDIAtoVIRCON
#   make music      write music/qasira.tone again (python3). The pictures in gfx/ are drawn by hand: no rule draws them
#   make map        draw gfx/map.png, the map page's picture, again from the maps (after changing one; tools/makemap.sh)
#   make check      play test scenes in v32sim (tests/play.sh)
#   make wav        render the songs to obj/*.wav (../shared/tonewav.c; V32CCSRC=../../v32cc/src)
#   make archive    zip the whole repository, both games (the Makefile above this folder)
#   make clean      remove what the rules above made
#
# The tools come from PATH, or V32CSHARP=, V32CC=, V32AS=, V32OPT=, V32SIM= name them; a v32tools tree
# beside the repository (../../v32csharp/bin/v32csharp ...) is used when they are not in PATH.

tool = $(or $(shell command -v $(1) 2>/dev/null),$(wildcard $(CURDIR)/../../$(1)/bin/$(1)),$(1))
export V32CSHARP ?= $(call tool,v32csharp)
export V32CC ?= $(call tool,v32cc)
export V32AS ?= $(call tool,v32as)
export V32OPT ?= $(call tool,v32opt)
export V32SIM ?= $(call tool,v32sim)
export PYTHON ?= python3
# v32pack comes with v32sim, and is in its folder when it is not in PATH. Long sounds as Ogg Vorbis, the rest without loss
V32PACK ?= $(or $(shell command -v v32pack 2>/dev/null),$(wildcard $(CURDIR)/../../v32sim/bin/v32pack),v32pack)
PACKFLAGS ?= --lossy=vorbis
HAVE_PACK := $(shell command -v "$(V32PACK)" 2>/dev/null)
PACKROM ?= packrom
MEDIACONV ?= MEDIAtoVIRCON
V32CCSRC ?= ../../v32cc/src
# (a plain = : only `make OPT=...` changes it, not a variable OPT that the shell happens to have)
export OPT = -O3
# garbage collection and exceptions: see README.md, "What it costs"
CSFLAGS = --alloc=gc --exceptions $(if $(strip $(OPT)),$(OPT) --opt=$(CURDIR)/../shared/opt.sh) $(DEFS)


# the name goes on the banner, and before what ../shared/opt.sh says
export GAME = Embers of Qasira
CART = bin/EMBERSofQASIRA.v32
# the optimized cartridge, compressed: only with v32opt and v32pack
PACKED = $(if $(strip $(OPT)),$(if $(HAVE_PACK),$(CART)z))

# the engine, which both games share, and what is this game's own
SRC = $(wildcard ../engine/*.cs) $(wildcard src/*.cs)
GFX = gfx/tiles.png gfx/actors.png gfx/actors2.png gfx/ui.png gfx/title.png gfx/glow.png gfx/story.png gfx/map.png
SONGS = town title dunes cistern battle boss inn finale canyon marsh tower palace guardian tool seal

all: $(CART) $(PACKED)
	@echo "[$(GAME)] ready: $(CART) $(PACKED)"

banner:
	@echo
	@echo "=================================================="
	@echo "  $$(echo "$(GAME)" | tr a-z A-Z)"
	@echo "=================================================="

# first of all, whatever is made (also with -j)
tools music assets map check wav clean: | banner

# the options and tools of the last build: when they change, so does this file, and make builds again
obj/options: FORCE | banner
	@mkdir -p obj
	@echo '$(V32CSHARP) $(V32CC) $(V32OPT) $(V32AS) $(CSFLAGS)' >$@.new
	@cmp -s $@.new $@ && rm $@.new || mv $@.new $@

obj/qasira.vbin obj/qasira.xml: $(SRC) music/qasira.tone ../shared/opt.sh obj/options
	@mkdir -p obj
	$(V32CSHARP) $(SRC) $(CSFLAGS) -o obj/qasira.vbin --rom-xml=obj/qasira.xml --no-build-scripts

$(CART): obj/qasira.vbin $(GFX) ../shared/pack.py
	@mkdir -p bin
	$(PYTHON) ../shared/pack.py obj/qasira.xml $@ gfx music
	@rm -f $@z

# (the .v32z of the cartridge before goes, above, so that the two never differ.) Where v32pack finds neither oggenc nor
# an ffmpeg with libvorbis, everything without loss
$(CART)z: $(CART)
	$(V32PACK) pack $(PACKFLAGS) $< $@ || $(V32PACK) pack $< $@

packrom: obj/qasira.vbin $(GFX)
	@mkdir -p bin
	for f in $(GFX); do $(MEDIACONV) $$f -o obj/$$(basename $$f .png).vtex || exit 1; done
	for f in music/v32synth_*.wav; do $(MEDIACONV) $$f -o obj/$$(basename $$f .wav).vsnd || exit 1; done
	$(PACKROM) obj/qasira.xml -o $(CART)

tools:
	@for t in "$(V32CSHARP)" "$(V32CC)" "$(V32OPT)" "$(V32AS)" "$(V32SIM)" "$(V32PACK)"; do \
	    printf '%s: ' "$$t"; "$$t" --version 2>&1 | head -n 1; done
	@echo "options: $(CSFLAGS)"

music:
	$(PYTHON) music/compose.py

# this used to draw gfx/*.png again from art/*.py, over the author's own pictures. It does not any more, and
# neither do the scripts: run by hand, they write to obj/art/ (art/handmade.py)
assets:
	@echo "The pictures in gfx/ are drawn by hand, and nothing here draws over them. (make music writes the music.)"

map:
	sh tools/makemap.sh

check:
	sh tests/play.sh

wav:
	@mkdir -p obj
	$(CC) -O2 -I$(V32CCSRC) -o obj/tonewav ../shared/tonewav.c $(V32CCSRC)/v32synth.c -lm
	for s in $(SONGS); do obj/tonewav music/qasira.tone $$s obj/$$s.wav; done

clean:
	rm -rf obj bin tests/out music/v32synth_*.wav art/__pycache__ music/__pycache__

archive:
	$(MAKE) -C .. archive

.PHONY: FORCE banner tools all packrom music assets map check wav archive clean
