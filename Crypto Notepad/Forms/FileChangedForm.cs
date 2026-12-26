using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Asks what to do if the file was changed by another program. Yes: replace the file, No: save the text to another file
    /// </summary>
    public partial class FileChangedForm : ScaledForm
    {
        public FileChangedForm(string fileName, bool deleted)
        {
            InitializeComponent();
            Text = PublicVar.appName;
            iconPictureBox.Image = new Icon(SystemIcons.Warning, 32, 32).ToBitmap();
            messageLabel.Text = deleted
                ? "\"" + fileName + "\" was deleted or moved by another program.\n\nCreate it again, or save the text to another file?"
                : "\"" + fileName + "\" was changed by another program after it had been opened.\n\n" +
                    "Replace it and lose these changes, or save the text to another file?";
            replaceButton.Text = deleted ? "Create" : "Replace";
        }
    }
}
