using System.Windows;
using System.Windows.Threading;

namespace D3Studio;

public partial class App : Application
{
	protected override void OnStartup(StartupEventArgs e)
	{
		DispatcherUnhandledException += OnError;
		base.OnStartup(e);
	}

	private void OnError(object sender, DispatcherUnhandledExceptionEventArgs e)
	{
		MessageBox.Show(e.Exception.Message + "\n\n" + e.Exception.StackTrace, "D3 Studio Recomp", MessageBoxButton.OK, MessageBoxImage.Hand);
		e.Handled = true;
	}
}
