D3 STUDIO RECOMP - save editor for Diablo III: Eternal Collection
==================================================================

Made by retrogameworld (https://github.com/retrogameworld, Reddit: u/evillurkz).
Edits Nintendo Switch saves and the saves of the Diablo III recomp (it's the same save format).
Windows 10/11, 64-bit. Nothing to install.


THE FOLDER IS PORTABLE
----------------------
Unzip the "D3StudioRecomp" folder anywhere (Desktop, a USB stick, next to the recomp...) and run
D3StudioRecomp.exe. Everything the editor keeps - settings, the item list it reads from your game files, and the
backups of every save it changes - goes into the "data" folder next to it. Move or copy the whole folder and it
comes along. (Only if the folder can't be written to, for example inside Program Files, does it use
%LOCALAPPDATA%\D3StudioRecomp instead.)


BEFORE YOU START
----------------
- Close the game (or the emulator) before you edit, and keep it closed until you clicked Save Changes.
- Every Save Changes first makes a backup of that save (Open Backups shows them).
- Keep an extra copy of your save anyway, just in case.


HOW TO USE IT
-------------
1. Open a save: pick it in the list at the top (saves the editor found on this PC), or "Open Save Folder".
2. Pick a hero on the left.
3. GEAR: click a slot on the hero picture (or the slot buttons). FIND ITEMS on the right then shows only items for
   that slot and your hero's class. Type a name (e.g. "crown", "natalya"), pick one, and:
     - Equip        puts it on (what was there goes to the backpack, or to the stash if the backpack is full)
     - Transmog     changes the look of the selected item (only looks your hero's class can wear)
     - To Backpack / To Stash   adds a new copy there
     - Socket       puts the selected gem into the selected item (3 gems at most, like the game)
4. SELECTED ITEM: quality, transmog, dye, stack size / gem rank, sockets, affixes and socketed gems of the item
   you picked.
5. BACKPACK / STASH / FOLLOWERS: the items there; Duplicate, x10 or Delete them, or move them between backpack
   and stash.
6. HERO: name, level, paragon, Kanai's Cube powers.
7. ACCOUNT: gold, blood shards and all materials (per game mode), Bigger Stash, wings / pets / pennants / frames.
8. Save Changes (or Ctrl+S). Then start the game.

Item names and pictures come from YOUR game files, never from this download:
- With the recomp installed, the editor finds them by itself (or click "Recomp Folder" and pick the recomp folder:
  the one with Diablo3Recomp.exe, bin and data).
- Otherwise click "Game Files" and pick a RomFS dump of Diablo III (the folder that has CPKs\CoreCommon.cpk).
- Without either, you can still edit, but items show as numbers.

Good to know
- The stash has a size. The game throws away stash items stored past it, so the editor never does that: when the
  stash is full it tells you. Bigger Stash (ACCOUNT tab) gives that game mode 420 squares.
- A transmog only shows in the game if the hero's class can wear that look (a Monk can't use Raekor's, a
  Barbarian set). Keep "Hero's class" ticked in FIND ITEMS and you only see looks that work.
- Text too small or too big? ABOUT tab > Text size, or Ctrl + mouse wheel. It starts at Windows' own text size.


EDITING RECOMP SAVES (Diablo III recomp on PC)
----------------------------------------------
1. Quit the game.
2. Start the editor. It looks for the recomp by itself (next to the editor and in the usual game folders); the
   saves show up as "Recomp - save_0" in the list at the top. If not, click "Recomp Folder" and pick the folder
   with Diablo3Recomp.exe. The saves are in that folder's data\save\save_0.
3. Edit, Save Changes, start the game.


EDITING NINTENDO SWITCH SAVES
-----------------------------
On a Switch that runs homebrew (e.g. with JKSV):
1. In JKSV pick Diablo III: Eternal Collection and make a backup. It goes to the SD card:
   JKSV\Diablo III Eternal Collection\<backup name>\
   (the folder with account.dat, profile.dat and the heroes folder).
2. Copy that folder to your PC (SD card reader, or JKSV's FTP / MTP).
3. In the editor: Open Save Folder > pick that folder. Edit, Save Changes.
4. Copy the folder back to the same place on the SD card and restore it with JKSV (pick the backup, Restore).
5. Start the game.

On an emulator (Ryujinx, Ryubing, yuzu, suyu, sudachi, eden, citron, torzu): close the emulator; the editor finds
their Diablo III saves by itself (they show up in the list at the top). Or: in the emulator, right-click the game and open
its save data folder, then open that folder in the editor.

Seasonal and hardcore heroes have their own stash, gold and materials (pick the game mode on the ACCOUNT tab).


WHICH GAME VERSIONS
-------------------
Made and tested for Diablo III: Eternal Collection 2.7.7 (the newest Switch update, and the version the recomp
uses). It isn't tied to that version: item names, pictures and stats are read from your own game files each time,
and parts of a save the editor doesn't know are kept exactly as they were. Saves of other 2.7.x versions use the
same format; if a later update ever changes the format, the editor still opens the save but items may show as
numbers until the editor is updated.


SOURCE CODE
-----------
https://github.com/retrogameworld/Diablo3Recomp, folder source/save_editor (GNU GPL version 2).


CREDITS
-------
Based on the ideas and save research of D3StudioFork by jester:
    https://github.com/god-jester/D3StudioFork
which is based on D3Studio by TonicBox:
    https://github.com/Tonic-Box/D3Studio-Source
Thank you!

Headings use the Marcellus SC font by Astigmatic, SIL Open Font License 1.1 (MarcellusSC-OFL.txt).
Diablo is a trademark of Blizzard Entertainment. This is a fan-made tool, not made or supported by Blizzard or
Nintendo, and no game files are included.
