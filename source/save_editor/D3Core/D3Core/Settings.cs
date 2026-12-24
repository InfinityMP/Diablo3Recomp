using System;
using System.IO;
using System.Text.Json;

namespace D3Core;

public sealed class Settings
{
	private static string _appDir;

	public string LastSave { get; set; }

	public string RecompFolder { get; set; }

	public string GameFiles { get; set; }

	public string Language { get; set; } = "enUS";

	public bool LivePreview { get; set; } = true;

	public double UiScale { get; set; }

	public static string AppDir => _appDir ?? (_appDir = PickAppDir());

	private static string FilePath => Path.Combine(AppDir, "settings.json");

	private static string PickAppDir()
	{
		string text = Path.Combine(Path.GetDirectoryName(Environment.ProcessPath ?? "") ?? AppContext.BaseDirectory, "data");
		try
		{
			Directory.CreateDirectory(text);
			string path = Path.Combine(text, ".write_test");
			File.WriteAllText(path, "");
			File.Delete(path);
			return text;
		}
		catch
		{
			return Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "D3StudioRecomp");
		}
	}

	public static Settings Load()
	{
		try
		{
			return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
		}
		catch
		{
			return new Settings();
		}
	}

	public void Save()
	{
		Directory.CreateDirectory(AppDir);
		File.WriteAllText(FilePath, JsonSerializer.Serialize(this, new JsonSerializerOptions
		{
			WriteIndented = true
		}));
	}
}
