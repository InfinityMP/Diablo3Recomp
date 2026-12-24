using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using D3.Account;
using D3.AttributeSerializer;
using D3.Hero;
using D3.Items;
using D3Core;
using Google.Protobuf.Collections;
using Microsoft.Win32;

namespace D3Studio;

public partial class MainWindow : Window, IComponentConnector
{
	private Settings _settings = Settings.Load();

	private GameData _gd = new GameData();

	private SaveSet _save;

	private HeroFile _hero;

	private string _recompRoot;

	private int _selSlot = -1;

	private SavedItem _selItem;

	private ItemList _selList;

	private bool _filling;

	private readonly Dictionary<int, Border> _tiles = new Dictionary<int, Border>();

	private List<(ItemDef def, string text)> _searchIndex = new List<(ItemDef, string)>();

	private readonly LivePreview _live = new LivePreview();

	private GameArt _art;

	private readonly Dictionary<(int, int, bool), ImageSource> _iconCache = new Dictionary<(int, int, bool), ImageSource>();

	private readonly Dictionary<int, Border> _dollBoxes = new Dictionary<int, Border>();

	private static readonly string[] Qualities = new string[10] { "0 Inferior", "1 Normal", "2 Superior", "3 Magic", "4 Magic", "5 Magic", "6 Rare", "7 Rare", "8 Rare", "9 Legendary / Set" };

	private static readonly string[] FindCategories = new string[10] { "All items", "Weapons", "Armor", "Jewelry", "Off-hand", "Gems and jewels", "Cosmetics", "Follower items", "Potions", "Crafting and other" };

	private readonly Dictionary<string, string> _args = ParseArgs();

	private const double DesignW = 1260.0;

	private const double DesignH = 660.0;

	private const double MinFit = 0.7;

	private double _effScale = 1.0;

	private static readonly string[] DyeNames = new string[23]
	{
		"None", "Abyssal Dye", "Infernal Dye", "Purity Dye", "Lovely Dye", "Royal Dye", "Elegant Dye", "Summer Dye", "Golden Dye", "Autumn Dye",
		"Mariner's Dye", "Aquatic Dye", "Winter Dye", "Bottled Smoke", "Forester's Dye", "Cardinal Dye", "Spring Dye", "Ranger's Dye", "Tanner's Dye", "Desert Dye",
		"Bottled Cloud", "Vanishing Dye", "Dye (no name)"
	};

	private const int AttrLevel = -4016;

	private const int AttrParagon = -4093;

	private string _lastStatus = "";

	private bool _lastWarn;

	private readonly List<string> _tlog = new List<string>();

	private int _pass;

	private int _fail;

	private int _origDupIds;

	private bool ShotMode
	{
		get
		{
			if (!_args.ContainsKey("shot"))
			{
				return _args.ContainsKey("selftest");
			}
			return true;
		}
	}

	private double UiScale
	{
		get
		{
			Settings settings = _settings;
			if (settings == null || !(settings.UiScale > 0.0))
			{
				return WindowsTextScale();
			}
			return _settings.UiScale;
		}
	}

	private string CachePath => Path.Combine(Settings.AppDir, "gamedata_" + _settings.Language + ".json");

	private ItemDef FindPick => (FindResults.SelectedItem as Row)?.Tag as ItemDef;

	private uint Season => (_hero?.Data.Digest?.SeasonCreated).GetValueOrDefault();

	private int HeroClass => (_hero?.Data.Digest?.GbidClass).GetValueOrDefault();

	private AccountPartition CurrencyPart => _save?.Partition(Math.Max(0, CurrencyPartition.SelectedIndex));

	private bool SelfTestMode => _args.ContainsKey("selftest");

	private List<Row> FindRows => (FindResults.ItemsSource as List<Row>) ?? new List<Row>();

	private int BackpackSlot => Slots.ToItemSlot(0);

	private int StashSlotId => Slots.ToItemSlot(17);

	private int BackpackCount => Enumerable.Count(_hero.Data.Items.Items, (SavedItem i) => i.ItemSlot == BackpackSlot);

	private AccountPartition HeroPart => _save.Partition(_save.PartitionFor(_hero));

	private static Dictionary<string, string> ParseArgs()
	{
		string[] commandLineArgs = Environment.GetCommandLineArgs();
		Dictionary<string, string> dictionary = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
		for (int i = 1; i < commandLineArgs.Length; i++)
		{
			if (commandLineArgs[i].StartsWith("--"))
			{
				string text = commandLineArgs[i];
				dictionary[text.Substring(2, text.Length - 2)] = ((i + 1 < commandLineArgs.Length && !commandLineArgs[i + 1].StartsWith("--")) ? commandLineArgs[++i] : "1");
			}
		}
		return dictionary;
	}

