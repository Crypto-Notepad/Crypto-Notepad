using Avalonia;
using System;

namespace Crypto_Notepad
{
    static class Program
    {
        [STAThread]
        public static void Main(string[] args)
        {
            BuildAvaloniaApp().StartWithClassicDesktopLifetime(args);
        }

        public static AppBuilder BuildAvaloniaApp()
        {
            return AppBuilder.Configure<App>().UsePlatformDetect().WithInterFont();
        }
    }

    static class PublicVar
    {
        public const string appName = "Crypto Notepad";
        public static bool metadataCorrupt = false;
    }
}
