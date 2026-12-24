using System.Collections.Generic;

namespace D3Core;

public sealed class CpkGameFiles : IGameFiles
{
	private readonly CpkFileSystem _fs;

	public IEnumerable<string> Names => _fs.Names;

	public CpkGameFiles(CpkFileSystem fs)
	{
		_fs = fs;
	}

	public byte[] Read(string name)
	{
		return _fs.Read(name);
	}
}
