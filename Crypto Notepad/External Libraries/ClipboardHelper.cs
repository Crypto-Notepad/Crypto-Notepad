using System;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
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

        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool EmptyClipboard();

        [DllImport("user32.dll")]
        private static extern IntPtr SetClipboardData(int format, IntPtr memory);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GlobalAlloc(uint flags, UIntPtr size);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GlobalLock(IntPtr memory);

        [DllImport("kernel32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool GlobalUnlock(IntPtr memory);

        [DllImport("kernel32.dll")]
        private static extern IntPtr GlobalFree(IntPtr memory);

        private static readonly NativeWindow clipboardOwner = new NativeWindow();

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

        /// <summary>
        /// The text is not added to the clipboard history of Windows and is not synchronized with other devices
        /// </summary>
        public static bool TrySetText(string text, string rtf = null)
        {
            if (string.IsNullOrEmpty(text))
            {
                return TryClear();
            }
            // The Clipboard class puts the data in two steps. The clipboard history asks for the text between them,
            // and both programs wait for each other
            if (clipboardOwner.Handle == IntPtr.Zero)
            {
                clipboardOwner.CreateHandle(new CreateParams());
            }
            for (int attempt = 0; !OpenClipboard(clipboardOwner.Handle); attempt++)
            {
                if (attempt == 10)
                {
                    return false;
                }
                Thread.Sleep(100);
            }
            try
            {
                byte[] no = new byte[sizeof(int)];
                // https://learn.microsoft.com/windows/win32/dataxchg/clipboard-formats#cloud-clipboard-and-clipboard-history-formats
                return EmptyClipboard()
                    && SetData("ExcludeClipboardContentFromMonitorProcessing", no)
                    && SetData("CanIncludeInClipboardHistory", no)
                    && SetData("CanUploadToCloudClipboard", no)
                    && (string.IsNullOrEmpty(rtf) || SetData(DataFormats.Rtf, Encoding.Default.GetBytes(rtf + "\0")))
                    && SetData(DataFormats.UnicodeText, Encoding.Unicode.GetBytes(text + "\0"));
            }
            finally
            {
                CloseClipboard();
            }
        }

        private static bool SetData(string format, byte[] data)
        {
            const uint GMEM_MOVEABLE = 2;
            IntPtr memory = GlobalAlloc(GMEM_MOVEABLE, (UIntPtr)(uint)data.Length);
            if (memory == IntPtr.Zero)
            {
                return false;
            }
            Marshal.Copy(data, 0, GlobalLock(memory), data.Length);
            GlobalUnlock(memory);
            if (SetClipboardData(DataFormats.GetFormat(format).Id, memory) == IntPtr.Zero)
            {
                GlobalFree(memory); // otherwise the memory belongs to the system
                return false;
            }
            return true;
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
