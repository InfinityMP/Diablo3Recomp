#!/bin/bash
# tools/hactool/build.sh <output file>: hactool (SciresM, ISC) from its pinned source, with one addition: the options
# --ncaoffset and --basencaoffset, which say where in its file an NCA starts. So the setup (runtime/d3_setup.c) reads
# the player's NSPs as they are, without unpacking them first. The patch also stops hactool from writing past the end
# of its buffer when prod.keys has a line of more than 1023 characters.
# Linux and Windows (MSYS2); CC / AR choose the tools (MinGW cross build: CC=x86_64-w64-mingw32-gcc).
set -euo pipefail
cd "$(dirname "$0")/../.."
OUT=$(realpath -m "$1")
COMMIT=1d64a83450e025622f3468c28fc4164dad2c5ef6
W=build/hactool-src
if [ "$(git -C "$W" rev-parse HEAD 2>/dev/null)" != "$COMMIT" ]; then
    rm -rf "$W" && mkdir -p "$W"
    git -C "$W" init -q
    git -C "$W" fetch -q --depth 1 https://github.com/SciresM/hactool "$COMMIT"
    git -C "$W" checkout -q FETCH_HEAD
fi
git -C "$W" checkout -q -f . && git -C "$W" clean -qfdx
git -C "$W" apply --whitespace=nowarn - < tools/hactool/nca-offset.patch
sed "s/^CC = .*/CC = ${CC:-gcc}/" "$W/config.mk.template" > "$W/config.mk"
make -C "$W/mbedtls" -s lib CC="${CC:-gcc}" AR="${AR:-ar}" ${WINDOWS_BUILD:+WINDOWS_BUILD=1}
make -C "$W" -s -j4 hactool
mkdir -p "$(dirname "$OUT")"
if [ -f "$W/hactool.exe" ]; then cp "$W/hactool.exe" "$OUT"; else cp "$W/hactool" "$OUT"; fi
