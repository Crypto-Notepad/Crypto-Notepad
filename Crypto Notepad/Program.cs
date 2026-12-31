using Crypto_Notepad.Properties;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    static class Program
    {
        private static readonly IntPtr HWND_BROADCAST = (IntPtr)0xFFFF;
        internal static readonly int WM_SHOWME = RegisterWindowMessage("Crypto_Notepad_ShowMe");

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool AllowSetForegroundWindow(int dwProcessId);

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        static extern int RegisterWindowMessage(string message);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        static extern bool PostMessage(IntPtr hWnd, int msg, IntPtr wParam, IntPtr lParam);
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            HighDpi.Enable();
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Methods.WarnIfDotNetOutdated();
            Settings settings = Settings.Default;
            Theme.Upgrade(settings);
            Icons.Upgrade(settings);
            WindowTheme.Load(settings);
            using (Mutex mutex = new Mutex(true, PublicVar.appName, out bool createdNew))
            {
                if (!settings.singleInstance)
                {
                    createdNew = true;
                }
                if (createdNew)
                {
                    Application.Run(new MainForm());
                }
                else
                {
                    DialogResult dialogResult = MessageBox.Show(
                    PublicVar.appName + " is already running.\nDo you still want to open a new copy of the app?", 
                    PublicVar.appName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, 
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.DefaultDesktopOnly);
                    if (dialogResult == DialogResult.Yes)
                    {
                        Application.Run(new MainForm());
                    }
                    if (dialogResult == DialogResult.No)
                    {
                        Process current = Process.GetCurrentProcess();
                        foreach (Process process in Process.GetProcessesByName(current.ProcessName))
                        {
                            if (process.Id != current.Id)
                            {
                                AllowSetForegroundWindow(process.Id);
                                if (process.MainWindowHandle != IntPtr.Zero)
                                {
                                    SetForegroundWindow(process.MainWindowHandle);
                                }
                                break;
                            }
                        }
                        if (WM_SHOWME != 0)
                        {
                            PostMessage(HWND_BROADCAST, WM_SHOWME, IntPtr.Zero, IntPtr.Zero);
                        }
                    }
                }
            }
            // Only now, otherwise the new version would say that the app is already running
            if (AppUpdate.RestartNeeded)
            {
                Process.Start(Application.ExecutablePath);
            }
        }
    }

    static class PublicVar
    {
        public static EncryptedString password = new EncryptedString();
        public static KeyFile keyFile; // null if the current file doesn't need it
        public static bool passwordChanged = false;
        public static bool okPressed = false;
        public static bool messageBoxCenterParent = false;       
        public const string appName = "Crypto Notepad";
        public const string webAddress = "https://crypto-notepad.github.io/web/";
        public static string openFileName;
        public static bool metadataCorrupt = false;

        public static void SetPassword(string newPassword, KeyFile newKeyFile)
        {
            password.Set(newPassword);
            keyFile = newKeyFile;
            if (newKeyFile != null && Properties.Settings.Default.rememberKeyFile)
            {
                Properties.Settings.Default.keyFilePath = newKeyFile.FilePath;
            }
        }
    }

    static class TypedPassword
    {
        public static string Value { get; set; }
        public static KeyFile KeyFile { get; set; }
    } 

}
