using System.Windows;
using IconMaker.Core;

namespace IconMaker;

public partial class App : Application
{
    private Mutex? _mutex;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        var languages = new LanguageStore();
        UiStrings text = UiStrings.For(languages.Load());
        _mutex = new Mutex(true, @"Local\IconMaker.SingleInstance", out bool created);
        if (!created)
        {
            MessageBox.Show(
                text.AlreadyRunning,
                text.AppTitle,
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            Shutdown();
            return;
        }

        var window = new MainWindow(new MainViewModel(languages));
        MainWindow = window;
        window.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_mutex is not null)
        {
            try
            {
                _mutex.ReleaseMutex();
            }
            catch (ApplicationException)
            {
            }

            _mutex.Dispose();
        }

        base.OnExit(e);
    }
}
