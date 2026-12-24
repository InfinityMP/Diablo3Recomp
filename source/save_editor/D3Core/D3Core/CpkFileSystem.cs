using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace D3Core;

public sealed class CpkFileSystem : IDisposable
{
	private readonly List<CpkArchive> _archives = new List<CpkArchive>();

	private readonly Dictionary<string, (CpkArchive a, CpkArchive.Entry e)> _files = new Dictionary<string, (CpkArchive, CpkArchive.Entry)>(StringComparer.OrdinalIgnoreCase);

	public string Root { get; }

	public IEnumerable<string> Names => _files.Keys;

	public static bool LooksLikeRomfs(string dir)
	{
		if (Directory.Exists(Path.Combine(dir, "CPKs")))
		{
			return File.Exists(Path.Combine(dir, "CPKs", "CoreCommon.cpk"));
		}
		return false;
	}

	public CpkFileSystem(string romfs, Func<string, bool> wantArchive = null)
	{
		Root = romfs;
		string path = Path.Combine(romfs, "CPKs");
		string path2 = Path.Combine(romfs, "Update", "CPKs");
		List<string> list = Directory.GetFiles(path, "*.cpk").OrderBy((string f) => f, NaturalComparer.Instance).ToList();
		if (Directory.Exists(path2))
		{
			list.AddRange(Directory.GetFiles(path2, "*.cpk").OrderBy((string f) => Path.GetFileName(f), NaturalComparer.Instance));
		}
		foreach (string item in list)
		{
			string fileNameWithoutExtension = Path.GetFileNameWithoutExtension(item);
			if (fileNameWithoutExtension.Contains("Cutscene", StringComparison.OrdinalIgnoreCase) || (wantArchive != null && !wantArchive(fileNameWithoutExtension)))
			{
				continue;
			}
			CpkArchive cpkArchive;
			try
			{
				cpkArchive = new CpkArchive(item);
			}
			catch
			{
				continue;
			}
			_archives.Add(cpkArchive);
			foreach (CpkArchive.Entry value in cpkArchive.Entries.Values)
			{
				_files[value.Name] = (cpkArchive, value);
			}
		}
	}

	public bool Exists(string name)
	{
		return _files.ContainsKey(name);
	}

	public byte[] Read(string name)
	{
		if (!_files.TryGetValue(name, out (CpkArchive, CpkArchive.Entry) value))
		{
			return null;
		}
		return value.Item1.Read(value.Item2);
	}

	public void Dispose()
	{
		foreach (CpkArchive archive in _archives)
		{
			archive.Dispose();
		}
	}
}
