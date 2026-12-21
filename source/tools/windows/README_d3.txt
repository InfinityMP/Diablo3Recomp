Diablo III Recomp v@VERSION@ (Windows) - a native PC port of Diablo III: Eternal Collection for Nintendo Switch.
No game files are included: you need your own.

FIRST START
1. Put these in the "data" folder:
     - your Diablo III: Eternal Collection base game NSP
     - your update 2.7.7 NSP (v1441792)
     - your prod.keys (from your own Switch, firmware 22.5.0 or newer)
     - optional: your Diablo III DLC NSPs and voice pack NSPs (voice packs are unpacked once; then pick
       the voice language in the game's own Options)
2. Double-click Diablo3Recomp.exe.
   The first start unpacks the game and builds it for your PC (about 15-45 minutes, needs ~25 GB free).
   After that the game starts straight away.
3. Afterwards your NSPs and prod.keys are moved to the folder "Your game files (no longer needed)"
   next to Diablo3Recomp.exe. The game does not use them any more: delete that folder or keep it as a backup.

Needs: Windows 10/11 64-bit, a graphics card with Vulkan 1.3, a CPU with AVX2.
Licences: LICENSE.txt (Diablo III Recomp: GNU GPL version 2 - the source code is on GitHub; parts from LAS
Recomp stay MIT: bin\LASRecomp-LICENSE.txt), bin\hactool-LICENSE.txt (ISC), bin\zig\LICENSE (MIT),
bin\MarcellusSC-OFL.txt and bin\EBGaramond-OFL.txt (SIL Open Font License). In bin: FFmpeg (LGPL 2.1 or later,
tools/build_deps_windows.sh in the source code builds it), SDL 3 (zlib), shaderc (Apache 2.0).
