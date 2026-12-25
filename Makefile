# Qasira -- both games: Embers of Qasira (embers/) and its prequel, Kindling of Qasira (kindling/)
#
#   make                 both cartridges: embers/bin/EMBERSofQASIRA.v32 and kindling/bin/KINDLINGofQASIRA.v32
#   make embers          only that one (make kindling: only the other)
#   make check           the test scenes of both; SCENES="texts world" picks some
#   make music, make wav, make tools, make clean     the same rule in both
#   make archive         zip the repository to ../QASIRA-project-YYYYMMDD.zip (today; ARCHDATE= for another date)
#
# Options go through to both: make OPT=, make embers OPT=-O2. Each game has a Makefile of its own, and builds with
# what is in engine/ and shared/.

GAMES = embers kindling
PROJ = QASIRA
ARCHDATE ?= $(shell date '+%Y%m%d')
ARCHIVE ?= ../$(PROJ)-project-$(ARCHDATE).zip

all: $(GAMES)

$(GAMES):
	@$(MAKE) --no-print-directory -C $@

check music wav tools clean:
	@for g in $(GAMES); do $(MAKE) --no-print-directory -C $$g $@ || exit 1; done

# what .gitignore leaves out is left out here too; the cartridges in bin/ are not touched
archive:
	@rm -f $(ARCHIVE)
	@zip -qr $(ARCHIVE) . -x '.git' '.git/*' '*/obj/*' '*/bin/*' '*/build/*' '*/out/*' 'obj/*' 'bin/*' '*/v32synth_*.wav' \
	    '*/__pycache__/*' '*.pyc' '*.zip' '*.patch' '*.v32' '*.vbin' '*.vtex' '*.vsnd' '*.asm' \
	    '*.memc' '*~' '.*.sw[op]' '*.DS_Store' '*.tmp'
	@echo "wrote $(ARCHIVE)"

.PHONY: all $(GAMES) check music wav tools archive clean
