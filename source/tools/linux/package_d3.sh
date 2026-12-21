#!/bin/bash
# tools/linux/package_d3.sh: Diablo III Recomp for Linux x86-64, build/dist/Diablo3Recomp-v<version>-Linux-x64.zip, laid
# out like the Windows one: the starter on top, the program with what it needs in bin/, the player's data in data/.
# On a machine with podman it runs itself inside the build container (tools/linux/Containerfile: Ubuntu 22.04, so the
# result runs on glibc 2.35+). No game code or game files: the setup makes them from the player's own.
# The system provides glibc, libstdc++, zlib, the Vulkan loader and the GPU drivers.
set -euo pipefail
cd "$(dirname "$0")/../.."
IMG=localhost/lasrecomp-build:amd64
if [ "${1:-}" != inside ]; then
    podman build -q --arch amd64 -t "$IMG" -f tools/linux/Containerfile tools/linux >/dev/null
    exec podman run --rm --arch amd64 -e PACKAGE_SUFFIX -v "$PWD:/src" -v "$(dirname "$PWD"):/repo:ro" -w /src "$IMG" tools/linux/package_d3.sh inside
fi
L=$PWD/build/linux/x86_64
P=$L/deps
B=$L/game
NAME=Diablo3Recomp
VERSION=$(head -1 D3_VERSION)${PACKAGE_SUFFIX:-}
TOP=build/dist/$NAME
OUT=build/dist/$NAME-v$VERSION-Linux-x64.zip

tools/linux/build_deps.sh x86_64
# side by side: the program, the game code generator, hactool, the compiler for the player's machine
make -j"$(nproc)" B="$B" DEPS="$P" SHADERC=-lshaderc_shared ARCH=x86_64 "$B/lasrecomp" & J1=$!
( V=$L/gen-venv
  if [ ! -f "$V/.ok" ]; then
      rm -rf "$V" && python3.12 -m venv "$V"
      "$V/bin/python" -m pip install -q pyinstaller==6.22.3 capstone==5.0.9 unicorn==2.1.4 lz4==4.4.5
      touch "$V/.ok"
  fi
  "$V/bin/python" -m PyInstaller --noconfirm --clean --log-level WARN --distpath "$L/helper" --workpath "$L/pyinstaller" \
      tools/lasgen.spec ) & J2=$!
CC=clang tools/hactool/build.sh "$L/helper/hactool" & J3=$!
( grep -q "^VER=$(cat build/zig/.version 2>/dev/null)$" tools/fetch_zig.sh && [ -x build/zig/zig ] ||
  { ZIG_TARGET=x86_64-linux tools/fetch_zig.sh && sed -n 's/^VER=//p' tools/fetch_zig.sh > build/zig/.version; } ) & J4=$!
for j in $J1 $J2 $J3 $J4; do wait "$j"; done
if nm "$B/lasrecomp" | grep ' f_70' >/dev/null; then echo "$B/lasrecomp has game code linked in"; exit 1; fi

rm -rf "$TOP" && mkdir -p "$TOP/bin/lib" "$TOP/bin/gamelib-src" "$TOP/data"
cp "$B/lasrecomp" "$L/helper/hactool" "$TOP/bin/"
llvm-strip --strip-debug "$TOP/bin/lasrecomp"  # (symbols stay: crash backtraces name functions)
llvm-strip "$TOP/bin/hactool"
cp -R "$L/helper/lasgen" build/zig assets/d3_art "$TOP/bin/"
rm -f "$TOP/bin/zig/.version"
cp runtime/cpu.h runtime/simd.h runtime/simd_fp.h runtime/gamelib.h tools/gamelib_entry.c runtime/hle/hle_symbols.txt \
   "$TOP/bin/gamelib-src/"
