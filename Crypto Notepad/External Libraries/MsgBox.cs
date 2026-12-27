using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Messages in the style of the other windows. The standard message box can't be dark and its buttons are in the language of Windows
    /// </summary>
    static class MsgBox
    {
        public static DialogResult Show(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            return Show(null, text, caption, buttons, icon, defaultButton);
        }

        public static DialogResult Show(IWin32Window owner, string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton = MessageBoxDefaultButton.Button1)
        {
            if (SystemInformation.HighContrast)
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
