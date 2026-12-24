using System.Collections.Generic;

namespace D3Core;

public interface IGameFiles
{
	IEnumerable<string> Names { get; }

	byte[] Read(string name);
}
