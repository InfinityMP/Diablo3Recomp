using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;

namespace D3Core;

public static class Locator
{
	private const string TitleId = "01001B300B9BE000";

	public static string RecompDataRoot(string folder)
	{
		if (string.IsNullOrEmpty(folder) || !Directory.Exists(folder))
		{
			return null;
		}
		string[] array = new string[3]
		{
			folder,
			Path.Combine(folder, "bin"),
			Path.Combine(folder, "build")
		};
		foreach (string text in array)
		{
			if (File.Exists(Path.Combine(text, "lasrecomp.exe")) || File.Exists(Path.Combine(text, "lasrecomp")))
			{
				string text2 = Pointer(text);
				if (text2 != null)
				{
					return text2;
				}
				if (IsRoot(text))
				{
					return text;
				}
				string directoryName = Path.GetDirectoryName(text);
				string text3 = ((directoryName == null) ? null : Path.Combine(directoryName, "data"));
				if (text3 != null && IsRoot(text3))
				{
					return text3;
				}
				if (IsRoot(directoryName))
				{
					return directoryName;
				}
				return text;
			}
		}
		if (IsRoot(folder))
		{
			return folder;
		}
		if (IsRoot(Path.Combine(folder, "data")) && File.Exists(Path.Combine(folder, "Diablo3Recomp.exe")))
		{
			return Path.Combine(folder, "data");
		}
		string text4 = Path.Combine(folder, "src", "d3recomp");
		if (IsRoot(text4))
		{
			return text4;
		}
		return null;
		static bool IsRoot(string d)
		{
			if (d != null)
			{
				if (!Directory.Exists(Path.Combine(d, "extracted")) && !Directory.Exists(Path.Combine(d, "save")))
				{
					return File.Exists(Path.Combine(d, "larecomp.ini"));
				}
				return true;
			}
			return false;
		}
		static string Pointer(string exeDir)
		{
			string path = Path.Combine(exeDir, "data_root.txt");
			if (!File.Exists(path))
			{
				return null;
			}
			string text5 = File.ReadLines(path).FirstOrDefault()?.Trim();
			if (string.IsNullOrEmpty(text5) || !Directory.Exists(text5))
			{
				return null;
			}
			return text5;
		}
	}

