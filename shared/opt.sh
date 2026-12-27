#!/bin/sh
# opt.sh -- v32csharp runs this in place of v32opt (--opt=../shared/opt.sh in the Makefiles). v32opt works in
# silence and the cartridge hardly changes its size; this says that it ran, which one, and what it did.
#     opt.sh -O3 IN.asm -o OUT.asm
tool=${V32OPT:-v32opt}
game=${GAME:+[$GAME] }          # which game this is, from its Makefile
if ! command -v "$tool" >/dev/null 2>&1; then
    echo "opt.sh: cannot run v32opt ($tool): put it in PATH, set V32OPT=, or build without it (make OPT=)" >&2
    exit 1
fi
# instructions: the lines that are not blank, comments, labels or directives
count() { grep -cE '^[[:space:]]+[A-Za-z]' "$1"; }
before=$(count "$2")
echo "${game}v32opt $1: $tool ($("$tool" --version 2>/dev/null | sed -n '1s/.* //p')), this takes some seconds..."
"$tool" "$@" || { echo "opt.sh: v32opt failed" >&2; exit 1; }
[ -s "$4" ] || { echo "opt.sh: v32opt wrote no $4" >&2; exit 1; }
calls() { grep -ciE '^[[:space:]]+call[[:space:]]' "$1"; }
echo "${game}v32opt $1: $before instructions and $(calls "$2") calls before, $(count "$4") and $(calls "$4") after"