cp docs/icon/icon_1024.png "$TOP/bin/icon.png"
F=third_party/fonts
cp $F/MarcellusSC/MarcellusSC-Regular.ttf $F/EBGaramond/EBGaramond.ttf $F/BIZUDPGothic/BIZUDPGothic-Regular.ttf \
   $F/DejaVu/DejaVuSans.ttf $F/DejaVu/DejaVuSans-Bold.ttf "$TOP/bin/"
for f in MarcellusSC EBGaramond BIZUDPGothic; do cp "$F/$f/OFL.txt" "$TOP/bin/$f-OFL.txt"; done
cp $F/DejaVu/LICENSE "$TOP/bin/DejaVu-LICENSE.txt"
cp LICENSE "$TOP/bin/LASRecomp-LICENSE.txt"
cp build/hactool-src/LICENSE "$TOP/bin/hactool-LICENSE.txt"
cp /repo/LICENSE "$TOP/LICENSE.txt"
cp /repo/CHANGELOG.md "$TOP/CHANGELOG.txt"
sed "s/@VERSION@/$VERSION/" tools/linux/README_d3.txt > "$TOP/README.txt"
cp tools/linux/Diablo3Recomp "$TOP/"
echo "Base game NSP + update 2.7.7 NSP + prod.keys (+ optional DLC and voice pack NSPs). See README.txt." \
    > "$TOP/data/PUT YOUR GAME FILES HERE.txt"

# libraries: what the program needs (DT_NEEDED, recursively) that deps/ provides; anything else must be a system one
SYSTEM_LIBS='^(libc|libm|libdl|libpthread|librt|libresolv|libstdc\+\+|libgcc_s|libvulkan|libz)\.so|^ld-linux'
todo=("$TOP/bin/lasrecomp" "$TOP/bin/hactool")
while [ ${#todo[@]} -gt 0 ]; do
    f=${todo[0]}; todo=("${todo[@]:1}")
    for n in $(readelf -d "$f" | sed -n 's/.*(NEEDED).*\[\(.*\)\]/\1/p'); do
        [ -e "$TOP/bin/lib/$n" ] && continue
        if [ -e "$P/lib/$n" ]; then
            cp -L "$P/lib/$n" "$TOP/bin/lib/$n"
            patchelf --set-rpath '$ORIGIN' "$TOP/bin/lib/$n"
            todo+=("$TOP/bin/lib/$n")
        elif ! [[ $n =~ $SYSTEM_LIBS ]]; then
            echo "package: $(basename "$f") needs $n, neither bundled nor a base system library"; exit 1
        fi
    done
done
patchelf --set-rpath '$ORIGIN/lib' "$TOP/bin/lasrecomp"
if ls "$TOP/bin/lib" | grep -iE 'x264|x265|xvid|postproc|vulkan'; then echo "package: library that must not ship"; exit 1; fi
if [ -n "$(find "$TOP" \( -name '*.nsp' -o -name '*.keys' -o -name 'lasgame*' \) -print -quit)" ]; then
    echo "package: game files inside"; exit 1
fi

# (a checkout on a Windows drive has every file executable: here only programs and libraries are)
rm -f "$OUT"
python3.12 - "$TOP" "$OUT" <<'EOF'
import os, stat, sys, zipfile
top, out = sys.argv[1:]
with zipfile.ZipFile(out, 'w', zipfile.ZIP_DEFLATED, compresslevel=9) as z:
    for folder, dirs, files in os.walk(top):
        dirs.sort()
        for name in sorted(files):
            path = os.path.join(folder, name)
            if os.path.islink(path):
                sys.exit(f'package: {path} is a link')
            data = open(path, 'rb').read()
            e = zipfile.ZipInfo(os.path.relpath(path, os.path.dirname(top)))
            e.create_system, e.compress_type = 3, zipfile.ZIP_DEFLATED  # (3: Unix, for the permissions)
            e.external_attr = (stat.S_IFREG | (0o755 if data[:4] == b'\x7fELF' or data[:2] == b'#!' else 0o644)) << 16
            z.writestr(e, data)
EOF
ls -la "$OUT"
sha256sum "$OUT"
