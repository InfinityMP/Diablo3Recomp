namespace D3Core;

public static class Partitions
{
	public static string Name(int id)
	{
		return id switch
		{
			0 => "Normal", 
			1 => "Hardcore", 
			2 => "Seasonal", 
			3 => "Seasonal Hardcore", 
			_ => $"Partition {id}", 
		};
	}
}
