#!/bin/bash
# tools/windows/package_d3.sh (MSYS2 UCRT64 shell, packages as in .github/workflows/build.yml): Diablo III Recomp for
# Windows x64, build/dist/Diablo3Recomp-v<version>-Windows-x64.zip: the starter on top, the program with what it needs in
# bin/, the player's data in data/. tools/linux/package_d3.sh is the same for Linux. No game code or game files.
# PY: a python.org CPython 3.12 (default: py -3.12). FFmpeg is the LGPL one of tools/build_deps_windows.sh.
set -euo pipefail
cd "$(dirname "$0")/../.."
B=build/win-release
P=$PWD/build/deps-win
NAME=Diablo3Recomp
VERSION=$(head -1 D3_VERSION | tr -d '\r')${PACKAGE_SUFFIX:-}
TOP=build/dist/$NAME
OUT=build/dist/$NAME-v$VERSION-Windows-x64.zip

tools/build_deps_windows.sh
make -j"$(nproc)" B="$B" DEPS="$P" RELEASE=1 "$B/lasrecomp.exe"
! nm "$B/lasrecomp.exe" | grep ' f_70' >/dev/null  # (no game code inside)

V=build/gen-venv
if [ ! -f $V/.ok ]; then
    rm -rf $V
    if [ -n "${PY:-}" ]; then "$PY" -m venv $V; else py -3.12 -m venv $V; fi
    $V/Scripts/python.exe -m pip install -q pyinstaller==6.22.3 capstone==5.0.9 unicorn==2.1.4 lz4==4.4.5
    touch $V/.ok
fi
$V/Scripts/python.exe -m PyInstaller --noconfirm --clean --log-level WARN --distpath build/helper \
    --workpath build/pyinstaller tools/lasgen.spec
$V/Scripts/python.exe tools/pe_no_cfg.py build/helper/lasgen/lasgen.exe

CC=clang tools/hactool/build.sh build/helper/hactool.exe
[ -x build/zig/zig.exe ] || tools/fetch_zig.sh
make zig-slim
windres -I docs/icon -I runtime/platform runtime/platform/windows.rc -o build/starter_rc.o
clang -O2 -municode -mwindows -static -s tools/d3_starter.c build/starter_rc.o -o build/$NAME.exe -lcomctl32 -lgdi32 -luser32

rm -rf "$TOP" "$OUT" && mkdir -p "$TOP/bin/gamelib-src" "$TOP/data"
cp build/$NAME.exe "$TOP/"
cp $B/lasrecomp.exe $B/lasrecomp.dll.a build/helper/hactool.exe "$TOP/bin/"
cp -R build/helper/lasgen assets/d3_art "$TOP/bin/"
cp -R build/zig-slim "$TOP/bin/zig"
cp runtime/cpu.h runtime/simd.h runtime/simd_fp.h runtime/gamelib.h tools/gamelib_entry.c runtime/hle/hle_symbols.txt \
   "$TOP/bin/gamelib-src/"
F=third_party/fonts
cp $F/MarcellusSC/MarcellusSC-Regular.ttf $F/EBGaramond/EBGaramond.ttf "$TOP/bin/"
for f in MarcellusSC EBGaramond; do cp $F/$f/OFL.txt "$TOP/bin/$f-OFL.txt"; done
cp LICENSE "$TOP/bin/LASRecomp-LICENSE.txt"
cp build/hactool-src/LICENSE "$TOP/bin/hactool-LICENSE.txt"
cp ../LICENSE "$TOP/LICENSE.txt"
cp ../CHANGELOG.md "$TOP/CHANGELOG.txt"
sed "s/@VERSION@/$VERSION/" tools/windows/README_d3.txt > "$TOP/README.txt"
echo "Base game NSP + update 2.7.7 NSP + prod.keys (+ optional DLC and voice pack NSPs). See README.txt." \
    > "$TOP/data/PUT YOUR GAME FILES HERE.txt"
# the DLLs (vulkan-1.dll comes with every Vulkan driver)
for f in $B/lasrecomp.exe build/helper/hactool.exe; do PATH="$P/bin:$PATH" ldd $f; done |
    awk '(/ucrt64/ || /deps-win/) && !/vulkan-1/ {print $3}' | sort -u | xargs -I{} cp -u {} "$TOP/bin/"
! ls "$TOP/bin" | grep -iE 'x264|x265|xvid|postproc'  # (no GPL codec libraries)
[ -z "$(find "$TOP" \( -name '*.nsp' -o -name '*.keys' -o -name 'lasgame*' \) -print -quit)" ] || { echo "game files inside"; exit 1; }
(cd build/dist && zip -qr "$(basename "$OUT")" $NAME)
ls -la "$OUT"
sha256sum "$OUT"
