using System;
using System.Windows;
using System.Windows.Controls;
using D3Core;

namespace D3Studio;

public sealed class LivePreview
{
	public bool Running { get; private set; }

	public void Start(Window owner, string exe, string dataRoot, Border host, FrameworkElement placeholder, SaveSet save, HeroFile hero, Action<string, bool> status)
	{
		status("The live preview needs a newer recomp build; the static view is shown for now.", arg2: true);
	}

	public void Stop()
	{
		Running = false;
	}

	public void HeroChanged(Window owner, SaveSet save, HeroFile hero)
	{
	}

	public void GearChanged(SaveSet save, HeroFile hero)
	{
	}
}
