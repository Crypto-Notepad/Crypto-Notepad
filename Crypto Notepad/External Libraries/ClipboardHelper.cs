using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Only one program can use the clipboard at a time, and the Clipboard class throws an exception if another one keeps it busy
    /// </summary>
    static class ClipboardHelper
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool OpenClipboard(IntPtr newOwner);

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool CloseClipboard();

        /// <summary>
        /// Doesn't wait, unlike the other methods, which try again for a second. For timers, so they don't freeze the window.
        /// The owner is needed, because without a window the clipboard could be taken away from another program that opened it without one
        /// </summary>
        public static bool IsBusy(IWin32Window owner)
        {
            if (!OpenClipboard(owner.Handle))
            {
                return true;
            }
            CloseClipboard();
            return false;
        }

        public static bool TryGetText(out string text)
        {
            text = "";
            try
            {
                text = Clipboard.GetText();
                return true;
            }
            catch (ExternalException)
            {
                return false;
            }
        }

        public static bool TrySetText(string text)
        {
            if (string.IsNullOrEmpty(text))
            {
                return TryClear();
            }
            try
            {
                Clipboard.SetText(text);
                return true;
            }
            catch (ExternalException)
            {
                return false;
            }
        }

        public static bool TryClear()
        {
            try
            {
                Clipboard.Clear();
                return true;
            }
            catch (ExternalException)
            {
                return false;
            }
        }

        public static void ShowBusyMessage(IWin32Window owner)
        {
            MessageBox.Show(owner, "The clipboard is being used by another program. Try again.", PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
