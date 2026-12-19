# Embers of Qasira -- builds the cartridge bin/qasira.v32
#
#   make            translate, compile, assemble and pack (v32cs, v32cc, v32as, python3)
#   make OPT=-O2    the same through v32opt
#   make packrom    pack with the stock packrom, and png2vircon / wav2vircon or MEDIAtoVIRCON
#   make assets     draw the pictures and write the music again (python3, Pillow, numpy)
#   make check      play test scenes in v32sim (tests/play.sh)
#   make wav        render the songs to obj/*.wav (tools/tonewav.c; V32CCSRC=../v32cc/src)
#
# The tools come from PATH, or V32CS=, V32CC=, V32AS=, V32OPT=, V32SIM= name them; a v32tools tree
# beside this folder (../v32cs/bin/v32cs ...) is used when they are not in PATH.

tool = $(or $(shell command -v $(1) 2>/dev/null),$(wildcard $(CURDIR)/../$(1)/bin/$(1)),$(1))
V32CS ?= $(call tool,v32cs)
export V32CC ?= $(call tool,v32cc)
export V32AS ?= $(call tool,v32as)
export V32OPT ?= $(call tool,v32opt)
export V32SIM ?= $(call tool,v32sim)
PYTHON ?= python3
PACKROM ?= packrom
MEDIACONV ?= MEDIAtoVIRCON
V32CCSRC ?= ../v32cc/src
OPT ?=
# garbage collection and exceptions: see README.md, "What it costs"
CSFLAGS = --alloc=gc --exceptions $(OPT) $(DEFS)

SRC = $(wildcard src/*.cs)
GFX = gfx/tiles.png gfx/actors.png gfx/ui.png gfx/title.png gfx/glow.png
SONGS = town title dunes cistern battle boss inn finale

all: bin/QASIRA.v32

obj/qasira.vbin obj/qasira.xml: $(SRC) music/qasira.tone
	@mkdir -p obj
	$(V32CS) $(SRC) $(CSFLAGS) -o obj/qasira.vbin --rom-xml=obj/qasira.xml --no-build-scripts

bin/QASIRA.v32: obj/qasira.vbin $(GFX) tools/pack.py
	@mkdir -p bin
	$(PYTHON) tools/pack.py obj/qasira.xml $@ gfx music

packrom: obj/qasira.vbin $(GFX)
	@mkdir -p bin
	for f in $(GFX); do $(MEDIACONV) $$f -o obj/$$(basename $$f .png).vtex || exit 1; done
	for f in music/v32synth_*.wav; do $(MEDIACONV) $$f -o obj/$$(basename $$f .wav).vsnd || exit 1; done
	$(PACKROM) obj/qasira.xml -o bin/qasira.v32

assets:
	$(PYTHON) art/make_tiles.py
	$(PYTHON) art/make_sprites.py
	$(PYTHON) art/make_glow.py
	$(PYTHON) music/compose.py

check:
	sh tests/play.sh

wav:
	@mkdir -p obj
	$(CC) -O2 -I$(V32CCSRC) -o obj/tonewav tools/tonewav.c $(V32CCSRC)/v32synth.c -lm
	for s in $(SONGS); do obj/tonewav music/qasira.tone $$s obj/$$s.wav; done

clean:
	rm -rf obj bin tests/out music/v32synth_*.wav art/__pycache__ music/__pycache__

.PHONY: all packrom assets check wav clean
