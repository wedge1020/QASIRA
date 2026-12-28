# Qasira -- both games: Embers of Qasira (embers/) and its prequel, Kindling of Qasira (kindling/)
#
#   make                 both cartridges: embers/bin/EMBERSofQASIRA.v32 and kindling/bin/KINDLINGofQASIRA.v32
#                        (and each one compressed, .v32z, when v32pack is there)
#   make embers          only that one (make kindling: only the other)
#   make check           the test scenes of both; SCENES="texts world" picks some
#   make music, make wav, make tools, make clean     the same rule in both
#   make archive         zip the repository to ../QASIRA-project-YYYYMMDD.zip (today; ARCHDATE= for another date), and
#                        remove the older QASIRA-project-YYYYMMDD.zip beside it once the new one is written
#
# Options go through to both: make OPT=, make embers OPT=-O2. Each game has a Makefile of its own, and builds with
# what is in engine/ and shared/.

GAMES = embers kindling
PROJ = QASIRA
ARCHDATE ?= $(shell date '+%Y%m%d')
ARCHIVE ?= ../$(PROJ)-project-$(ARCHDATE).zip
# the archives to replace: only files of exactly this name, eight digits for the date, in the folder above (none with an ARCHIVE= of your own)
DATED = ../$(PROJ)-project-$(ARCHDATE).zip
OLDARCH = $(if $(filter $(DATED),$(ARCHIVE)),$(wildcard ../$(PROJ)-project-[0-9][0-9][0-9][0-9][0-9][0-9][0-9][0-9].zip))

all: $(GAMES)

$(GAMES):
	@$(MAKE) --no-print-directory -C $@

check music wav tools clean:
	@for g in $(GAMES); do $(MAKE) --no-print-directory -C $$g $@ || exit 1; done

# what .gitignore leaves out is left out here too; the cartridges in bin/ are not touched
archive:
	@rm -f "$(ARCHIVE).new"
	@zip -qr "$(ARCHIVE).new" . -x '.git' '.git/*' '*/obj/*' '*/bin/*' '*/build/*' '*/out/*' 'obj/*' 'bin/*' '*/v32synth_*.wav' \
	    '*/__pycache__/*' '*.pyc' '*.zip' '*.patch' '*.v32' '*.v32z' '*.vbin' '*.vtex' '*.vsnd' '*.asm' \
	    '*.memc' '*~' '.*.sw[op]' '*.DS_Store' '*.tmp'
	@mv -f "$(ARCHIVE).new" "$(ARCHIVE)"
	@echo "wrote $(ARCHIVE)"
	@for old in $(OLDARCH); do [ "$$old" = "$(ARCHIVE)" ] || { rm -f "$$old" && echo "removed $$old"; }; done

.PHONY: all $(GAMES) check music wav tools archive clean
