using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// The standard message box can't be dark, so another window is shown if the theme changes the colors of windows
    /// </summary>
    static class MsgBox
    {
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            return Show(null, text, caption, buttons, icon, defaultButton);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            if (!WindowTheme.IsActive)
            {
                return MessageBox.Show(owner, text, caption, buttons, icon, defaultButton);
            }
            using (MessageForm form = new MessageForm(text, caption, buttons, icon, defaultButton))
            {
                return form.ShowDialog(owner);
            }
        }
    }
}
