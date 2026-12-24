using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using D3.Account;
using D3.Console;
using D3.Hero;
using D3.Items;
using Google.Protobuf;

namespace D3Core;

public sealed class SaveSet
{
	private byte[] _accountOrig;

	private byte[] _profileOrig;

	public string Folder { get; private set; }

	public SaveKind Kind { get; set; }

	public D3.Account.SavedDefinition Account { get; private set; }

	public Profile Profile { get; private set; }

	public List<HeroFile> Heroes { get; } = new List<HeroFile>();

	public bool AccountChanged
	{
		get
		{
			if (Account != null)
			{
				return !SameBytes(Pack(Account), _accountOrig);
			}
			return false;
		}
	}

	public bool ProfileChanged
	{
		get
		{
			if (Profile != null)
			{
				return !SameBytes(Pack(Profile), _profileOrig);
			}
			return false;
		}
	}

	public IEnumerable<HeroFile> ChangedHeroes => Heroes.Where((HeroFile h) => !h.Deleted && !SameBytes(Pack(h.Data), h.Original));

	public bool HasChanges
	{
		get
		{
			if (!AccountChanged && !ProfileChanged && !ChangedHeroes.Any())
			{
				return Heroes.Any((HeroFile h) => h.Deleted || h.Original == null);
			}
			return true;
		}
	}

	public static string FindSaveRoot(string path)
	{
		if (string.IsNullOrEmpty(path))
		{
			return null;
		}
		if (File.Exists(path))
		{
			path = Path.GetDirectoryName(path);
		}
		if (Path.GetFileName(path).Equals("heroes", StringComparison.OrdinalIgnoreCase))
		{
			path = Path.GetDirectoryName(path);
		}
		string[] array = new string[3]
		{
			path,
			Path.Combine(path, "save_0"),
			Path.Combine(path, "save", "save_0")
		};
		foreach (string text in array)
		{
			if (File.Exists(Path.Combine(text, "account.dat")) || Directory.Exists(Path.Combine(text, "heroes")))
			{
				return text;
			}
		}
		return null;
	}

	public static T Parse<T>(byte[] enc) where T : IMessage<T>, new()
	{
		return new MessageParser<T>(() => new T()).ParseFrom(SaveCrypto.Decrypt(enc));
	}

	public static byte[] Pack(IMessage m)
	{
		return SaveCrypto.Encrypt(m.ToByteArray());
	}

	public static SaveSet Load(string folder)
	{
		string text = FindSaveRoot(folder) ?? throw new DirectoryNotFoundException("No Diablo III save (account.dat / heroes) in " + folder);
		SaveSet saveSet = new SaveSet
		{
			Folder = text
		};
		string path = Path.Combine(text, "account.dat");
		if (File.Exists(path))
		{
			saveSet._accountOrig = File.ReadAllBytes(path);
			saveSet.Account = Parse<D3.Account.SavedDefinition>(saveSet._accountOrig);
		}
		string path2 = Path.Combine(text, "profile.dat");
		if (File.Exists(path2))
		{
			saveSet._profileOrig = File.ReadAllBytes(path2);
			saveSet.Profile = Parse<Profile>(saveSet._profileOrig);
		}
		string path3 = Path.Combine(text, "heroes");
		if (Directory.Exists(path3))
		{
			foreach (string item in from f in Directory.GetFiles(path3, "*.dat")
				orderby f
				select f)
			{
				byte[] array = File.ReadAllBytes(item);
				try
				{
					saveSet.Heroes.Add(new HeroFile
					{
						Path = item,
						Original = array,
						Data = Parse<D3.Hero.SavedDefinition>(array)
					});
				}
				catch
				{
				}
			}
		}
		saveSet.Kind = GuessKind(text);
		return saveSet;
	}

	private static SaveKind GuessKind(string root)
	{
		string directoryName = Path.GetDirectoryName(root);
		string text = ((directoryName == null) ? null : Path.GetDirectoryName(directoryName));
		if (text != null && (File.Exists(Path.Combine(text, "larecomp.ini")) || Directory.Exists(Path.Combine(text, "extracted"))))
		{
			return SaveKind.Recomp;
		}
		return SaveKind.Switch;
	}

	private static bool SameBytes(byte[] a, byte[] b)
	{
		if (b != null)
		{
			return a.AsSpan().SequenceEqual(b);
		}
		return false;
	}

	public string Backup(string backupRoot, string label)
	{
		string text = Path.Combine(backupRoot, $"{label}_{DateTime.Now:yyyyMMdd_HHmmss}");
		CopyDir(Folder, text);
		return text;
	}

	private static void CopyDir(string from, string to)
	{
		Directory.CreateDirectory(to);
		string[] files = Directory.GetFiles(from);
		foreach (string text in files)
		{
			File.Copy(text, Path.Combine(to, Path.GetFileName(text)), overwrite: true);
		}
		files = Directory.GetDirectories(from);
		foreach (string text2 in files)
		{
			CopyDir(text2, Path.Combine(to, Path.GetFileName(text2)));
		}
	}

	private static void WriteAtomic(string path, byte[] data)
	{
		string text = path + ".d3studio.tmp";
		File.WriteAllBytes(text, data);
		if (File.Exists(path))
		{
			File.Replace(text, path, null);
		}
		else
		{
			File.Move(text, path);
		}
	}

	public List<string> Save()
	{
		List<string> list = new List<string>();
		if (AccountChanged)
		{
			byte[] array = Pack(Account);
			WriteAtomic(Path.Combine(Folder, "account.dat"), array);
			_accountOrig = array;
			list.Add("account.dat");
		}
		if (ProfileChanged)
		{
			byte[] array2 = Pack(Profile);
			WriteAtomic(Path.Combine(Folder, "profile.dat"), array2);
			_profileOrig = array2;
			list.Add("profile.dat");
		}
		foreach (HeroFile item in Heroes.ToList())
		{
			if (item.Deleted)
			{
				if (File.Exists(item.Path))
				{
					File.Move(item.Path, item.Path + ".removed", overwrite: true);
				}
				Heroes.Remove(item);
				list.Add(Path.GetFileName(item.Path) + " (removed)");
				continue;
			}
			byte[] array3 = Pack(item.Data);
			if (!SameBytes(array3, item.Original))
			{
				Directory.CreateDirectory(Path.GetDirectoryName(item.Path));
				WriteAtomic(item.Path, array3);
				int index = Heroes.IndexOf(item);
				Heroes[index] = new HeroFile
				{
					Path = item.Path,
					Original = array3,
					Data = item.Data
				};
				list.Add("heroes\\" + Path.GetFileName(item.Path));
			}
		}
		return list;
	}

	public IEnumerable<SavedItem> AllItems()
	{
		foreach (HeroFile hero in Heroes)
		{
			if (hero.Data.Items == null)
			{
				continue;
			}
			foreach (SavedItem item in hero.Data.Items.Items)
			{
				yield return item;
			}
		}
		if (Account == null)
		{
			yield break;
		}
		foreach (AccountPartition partition in Account.Partitions)
		{
			if (partition.Items == null)
			{
				continue;
			}
			foreach (SavedItem item2 in partition.Items.Items)
			{
				yield return item2;
			}
		}
	}

	public AccountPartition Partition(int id)
	{
		return Account?.Partitions.FirstOrDefault((AccountPartition p) => p.PartitionId == id);
	}

	public int PartitionFor(HeroFile h)
	{
		D3.Hero.Digest digest = h.Data.Digest;
		bool flag = HeroFlags.Hardcore(digest);
		return (HeroFlags.Seasonal(digest) ? 2 : 0) + (flag ? 1 : 0);
	}
}