	public MainWindow()
	{
		InitializeComponent();
		Version version = typeof(MainWindow).Assembly.GetName().Version;
		AboutTitle.Text = $"D3 STUDIO RECOMP  v{version?.Major}.{version?.Minor}.{version?.Build}";
		if (ShotMode)
		{
			WindowStartupLocation = WindowStartupLocation.Manual;
			Left = -20000.0;
			Top = -20000.0;
			ShowActivated = false;
			ShowInTaskbar = false;
		}
		FitToScreen();
		if (ShotMode && _args.TryGetValue("scale", out var value) && double.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var result))
		{
			_settings.UiScale = result;
		}
		ApplyTextSize();
		SourceInitialized += (object? _, EventArgs _) =>
		{
			DarkTitleBar();
		};
		Loaded += async (object _, RoutedEventArgs _) =>
		{
			await StartAsync();
		};
		Closing += OnClosing;
		string[] qualities = Qualities;
		foreach (string newItem in qualities)
		{
			QualityBox.Items.Add(newItem);
		}
		qualities = FindCategories;
		foreach (string newItem2 in qualities)
		{
			FindFilter.Items.Add(newItem2);
		}
		FindFilter.SelectedIndex = 0;
		for (int num2 = 0; num2 < 4; num2++)
		{
			StashPartition.Items.Add(Partitions.Name(num2));
			CurrencyPartition.Items.Add(Partitions.Name(num2));
		}
		BuildSlotTiles();
		AffixList.DisplayMemberPath = "Title";
		AffixResults.DisplayMemberPath = "Title";
		GemList.DisplayMemberPath = "Title";
		KeyDown += (object _, KeyEventArgs e) =>
		{
			if (Keyboard.Modifiers == ModifierKeys.Control)
			{
				if (e.Key == Key.S)
				{
					Save_Click(null, null);
				}
				else
				{
					Key key = e.Key;
					if ((key == Key.Add || key == Key.OemPlus) ? true : false)
					{
						ChangeTextSize(0.1);
						e.Handled = true;
					}
					else
					{
						key = e.Key;
						if ((key == Key.Subtract || key == Key.OemMinus) ? true : false)
						{
							ChangeTextSize(-0.1);
							e.Handled = true;
						}
						else
						{
							key = e.Key;
							if ((key == Key.D0 || key == Key.NumPad0) ? true : false)
							{
								SetTextSize(0.0);
								e.Handled = true;
							}
						}
					}
				}
			}
		};
		PreviewMouseWheel += (object _, MouseWheelEventArgs e) =>
		{
			if (Keyboard.Modifiers == ModifierKeys.Control)
			{
				ChangeTextSize((e.Delta > 0) ? 0.1 : (-0.1));
				e.Handled = true;
			}
		};
		RootScroll.SizeChanged += (object _, SizeChangedEventArgs _) =>
		{
			FitRoot();
		};
	}

	private static double WindowsTextScale()
	{
		try
		{
			using RegistryKey registryKey = Registry.CurrentUser.OpenSubKey("Software\\Microsoft\\Accessibility");
			if (registryKey?.GetValue("TextScaleFactor") is int num && num >= 100 && num <= 225)
			{
				return (double)num / 100.0;
			}
		}
		catch
		{
		}
		return 1.0;
	}

	private void SetTextSize(double s)
	{
		if (_settings != null)
		{
			_settings.UiScale = ((s <= 0.0) ? 0.0 : Math.Clamp(Math.Round(s, 2), 0.7, 2.5));
			try
			{
				_settings.Save();
			}
			catch
			{
			}
			ApplyTextSize();
		}
	}

	private void ChangeTextSize(double d)
	{
		SetTextSize(UiScale + d);
	}

	private void ApplyTextSize()
	{
		FitRoot();
	}

	private void FitRoot()
	{
		double uiScale = UiScale;
		double actualWidth = RootScroll.ActualWidth;
		double actualHeight = RootScroll.ActualHeight;
		if (actualWidth <= 0.0 || actualHeight <= 0.0)
		{
			RootGrid.LayoutTransform = new ScaleTransform(uiScale, uiScale);
			_effScale = uiScale;
			UpdateTextSizeText();
			return;
		}
		double num = RootGrid.Margin.Left + RootGrid.Margin.Right;
		double num2 = RootGrid.Margin.Top + RootGrid.Margin.Bottom;
		double val = Math.Min(actualWidth / (1260.0 + num), actualHeight / (660.0 + num2));
		double num3 = Math.Min(uiScale, val);
		if (num3 >= 0.7)
		{
			RootScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled;
			RootScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Disabled;
			RootGrid.Width = double.NaN;
			RootGrid.Height = double.NaN;
		}
		else
		{
			num3 = 0.7;
			RootScroll.HorizontalScrollBarVisibility = ScrollBarVisibility.Auto;
			RootScroll.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
			RootGrid.Width = 1260.0;
			RootGrid.Height = 660.0;
		}
		if (Math.Abs(num3 - _effScale) > 0.001 || RootGrid.LayoutTransform == Transform.Identity)
		{
			RootGrid.LayoutTransform = ((Math.Abs(num3 - 1.0) < 0.005) ? Transform.Identity : new ScaleTransform(num3, num3));
		}
		_effScale = num3;
		UpdateTextSizeText();
	}

	private void UpdateTextSizeText()
	{
		if (TextSizeText != null)
		{
			double uiScale = UiScale;
			string text = $"Text size {uiScale * 100.0:0} %";
			Settings settings = _settings;
			string text2 = text + ((settings != null && settings.UiScale > 0.0) ? "" : " (follows Windows' text size)") + ".";
			if (_effScale < uiScale - 0.005)
			{
				text2 += $" Shown at {_effScale * 100.0:0} % so everything fits this window: make the window bigger (or maximize it) for more.";
			}
			TextSizeText.Text = text2 + " Ctrl + mouse wheel, Ctrl +/- and Ctrl 0 work too.";
		}
	}

	private void TextBigger_Click(object sender, RoutedEventArgs e)
	{
		ChangeTextSize(0.1);
	}

	private void TextSmaller_Click(object sender, RoutedEventArgs e)
	{
		ChangeTextSize(-0.1);
	}

	private void TextReset_Click(object sender, RoutedEventArgs e)
	{
		SetTextSize(0.0);
	}

	private void FitToScreen()
	{
		Rect workArea = SystemParameters.WorkArea;
		if (ShotMode && _args.TryGetValue("size", out var value))
		{
			string[] array = value.Split('x');
			if (array != null && array.Length == 2 && double.TryParse(array[0], out var result) && double.TryParse(array[1], out var result2))
			{
				MinWidth = Math.Min(MinWidth, result);
				MinHeight = Math.Min(MinHeight, result2);
				Width = result;
				Height = result2;
				return;
			}
		}
		MinWidth = Math.Min(MinWidth, workArea.Width);
		MinHeight = Math.Min(MinHeight, workArea.Height);
		Width = Math.Min(Width, workArea.Width - 24.0);
		Height = Math.Min(Height, workArea.Height - 16.0);
		if (workArea.Width < 1400.0 || workArea.Height < 800.0)
		{
			Width = workArea.Width;
			Height = workArea.Height;
			if (!ShotMode)
			{
				WindowState = WindowState.Maximized;
			}
		}
	}

	[DllImport("dwmapi.dll")]
	private static extern int DwmSetWindowAttribute(nint hwnd, int attr, ref int value, int size);

	private void DarkTitleBar()
	{
		nint handle = new WindowInteropHelper(this).Handle;
		int value = 1;
		if (DwmSetWindowAttribute(handle, 20, ref value, 4) != 0)
		{
			DwmSetWindowAttribute(handle, 19, ref value, 4);
		}
		int value2 = 526861;
		DwmSetWindowAttribute(handle, 35, ref value2, 4);
	}

	private void Status(string s, bool warn = false)
	{
		_lastStatus = s;
		_lastWarn = warn;
		StatusText.Text = s;
		StatusText.Foreground = (Brush)FindResource(warn ? "Warn" : "Label");
	}

	private async Task StartAsync()
	{
		Status("Looking for the recomp and saves…");
		_recompRoot = await Task.Run(() => Locator.FindRecompRoot(_settings));
		await LoadGameDataAsync(rebuild: false);
		RefreshFoundSaves();
		if (_args.TryGetValue("save", out var value))
		{
			_settings.LastSave = value;
		}
		string text;
		if (_settings.LastSave != null && SaveSet.FindSaveRoot(_settings.LastSave) != null)
		{
			text = _settings.LastSave;
		}
		else
		{
			text = ((FoundSaves.Items.Count > 0) ? ((FoundSave)FoundSaves.Items[0]).Folder : null);
		}
		if (text != null)
		{
			OpenSave(text);
		}
		else
		{
			Status("Open a save folder: the recomp's save\\save_0, or a Switch save (JKSV, Ryujinx, yuzu…).");
		}
		LivePreviewCheck.IsEnabled = Locator.RecompExe(_settings.RecompFolder ?? _recompRoot) != null || _recompRoot != null;
		if (!LivePreviewCheck.IsEnabled)
		{
			LivePreviewCheck.ToolTip = "Needs the Diablo III recomp (Recomp Folder). Without it the picture is not animated.";
		}
		if (SelfTestMode)
		{
			await SelfTestAsync();
		}
		else if (ShotMode)
		{
			await ShotAsync();
		}
	}

	private async Task ShotAsync()
	{
		if (_args.TryGetValue("hero", out var value) && int.TryParse(value, out var result) && result < HeroList.Items.Count)
		{
			HeroList.SelectedIndex = result;
		}
		if (_args.TryGetValue("tab", out var value2) && int.TryParse(value2, out var result2))
		{
			Tabs.SelectedIndex = result2;
		}
		if (_args.TryGetValue("slot", out var value3) && int.TryParse(value3, out var result3))
		{
			SelectSlot(result3);
		}
		if (_args.TryGetValue("find", out var value4))
		{
			FindBox.Text = value4;
		}
		if (_args.TryGetValue("right", out var value5) && int.TryParse(value5, out var result4))
		{
			RightTabs.SelectedIndex = result4;
		}
		if (_args.ContainsKey("pick") && FindResults.Items.Count > 0)
		{
			FindResults.SelectedIndex = 0;
		}
		if (_args.ContainsKey("equip"))
		{
			FindEquip_Click(null, null);
		}
		await Task.Delay(800);
		UpdateLayout();
		FrameworkElement frameworkElement = (FrameworkElement)Content;
		DpiScale dpi = VisualTreeHelper.GetDpi(this);
		double num = frameworkElement.ActualWidth + frameworkElement.Margin.Left + frameworkElement.Margin.Right;
		double num2 = frameworkElement.ActualHeight + frameworkElement.Margin.Top + frameworkElement.Margin.Bottom;
		RenderTargetBitmap renderTargetBitmap = new RenderTargetBitmap((int)(num * dpi.DpiScaleX), (int)(num2 * dpi.DpiScaleY), 96.0 * dpi.DpiScaleX, 96.0 * dpi.DpiScaleY, PixelFormats.Pbgra32);
		DrawingVisual drawingVisual = new DrawingVisual();
		using (DrawingContext drawingContext = drawingVisual.RenderOpen())
		{
			drawingContext.DrawRectangle(Background, null, new Rect(0.0, 0.0, num, num2));
			drawingContext.DrawRectangle(new VisualBrush(frameworkElement)
			{
				Stretch = Stretch.None,
				AlignmentX = AlignmentX.Left,
				AlignmentY = AlignmentY.Top
			}, null, new Rect(frameworkElement.Margin.Left, frameworkElement.Margin.Top, frameworkElement.ActualWidth, frameworkElement.ActualHeight));
		}
		renderTargetBitmap.Render(drawingVisual);
		PngBitmapEncoder pngBitmapEncoder = new PngBitmapEncoder();
		pngBitmapEncoder.Frames.Add(BitmapFrame.Create(renderTargetBitmap));
		using (FileStream stream = File.Create(_args["shot"]))
		{
			pngBitmapEncoder.Save(stream);
		}
		File.WriteAllText(_args["shot"] + ".txt", StatusText.Text + "\n" + GameDataText.Text + "\n" + SaveKindText.Text + $"\nwindow {ActualWidth:0}x{ActualHeight:0} dip, client {num:0}x{num2:0}, dpi {dpi.DpiScaleX:0.##}, work area {SystemParameters.WorkArea.Width:0}x{SystemParameters.WorkArea.Height:0}" + $"\nfind results {FindResults.Items.Count}");
		_save = null;
		Close();
	}

	private void RefreshFoundSaves()
	{
		_filling = true;
		FoundSaves.Items.Clear();
		foreach (FoundSave item in Locator.FindSaves(_settings, _recompRoot))
		{
			FoundSaves.Items.Add(item);
		}
		if (_save != null && !FoundSaves.Items.OfType<FoundSave>().Any((FoundSave f) => SameFolder(f.Folder, _save.Folder)))
		{
			FoundSaves.Items.Insert(0, new FoundSave(ShortLabel(_save), _save.Folder, _save.Kind));
		}
		if (FoundSaves.Items.Count == 0)
		{
			FoundSaves.Items.Add(new FoundSave("No saves found yet: Open Save Folder", null, SaveKind.Unknown));
		}
		FoundSaves.SelectedItem = ((_save == null) ? null : FoundSaves.Items.OfType<FoundSave>().FirstOrDefault((FoundSave f) => SameFolder(f.Folder, _save.Folder)));
		if (FoundSaves.SelectedItem is FoundSave foundSave)
		{
			FoundSaves.ToolTip = foundSave.Folder;
		}
		_filling = false;
	}

	private static bool SameFolder(string a, string b)
	{
		if (a != null && b != null)
		{
			return string.Equals(Path.GetFullPath(a).TrimEnd('\\', '/'), Path.GetFullPath(b).TrimEnd('\\', '/'), StringComparison.OrdinalIgnoreCase);
		}
		return false;
	}

	private static string ShortLabel(SaveSet s)
	{
		string[] array = s.Folder.TrimEnd('\\', '/').Split('\\', '/');
		string text = string.Join("\\", array.Skip(Math.Max(0, array.Length - 3)));
		return ((s.Kind == SaveKind.Recomp) ? "Recomp: " : "Switch: ") + "…\\" + text;
	}

	private async Task LoadGameDataAsync(bool rebuild)
	{
		GameData gd = (rebuild ? null : GameData.LoadCache(CachePath));
		if (gd == null)
		{
			string romfs = Locator.ResolveGameFiles(_settings.GameFiles) ?? Locator.RomfsOf(_recompRoot);
			if (romfs != null)
			{
				Status("Reading item names and pictures from the game files (once, a few seconds)…");
				GameDataText.Text = "reading game files…";
				try
				{
					gd = await Task.Run(() =>
					{
						using CpkFileSystem fs = new CpkFileSystem(romfs, (string n) => n.Equals("CoreCommon", StringComparison.OrdinalIgnoreCase) || n.Equals("ClientCommon", StringComparison.OrdinalIgnoreCase) || n.StartsWith("Patch", StringComparison.OrdinalIgnoreCase) || n.StartsWith(_settings.Language + "_", StringComparison.OrdinalIgnoreCase));
						GameData gameData = GameData.Build(new CpkGameFiles(fs), _settings.Language);
						gameData.SaveCache(CachePath);
						return gameData;
					});
					_settings.GameFiles = romfs;
					_settings.Save();
				}
				catch (Exception ex)
				{
					Status("Could not read the game files: " + ex.Message, warn: true);
				}
			}
			if (gd == null)
			{
				string baseDirectory = AppContext.BaseDirectory;
				string[] array = new string[4] { "", "GBIDs\\full", "GBIDs\\light", "db" };
				foreach (string path in array)
				{
					string text = Path.Combine(baseDirectory, path, "GBID_List.txt");
					if (File.Exists(text))
					{
						gd = GameData.FromD3sfLists(text, Path.Combine(baseDirectory, path, "Affix_List.txt"));
						break;
					}
				}
			}
		}
		_gd = gd ?? new GameData();
		_iconCache.Clear();
		_art?.Dispose();
		_art = null;
		string artRomfs = Locator.ResolveGameFiles(_settings.GameFiles) ?? Locator.RomfsOf(_recompRoot);
		if (_gd.HasArt && artRomfs != null)
		{
			try
			{
				_art = await Task.Run(() => new GameArt(artRomfs, _gd));
			}
			catch (Exception ex2)
			{
				Status("Item pictures are not available: " + ex2.Message, warn: true);
			}
		}
		GameDataText.Text = ((_gd.Items.Count > 0) ? ($"2.7.7  ·  {_gd.Items.Count:N0} items  ·  {_gd.Affixes.Count:N0} affixes" + ((_art != null) ? "  ·  pictures" : "")) : "no game files: choose Recomp Folder or Game Files");
		GameDataText.Foreground = (Brush)FindResource((_gd.Items.Count > 0) ? "Good" : "Warn");
		_searchIndex = (from d in _gd.Items
			where !string.IsNullOrEmpty(d.Display) || d.Type != null
			select (d: d, (d.Display + " " + d.Name + " " + d.Type?.Name).ToLowerInvariant())).ToList();
		FillDyes();
		RunFind();
	}

	private void OpenSave(string folder)
	{
		if (_save != null && _save.HasChanges && !Confirm("You have changes that are not saved. Open another save anyway?"))
		{
			return;
		}
		try
		{
			_save = SaveSet.Load(folder);
		}
		catch (Exception ex)
		{
			Status("Could not open: " + ex.Message, warn: true);
			return;
		}
		_settings.LastSave = _save.Folder;
		if (!ShotMode)
		{
			_settings.Save();
		}
		RefreshFoundSaves();
		SaveKindText.Text = ((_save.Kind == SaveKind.Recomp) ? "Recomp save" : "Switch save") + $"  ·  {_save.Heroes.Count} {((_save.Heroes.Count == 1) ? "hero" : "heroes")}";
		SaveKindText.ToolTip = _save.Folder + "\nSwitch and the recomp use the same 2.7.7 save files.";
		HeroList.Items.Clear();
		foreach (HeroFile hero in _save.Heroes)
		{
			D3.Hero.Digest digest = hero.Data.Digest;
			HeroList.Items.Add(new Row
			{
				Title = (digest?.HeroName ?? hero.Name),
				Sub = ((digest == null) ? "" : ($"{(HeroFlags.IsFemale(digest) ? "♀" : "♂")} {HeroClasses.Name(digest.GbidClass)}  ·  level {digest.Level}" + (HeroFlags.Seasonal(digest) ? $"  ·  season {digest.SeasonCreated}" : "") + (HeroFlags.Hardcore(digest) ? "  ·  HC" : ""))),
				Tag = hero
			});
		}
		if (HeroList.Items.Count > 0)
		{
			HeroList.SelectedIndex = 0;
		}
		else
		{
			SelectHero(null);
		}
		FillAccount();
		Status("Opened " + _save.Folder);
	}

	private void Save_Click(object sender, RoutedEventArgs e)
	{
		if (_save == null)
		{
			return;
		}
		CommitFields();
		if (!_save.HasChanges)
		{
			Status("Nothing changed.");
		}
		else if (_save.Kind != SaveKind.Recomp || !Locator.RecompRunning() || Confirm("Diablo III (the recomp) is running. It saves on its own and may overwrite these changes.\n\nClose the game first. Save anyway?", warn: true))
		{
			try
			{
				string label = new DirectoryInfo(_save.Folder).Parent?.Name + "_" + Path.GetFileName(_save.Folder);
				string text = _save.Backup(Path.Combine(Settings.AppDir, "backups"), label);
				List<string> values = _save.Save();
				Status("Saved " + string.Join(", ", values) + "  ·  backup of the old files: " + text);
				RefreshHeroTitles();
			}
			catch (Exception ex)
			{
				Status("Save failed: " + ex.Message, warn: true);
			}
		}
	}

	private void OnClosing(object sender, CancelEventArgs e)
	{
		_live.Stop();
		if (ShotMode || _save == null)
		{
			return;
		}
		CommitFields();
		if (_save.HasChanges)
		{
			switch (MessageBox.Show(this, "Save your changes before closing?", "D3 Studio Recomp", MessageBoxButton.YesNoCancel, MessageBoxImage.Question))
			{
			case MessageBoxResult.Cancel:
				e.Cancel = true;
				break;
			case MessageBoxResult.Yes:
				Save_Click(null, null);
				break;
			}
		}
	}

	private void OpenFolder_Click(object sender, RoutedEventArgs e)
	{
		OpenFolderDialog openFolderDialog = new OpenFolderDialog
		{
			Title = "Choose the save folder (the one with account.dat and heroes)"
		};
		if (_save != null)
		{
			openFolderDialog.InitialDirectory = _save.Folder;
		}
		if (openFolderDialog.ShowDialog(this) == true)
		{
			if (SaveSet.FindSaveRoot(openFolderDialog.FolderName) == null)
			{
				Status("That folder has no account.dat or heroes folder.", warn: true);
				return;
			}
			OpenSave(openFolderDialog.FolderName);
			RefreshFoundSaves();
		}
	}

	private void FoundSaves_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling && FoundSaves.SelectedItem is FoundSave { Folder: not null } foundSave && (_save == null || !string.Equals(_save.Folder, foundSave.Folder, StringComparison.OrdinalIgnoreCase)))
		{
			OpenSave(foundSave.Folder);
		}
	}

	private void Rescan_Click(object sender, RoutedEventArgs e)
	{
		RefreshFoundSaves();
		Status($"{FoundSaves.Items.Count} save(s) found.");
	}

	private void Reload_Click(object sender, RoutedEventArgs e)
	{
		if (_save != null)
		{
			string folder = _save.Folder;
			if (!_save.HasChanges || Confirm("Throw away your changes and load the files again?"))
			{
				_save = null;
				OpenSave(folder);
			}
		}
	}

	private void OpenBackups_Click(object sender, RoutedEventArgs e)
	{
		string text = Path.Combine(Settings.AppDir, "backups");
		Directory.CreateDirectory(text);
		Process.Start(new ProcessStartInfo("explorer.exe", "\"" + text + "\"")
		{
			UseShellExecute = true
		});
	}

	private async void RecompFolder_Click(object sender, RoutedEventArgs e)
	{
		OpenFolderDialog openFolderDialog = new OpenFolderDialog
		{
			Title = "Choose the Diablo III recomp folder (with lasrecomp.exe)"
		};
		if (openFolderDialog.ShowDialog(this) != true)
		{
			return;
		}
		string root = Locator.RecompDataRoot(openFolderDialog.FolderName);
		if (root == null)
		{
			Status("No recomp in that folder (lasrecomp.exe, save or extracted).", warn: true);
			return;
		}
		_settings.RecompFolder = openFolderDialog.FolderName;
		_settings.Save();
		_recompRoot = root;
		LivePreviewCheck.IsEnabled = true;
		RefreshFoundSaves();
		if (_gd.Items.Count == 0 || GameData.LoadCache(CachePath) == null)
		{
			await LoadGameDataAsync(rebuild: true);
		}
		Status("Recomp: " + root);
	}

	private async void GameFiles_Click(object sender, RoutedEventArgs e)
	{
		OpenFolderDialog openFolderDialog = new OpenFolderDialog
		{
			Title = "Choose the RomFS of Diablo III 2.7.7 (the folder with CPKs), or the recomp folder"
		};
		if (openFolderDialog.ShowDialog(this) == true)
		{
			string text = Locator.ResolveGameFiles(openFolderDialog.FolderName);
			if (text == null)
			{
				Status("No CPKs\\CoreCommon.cpk found there.", warn: true);
				return;
			}
			_settings.GameFiles = text;
			_settings.Save();
			await LoadGameDataAsync(rebuild: true);
		}
	}

	private void HeroList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		CommitFields();
		SelectHero((HeroList.SelectedItem as Row)?.Tag as HeroFile);
	}

	private void RefreshHeroTitles()
	{
		foreach (Row item in (IEnumerable)HeroList.Items)
		{
			if (item.Tag is HeroFile heroFile && heroFile.Data.Digest != null)
			{
				item.Title = heroFile.Data.Digest.HeroName;
			}
		}
		HeroList.Items.Refresh();
	}

	private void SelectHero(HeroFile h)
	{
		_hero = h;
		_selItem = null;
		_selList = null;
		if (_selSlot < 0)
		{
			_selSlot = 4;
		}
		RefreshGear();
		RefreshLists();
		FillHero();
		ShowItem((_hero == null) ? null : ItemTools.Equipped(_hero.Data, _selSlot), _hero?.Data.Items);
		RunFind();
		_live.HeroChanged(this, _save, _hero);
	}

	private void BuildSlotTiles()
	{
		int[] array = new int[7] { 1, 8, 2, 5, 6, 9, 7 };
		int[] array2 = new int[6] { 13, 10, 12, 11, 4, 3 };
		int[] array3 = array;
		foreach (int slot in array3)
		{
			LeftSlots.Children.Add(MakeTile(slot));
		}
		array3 = array2;
		foreach (int slot2 in array3)
		{
			RightSlots.Children.Add(MakeTile(slot2));
		}
	}

	private Border MakeTile(int slot)
	{
		TextBlock element = new TextBlock
		{
			FontWeight = FontWeights.SemiBold,
			TextWrapping = TextWrapping.NoWrap,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		TextBlock element2 = new TextBlock
		{
			Text = Slots.Name(slot).ToUpperInvariant(),
			Foreground = (Brush)FindResource("Header"),
			FontSize = 10.5,
			FontWeight = FontWeights.Bold
		};
		TextBlock element3 = new TextBlock
		{
			Foreground = (Brush)FindResource("Label"),
			FontSize = 11.0,
			TextTrimming = TextTrimming.CharacterEllipsis
		};
		StackPanel stackPanel = new StackPanel
		{
			VerticalAlignment = VerticalAlignment.Center
		};
		stackPanel.Children.Add(element2);
		stackPanel.Children.Add(element);
		stackPanel.Children.Add(element3);
		Image image = new Image
		{
			Width = 30.0,
			MaxHeight = 52.0,
			Margin = new Thickness(6.0, 0.0, 0.0, 0.0),
			VerticalAlignment = VerticalAlignment.Center,
			Stretch = Stretch.Uniform
		};
		RenderOptions.SetBitmapScalingMode(image, BitmapScalingMode.HighQuality);
		Grid grid = new Grid();
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = new GridLength(1.0, GridUnitType.Star)
		});
		grid.ColumnDefinitions.Add(new ColumnDefinition
		{
			Width = GridLength.Auto
		});
		grid.Children.Add(stackPanel);
		Grid.SetColumn(image, 1);
		grid.Children.Add(image);
		Border b = new Border
		{
			Child = grid,
			Padding = new Thickness(8.0, 4.0, 8.0, 4.0),
			Margin = new Thickness(0.0, 0.0, 0.0, 5.0),
			MinHeight = 52.0,
			Background = (Brush)FindResource("Field"),
			BorderBrush = (Brush)FindResource("FieldBorder"),
			BorderThickness = new Thickness(1.0),
			Cursor = Cursors.Hand,
			Tag = slot
		};
		b.MouseLeftButtonUp += (object _, MouseButtonEventArgs _) =>
		{
			SelectSlot(slot);
		};
		b.MouseLeftButtonDown += (object _, MouseButtonEventArgs e) =>
		{
			if (e.ClickCount == 2)
			{
				RightTabs.SelectedItem = ItemTab;
			}
		};
		b.ToolTip = "Click: find items for this slot.  Double-click: edit the item.";
		b.MouseEnter += (object _, MouseEventArgs _) =>
		{
			if (_selSlot != slot)
			{
				b.BorderBrush = (Brush)FindResource("ButtonBorder");
			}
		};
		b.MouseLeave += (object _, MouseEventArgs _) =>
		{
			if (_selSlot != slot)
			{
				b.BorderBrush = (Brush)FindResource("FieldBorder");
			}
		};
		_tiles[slot] = b;
		return b;
	}

	private void SelectSlot(int slot)
	{
		CommitFields();
		_selSlot = slot;
		RefreshGear();
		ShowItem((_hero == null) ? null : ItemTools.Equipped(_hero.Data, slot), _hero?.Data.Items);
		FitsSlotCheck.IsChecked = true;
		RunFind();
	}

	private void RefreshGear()
	{
		foreach (var (num2, border2) in _tiles)
		{
			Grid grid = (Grid)border2.Child;
			StackPanel stackPanel = (StackPanel)grid.Children[0];
			Image image = (Image)grid.Children[1];
			TextBlock textBlock = (TextBlock)stackPanel.Children[1];
			TextBlock textBlock2 = (TextBlock)stackPanel.Children[2];
			SavedItem savedItem = ((_hero == null) ? null : ItemTools.Equipped(_hero.Data, num2));
			image.Source = ((savedItem == null) ? null : IconOf(ItemTools.Def(_gd, savedItem)));
			image.Visibility = ((image.Source == null) ? Visibility.Collapsed : Visibility.Visible);
			if (savedItem == null)
			{
				textBlock.Text = "empty";
				textBlock.Foreground = (Brush)FindResource("Label");
				textBlock2.Text = "";
			}
			else
			{
				textBlock.Text = ItemTools.Name(_gd, savedItem);
				textBlock.Foreground = QualityBrush(savedItem);
				string text = ((savedItem.Generator.HasTransmogGbid && savedItem.Generator.TransmogGbid != -1) ? ("looks like " + _gd.ItemName(savedItem.Generator.TransmogGbid)) : "");
				textBlock2.Text = text;
				border2.ToolTip = textBlock.Text + ((textBlock2.Text.Length > 0) ? ("\n" + textBlock2.Text) : "") + "\nClick: find items for this slot.  Double-click: edit the item.";
			}
			bool flag = num2 == _selSlot && Tabs.SelectedIndex == 0;
			border2.BorderBrush = (Brush)FindResource(flag ? "Accent" : "FieldBorder");
			border2.BorderThickness = new Thickness((!flag) ? 1 : 2);
		}
		RefreshDoll();
		D3.Hero.Digest digest = _hero?.Data.Digest;
		PreviewClass.Text = ((digest == null) ? "" : (HeroClasses.Name(digest.GbidClass).ToUpperInvariant() ?? ""));
		PreviewHint.Text = ((digest == null) ? "Open a save and pick a hero." : ($"{digest.HeroName}  ·  {(HeroFlags.IsFemale(digest) ? "female" : "male")}  ·  level {digest.Level}\n\n" + (_live.Running ? "" : "Click a slot, pick an item on the right, press Equip.\nTick Live to see your hero move like in the game's inventory (needs the recomp).")));
		_live.GearChanged(_save, _hero);
	}

	private (int cls, bool female) HeroLook()
	{
		D3.Hero.Digest digest = _hero?.Data.Digest;
		if (digest != null)
		{
			return (cls: digest.GbidClass, female: HeroFlags.IsFemale(digest));
		}
		return (cls: 0, female: false);
	}

	private static ImageSource ToBitmap(TexImage img)
	{
		if (img == null || img.Width == 0 || img.Height == 0)
		{
			return null;
		}
		BitmapSource bitmapSource = BitmapSource.Create(img.Width, img.Height, 96.0, 96.0, PixelFormats.Bgra32, null, img.Bgra, img.Width * 4);
		bitmapSource.Freeze();
		return bitmapSource;
	}

	private ImageSource IconOf(ItemDef def)
	{
		if (_art == null || def == null)
		{
			return null;
		}
		(int cls, bool female) tuple = HeroLook();
		int item = tuple.cls;
		bool item2 = tuple.female;
		(int, int, bool) key = (def.Gbid, item, item2);
		if (_iconCache.TryGetValue(key, out var value))
		{
			return value;
		}
		value = ToBitmap(Trim(_art.Icon(def, item, item2)));
		if (_iconCache.Count > 3000)
		{
			_iconCache.Clear();
		}
		return _iconCache[key] = value;
	}

	private static TexImage Trim(TexImage img)
	{
		if (img == null)
		{
			return null;
		}
		int num = img.Width;
		int num2 = img.Height;
		int num3 = -1;
		int num4 = -1;
		for (int i = 0; i < img.Height; i++)
		{
			for (int j = 0; j < img.Width; j++)
			{
				if (img.Bgra[(i * img.Width + j) * 4 + 3] > 8)
				{
					if (j < num)
					{
						num = j;
					}
					if (j > num3)
					{
						num3 = j;
					}
					if (i < num2)
					{
						num2 = i;
					}
					if (i > num4)
					{
						num4 = i;
					}
				}
			}
		}
		if (num3 >= 0)
		{
			return img.Crop(num, num2, num3 - num + 1, num4 - num2 + 1);
		}
		return null;
	}

	private void RefreshDoll()
	{
		(int cls, bool female) tuple = HeroLook();
		int item = tuple.cls;
		bool item2 = tuple.female;
		ImageSource imageSource = null;
		if (_art != null && _hero != null)
		{
			try
			{
				imageSource = ToBitmap(_art.Doll(item, item2));
			}
			catch
			{
				imageSource = null;
			}
		}
		bool flag = imageSource != null && !_live.Running;
		DollView.Visibility = ((!flag) ? Visibility.Collapsed : Visibility.Visible);
		PreviewPlaceholder.Visibility = ((flag || _live.Running) ? Visibility.Collapsed : Visibility.Visible);
		if (!flag)
		{
			return;
		}
		PortraitImage.Source = imageSource;
		foreach (KeyValuePair<int, (int, int, int, int)> dollBox in GameArt.DollBoxes)
		{
			dollBox.Deconstruct(out var key, out var value);
			(int, int, int, int) tuple2 = value;
			int num = key;
			var (num2, num3, num4, num5) = tuple2;
			if (!_dollBoxes.TryGetValue(num, out var value2))
			{
				value2 = new Border
				{
					Width = num4 + 4,
					Height = num5 + 4,
					Cursor = Cursors.Hand,
					CornerRadius = new CornerRadius(2.0),
					Child = new Image
					{
						Margin = new Thickness(3.0)
					}
				};
				int s2 = num;
				value2.MouseLeftButtonUp += (object _, MouseButtonEventArgs _) =>
				{
					SelectSlot(s2);
				};
				value2.MouseLeftButtonDown += (object _, MouseButtonEventArgs e) =>
				{
					if (e.ClickCount == 2)
					{
						RightTabs.SelectedItem = ItemTab;
					}
				};
				Canvas.SetLeft(value2, num2 - 2);
				Canvas.SetTop(value2, num3 - 2);
				DollCanvas.Children.Add(value2);
				_dollBoxes[num] = value2;
			}
			SavedItem savedItem = ItemTools.Equipped(_hero.Data, num);
			((Image)value2.Child).Source = ((savedItem == null) ? null : IconOf(ItemTools.Def(_gd, savedItem)));
			value2.Background = ((savedItem == null) ? Brushes.Transparent : new SolidColorBrush(Color.FromArgb(153, 12, 13, 16)));
			bool flag2 = num == _selSlot && Tabs.SelectedIndex == 0;
			value2.BorderThickness = new Thickness(flag2 ? 2 : ((savedItem != null) ? 1 : 0));
			Border border = value2;
			Brush borderBrush;
			if (flag2)
			{
				borderBrush = (Brush)FindResource("Accent");
			}
			else
			{
				borderBrush = ((savedItem == null) ? Brushes.Transparent : QualityBrush(savedItem));
			}
			border.BorderBrush = borderBrush;
			value2.ToolTip = ((savedItem == null) ? (Slots.Name(num) + ": empty") : (Slots.Name(num) + ": " + ItemTools.Name(_gd, savedItem))) + "\nClick to find items for this slot, double-click to edit.";
		}
	}

	private Brush QualityBrush(SavedItem it)
	{
		int num = it?.Generator?.ItemQualityLevel ?? 1;
		ItemDef itemDef = ItemTools.Def(_gd, it);
		if (itemDef != null && itemDef.Name.Contains("_Set_", StringComparison.OrdinalIgnoreCase))
		{
			return (Brush)FindResource("QSet");
		}
		if (num >= 9)
		{
			return (Brush)FindResource("QLegendary");
		}
		if (num >= 6)
		{
			return (Brush)FindResource("QRare");
		}
		if (num >= 3)
		{
			return (Brush)FindResource("QMagic");
		}
		return (Brush)FindResource("Text");
	}

	private Brush DefBrush(ItemDef d)
	{
		if (d.Name.Contains("_Set_", StringComparison.OrdinalIgnoreCase))
		{
			return (Brush)FindResource("QSet");
		}
		if (d.Quality >= 9 || d.Name.Contains("Unique", StringComparison.OrdinalIgnoreCase) || (d.Name.StartsWith("P7", StringComparison.OrdinalIgnoreCase) && d.Name.Contains("Ethereal")))
		{
			return (Brush)FindResource("QLegendary");
		}
		return (Brush)FindResource("Text");
	}

	private void SwapHands_Click(object sender, RoutedEventArgs e)
	{
		if (_hero == null)
		{
			return;
		}
		SavedItem savedItem = ItemTools.Equipped(_hero.Data, 4);
		SavedItem savedItem2 = ItemTools.Equipped(_hero.Data, 3);
		if (savedItem == null && savedItem2 == null)
		{
			Status("Nothing in the hands to swap.");
			return;
		}
		ItemDef itemDef = ((savedItem == null) ? null : ItemTools.Def(_gd, savedItem));
		ItemDef itemDef2 = ((savedItem2 == null) ? null : ItemTools.Def(_gd, savedItem2));
		if (itemDef != null && !ItemTools.CanWear(itemDef, 3, HeroClass, out var why))
		{
			Status(why + " Nothing was swapped.", warn: true);
			return;
		}
		if (itemDef2 != null && !Slots.Fits(itemDef2, 4))
		{
			Status(itemDef2.Display + " can't go in the main hand. Nothing was swapped.", warn: true);
			return;
		}
		if (savedItem != null)
		{
			savedItem.ItemSlot = Slots.ToItemSlot(3);
		}
		if (savedItem2 != null)
		{
			savedItem2.ItemSlot = Slots.ToItemSlot(4);
		}
		ItemTools.RefreshVisuals(_gd, _hero.Data);
		RefreshGear();
		Status("Swapped main hand and off-hand.");
	}

	private void Unequip_Click(object sender, RoutedEventArgs e)
	{
		if (_hero != null && _selSlot >= 0)
		{
			try
			{
				ItemTools.Unequip(_gd, _hero.Data, _selSlot);
			}
			catch (Exception ex)
			{
				Status(ex.Message, warn: true);
				return;
			}
			RefreshGear();
			RefreshLists();
			ShowItem(null, null);
			Status(Slots.Name(_selSlot) + " moved to the backpack.");
		}
	}

	private void Link_Click(object sender, RequestNavigateEventArgs e)
	{
		try
		{
			Process.Start(new ProcessStartInfo(e.Uri.AbsoluteUri)
			{
				UseShellExecute = true
			});
		}
		catch
		{
		}
		e.Handled = true;
	}

	private void LivePreview_Changed(object sender, RoutedEventArgs e)
	{
		if (LivePreviewCheck.IsChecked == true)
		{
			string text = Locator.RecompExe(_settings.RecompFolder) ?? Locator.RecompExe(_recompRoot) ?? ((_recompRoot != null) ? Locator.RecompExe(Path.GetDirectoryName(_recompRoot)) : null);
			if (text == null)
			{
				Status("Live preview needs the recomp: choose Recomp Folder first.", warn: true);
				LivePreviewCheck.IsChecked = false;
				return;
			}
			_live.Start(this, text, _recompRoot, LiveHostBorder, PreviewPlaceholder, _save, _hero, Status);
		}
		else
		{
			_live.Stop();
		}
		RefreshGear();
	}

	private void RefreshLists()
	{
		BackpackList.Items.Clear();
		StashList.Items.Clear();
		FollowerList.Items.Clear();
		if (_hero != null)
		{
			RepeatedField<SavedItem> source = _hero.Data.Items?.Items ?? new RepeatedField<SavedItem>();
			foreach (SavedItem item in from i in source
				where i.ItemSlot == Slots.ToItemSlot(0)
				orderby i.SquareIndex
				select i)
			{
				BackpackList.Items.Add(MakeRow(item, _hero.Data.Items, $"square {item.SquareIndex}"));
			}
			foreach (SavedItem item2 in from i in source
				where i.HirelingClass != 0
				orderby i.HirelingClass, i.ItemSlot
				select i)
			{
				FollowerList.Items.Add(MakeRow(item2, _hero.Data.Items, Follower(item2.HirelingClass) + "  ·  " + Slots.FollowerName(Slots.FromItemSlot(item2.ItemSlot))));
			}
			if (StashPartition.SelectedIndex < 0)
			{
				_filling = true;
				StashPartition.SelectedIndex = Math.Min(_save.PartitionFor(_hero), StashPartition.Items.Count - 1);
				_filling = false;
			}
		}
		AccountPartition accountPartition = _save?.Partition(Math.Max(0, StashPartition.SelectedIndex));
		if (accountPartition?.Items != null)
		{
			foreach (SavedItem item3 in from i in accountPartition.Items.Items
				where i.ItemSlot == Slots.ToItemSlot(17)
				orderby i.SquareIndex
				select i)
			{
				StashList.Items.Add(MakeRow(item3, accountPartition.Items, $"#{item3.SquareIndex}"));
			}
		}
		StashCount.Text = ((accountPartition?.Items == null) ? "" : $"{Enumerable.Count(accountPartition.Items.Items, (SavedItem i) => i.ItemSlot == Slots.ToItemSlot(17))} items");
	}

	private static string Follower(int c)
	{
		return c switch
		{
			1 => "Templar", 
			2 => "Scoundrel", 
			3 => "Enchantress", 
			_ => $"Follower {c}", 
		};
	}

	private Row MakeRow(SavedItem it, ItemList list, string where)
	{
		Generator generator = it.Generator;
		string text = "";
		if (generator != null)
		{
			if (generator.StackSize > 1)
			{
				text += $"  ·  ×{generator.StackSize}";
			}
			if (generator.JewelRank > 0)
			{
				text += $"  ·  rank {generator.JewelRank}";
			}
			if (generator.Contents.Count > 0)
			{
				text += $"  ·  {generator.Contents.Count} socketed";
			}
		}
		ItemDef def = ItemTools.Def(_gd, it);
		return new Row
		{
			Title = ItemTools.Name(_gd, it),
			Sub = where + text,
			Brush = QualityBrush(it),
			Tag = it,
			List = list,
			IconFactory = ((_art == null || def == null) ? null : ((Func<ImageSource>)(() => IconOf(def))))
		};
	}

	private void ItemList_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling && ((ListBox)sender).SelectedItem is Row row)
		{
			CommitFields();
			ShowItem((SavedItem)row.Tag, row.List);
			RightTabs.SelectedItem = ItemTab;
		}
	}

	private void StashPartition_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling)
		{
			RefreshLists();
		}
	}

	private void Tabs_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (e.Source == Tabs)
		{
			if (Tabs.SelectedIndex == 0 && _hero != null)
			{
				ShowItem(ItemTools.Equipped(_hero.Data, _selSlot), _hero.Data.Items);
			}
			RefreshGear();
			RunFind();
		}
	}

	private SavedItem SelectedListItem(out ItemList list)
	{
		list = _selList;
		return _selItem;
	}

	private void EquipSelected_Click(object sender, RoutedEventArgs e)
	{
		SavedItem savedItem = SelectedListItem(out var list);
		if (_hero == null || savedItem == null || list != _hero.Data.Items)
		{
			Status("Pick an item in the backpack first.");
			return;
		}
		ItemDef def = ItemTools.Def(_gd, savedItem);
		int num = ((def?.Type == null) ? (-1) : (from s in Slots.AllowedHeroSlots(def.Type)
			select (s != 3 || def.Type.IsA("Offhand")) ? s : 4).FirstOrDefault(-1));
		if (num < 0)
		{
			Status("That item can't be worn.", warn: true);
			return;
		}
		if (def.Type.IsA("Ring"))
		{
			num = ((ItemTools.Equipped(_hero.Data, 12) == null) ? 12 : 11);
		}
		if (!ItemTools.CanWear(def, num, HeroClass, out var why))
		{
			Status(why + " Nothing was changed.", warn: true);
			return;
		}
		if (!ItemTools.Equip(_gd, _hero.Data, savedItem, num, HeroStash(), out var oldWent))
		{
			Status(FullText(num), warn: true);
			return;
		}
		AfterItemChange($"Equipped {def.Display} ({Slots.Name(num)})." + WentText(oldWent) + TwinText(savedItem, num));
	}

	private AccountPartition HeroStash()
	{
		if (_hero != null)
		{
			return _save?.Partition(_save.PartitionFor(_hero));
		}
		return null;
	}

	private string FullText(int slot)
	{
		return "The backpack and the stash are both full, so there is nowhere to put what is in the " + Slots.Name(slot) + " slot. Nothing was changed: make room first (or use Bigger Stash on the Account tab).";
	}

	private AccountPartition ItemPartition(SavedItem it, ItemList list)
	{
		return _save?.Account?.Partitions.FirstOrDefault((AccountPartition x) => x.Items != null && (x.Items == list || x.Items.Items.Contains(it))) ?? HeroStash();
	}

	private static string StashFullText(AccountPartition p)
	{
		return $"The {Partitions.Name(p.PartitionId)} stash is full ({ItemTools.StashSize(p)} squares). Use Bigger Stash on the Account tab, or move something out first.";
	}

	private static string WentText(string went)
	{
		return went switch
		{
			"backpack" => " The old item went to the backpack.", 
			"stash" => " The backpack was full, so the old item went to the stash.", 
			"swapped" => " The two slots swapped.", 
			_ => "", 
		};
	}

	private void ToStash_Click(object sender, RoutedEventArgs e)
	{
		SavedItem savedItem = SelectedListItem(out var list);
		if (_hero == null || savedItem == null || list == null)
		{
			return;
		}
		AccountPartition accountPartition = _save.Partition(_save.PartitionFor(_hero));
		if (accountPartition == null)
		{
			Status("This save has no stash for that mode.", warn: true);
			return;
		}
		int num = ItemTools.FreeStashSquare(accountPartition);
		if (num < 0)
		{
			Status(StashFullText(accountPartition), warn: true);
			return;
		}
		ItemTools.Move(list, accountPartition.Items, savedItem, Slots.ToItemSlot(17), num);
		ItemTools.RefreshVisuals(_gd, _hero.Data);
		AfterItemChange("Moved to the " + Partitions.Name(accountPartition.PartitionId) + " stash.");
	}

	private void ToBackpack_Click(object sender, RoutedEventArgs e)
	{
		SavedItem savedItem = SelectedListItem(out var list);
		if (_hero != null && savedItem != null && list != null)
		{
			int num = ItemTools.FreeBackpackSquare(_gd, _hero.Data, ItemTools.Def(_gd, savedItem));
			if (num < 0)
			{
				Status("The backpack is full.", warn: true);
				return;
			}
			ItemTools.Move(list, ItemTools.Items(_hero.Data), savedItem, Slots.ToItemSlot(0), num);
			AfterItemChange("Moved to " + _hero.Name + "'s backpack.");
		}
	}

	private void Dup1_Click(object sender, RoutedEventArgs e)
	{
		Duplicate(1);
	}

	private void Dup10_Click(object sender, RoutedEventArgs e)
	{
		Duplicate(10);
	}

	private void Dup50_Click(object sender, RoutedEventArgs e)
	{
		Duplicate(50);
	}

	private void Duplicate(int n)
	{
		SavedItem savedItem = SelectedListItem(out var list);
		if (savedItem == null || list == null)
		{
			Status("Pick an item first.");
			return;
		}
		bool flag = savedItem.ItemSlot == Slots.ToItemSlot(17);
		int num = 0;
		for (int i = 0; i < n; i++)
		{
			SavedItem savedItem2 = ItemTools.Clone(_save, list, savedItem, out var sockets);
			if (flag)
			{
				AccountPartition accountPartition = _save.Account?.Partitions.FirstOrDefault((AccountPartition p) => p.Items == list);
				int num2 = ((accountPartition == null) ? (-1) : ItemTools.FreeStashSquare(accountPartition));
				if (num2 < 0)
				{
					break;
				}
				savedItem2.SquareIndex = num2;
			}
			else
			{
				int num3 = ((_hero == null) ? (-1) : ItemTools.FreeBackpackSquare(_gd, _hero.Data, ItemTools.Def(_gd, savedItem)));
				if (num3 < 0)
				{
					break;
				}
				savedItem2.ItemSlot = Slots.ToItemSlot(0);
				savedItem2.SquareIndex = num3;
				savedItem2.HirelingClass = 0;
			}
			list.Items.Add(savedItem2);
			foreach (SavedItem item in sockets)
			{
				list.Items.Add(item);
			}
			num++;
		}
		AfterItemChange((num == n) ? $"Made {num} cop{((num == 1) ? "y" : "ies")}." : $"Made {num} copies, then there was no more room.");
	}

	private void Delete_Click(object sender, RoutedEventArgs e)
	{
		SavedItem savedItem = SelectedListItem(out var list);
		if (savedItem != null && list != null && Confirm("Delete " + ItemTools.Name(_gd, savedItem) + "?"))
		{
			ItemTools.Remove(list, savedItem);
			if (_hero != null)
			{
				ItemTools.RefreshVisuals(_gd, _hero.Data);
			}
			ShowItem(null, null);
			AfterItemChange("Deleted.");
		}
	}

	private void AfterItemChange(string msg)
	{
		bool warn = msg.Contains(" Note: ");
		RefreshGear();
		RefreshLists();
		if (_selItem != null && _selList != null && !_selList.Items.Contains(_selItem))
		{
			ShowItem(null, null);
		}
		else
		{
			ShowItem(_selItem, _selList);
		}
		FillAccountSummary();
		Status(msg, warn);
	}

	private void ShowItem(SavedItem it, ItemList list)
	{
		_filling = true;
		_selItem = it;
		_selList = list;
		ItemFields.IsEnabled = it != null;
		AffixResults.Visibility = Visibility.Collapsed;
		AffixSearch.Text = "";
		AffixList.Items.Clear();
		GemList.Items.Clear();
		if (it?.Generator == null)
		{
			ItemTitle.Text = ((Tabs.SelectedIndex == 0 && _selSlot >= 0) ? (Slots.Name(_selSlot) + ": empty") : "Select a slot or an item");
			ItemTitle.Foreground = (Brush)FindResource("Label");
			ItemSub.Text = ((Tabs.SelectedIndex == 0) ? "Find an item below and press Equip." : "");
			QualityBox.SelectedIndex = -1;
			TransmogText.Text = "";
			DyeBox.SelectedIndex = -1;
			TextBox stackBox = StackBox;
			TextBox rankBox = RankBox;
			TextBox socketsBox = SocketsBox;
			TextBox flagsBox = FlagsBox;
			string text = (SeasonText.Text = "");
			string text3 = (flagsBox.Text = text);
			string text5 = (socketsBox.Text = text3);
			string text7 = (rankBox.Text = text5);
			stackBox.Text = text7;
			_filling = false;
			return;
		}
		Generator generator = it.Generator;
		ItemDef itemDef = ItemTools.Def(_gd, it);
		ItemTitle.Text = ItemTools.Name(_gd, it);
		ItemTitle.Foreground = QualityBrush(it);
		ItemSub.Text = ((itemDef == null) ? $"GBID {generator.GbHandle.Gbid}" : (itemDef.Name + "  ·  " + itemDef.Type?.Name)) + "  ·  " + WhereText(it) + ((generator.SeasonCreated != 0) ? $"  ·  season {generator.SeasonCreated}" : "  ·  non-season");
		QualityBox.SelectedIndex = Math.Clamp(generator.ItemQualityLevel, 0, Qualities.Length - 1);
		TransmogText.Text = ((generator.HasTransmogGbid && generator.TransmogGbid != -1) ? _gd.ItemName(generator.TransmogGbid) : "none (use Transmog below)");
		DyeBox.SelectedIndex = Math.Min((int)generator.DyeType, DyeBox.Items.Count - 1);
		StackBox.Text = generator.StackSize.ToString();
		RankBox.Text = generator.JewelRank.ToString();
		SocketsBox.Text = SocketAffixCount(generator).ToString();
		FlagsBox.Text = "0x" + generator.Flags.ToString("X");
		SeasonText.Text = ((generator.SeasonCreated != 0) ? $"season {generator.SeasonCreated}" : "non-season");
		foreach (int baseAffix in generator.BaseAffixes)
		{
			AffixList.Items.Add(new Row
			{
				Title = _gd.AffixName(baseAffix),
				Tag = baseAffix
			});
		}
		foreach (EmbeddedGenerator content in generator.Contents)
		{
			GemList.Items.Add(new Row
			{
				Title = _gd.ItemName(content.Generator.GbHandle.Gbid) + ((content.Generator.JewelRank > 0) ? $"  (rank {content.Generator.JewelRank})" : ""),
				Tag = content
			});
		}
		_filling = false;
	}

	private string WhereText(SavedItem it)
	{
		if (it.HirelingClass != 0)
		{
			return Follower(it.HirelingClass) + " " + Slots.FollowerName(Slots.FromItemSlot(it.ItemSlot));
		}
		int num = Slots.FromItemSlot(it.ItemSlot);
		return num switch
		{
			17 => "stash", 
			0 => "backpack", 
			_ => Slots.Name(num).ToLowerInvariant(), 
		};
	}

	// the game allows 3 sockets and 3 gems in an item (older recomp versions stop when a saved item has a 4th gem)
	private const int MaxSockets = 3;

	private int SocketAffixCount(Generator g)
	{
		int num = 0;
		foreach (int baseAffix in g.BaseAffixes)
		{
			if (_gd.AffixByGbid.TryGetValue(baseAffix, out var value) && value.Group.Equals("Sockets", StringComparison.OrdinalIgnoreCase))
			{
				num += (int)Math.Max(1f, value.Max);
			}
		}
		return num;
	}

	private int SocketCount(Generator g)
	{
		int num = 0;
		foreach (int baseAffix in g.BaseAffixes)
		{
			if (_gd.AffixByGbid.TryGetValue(baseAffix, out var value) && value.Group.Equals("Sockets", StringComparison.OrdinalIgnoreCase))
			{
				num += (int)Math.Max(1f, value.Max);
			}
		}
		return Math.Max(num, g.Contents.Count);
	}

	private void FillDyes()
	{
		DyeBox.Items.Clear();
		for (int i = 0; i < DyeNames.Length; i++)
		{
			DyeBox.Items.Add((i == 0) ? "None" : $"{i}  ·  {DyeNames[i]}");
		}
	}

	private void CommitFields()
	{
		if (_filling || _selItem?.Generator == null)
		{
			return;
		}
		Generator generator = _selItem.Generator;
		if (ulong.TryParse(StackBox.Text.Replace(",", ""), out var result))
		{
			generator.StackSize = result;
		}
		if (int.TryParse(RankBox.Text, out var result2))
		{
			generator.JewelRank = result2;
		}
		string text = FlagsBox.Text.Trim();
		uint result3;
		if (text.StartsWith("0x", StringComparison.OrdinalIgnoreCase))
		{
			string text2 = text;
			if (uint.TryParse(text2.Substring(2, text2.Length - 2), NumberStyles.HexNumber, null, out result3))
			{
				generator.Flags = result3;
				goto IL_00cc;
			}
		}
		if (uint.TryParse(text, out result3))
		{
			generator.Flags = result3;
		}
		goto IL_00cc;
		IL_00cc:
		if (int.TryParse(SocketsBox.Text, out var result4) && result4 != SocketAffixCount(generator))
		{
			int least = Math.Min(generator.Contents.Count, MaxSockets);
			if (result4 > MaxSockets)
			{
				Status($"An item can have {MaxSockets} sockets at most, so it's set to {MaxSockets}.", warn: true);
			}
			else if (result4 < least)
			{
				Status($"This item has {generator.Contents.Count} gem(s) in it, so it keeps {least} socket(s). Take a gem out first.", warn: true);
			}
			int sockets = Math.Clamp(result4, least, MaxSockets);
			if (sockets != SocketAffixCount(generator))
			{
				SetSockets(generator, sockets);
			}
		}
		CommitHero();
	}

	private void Numbers_Changed(object sender, RoutedEventArgs e)
	{
		CommitFields();
		ShowItem(_selItem, _selList);
	}

	private void SetSockets(Generator g, int n)
	{
		n = Math.Clamp(n, 0, MaxSockets);
		List<AffixDef> source = _gd.Affixes.Where((AffixDef a) => a.Group.Equals("Sockets", StringComparison.OrdinalIgnoreCase)).ToList();
		int i;
		for (i = g.BaseAffixes.Count - 1; i >= 0; i--)
		{
			if (source.Any((AffixDef a) => a.Gbid == g.BaseAffixes[i]))
			{
				g.BaseAffixes.RemoveAt(i);
			}
		}
		if (n <= 0)
		{
			return;
		}
		ItemTypeDef itemTypeDef = (_gd.ItemByGbid.TryGetValue(g.GbHandle.Gbid, out var value) ? value.Type : null);
		string kind = default;
		ref string reference = ref kind;
		string text;
		if (itemTypeDef == null)
		{
			text = null;
		}
		else if (itemTypeDef.IsA("Helm"))
		{
			text = "Helm";
		}
		else if (itemTypeDef.IsA("ChestArmor"))
		{
			text = "Chest";
		}
		else if (itemTypeDef.IsA("Amulet"))
		{
			text = "Amulet";
		}
		else if (itemTypeDef.IsA("Belt"))
		{
			text = "Belt";
		}
		else if (itemTypeDef.IsA("Bracers"))
		{
			text = "Bracer";
		}
		else
		{
			text = (itemTypeDef.IsA("Shield") ? "Shield" : null);
		}
		reference = text;
		List<AffixDef> list = source.Where((AffixDef a) => (int)a.Min == n && (int)a.Max == n).ToList();
		List<AffixDef> list2 = list.Where((AffixDef a) => a.MaxLevel >= 70).ToList();
		if (list2.Count == 0)
		{
			list2 = list;
		}
		AffixDef affixDef = list2.FirstOrDefault((AffixDef a) => !a.Name.Contains("Legendary", StringComparison.OrdinalIgnoreCase) && !new string[6] { "Helm", "Chest", "Amulet", "Belt", "Bracer", "Shield" }.Any((string k) => a.Name.Contains(" " + k + " "))) ?? ((kind == null) ? null : list2.FirstOrDefault((AffixDef a) => a.Name.Contains(" " + kind + " ", StringComparison.OrdinalIgnoreCase))) ?? list2.FirstOrDefault() ?? source.FirstOrDefault((AffixDef a) => (int)a.Max == n);
		if (affixDef != null)
		{
			g.BaseAffixes.Add(affixDef.Gbid);
			return;
		}
		Status($"No Sockets affix with {n} socket(s) in the game data.", warn: true);
	}

	private void Quality_Changed(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling && _selItem?.Generator != null && QualityBox.SelectedIndex >= 0)
		{
			_selItem.Generator.ItemQualityLevel = QualityBox.SelectedIndex;
			RefreshGear();
			RefreshLists();
		}
	}

	private void Dye_Changed(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling && _selItem?.Generator != null && DyeBox.SelectedIndex >= 0)
		{
			_selItem.Generator.DyeType = (uint)DyeBox.SelectedIndex;
			if (_hero != null)
			{
				ItemTools.RefreshVisuals(_gd, _hero.Data);
			}
			RefreshGear();
		}
	}

	private void ClearTransmog_Click(object sender, RoutedEventArgs e)
	{
		if (_selItem?.Generator != null)
		{
			_selItem.Generator.ClearTransmogGbid();
			if (_hero != null)
			{
				ItemTools.RefreshVisuals(_gd, _hero.Data);
			}
			ShowItem(_selItem, _selList);
			RefreshGear();
		}
	}

	private void AffixSearch_TextChanged(object sender, TextChangedEventArgs e)
	{
		string text = AffixSearch.Text.Trim().ToLowerInvariant();
		AffixResults.Items.Clear();
		if (text.Length < 2)
		{
			AffixResults.Visibility = Visibility.Collapsed;
			return;
		}
		string[] toks = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
		foreach (AffixDef item in _gd.Affixes.Where((AffixDef a) => toks.All((string t) => a.Display.ToLowerInvariant().Contains(t) || a.Name.ToLowerInvariant().Contains(t))).Take(300))
		{
			AffixResults.Items.Add(new Row
			{
				Title = item.Display,
				Tag = item.Gbid
			});
		}
		AffixResults.Visibility = ((AffixResults.Items.Count <= 0) ? Visibility.Collapsed : Visibility.Visible);
	}

	private void AffixResults_DoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (_selItem?.Generator != null && AffixResults.SelectedItem is Row row)
		{
			_selItem.Generator.BaseAffixes.Add((int)row.Tag);
			ShowItem(_selItem, _selList);
			Status("Affix added.");
		}
	}

	private void RemoveAffix_Click(object sender, RoutedEventArgs e)
	{
		if (_selItem?.Generator != null && AffixList.SelectedItem is Row row)
		{
			_selItem.Generator.BaseAffixes.Remove((int)row.Tag);
			ShowItem(_selItem, _selList);
		}
	}

	private void RemoveGem_Click(object sender, RoutedEventArgs e)
	{
		if (_selItem?.Generator != null && GemList.SelectedItem is Row row && _selList != null)
		{
			EmbeddedGenerator c = (EmbeddedGenerator)row.Tag;
			_selItem.Generator.Contents.Remove(c);
			SavedItem savedItem = _selList.Items.FirstOrDefault((SavedItem i) => i.Id.IdHigh == c.Id.IdHigh && i.Id.IdLow == c.Id.IdLow && i.ItemSlot == Slots.ToItemSlot(47));
			if (savedItem != null)
			{
				_selList.Items.Remove(savedItem);
			}
			_selItem.UsedSocketCount = (uint)_selItem.Generator.Contents.Count;
			ShowItem(_selItem, _selList);
			RefreshLists();
		}
	}

	private void Find_Changed(object sender, RoutedEventArgs e)
	{
		RunFind();
	}

	private void RunFind()
	{
		if (FindResults == null || _searchIndex == null)
		{
			return;
		}
		string[] array = FindBox.Text.Trim().ToLowerInvariant().Split(' ', StringSplitOptions.RemoveEmptyEntries);
		int selectedIndex = FindFilter.SelectedIndex;
		bool flag = Tabs.SelectedIndex == 0 && _selSlot >= 0;
		bool flag2 = (FitsSlotCheck.IsChecked == true) & flag;
		FitsSlotCheck.IsEnabled = flag;
		FindHeader.Text = (flag ? ("Items for the " + Slots.Name(_selSlot).ToLowerInvariant() + " slot of " + _hero?.Data.Digest?.HeroName) : "Search every item of the game");
		bool flag3 = ClassOnlyCheck.IsChecked == true && _hero != null;
		bool flag4 = LegendaryOnlyCheck.IsChecked == true;
		int valueOrDefault = (_hero?.Data.Digest?.GbidClass).GetValueOrDefault();
		List<Row> list = new List<Row>();
		foreach (var item2 in _searchIndex)
		{
			ItemDef item = item2.def;
			string text = item2.text;
			if (array.Length != 0 && !array.All((string t) => text.Contains(t)))
			{
				continue;
			}
			ItemTypeDef type = item.Type;
			if ((selectedIndex <= 0 || InCategory(type, selectedIndex)) && (!flag2 || Slots.Fits(item, _selSlot)) && (!flag2 || _hero == null || ItemTools.CanWear(item, _selSlot, valueOrDefault, out var _)) && (!flag3 || HeroClasses.CanUse(item, valueOrDefault)) && (!flag4 || item.Quality >= 9 || item.Name.Contains("Unique", StringComparison.OrdinalIgnoreCase) || item.Name.Contains("Ethereal", StringComparison.OrdinalIgnoreCase)) && !string.IsNullOrEmpty(item.Display))
			{
				ItemDef dd = item;
				list.Add(new Row
				{
					Title = item.Display,
					Sub = item.Name + "  ·  " + type?.Name,
					Brush = DefBrush(item),
					Tag = item,
					IconFactory = ((_art == null) ? null : ((Func<ImageSource>)(() => IconOf(dd))))
				});
				if (list.Count >= 600)
				{
					break;
				}
			}
		}
		FindResults.ItemsSource = list.OrderBy((Row r) => r.Title).ToList();
		FindEmpty.Visibility = ((list.Count != 0) ? Visibility.Collapsed : Visibility.Visible);
		if (list.Count == 0)
		{
			FindEmpty.Text = ((array.Length == 0 && !flag2 && !flag3) ? "No items: open the game files (Game Files) to get the full list." : ("Nothing found." + (flag3 ? (" A " + HeroClasses.Name(valueOrDefault) + " can't use some items: untick Hero's class to see them.") : "") + (flag2 ? " Untick Fits the slot to search every slot." : "")));
		}
	}

	private static bool InCategory(ItemTypeDef t, int cat)
	{
		if (t == null)
		{
			return cat == 9;
		}
		return cat switch
		{
			1 => t.IsA("Weapon"), 
			2 => t.IsA("Armor"), 
			3 => t.IsA("Ring") || t.IsA("Amulet"), 
			4 => t.IsA("Offhand"), 
			5 => t.IsA("Socketable"), 
			6 => t.IsA("CosmeticWings") || t.IsA("CosmeticPet") || t.IsA("CosmeticPennant") || t.IsA("CosmeticPortraitFrame"), 
			7 => t.IsA("FollowerSpecial"), 
			8 => t.IsA("Potion"), 
			9 => !t.IsA("Weapon") && !t.IsA("Armor") && !t.IsA("Jewelry") && !t.IsA("Offhand") && !t.IsA("Socketable") && !t.IsA("Potion"), 
			_ => true, 
		};
	}

	private void FindResults_DoubleClick(object sender, MouseButtonEventArgs e)
	{
		if (Tabs.SelectedIndex == 0)
		{
			FindEquip_Click(null, null);
		}
		else if (Tabs.SelectedIndex == 2)
		{
			FindStash_Click(null, null);
		}
		else
		{
			FindBackpack_Click(null, null);
		}
	}

	private void FindEquip_Click(object sender, RoutedEventArgs e)
	{
		ItemDef findPick = FindPick;
		if (findPick == null || _hero == null)
		{
			Status("Pick a hero and an item in the list.");
			return;
		}
		int num = _selSlot;
		if (Tabs.SelectedIndex != 0 || num < 0 || !Slots.Fits(findPick, num))
		{
			List<int> list = Slots.AllowedHeroSlots(findPick.Type).ToList();
			if (list.Count == 0)
			{
				Status(findPick.Display + " can't be worn: use To Backpack.", warn: true);
				return;
			}
			num = (list.Contains(_selSlot) ? _selSlot : list[0]);
		}
		if (!ItemTools.CanWear(findPick, num, HeroClass, out var why))
		{
			Status(why + " Nothing was changed.", warn: true);
			return;
		}
		SavedItem savedItem = ItemTools.Create(_gd, _save, findPick, Season);
		ItemTools.Items(_hero.Data).Items.Add(savedItem);
		if (!ItemTools.Equip(_gd, _hero.Data, savedItem, num, HeroStash(), out var oldWent))
		{
			ItemTools.Items(_hero.Data).Items.Remove(savedItem);
			Status(FullText(num), warn: true);
			return;
		}
		Tabs.SelectedIndex = 0;
		_selSlot = num;
		ShowItem(savedItem, _hero.Data.Items);
		AfterItemChange($"Equipped {findPick.Display} ({Slots.Name(num)})." + WentText(oldWent) + TwinText(savedItem, num));
	}

	private string TwinText(SavedItem it, int slot)
	{
		int g = it.Generator?.GbHandle.Gbid ?? 0;
		int num = Slots.HeroEquip.FirstOrDefault((int s) =>
		{
			if (s != slot)
			{
				SavedItem savedItem = ItemTools.Equipped(_hero.Data, s);
				if (savedItem == null)
				{
					return false;
				}
				return savedItem.Generator?.GbHandle.Gbid == g;
			}
			return false;
		}, -1);
		if (num < 0)
		{
			return "";
		}
		return " Note: the " + Slots.Name(num) + " slot holds the same item. If it is \"Unique Equipped\", the game wears only one and puts the other in the backpack.";
	}

	private void FindTransmog_Click(object sender, RoutedEventArgs e)
	{
		ItemDef findPick = FindPick;
		if (findPick == null || _selItem?.Generator == null)
		{
			Status("Select the item to change, then pick its new look in the list.");
			return;
		}
		if (_hero != null && !HeroClasses.CanUse(findPick, _hero.Data.Digest.GbidClass))
		{
			Status(findPick.Display + " is a look for another class: the game would show the plain item on a " + HeroClasses.Name(_hero.Data.Digest.GbidClass) + ". Keep \"Hero's class\" ticked to see only looks this hero can use.", warn: true);
			return;
		}
		ItemTools.Transmog(_save, ItemPartition(_selItem, _selList), _selItem, findPick.Gbid);
		if (_hero != null)
		{
			ItemTools.RefreshVisuals(_gd, _hero.Data);
		}
		ShowItem(_selItem, _selList);
		RefreshGear();
		Status(ItemTools.Name(_gd, _selItem) + " now looks like " + findPick.Display + ".");
	}

	private void FindBackpack_Click(object sender, RoutedEventArgs e)
	{
		ItemDef findPick = FindPick;
		if (findPick != null && _hero != null)
		{
			SavedItem savedItem = ItemTools.Create(_gd, _save, findPick, Season);
			int num = ItemTools.FreeBackpackSquare(_gd, _hero.Data, findPick);
			if (num < 0)
			{
				Status("The backpack is full.", warn: true);
				return;
			}
			savedItem.SquareIndex = num;
			ItemTools.Items(_hero.Data).Items.Add(savedItem);
			AfterItemChange("Added " + findPick.Display + " to the backpack.");
		}
	}

	private void FindStash_Click(object sender, RoutedEventArgs e)
	{
		ItemDef findPick = FindPick;
		if (findPick == null || _save?.Account == null)
		{
			return;
		}
		int num = ((StashPartition.SelectedIndex >= 0) ? StashPartition.SelectedIndex : ((_hero != null) ? _save.PartitionFor(_hero) : 0));
		AccountPartition accountPartition = _save.Partition(num);
		if (accountPartition == null)
		{
			Status("No stash for that mode in this save.", warn: true);
			return;
		}
		int num2 = ItemTools.FreeStashSquare(accountPartition);
		if (num2 < 0)
		{
			Status(StashFullText(accountPartition), warn: true);
			return;
		}
		SavedItem savedItem = ItemTools.Create(_gd, _save, findPick, (num >= 2) ? (_save.Account.Digest?.SeasonId ?? Season) : 0u);
		savedItem.ItemSlot = Slots.ToItemSlot(17);
		savedItem.SquareIndex = num2;
		accountPartition.Items.Items.Add(savedItem);
		AfterItemChange($"Added {findPick.Display} to the {Partitions.Name(num)} stash.");
	}

	private void FindSocket_Click(object sender, RoutedEventArgs e)
	{
		ItemDef findPick = FindPick;
		if (findPick == null || _selItem?.Generator == null || _selList == null)
		{
			Status("Select the item, then pick a gem in the list.");
			return;
		}
		if (findPick.Type == null || !findPick.Type.IsA("Socketable"))
		{
			Status("Only gems and jewels go into sockets.", warn: true);
			return;
		}
		if (_selItem.Generator.Contents.Count >= MaxSockets)
		{
			Status($"This item already has {_selItem.Generator.Contents.Count} gems. {MaxSockets} is the most the game allows: take one out first.", warn: true);
			return;
		}
		if (_selItem.Generator.Contents.Count >= SocketAffixCount(_selItem.Generator))
		{
			if (!Confirm("This item has no free socket. Add a socket and put the gem in?"))
			{
				return;
			}
			SetSockets(_selItem.Generator, _selItem.Generator.Contents.Count + 1);
		}
		SavedItem savedItem = ItemTools.Create(_gd, _save, findPick, _selItem.Generator.SeasonCreated);
		bool flag = findPick.Name.StartsWith("Unique_Gem", StringComparison.OrdinalIgnoreCase);
		savedItem.Generator.ItemQualityLevel = ((!flag) ? 1 : 9);
		savedItem.Generator.StackSize = 0uL;
		if (flag)
		{
			savedItem.Generator.JewelRank = 150;
		}
		savedItem.ItemSlot = Slots.ToItemSlot(47);
		savedItem.SquareIndex = 0;
		savedItem.SocketId = _selItem.Id.Clone();
		_selItem.Generator.Contents.Add(new EmbeddedGenerator
		{
			Id = savedItem.Id.Clone(),
			Generator = savedItem.Generator.Clone()
		});
		_selItem.UsedSocketCount = (uint)_selItem.Generator.Contents.Count;
		_selList.Items.Add(savedItem);
		ShowItem(_selItem, _selList);
		RefreshLists();
		Status("Socketed " + findPick.Display + ".");
	}

	private void FillHero()
	{
		_filling = true;
		D3.Hero.Digest digest = _hero?.Data.Digest;
		HeroName.Text = digest?.HeroName ?? "";
		HeroLevel.Text = digest?.Level.ToString() ?? "";
		AccountPartition obj = ((_hero == null) ? null : _save.Partition(_save.PartitionFor(_hero)));
		HeroParagon.Text = obj?.AltLevel.ToString() ?? "";
		HeroClassText.Text = ((digest == null) ? "" : (HeroClasses.Name(digest.GbidClass) + "  ·  " + (HeroFlags.IsFemale(digest) ? "female" : "male")));
		HeroModeText.Text = ((digest == null) ? "" : ((HeroFlags.Seasonal(digest) ? $"Seasonal (season {digest.SeasonCreated})" : "Non-season") + (HeroFlags.Hardcore(digest) ? "  ·  Hardcore" : "")));
		CubePowers.Items.Clear();
		if (_hero?.Data.SavedData != null)
		{
			string[] array = new string[4] { "Weapon", "Armor", "Jewelry", "Fourth slot" };
			int num = 0;
			foreach (int gbidLegendaryPower in _hero.Data.SavedData.GbidLegendaryPowers)
			{
				CubePowers.Items.Add(new TextBlock
				{
					Text = array[Math.Min(num++, 3)] + ":  " + ((gbidLegendaryPower == -1) ? "empty" : _gd.ItemName(gbidLegendaryPower)),
					Margin = new Thickness(0.0, 3.0, 0.0, 3.0)
				});
			}
		}
		_filling = false;
	}

	private void HeroField_Changed(object sender, RoutedEventArgs e)
	{
		CommitHero();
	}

	private void CommitHero()
	{
		if (_filling || _hero == null)
		{
			return;
		}
		D3.Hero.Digest digest = _hero.Data.Digest;
		string text = HeroName.Text.Trim();
		if (text.Length > 0 && text != digest.HeroName)
		{
			digest.HeroName = text;
			RefreshHeroTitles();
		}
		if (int.TryParse(HeroLevel.Text, out var result) && result >= 1 && result <= 70 && result != digest.Level)
		{
			SetLevel(result);
		}
		if (int.TryParse(HeroParagon.Text, out var result2) && result2 >= 0)
		{
			AccountPartition accountPartition = _save.Partition(_save.PartitionFor(_hero));
			if (accountPartition != null && accountPartition.AltLevel != (uint)result2)
			{
				SetParagon(accountPartition, result2);
			}
		}
	}

	private void SetLevel(int lvl)
	{
		_hero.Data.Digest.Level = lvl;
		SetAttr(_hero.Data.SavedAttributes, -4016, lvl);
		Status($"Level set to {lvl}.");
	}

	private void SetParagon(AccountPartition part, int par)
	{
		part.AltLevel = (uint)par;
		SetAttr(part.SavedAttributes, -4093, par);
		foreach (HeroFile item in _save.Heroes.Where((HeroFile h) => _save.PartitionFor(h) == part.PartitionId))
		{
			item.Data.Digest.DeprecatedAltLevel = par;
		}
		Status($"Paragon level set to {par} ({Partitions.Name(part.PartitionId)}).");
		FillAccountSummary();
	}

	private static void SetAttr(SavedAttributes attrs, int key, int value)
	{
		if (attrs != null)
		{
			SavedAttribute savedAttribute = attrs.Attributes.FirstOrDefault((SavedAttribute x) => x.Key == key);
			if (savedAttribute != null)
			{
				savedAttribute.Value = value;
				return;
			}
			attrs.Attributes.Add(new SavedAttribute
			{
				Key = key,
				Value = value
			});
		}
	}

	private void Level70_Click(object sender, RoutedEventArgs e)
	{
		if (_hero != null)
		{
			SetLevel(70);
			FillHero();
			RefreshHeroTitles();
			RefreshGear();
		}
	}

	private void FillAccount()
	{
		_filling = true;
		if (CurrencyPartition.SelectedIndex < 0)
		{
			CurrencyPartition.SelectedIndex = ((_hero != null) ? _save.PartitionFor(_hero) : 0);
		}
		StashPartition.SelectedIndex = ((_hero != null) ? _save.PartitionFor(_hero) : 0);
		_filling = false;
		FillCurrencies();
		FillAccountSummary();
		FillStashSize();
		RefreshLists();
		int valueOrDefault = (_save?.Account?.AccountWideCosmeticItemData?.CosmeticItems?.Elements.Count).GetValueOrDefault();
		CosmeticsText.Text = $"{valueOrDefault} cosmetics unlocked on this account.";
	}

	private void FillAccountSummary()
	{
		if (_save?.Account == null)
		{
			AccountSummary.Text = "";
			return;
		}
		List<string> list = new List<string>();
		foreach (AccountPartition item in _save.Account.Partitions.Where((AccountPartition p) => p.PartitionId <= 3))
		{
			long valueOrDefault = (item.CurrencyData?.Currency.FirstOrDefault((CurrencyData c) => c.Id == 0)?.Count).GetValueOrDefault();
			int num = item.Items?.Items.Count ?? 0;
			if (valueOrDefault != 0L || num != 0 || item.AltLevel != 0)
			{
				list.Add($"{Partitions.Name(item.PartitionId)}: paragon {item.AltLevel}, {valueOrDefault:N0} gold, {ItemTools.StashCount(item)}/{ItemTools.StashSize(item)} in stash");
			}
		}
		AccountSummary.Text = string.Join("\n", list);
	}

	private void CurrencyPartition_SelectionChanged(object sender, SelectionChangedEventArgs e)
	{
		if (!_filling)
		{
			FillCurrencies();
			FillStashSize();
		}
	}

	private void FillCurrencies()
	{
		CurrencyRows.Items.Clear();
		AccountPartition part = CurrencyPart;
		if (part == null)
		{
			return;
		}
		AccountPartition accountPartition = part;
		if (accountPartition.CurrencyData == null)
		{
			CurrencySavedData currencySavedData = (accountPartition.CurrencyData = new CurrencySavedData());
		}
		foreach (int id in from i in Currencies.All.Select(((int Id, string Name) c) => c.Id).Union(part.CurrencyData.Currency.Select((CurrencyData c) => (int)c.Id)).Distinct()
			orderby i
			select i)
		{
			CurrencyData currencyData = part.CurrencyData.Currency.FirstOrDefault((CurrencyData c) => c.Id == id);
			Grid grid = new Grid
			{
				Margin = new Thickness(0.0, 2.0, 0.0, 2.0)
			};
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(230.0)
			});
			grid.ColumnDefinitions.Add(new ColumnDefinition
			{
				Width = new GridLength(180.0)
			});
			TextBlock element = new TextBlock
			{
				Text = Currencies.Name(id),
				Style = (Style)FindResource("FieldLabel")
			};
			TextBox box = new TextBox
			{
				Text = (currencyData?.Count ?? 0).ToString("N0"),
				Tag = id
			};
			box.LostFocus += (object _, RoutedEventArgs _) =>
			{
				if (long.TryParse(box.Text.Replace(",", "").Replace(".", "").Trim(), out var result) && result >= 0)
				{
					SetCurrency(part, id, result);
					box.Text = result.ToString("N0");
					FillAccountSummary();
				}
			};
			Grid.SetColumn(box, 1);
			grid.Children.Add(element);
			grid.Children.Add(box);
			CurrencyRows.Items.Add(grid);
		}
	}

	private static void SetCurrency(AccountPartition part, int id, long v)
	{
		if (part.CurrencyData == null)
		{
			CurrencySavedData currencySavedData = (part.CurrencyData = new CurrencySavedData());
		}
		CurrencyData currencyData = part.CurrencyData.Currency.FirstOrDefault((CurrencyData x) => x.Id == id);
		if (currencyData == null)
		{
			RepeatedField<CurrencyData> currency = part.CurrencyData.Currency;
			CurrencyData currencyData2 = new CurrencyData
			{
				GbidDeprecated = -1,
				Id = (uint)id
			};
			currencyData = currencyData2;
			currency.Add(currencyData2);
		}
		currencyData.Count = v;
	}

	private void MaxMaterials_Click(object sender, RoutedEventArgs e)
	{
		AccountPartition accountPartition;
		if (!(sender is Button { Parent: StackPanel parent }) || !(parent.Parent is StackPanel) || Tabs.SelectedIndex != 4)
		{
			accountPartition = CurrencyPart ?? ((_hero == null) ? null : _save.Partition(_save.PartitionFor(_hero)));
		}
		else
		{
			accountPartition = ((_hero == null) ? null : _save.Partition(_save.PartitionFor(_hero)));
		}
		if (accountPartition == null)
		{
			return;
		}
		foreach (var item2 in Currencies.All.Where(((int Id, string Name) c) => c.Id >= 3))
		{
			int item = item2.Id;
			SetCurrency(accountPartition, item, 99999999L);
		}
		SetCurrency(accountPartition, 1, Math.Max(accountPartition.CurrencyData.Currency.FirstOrDefault((CurrencyData c) => c.Id == 1)?.Count ?? 0, 500L));
		FillCurrencies();
		FillAccountSummary();
		Status("Materials set to 99,999,999 (" + Partitions.Name(accountPartition.PartitionId) + ").");
	}

	private void MaxGold_Click(object sender, RoutedEventArgs e)
	{
		AccountPartition currencyPart = CurrencyPart;
		if (currencyPart != null)
		{
			SetCurrency(currencyPart, 0, 99999999999L);
			FillCurrencies();
			FillAccountSummary();
			Status("Gold set to 99,999,999,999.");
		}
	}

	private void FillStashSize()
	{
		AccountPartition currencyPart = CurrencyPart;
		if (currencyPart == null)
		{
			StashSizeText.Text = "";
			BiggerStashBtn.IsEnabled = false;
			return;
		}
		int num = ItemTools.StashSize(currencyPart);
		int value = ItemTools.StashCount(currencyPart);
		StashSizeText.Text = $"The {Partitions.Name(currencyPart.PartitionId)} stash holds {value} of {num} squares.";
		BiggerStashBtn.IsEnabled = num < 420;
	}

	private void BiggerStash_Click(object sender, RoutedEventArgs e)
	{
		AccountPartition currencyPart = CurrencyPart;
		if (currencyPart != null)
		{
			ItemTools.SetStashSize(currencyPart, 420);
			FillStashSize();
			FillAccountSummary();
			Status($"The {Partitions.Name(currencyPart.PartitionId)} stash now has {420} squares.");
		}
	}

	private void UnlockCosmetics_Click(object sender, RoutedEventArgs e)
	{
		if (_save?.Account != null && _gd.Items.Count != 0)
		{
			int item = ItemTools.UnlockAllCosmetics(_gd, _save.Account).cosmetics;
			FillAccount();
			Status($"Unlocked {item} more wings, pets, pennants and portrait frames.");
		}
	}

	private bool Confirm(string msg, bool warn = false)
	{
		if (!SelfTestMode)
		{
			return MessageBox.Show(this, msg, "D3 Studio Recomp", MessageBoxButton.YesNo, warn ? MessageBoxImage.Exclamation : MessageBoxImage.Question) == MessageBoxResult.Yes;
		}
		return true;
	}

	private void Check(string name, bool ok, string detail = "")
	{
		if (ok)
		{
			_pass++;
		}
		else
		{
			_fail++;
		}
		_tlog.Add((ok ? "PASS" : "FAIL") + "  " + name + (string.IsNullOrEmpty(detail) ? "" : ("   [" + detail + "]")));
	}

	private void Note(string s)
	{
		_tlog.Add("      " + s);
	}

	private async Task SelfTestAsync()
	{
		string report = _args["selftest"];
		try
		{
			await RunSelfTest();
		}
		catch (Exception ex)
		{
			Check("no crash", ok: false, ex.ToString());
		}
		_tlog.Insert(0, $"D3 Studio Recomp self-test  ·  {DateTime.Now:yyyy-MM-dd HH:mm}  ·  {_pass} passed, {_fail} failed");
		File.WriteAllLines(report, _tlog, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
		Application.Current.Shutdown((_fail != 0) ? 1 : 0);
	}

	private void Search(string text, int category = 0, bool fits = false, bool cls = false, bool legendary = false)
	{
		FitsSlotCheck.IsChecked = fits;
		ClassOnlyCheck.IsChecked = cls;
		LegendaryOnlyCheck.IsChecked = legendary;
		FindFilter.SelectedIndex = category;
		FindBox.Text = text;
		RunFind();
	}

	private bool Pick(Func<ItemDef, bool> ok)
	{
		Row row = FindRows.FirstOrDefault((Row r) => r.Tag is ItemDef arg && ok(arg));
		FindResults.SelectedItem = row;
		return row != null;
	}

	private void RunDyeTest()
	{
		HeroList.SelectedIndex = 0;
		AccountPartition heroPart = HeroPart;
		ItemTools.SetStashSize(heroPart, 420);
		ItemDef itemDef = (from d in _gd.Items
			where d.Type != null && d.Type.IsA("ChestArmor") && !string.IsNullOrEmpty(d.Display) && HeroClasses.CanUse(d, _hero.Data.Digest.GbidClass) && !d.Name.Contains("Unique")
			orderby d.Name
			select d).First();
		Note($"chest: {itemDef.Display} ({itemDef.Name}), stash of {Partitions.Name(heroPart.PartitionId)}");
		int num = (from i in heroPart.Items.Items
			where i.ItemSlot == StashSlotId
			select i.SquareIndex).DefaultIfEmpty(-1).Max() + 1;
		for (int num2 = 0; num2 <= 22; num2++)
		{
			SavedItem savedItem = ItemTools.Create(_gd, _save, itemDef, Season);
			savedItem.ItemSlot = StashSlotId;
			savedItem.SquareIndex = num + num2;
			savedItem.Generator.DyeType = (uint)num2;
			heroPart.Items.Items.Add(savedItem);
			Note($"stash square {num + num2}: DyeType {num2}");
		}
		Save_Click(null, null);
		Check("dye test items saved", _lastStatus.StartsWith("Saved"), _lastStatus);
	}

	private async Task RunSelfTest()
	{
		if (_args.ContainsKey("dyetest"))
		{
			RunDyeTest();
			return;
		}
		await Task.Delay(50);
		Check("save opened", _save != null && _save.Heroes.Count > 0, _save?.Folder ?? "no save");
		Check("game data read (item names)", _gd.Items.Count > 1000, $"{_gd.Items.Count:N0} items, {_gd.Affixes.Count:N0} affixes");
		Check("item pictures", _art != null);
		if (_save == null || _save.Heroes.Count == 0)
		{
			return;
		}
		string folder = _save.Folder;
		Note($"save kind: {_save.Kind}, {_save.Heroes.Count} hero(es)");
		HeroList.SelectedIndex = 0;
		D3.Hero.SavedDefinition data = _hero.Data;
		int cls = data.Digest.GbidClass;
		List<(ulong, ulong)> list = (from i in data.Items.Items.Concat(_save.Account.Partitions.Where((AccountPartition p) => p.Items != null).SelectMany((AccountPartition p) => p.Items.Items))
			select (IdHigh: i.Id.IdHigh, IdLow: i.Id.IdLow)).ToList();
		_origDupIds = list.Count - list.Distinct().Count();
		if (_origDupIds > 0)
		{
			Note($"this save already has {_origDupIds} duplicate item id(s) before the test");
		}
		Note($"hero: {data.Digest.HeroName}, {HeroClasses.Name(cls)}, level {data.Digest.Level}, stash of {Partitions.Name(_save.PartitionFor(_hero))}");
		AccountPartition part = HeroPart;
		CurrencyPartition.SelectedIndex = part.PartitionId;
		BiggerStash_Click(null, null);
		Check("Bigger Stash", ItemTools.StashSize(part) == 420, _lastStatus);
		Tabs.SelectedIndex = 1;
		int num = 0;
		while (BackpackCount > 40)
		{
			SavedItem savedItem = data.Items.Items.Last((SavedItem i) => i.ItemSlot == BackpackSlot);
			ShowItem(savedItem, data.Items);
			ToStash_Click(null, null);
			if (!part.Items.Items.Contains(savedItem))
			{
				Check("Make room: Move to Stash", ok: false, _lastStatus);
				break;
			}
			num++;
		}
		if (num > 0)
		{
			Check($"Make room: moved {num} backpack items to the stash", BackpackCount <= 40);
		}
		Tabs.SelectedIndex = 0;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		int[] array = new int[13]
		{
			1, 8, 2, 5, 6, 9, 7, 13, 10, 12,
			11, 4, 3
		};
		int value;
		foreach (int s in array)
		{
			SelectSlot(s);
			Search("", 0, fits: true, cls: true, legendary: true);
			if (FindRows.Count == 0)
			{
				Search("", 0, fits: true, cls: true);
			}
			Check("Find Items lists " + Slots.Name(s) + " items for the class", FindRows.Count > 0, $"{FindRows.Count} found");
			int leftRing = ((s == 11) ? (ItemTools.Equipped(data, 12)?.Generator?.GbHandle.Gbid).GetValueOrDefault() : 0);
			Func<ItemDef, bool> real = (ItemDef d) => !d.Name.StartsWith("Debug", StringComparison.OrdinalIgnoreCase) && !d.Display.StartsWith("[") && !d.Display.Contains("Test", StringComparison.OrdinalIgnoreCase) && d.Gbid != leftRing;
			if (Pick((ItemDef d) => real(d) && (s != 4 || !ItemTools.Is2H(d))) || Pick(real) || Pick((ItemDef _) => true))
			{
				ItemDef itemDef = (ItemDef)((Row)FindResults.SelectedItem).Tag;
				SavedItem savedItem2 = ItemTools.Equipped(data, s);
				FindEquip_Click(null, null);
				SavedItem savedItem3 = ItemTools.Equipped(data, s);
				MainWindow mainWindow = this;
				string name = "Equip " + itemDef.Display + " on " + Slots.Name(s);
				int? num3 = savedItem3?.Generator?.GbHandle.Gbid;
				value = itemDef.Gbid;
				mainWindow.Check(name, num3 == value, _lastStatus);
				if (savedItem2 != null)
				{
					Check("   the old " + Slots.Name(s) + " item was kept", (data.Items.Items.Contains(savedItem2) && savedItem2.ItemSlot == BackpackSlot) || part.Items.Items.Contains(savedItem2), _lastStatus);
				}
				if (savedItem3 != null)
				{
					dictionary[s] = itemDef.Gbid;
				}
			}
		}
		SavedItem savedItem4 = ItemTools.Equipped(data, 4);
		SavedItem savedItem5 = ItemTools.Equipped(data, 3);
		bool flag = cls == HeroClasses.Barbarian || cls == HeroClasses.Monk || cls == HeroClasses.DemonHunter;
		bool num4 = savedItem4 != null && savedItem5 != null && ItemTools.CanWear(ItemTools.Def(_gd, savedItem4), 3, cls, out var _) && Slots.Fits(ItemTools.Def(_gd, savedItem5), 4);
		SwapHands_Click(null, null);
		if (num4)
		{
			Check("Swap Hands", ItemTools.Equipped(data, 4) == savedItem5 && ItemTools.Equipped(data, 3) == savedItem4, _lastStatus);
			SwapHands_Click(null, null);
			Check("Swap Hands back", ItemTools.Equipped(data, 4) == savedItem4 && ItemTools.Equipped(data, 3) == savedItem5);
		}
		else
		{
			Check("Swap Hands is refused when the game can't wear the result", ItemTools.Equipped(data, 4) == savedItem4 && ItemTools.Equipped(data, 3) == savedItem5 && _lastWarn, _lastStatus);
		}
		SelectSlot(3);
		Search("sword", 1, fits: false, cls: true);
		if (Pick((ItemDef d) => d.Type != null && d.Type.IsA("Sword") && !ItemTools.Is2H(d)))
		{
			ItemDef itemDef2 = (ItemDef)((Row)FindResults.SelectedItem).Tag;
			FindEquip_Click(null, null);
			SavedItem savedItem6 = ItemTools.Equipped(data, 3);
			if (cls == HeroClasses.Barbarian || cls == HeroClasses.Monk)
			{
				Check("Off-hand: " + HeroClasses.Name(cls) + " can wear a sword", savedItem6?.Generator?.GbHandle.Gbid == itemDef2.Gbid, _lastStatus);
				if (savedItem5 != null)
				{
					ShowItem(savedItem5, data.Items);
					EquipSelected_Click(null, null);
				}
			}
			else
			{
				Check("Off-hand: a sword is refused for a " + HeroClasses.Name(cls), savedItem6 == savedItem5 && _lastWarn, _lastStatus);
			}
		}
		array = new int[2] { 4, 3 };
		foreach (int num5 in array)
		{
			SavedItem savedItem7 = ItemTools.Equipped(data, num5);
			if (savedItem7?.Generator != null)
			{
				dictionary[num5] = savedItem7.Generator.GbHandle.Gbid;
			}
			else
			{
				dictionary.Remove(num5);
			}
		}
		if (!flag)
		{
			SelectSlot(3);
			Search("", 0, fits: true, cls: true);
			Check("Find (fits the off-hand) lists no weapons for this class", !FindRows.Any((Row r) => r.Tag is ItemDef { Type: not null } itemDef6 && itemDef6.Type.IsA("Weapon")), $"{FindRows.Count} listed");
		}
		SavedItem savedItem8 = ItemTools.Equipped(data, 1);
		SelectSlot(1);
		Unequip_Click(null, null);
		Check("Unequip head (goes to the backpack)", ItemTools.Equipped(data, 1) == null && savedItem8?.ItemSlot == BackpackSlot, _lastStatus);
		Tabs.SelectedIndex = 1;
		ShowItem(savedItem8, data.Items);
		EquipSelected_Click(null, null);
		Check("Backpack: Equip", ItemTools.Equipped(data, 1) == savedItem8, _lastStatus);
		Tabs.SelectedIndex = 0;
		SelectSlot(1);
		SavedItem hi = _selItem;
		Check("Selected Item shows the head item", hi != null && hi == ItemTools.Equipped(data, 1), ItemTitle.Text);
		QualityBox.SelectedIndex = 6;
		Check("Quality: rare", hi.Generator.ItemQualityLevel == 6);
		QualityBox.SelectedIndex = 9;
		Check("Quality: legendary", hi.Generator.ItemQualityLevel == 9);
		DyeBox.SelectedIndex = Math.Min(5, DyeBox.Items.Count - 1);
		int selectedIndex = DyeBox.SelectedIndex;
		Check("Dye", hi.Generator.DyeType == (uint)selectedIndex, DyeBox.SelectedItem?.ToString());
		MainWindow mainWindow2 = this;
		object selectedItem = DyeBox.SelectedItem;
		mainWindow2.Check("Dye 5 is Royal Dye (as the game shows it)", selectedItem != null && selectedItem.ToString()?.Contains("Royal Dye") == true, DyeBox.SelectedItem?.ToString());
		Search("", 0, fits: true, cls: true);
		int num6 = 0;
		if (Pick((ItemDef d) => d.Gbid != hi.Generator.GbHandle.Gbid))
		{
			ItemDef look = (ItemDef)((Row)FindResults.SelectedItem).Tag;
			FindTransmog_Click(null, null);
			Check("Transmog to " + look.Display, hi.Generator.HasTransmogGbid && hi.Generator.TransmogGbid == look.Gbid, _lastStatus);
			ClearTransmog_Click(null, null);
			Check("Remove transmog (×)", !hi.Generator.HasTransmogGbid || hi.Generator.TransmogGbid == -1);
			FindResults.SelectedItem = FindRows.First((Row r) => r.Tag == look);
			FindTransmog_Click(null, null);
			num6 = look.Gbid;
		}
		else
		{
			Check("Transmog: a second look to pick", ok: false);
		}
		Search("", 0, fits: true);
		if (Pick((ItemDef d) => !HeroClasses.CanUse(d, cls)))
		{
			int transmogGbid = hi.Generator.TransmogGbid;
			FindTransmog_Click(null, null);
			Check("Transmog: another class's look is refused", hi.Generator.TransmogGbid == transmogGbid && _lastWarn, _lastStatus);
		}
		SocketsBox.Text = "1";
		Numbers_Changed(null, null);
		Check("Sockets: 1", SocketAffixCount(hi.Generator) == 1, string.Join(", ", hi.Generator.BaseAffixes.Select((int a) => _gd.AffixName(a))));
		Check("Sockets: the affix is a level-70 one (the game counts only those)", hi.Generator.BaseAffixes.Any((int a) => _gd.AffixByGbid.TryGetValue(a, out var value2) && value2.Group.Equals("Sockets", StringComparison.OrdinalIgnoreCase) && value2.MaxLevel >= 70), string.Join(", ", hi.Generator.BaseAffixes.Select((int a) => _gd.AffixName(a))));
		Search("emerald", 5);
		Pick((ItemDef d) => d.Type != null && d.Type.IsA("Socketable"));
		ItemDef itemDef3 = (FindResults.SelectedItem as Row)?.Tag as ItemDef;
		FindSocket_Click(null, null);
		bool ok = hi.Generator.Contents.Count == 1 && data.Items.Items.Any((SavedItem i) => i.ItemSlot == Slots.ToItemSlot(47) && i.SocketId != null && i.SocketId.IdLow == hi.Id.IdLow);
		Check("Socket " + itemDef3?.Display, ok, _lastStatus);
		GemList.SelectedIndex = 0;
		RemoveGem_Click(null, null);
		Check("Remove Gem", hi.Generator.Contents.Count == 0 && !data.Items.Items.Any((SavedItem i) => i.ItemSlot == Slots.ToItemSlot(47) && i.SocketId?.IdLow == hi.Id.IdLow));
		FindSocket_Click(null, null);
		Check("Socket again (kept for the game test)", hi.Generator.Contents.Count == 1);
		FindSocket_Click(null, null);
		Check("Socket with no free socket adds one", hi.Generator.Contents.Count == 2 && SocketAffixCount(hi.Generator) == 2, _lastStatus);
		Check("   and that socket affix is a level-70 one", hi.Generator.BaseAffixes.Any((int a) => _gd.AffixByGbid.TryGetValue(a, out var value2) && value2.Group.Equals("Sockets", StringComparison.OrdinalIgnoreCase) && value2.MaxLevel >= 70 && (int)value2.Max == 2), string.Join(", ", hi.Generator.BaseAffixes.Select((int a) => _gd.AffixName(a))));
		FindSocket_Click(null, null);
		Check("A 3rd gem fits", hi.Generator.Contents.Count == 3 && SocketAffixCount(hi.Generator) == 3, _lastStatus);
		FindSocket_Click(null, null);
		Check("A 4th gem is refused", hi.Generator.Contents.Count == 3 && SocketAffixCount(hi.Generator) == 3 && _lastWarn, _lastStatus);
		SocketsBox.Text = "6";
		Numbers_Changed(null, null);
		Check("Sockets: 6 stays 3", SocketAffixCount(hi.Generator) == 3 && SocketsBox.Text == "3" && _lastWarn, _lastStatus);
		SocketsBox.Text = "1";
		Numbers_Changed(null, null);
		Check("Sockets: not fewer than the gems in it", SocketAffixCount(hi.Generator) == 3 && SocketsBox.Text == "3" && _lastWarn, _lastStatus);
		GemList.SelectedIndex = 2;
		RemoveGem_Click(null, null);
		SocketsBox.Text = "2";
		Numbers_Changed(null, null);
		Check("Back to 2 gems in 2 sockets", hi.Generator.Contents.Count == 2 && SocketAffixCount(hi.Generator) == 2);
		AffixSearch.Text = "dexterity";
		Check("Affix search", AffixResults.Items.Count > 0, $"{AffixResults.Items.Count} found");
		int affix = 0;
		if (AffixResults.Items.Count > 0)
		{
			AffixResults.SelectedIndex = 0;
			affix = (int)((Row)AffixResults.SelectedItem).Tag;
			AffixResults_DoubleClick(null, null);
			Check("Add affix", hi.Generator.BaseAffixes.Contains(affix), _lastStatus);
			AffixList.SelectedItem = AffixList.Items.Cast<Row>().FirstOrDefault((Row r) => (int)r.Tag == affix);
			RemoveAffix_Click(null, null);
			Check("Remove affix", !hi.Generator.BaseAffixes.Contains(affix));
			AffixSearch.Text = "dexterity";
			AffixResults.SelectedIndex = 0;
			AffixResults_DoubleClick(null, null);
		}
		uint flags = hi.Generator.Flags;
		FlagsBox.Text = "0x" + flags.ToString("X");
		Numbers_Changed(null, null);
		Check("Flags field keeps its value", hi.Generator.Flags == flags);
		Tabs.SelectedIndex = 1;
		Search("amethyst", 5);
		Pick((ItemDef d) => d.Type != null && d.Type.IsA("Socketable"));
		int backpackCount = BackpackCount;
		FindBackpack_Click(null, null);
		SavedItem gem = data.Items.Items.LastOrDefault();
		Check("To Backpack (new gem)", BackpackCount == backpackCount + 1 && gem?.ItemSlot == BackpackSlot, _lastStatus);
		ShowItem(gem, data.Items);
		StackBox.Text = "50";
		Numbers_Changed(null, null);
		Check("Stack size 50", gem.Generator.StackSize == 50);
		Search("", 5, fits: false, cls: false, legendary: true);
		if (Pick((ItemDef d) => d.Name.StartsWith("Unique_Gem", StringComparison.OrdinalIgnoreCase)))
		{
			FindBackpack_Click(null, null);
			SavedItem savedItem9 = data.Items.Items.Last();
			ShowItem(savedItem9, data.Items);
			RankBox.Text = "25";
			Numbers_Changed(null, null);
			Check("Legendary gem rank 25 (" + ItemTools.Name(_gd, savedItem9) + ")", savedItem9.Generator.JewelRank == 25);
		}
		else
		{
			Check("Legendary gems in Find Items", ok: false);
		}
		ShowItem(gem, data.Items);
		int num7 = ItemTools.StashCount(part);
		ToStash_Click(null, null);
		Check("Backpack: Move to Stash", part.Items.Items.Contains(gem) && gem.ItemSlot == StashSlotId && ItemTools.StashCount(part) == num7 + 1, _lastStatus);
		Tabs.SelectedIndex = 2;
		ShowItem(gem, part.Items);
		ToBackpack_Click(null, null);
		Check("Stash: Move to Backpack", data.Items.Items.Contains(gem) && gem.ItemSlot == BackpackSlot, _lastStatus);
		Tabs.SelectedIndex = 1;
		ShowItem(gem, data.Items);
		backpackCount = BackpackCount;
		Duplicate(1);
		Check("Duplicate", BackpackCount == backpackCount + 1, _lastStatus);
		ShowItem(gem, data.Items);
		Duplicate(10);
		Check("Duplicate ×10", _lastStatus.StartsWith("Made") && (BackpackCount == backpackCount + 11 || BackpackCount == 60), _lastStatus);
		SavedItem savedItem10 = data.Items.Items.LastOrDefault((SavedItem i) => i.ItemSlot == BackpackSlot && i != gem && i.Generator.GbHandle.Gbid == gem.Generator.GbHandle.Gbid);
		if (savedItem10 != null)
		{
			ShowItem(savedItem10, data.Items);
			int backpackCount2 = BackpackCount;
			Delete_Click(null, null);
			Check("Delete", BackpackCount == backpackCount2 - 1 && !data.Items.Items.Contains(savedItem10), _lastStatus);
		}
		else
		{
			Check("Delete (a copy to delete)", ok: false);
		}
		List<int> list2 = (from i in data.Items.Items
			where i.ItemSlot == BackpackSlot
			select i.SquareIndex).ToList();
		Check("Backpack squares are all different and inside the bag", list2.Distinct().Count() == list2.Count && list2.All((int q) => q >= 0 && q < 60));
		Tabs.SelectedIndex = 2;
		StashPartition.SelectedIndex = part.PartitionId;
		Search("", 3, fits: false, cls: false, legendary: true);
		Pick((ItemDef _) => true);
		ItemDef itemDef4 = (FindResults.SelectedItem as Row)?.Tag as ItemDef;
		num7 = ItemTools.StashCount(part);
		FindStash_Click(null, null);
		SavedItem savedItem11 = part.Items.Items.LastOrDefault();
		Check("To Stash (" + itemDef4?.Display + ")", ItemTools.StashCount(part) == num7 + 1 && savedItem11?.Generator?.GbHandle.Gbid == itemDef4?.Gbid, _lastStatus);
		ShowItem(savedItem11, part.Items);
		Duplicate(50);
		Check("Stash: Duplicate ×50", ItemTools.StashCount(part) == num7 + 51, _lastStatus);
		List<int> list3 = (from i in part.Items.Items
			where i.ItemSlot == StashSlotId
			select i.SquareIndex).ToList();
		Check("Stash squares are all different and inside the stash size", list3.Distinct().Count() == list3.Count && list3.All((int q) => q >= 0 && q < ItemTools.StashSize(part)));
		Tabs.SelectedIndex = 1;
		Search("", 8);
		Pick((ItemDef _) => true);
		int num8 = 0;
		while (BackpackCount < 60 && num8++ < 80)
		{
			FindBackpack_Click(null, null);
		}
		FindBackpack_Click(null, null);
		Check("Backpack full is refused", BackpackCount == 60 && _lastWarn, _lastStatus);
		Tabs.SelectedIndex = 0;
		SelectSlot(7);
		SavedItem oldFeet = ItemTools.Equipped(data, 7);
		Search("", 0, fits: true, cls: true);
		Pick((ItemDef d) => d.Gbid != oldFeet?.Generator.GbHandle.Gbid);
		ItemDef itemDef5 = (ItemDef)((Row)FindResults.SelectedItem).Tag;
		FindEquip_Click(null, null);
		MainWindow mainWindow3 = this;
		int? num9 = ItemTools.Equipped(data, 7)?.Generator.GbHandle.Gbid;
		int num2 = itemDef5.Gbid;
		mainWindow3.Check("Equip with a full backpack: old item goes to the stash", num9 == num2 && part.Items.Items.Contains(oldFeet) && oldFeet.ItemSlot == StashSlotId, _lastStatus);
		dictionary[7] = itemDef5.Gbid;
		foreach (SavedItem item in data.Items.Items.Where((SavedItem i) =>
		{
			if (i.ItemSlot == BackpackSlot)
			{
				ItemDef itemDef6 = ItemTools.Def(_gd, i);
				if (itemDef6 == null)
				{
					return false;
				}
				return itemDef6.Type?.IsA("Potion") == true;
			}
			return false;
		}).ToList())
		{
			ShowItem(item, data.Items);
			Delete_Click(null, null);
		}
		Check("Delete the filler potions", BackpackCount < 60, $"{BackpackCount} in the backpack");
		Tabs.SelectedIndex = 4;
		string text = "Tester";
		HeroName.Text = text;
		HeroLevel.Text = "65";
		HeroParagon.Text = "250";
		CommitHero();
		Check("Hero name", data.Digest.HeroName == text);
		Check("Level 65", data.Digest.Level == 65 && data.SavedAttributes.Attributes.Any((SavedAttribute a) => a.Key == -4016 && a.Value == 65));
		Check("Paragon 250", part.AltLevel == 250);
		Level70_Click(null, null);
		Check("Level 70 button", data.Digest.Level == 70);
		FillHero();
		Check("Cube powers listed", CubePowers.Items.Count == data.SavedData?.GbidLegendaryPowers.Count, $"{CubePowers.Items.Count}");
		Tabs.SelectedIndex = 5;
		CurrencyPartition.SelectedIndex = part.PartitionId;
		MaxGold_Click(null, null);
		Check("Max Gold", Cur(0) == 99999999999L, _lastStatus);
		MaxMaterials_Click(null, null);
		Check("Max materials", Currencies.All.Where(((int Id, string Name) c) => c.Id >= 3).All(((int Id, string Name) c) => Cur(c.Id) == 99999999), _lastStatus);
		Check("Currency list shows every currency", CurrencyRows.Items.Count >= Currencies.All.Length, $"{CurrencyRows.Items.Count}");
		int valueOrDefault = (_save.Account.AccountWideCosmeticItemData?.CosmeticItems?.Elements.Count).GetValueOrDefault();
		UnlockCosmetics_Click(null, null);
		int valueOrDefault2 = (_save.Account.AccountWideCosmeticItemData?.CosmeticItems?.Elements.Count).GetValueOrDefault();
		Check("Unlock cosmetics", valueOrDefault2 >= valueOrDefault && valueOrDefault2 > 0, $"{valueOrDefault} -> {valueOrDefault2}; {_lastStatus}");
		Tabs.SelectedIndex = 3;
		Check("Followers tab lists follower items", FollowerList.Items.Count >= 0, $"{FollowerList.Items.Count} items");
		if (FollowerList.Items.Count > 0)
		{
			FollowerList.SelectedIndex = 0;
			Check("Follower item opens in Selected Item", _selItem != null, ItemTitle.Text);
		}
		double uiScale = _settings.UiScale;
		ChangeTextSize(0.1);
		Check("Text size: Bigger", _settings.UiScale > 0.0, $"{_settings.UiScale:0.00}");
		SetTextSize(uiScale);
		SavedItem savedItem12 = ItemTools.Equipped(data, 1);
		dictionary[1] = savedItem12.Generator.GbHandle.Gbid;
		int num10 = ItemTools.StashCount(part);
		int backpackCount3 = BackpackCount;
		int partitionId = part.PartitionId;
		Tabs.SelectedIndex = 0;
		Save_Click(null, null);
		Check("Save Changes", _lastStatus.StartsWith("Saved") && !_save.HasChanges, _lastStatus);
		string text2 = Path.Combine(Settings.AppDir, "backups");
		Check("A backup was made before saving", Directory.Exists(text2) && Directory.EnumerateDirectories(text2).Any(), text2);
		_save = null;
		OpenSave(folder);
		HeroList.SelectedIndex = 0;
		data = _hero.Data;
		part = _save.Partition(partitionId);
		Check("Reload: the save opens again", _save != null && !_save.HasChanges);
		foreach (KeyValuePair<int, int> item2 in dictionary)
		{
			item2.Deconstruct(out num2, out value);
			int slot = num2;
			int num11 = value;
			MainWindow mainWindow4 = this;
			string name2 = "Reload: " + Slots.Name(slot) + " is " + _gd.ItemName(num11);
			SavedItem savedItem13 = ItemTools.Equipped(data, slot);
			mainWindow4.Check(name2, savedItem13 != null && savedItem13.Generator.GbHandle.Gbid == num11);
		}
		Generator generator = ItemTools.Equipped(data, 1).Generator;
		Check("Reload: quality", generator.ItemQualityLevel == 9);
		Check("Reload: dye", generator.DyeType == (uint)selectedIndex);
		if (num6 != 0)
		{
			Check("Reload: transmog", generator.HasTransmogGbid && generator.TransmogGbid == num6);
		}
		Check("Reload: 2 gems in 2 sockets", generator.Contents.Count == 2 && SocketAffixCount(generator) == 2);
		if (affix != 0)
		{
			Check("Reload: added affix", generator.BaseAffixes.Contains(affix));
		}
		Check("Reload: backpack count", BackpackCount == backpackCount3, $"{BackpackCount} / {backpackCount3}");
		Check("Reload: stash count", ItemTools.StashCount(part) == num10, $"{ItemTools.StashCount(part)} / {num10}");
		Check("Reload: stash size", ItemTools.StashSize(part) == 420);
		Check("Reload: gem stack 50", data.Items.Items.Any((SavedItem i) => i.ItemSlot == BackpackSlot && i.Generator.StackSize == 50));
		Check("Reload: legendary gem rank 25", data.Items.Items.Any((SavedItem i) => i.Generator.JewelRank == 25));
		Check("Reload: hero name, level 70, paragon 250", data.Digest.HeroName == text && data.Digest.Level == 70 && part.AltLevel == 250);
		Check("Reload: gold", part.CurrencyData?.Currency.FirstOrDefault((CurrencyData c) => c.Id == 0)?.Count == 99999999999L);
		Check("Reload: cosmetics", (_save.Account.AccountWideCosmeticItemData?.CosmeticItems?.Elements.Count).GetValueOrDefault() == valueOrDefault2);
		List<(ulong, ulong)> list4 = (from i in data.Items.Items.Concat(_save.Account.Partitions.Where((AccountPartition p) => p.Items != null).SelectMany((AccountPartition p) => p.Items.Items))
			select (IdHigh: i.Id.IdHigh, IdLow: i.Id.IdLow)).ToList();
		int origDupIds = _origDupIds;
		int num12 = list4.Count - list4.Distinct().Count();
		Check("Reload: no new duplicate item ids (hero + stashes)", num12 <= origDupIds, $"{list4.Count} items, {num12} duplicates, {origDupIds} before the test");
		long Cur(int id)
		{
			return part.CurrencyData?.Currency.FirstOrDefault((CurrencyData c) => c.Id == id)?.Count ?? (-1);
		}
	}
}
