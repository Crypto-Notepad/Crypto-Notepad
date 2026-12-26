using System;
using System.Drawing;
using System.Linq;
using System.Media;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Works like the standard message box: the same sounds and keys, Ctrl+C copies the text
    /// </summary>
    public partial class MessageForm : ScaledForm
    {
        readonly MessageBoxIcon icon;
        readonly MessageBoxDefaultButton defaultButton;

        public MessageForm(string text, string caption, MessageBoxButtons buttons, MessageBoxIcon icon, MessageBoxDefaultButton defaultButton)
        {
            InitializeComponent();
            this.icon = icon;
            this.defaultButton = defaultButton;
            Text = caption;
            messageLabel.Text = text;
            iconPictureBox.Image = new Icon(GetIcon(), 32, 32).ToBitmap();
            DialogResult[] results = GetResults(buttons);
            foreach (DialogResult result in results)
            {
                buttonsPanel.Controls.Add(new Button { Text = (result == DialogResult.OK ? "" : "&") + result, Name = result.ToString().ToLower() + "Button", DialogResult = result });
            }
            Button[] items = buttonsPanel.Controls.OfType<Button>().ToArray();
            if (results.Length == 1)
            {
                CancelButton = items[0];
            }
            else
            {
                CancelButton = items.FirstOrDefault(button => button.DialogResult == DialogResult.Cancel);
            }
            ControlBox = CancelButton != null;
        }

        private static DialogResult[] GetResults(MessageBoxButtons buttons)
        {
            switch (buttons)
            {
                case MessageBoxButtons.OKCancel: return new[] { DialogResult.OK, DialogResult.Cancel };
                case MessageBoxButtons.YesNo: return new[] { DialogResult.Yes, DialogResult.No };
                case MessageBoxButtons.YesNoCancel: return new[] { DialogResult.Yes, DialogResult.No, DialogResult.Cancel };
                case MessageBoxButtons.RetryCancel: return new[] { DialogResult.Retry, DialogResult.Cancel };
                case MessageBoxButtons.OK: return new[] { DialogResult.OK };
                default: throw new NotSupportedException();
            }
        }

        private Icon GetIcon()
        {
            return icon == MessageBoxIcon.Error ? SystemIcons.Error : icon == MessageBoxIcon.Warning ? SystemIcons.Warning
                : icon == MessageBoxIcon.Question ? SystemIcons.Question : SystemIcons.Information;
        }

        // The buttons are added later than the other controls, so they are not scaled automatically
        private void MessageForm_Load(object sender, EventArgs e)
        {
            foreach (Button button in buttonsPanel.Controls)
            {
                button.Size = HighDpi.Scale(new Size(80, 25), HighDpi.StandardDpi, DeviceDpi);
                button.Margin = new Padding(HighDpi.Scale(6, HighDpi.StandardDpi, DeviceDpi), 0, 0, 0);
            }
            CenterToParent();
        }

        private void MessageForm_Shown(object sender, EventArgs e)
        {
            int index = defaultButton == MessageBoxDefaultButton.Button3 ? 2 : defaultButton == MessageBoxDefaultButton.Button2 ? 1 : 0;
            buttonsPanel.Controls[index].Focus();
            SystemSound sound = icon == MessageBoxIcon.Error ? SystemSounds.Hand : icon == MessageBoxIcon.Warning ? SystemSounds.Exclamation
                : icon == MessageBoxIcon.Question ? SystemSounds.Question : SystemSounds.Asterisk;
            sound.Play();
        }

        private void MessageForm_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyData == (Keys.Control | Keys.C))
            {
                ClipboardHelper.TrySetText(messageLabel.Text);
                e.Handled = true;
            }
        }
    }
}
