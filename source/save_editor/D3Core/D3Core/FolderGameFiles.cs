using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace D3Core;

public sealed class FolderGameFiles : IGameFiles
{
	private readonly string _dir;

	public IEnumerable<string> Names => from f in Directory.EnumerateFiles(_dir, "*", SearchOption.AllDirectories)
		select Path.GetRelativePath(_dir, f).Replace(Path.DirectorySeparatorChar, '\\').Replace("__", "|");

	public FolderGameFiles(string dir)
	{
		_dir = dir;
	}

	private string P(string name)
	{
		return Path.Combine(_dir, name.Replace('\\', Path.DirectorySeparatorChar).Replace("|", "__"));
	}

	public byte[] Read(string name)
	{
		string path = P(name);
		if (!File.Exists(path))
		{
			return null;
		}
		return File.ReadAllBytes(path);
	}
}
