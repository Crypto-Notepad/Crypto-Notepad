using Crypto_Notepad.Properties;
using System;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Asks for the name of a theme
    /// </summary>
    public partial class ThemeNameForm : ScaledForm
    {
        readonly string oldName;

        private ThemeNameForm(string title, string name, string oldName)
        {
            InitializeComponent();
            this.oldName = oldName;
            Text = title;
            nameTextBox.MaxLength = Theme.MaxNameLength;
            nameTextBox.Text = name;
        }

        /// <summary>
        /// Returns null if the user has canceled it
        /// </summary>
        public static string GetName(Form owner, string title, string name, string oldName)
        {
            using (ThemeNameForm form = new ThemeNameForm(title, name, oldName))
            {
                return form.ShowDialog(owner) == DialogResult.OK ? form.nameTextBox.Text.Trim() : null;
            }
        }

        private void NameTextBox_TextChanged(object sender, EventArgs e)
        {
            string error = Theme.GetNameError(Settings.Default, nameTextBox.Text.Trim(), oldName);
            okButton.Enabled = error == null;
            errorLabel.Text = error;
        }
    }
}
