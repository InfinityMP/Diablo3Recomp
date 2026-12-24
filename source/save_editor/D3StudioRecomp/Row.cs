using System;
using System.Windows;
using System.Windows.Media;
using D3.Items;

namespace D3Studio;

public sealed class Row
{
	private ImageSource _icon;

	private bool _iconDone;

	public string Title { get; set; }

	public string Sub { get; set; }

	public Brush Brush { get; set; }

	public object Tag { get; set; }

	public ItemList List { get; set; }

	public Func<ImageSource> IconFactory { get; set; }

	public ImageSource Icon
	{
		get
		{
			if (!_iconDone)
			{
				_iconDone = true;
				try
				{
					_icon = IconFactory?.Invoke();
				}
				catch
				{
				}
			}
			return _icon;
		}
	}

	public Visibility IconVisibility
	{
		get
		{
			if (IconFactory != null)
			{
				return Visibility.Visible;
			}
			return Visibility.Collapsed;
		}
	}

	public override string ToString()
	{
		return Title;
	}
}
