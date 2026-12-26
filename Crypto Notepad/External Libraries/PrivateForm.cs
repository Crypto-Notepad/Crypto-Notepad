using Crypto_Notepad.Properties;
using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A window that shows text or passwords. It's not visible in screenshots and recordings if this is turned on in the settings
    /// </summary>
    public class PrivateForm : ScaledForm
    {
        [DllImport("user32.dll")]
        [return: MarshalAs(UnmanagedType.Bool)]
        private static extern bool SetWindowDisplayAffinity(IntPtr window, uint affinity);

        private const uint WDA_NONE = 0;
        private const uint WDA_MONITOR = 1; // the window is black
        private const uint WDA_EXCLUDEFROMCAPTURE = 0x11; // the window is not visible at all, needs Windows 10 version 2004

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (Settings.Default.hideFromScreenshots)
            {
                UpdateVisibility();
            }
        }

        private bool UpdateVisibility()
        {
            if (!Settings.Default.hideFromScreenshots)
            {
                return SetWindowDisplayAffinity(Handle, WDA_NONE);
            }
            return SetWindowDisplayAffinity(Handle, WDA_EXCLUDEFROMCAPTURE) || SetWindowDisplayAffinity(Handle, WDA_MONITOR);
        }

        /// <summary>
        /// Applies the setting to the open windows. Returns false if the system doesn't allow it
        /// </summary>
        public static bool UpdateOpenForms()
        {
            return Application.OpenForms.OfType<PrivateForm>().Where(form => form.IsHandleCreated).ToList().All(form => form.UpdateVisibility());
        }
    }
}