	public static string RecompExe(string folder)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		string[] array = new string[4]
		{
			folder,
			Path.Combine(folder, "bin"),
			Path.Combine(folder, "build"),
			Path.Combine(folder, "src", "d3recomp", "build")
		};
		for (int i = 0; i < array.Length; i++)
		{
			string text = Path.Combine(array[i], "lasrecomp.exe");
			if (File.Exists(text))
			{
				return text;
			}
		}
		return null;
	}

	public static string RomfsOf(string recompRoot)
	{
		if (recompRoot == null)
		{
			return null;
		}
		string text = Path.Combine(recompRoot, "extracted", "romfs");
		if (!CpkFileSystem.LooksLikeRomfs(text))
		{
			return null;
		}
		return text;
	}

	public static string ResolveGameFiles(string folder)
	{
		if (string.IsNullOrEmpty(folder))
		{
			return null;
		}
		if (CpkFileSystem.LooksLikeRomfs(folder))
		{
			return folder;
		}
		if (Path.GetFileName(folder).Equals("CPKs", StringComparison.OrdinalIgnoreCase))
		{
			string directoryName = Path.GetDirectoryName(folder);
			if (CpkFileSystem.LooksLikeRomfs(directoryName))
			{
				return directoryName;
			}
		}
		string text = Path.Combine(folder, "romfs");
		if (CpkFileSystem.LooksLikeRomfs(text))
		{
			return text;
		}
		return RomfsOf(RecompDataRoot(folder));
	}

	public static IEnumerable<string> RecompCandidates(Settings s)
	{
		if (!string.IsNullOrEmpty(s.RecompFolder))
		{
			yield return s.RecompFolder;
		}
		string baseDirectory = AppContext.BaseDirectory;
		for (string d = baseDirectory; d != null; d = Path.GetDirectoryName(d))
		{
			yield return d;
		}
		foreach (string d in from driveInfo in DriveInfo.GetDrives()
			where driveInfo.IsReady && driveInfo.DriveType == DriveType.Fixed
			select driveInfo.RootDirectory.FullName)
		{
			yield return Path.Combine(d, "Diablo3Recomp");
			yield return Path.Combine(d, "Games", "Diablo3Recomp");
			yield return Path.Combine(d, "Games", "Diablo III Recomp");
			yield return Path.Combine(d, "Diablo III Recomp");
		}
		string docs = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
		yield return Path.Combine(docs, "Diablo3Recomp");
		yield return Path.Combine(docs, "Downloads", "Diablo3Recomp");
	}

	public static string FindRecompRoot(Settings s)
	{
		foreach (string item in RecompCandidates(s))
		{
			try
			{
				string text = RecompDataRoot(item);
				if (text != null && (Directory.Exists(Path.Combine(text, "save")) || RomfsOf(text) != null))
				{
					return text;
				}
				if (!Directory.Exists(item))
				{
					continue;
				}
				foreach (string item2 in from x in Directory.GetDirectories(item, "Diablo3Recomp*")
					orderby x descending
					select x)
				{
					text = RecompDataRoot(item2);
					if (text != null && (Directory.Exists(Path.Combine(text, "save")) || RomfsOf(text) != null))
					{
						return text;
					}
				}
			}
			catch
			{
			}
		}
		return null;
	}

	public static List<FoundSave> FindSaves(Settings s, string recompRoot)
	{
		List<FoundSave> list = new List<FoundSave>();
		try
		{
			string[] directories;
			if (recompRoot != null)
			{
				string path = Path.Combine(recompRoot, "save");
				if (Directory.Exists(path))
				{
					directories = Directory.GetDirectories(path, "save_*");
					foreach (string text in directories)
					{
						Add("Recomp  ·  " + Path.GetFileName(text), text, SaveKind.Recomp);
					}
					foreach (string item in from d in Directory.GetDirectories(path)
						where !Path.GetFileName(d).StartsWith("save_")
						select d)
					{
						Add("Recomp  ·  " + Path.GetFileName(item), item, SaveKind.Recomp);
					}
				}
			}
			string folderPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
			directories = new string[2] { "Ryujinx", "Ryubing" };
			foreach (string text2 in directories)
			{
				string path2 = Path.Combine(folderPath, text2, "bis", "user", "save");
				if (Directory.Exists(path2))
				{
					string[] directories2 = Directory.GetDirectories(path2);
					foreach (string text3 in directories2)
					{
						Add(text2 + "  ·  " + Path.GetFileName(text3), Path.Combine(text3, "0"), SaveKind.Switch);
					}
				}
			}
			directories = new string[6] { "yuzu", "suyu", "sudachi", "eden", "citron", "torzu" };
			foreach (string text4 in directories)
			{
				string path3 = Path.Combine(folderPath, text4, "nand", "user", "save", "0000000000000000");
				if (!Directory.Exists(path3))
				{
					continue;
				}
				string[] directories2 = Directory.GetDirectories(path3);
				foreach (string text5 in directories2)
				{
					string text6 = Path.Combine(text5, "01001B300B9BE000");
					if (Directory.Exists(text6))
					{
						Add(text4 + "  ·  user " + Path.GetFileName(text5).Substring(0, 8), text6, SaveKind.Switch);
					}
				}
			}
		}
		catch
		{
		}
		if (!string.IsNullOrEmpty(s.LastSave))
		{
			string last = SaveSet.FindSaveRoot(s.LastSave);
			if (last != null && !list.Any((FoundSave x) => string.Equals(x.Folder, last, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(new FoundSave("Last opened  ·  " + last, last, SaveKind.Unknown));
			}
		}
		return list;
		void Add(string label, string folder, SaveKind k)
		{
			string root = SaveSet.FindSaveRoot(folder);
			if (root != null && !list.Any((FoundSave x) => string.Equals(x.Folder, root, StringComparison.OrdinalIgnoreCase)))
			{
				list.Add(new FoundSave(label, root, k));
			}
		}
	}

	public static bool RecompRunning()
	{
		return Process.GetProcessesByName("lasrecomp").Length != 0;
	}
}
