using Avalonia;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Markup.Xaml;

namespace Crypto_Notepad
{
    public class App : Application
    {
        public override void Initialize()
        {
            AvaloniaXamlLoader.Load(this);
        }

        public override void OnFrameworkInitializationCompleted()
        {
            if (ApplicationLifetime is IClassicDesktopStyleApplicationLifetime desktop)
            {
                MainWindow window = new MainWindow();
                desktop.MainWindow = window;
                if (desktop.Args?.Length > 0)
                {
                    window.Opened += async (sender, e) => await window.OpenFile(desktop.Args[0]);
                }
            }
            base.OnFrameworkInitializationCompleted();
        }
    }
}
