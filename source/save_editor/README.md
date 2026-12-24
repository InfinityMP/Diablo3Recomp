# D3 Studio Recomp (source)

The save editor for this recomp and for Switch saves of Diablo III: Eternal Collection. C#, .NET 8, WPF, Windows only.

- `D3StudioRecomp`: the program's window.
- `D3Core`: reading and writing saves, item data and pictures from your own game files. The `D3.*` folders are the classes for the save format's messages (Google Protocol Buffers).
- `package`: the text files that go into the download.

The source of versions up to 0.4.9 was lost. This one was rebuilt from the released v0.4.9 program, so it has few comments and some odd variable names. It passed the same 490 self-test checks with the same results.

**Build** (.NET SDK 8 or newer):

`dotnet publish D3StudioRecomp/D3StudioRecomp.csproj -c Release -o out`

**Self-test** (changes the save, so use a copy; it runs off-screen and writes a report):

`D3StudioRecomp.exe --selftest report.txt --save <folder with a copy of a save>`

It contains no game files. Based on the ideas and save research of [D3StudioFork](https://github.com/god-jester/D3StudioFork) by jester, itself based on [D3Studio](https://github.com/Tonic-Box/D3Studio-Source) by TonicBox. License: GNU GPL version 2, like the rest of this repository. Google.Protobuf has its own BSD license, the Marcellus SC font the SIL Open Font License.
