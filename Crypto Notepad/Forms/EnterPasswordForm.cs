using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class EnterPasswordForm : PrivateForm
    {
        private readonly bool confirmPassword;
        private readonly bool keyFileRequired;
        private KeyFile keyFile;

        /// <param name="confirmPassword">The password is new</param>
        /// <param name="keyFileRequired">The file was encrypted with a key file</param>
        /// <param name="keyFile">Selected at first</param>
        internal EnterPasswordForm(bool confirmPassword = false, bool keyFileRequired = false, KeyFile keyFile = null)
        {
            PublicVar.okPressed = false;
            TypedPassword.KeyFile = null;
            InitializeComponent();
            KeyPreview = true;
            this.confirmPassword = confirmPassword;
            this.keyFileRequired = keyFileRequired;
            if (keyFileRequired)
            {
                keyFileTextBox.Hint = "Key file";
                clearKeyFileButton.Visible = false;
                keyFileTextBox.AddButtons(selectKeyFileButton);
                SetKeyFile(keyFile);
            }
            else
            {
                keyFileTextBox.AddButtons(selectKeyFileButton, clearKeyFileButton);
            }
            int rowHeight = confirmKeyTextBox.Top - keyTextBox.Top;
            if (confirmPassword)
            {
                keyTextBox.AddButtons(showKeyPictureBox, passwordGeneratorButton);
            }
            else
            {
                // There is nothing to generate for an existing file
                keyTextBox.AddButtons(showKeyPictureBox);
                passwordGeneratorButton.Visible = false;
                confirmKeyTextBox.Visible = false;
                keyFileTextBox.Top -= rowHeight;
                RemoveRow(rowHeight);
            }
            if (!confirmPassword && !keyFileRequired)
            {
                keyFileTextBox.Visible = false;
                selectKeyFileButton.Visible = false;
                clearKeyFileButton.Visible = false;
                RemoveRow(rowHeight);
            }
        }

        private void RemoveRow(int rowHeight)
        {
            mainPanel.Height -= rowHeight;
            statusLabel.Top -= rowHeight;
            okButton.Top -= rowHeight;
            ClientSize = new Size(ClientSize.Width, ClientSize.Height - rowHeight);
        }

        private void SetKeyFile(KeyFile newKeyFile)
        {
            keyFile = newKeyFile;
            keyFileTextBox.Text = keyFile == null ? "" : Path.GetFileName(keyFile.FilePath);
            enterKeyFormToolTip.SetToolTip(keyFileTextBox, keyFile?.FilePath);
            UpdateOkButton();
        }

        private void UpdateOkButton()
        {
            okButton.Enabled = keyTextBox.Text.Length > 0 && (!confirmPassword || confirmKeyTextBox.Text.Length > 0) && (!keyFileRequired || keyFile != null);
        }

        /*Form Events*/
        private void EnterPasswordForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (main != null && !main.Visible && !main.OpeningLastFile)
            {
                main.ExitWithoutSaving();
            }
            keyTextBox.Focus();
        }

        private void EnterPasswordForm_Load(object sender, EventArgs e)
        {
            fileNameLabel.Text = PublicVar.openFileName;
            AlignButtons();
            Properties.Settings settings = Properties.Settings.Default;
            TopMost = settings.alwaysOnTop;
            MainForm main = Owner as MainForm;
            if (main.Visible)
            {
                CenterToParent();
            }
            else
            {
                CenterToScreen();
            }
        }

        private void EnterPasswordForm_Shown(object sender, EventArgs e)
        {
            fileNameLabel.Text = PublicVar.openFileName;
            UpdatePasswordHint();
        }

        protected override void OnActivated(EventArgs e)
        {
            base.OnActivated(e);
            UpdatePasswordHint();
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (e.KeyCode == Keys.Capital)
            {
                UpdatePasswordHint();
            }
        }

        private void UpdatePasswordHint()
        {
            bool capsLock = Control.IsKeyLocked(Keys.CapsLock);
            if (confirmPassword && keyTextBox.Text.Length > 0)
            {
                string strength = PasswordStrength.Describe(keyTextBox.Text, out Color color);
                statusLabel.ForeColor = WindowTheme.GetReadable(capsLock ? Color.DarkOrange : color);
                statusLabel.Text = (capsLock ? "Caps Lock is on • " : "") + "Strength: " + strength;
            }
            else if (capsLock)
            {
                statusLabel.ForeColor = WindowTheme.GetReadable(Color.DarkOrange);
                statusLabel.Text = "Caps Lock is on";
            }
            else
            {
                statusLabel.Text = "";
            }
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }
        /*Form Events*/


        /*Enter key area*/
        private void KeyTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdatePasswordHint();
            UpdateOkButton();
            if (keyTextBox.Text.Length == 0)
            {
                ShowSavePasswordPanel(false);
            }
        }

        private void KeyTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter & okButton.Enabled)
            {
                OkButton_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Enter & confirmPassword & keyTextBox.Text.Length > 0)
            {
                confirmKeyTextBox.Focus();
            }
            else if (e.KeyCode == Keys.Enter & keyFileRequired & keyTextBox.Text.Length > 0)
            {
                SelectKeyFileButton_Click(sender, e);
            }
        }

        internal override void ApplyTheme()
        {
            base.ApplyTheme();
            UpdateIcons();
        }

        protected override void OnScaled()
        {
            base.OnScaled();
            UpdateIcons();
            AlignButtons();
        }

        // Scaling rounds every position on its own, so the right edges can differ by some pixels
        private void AlignButtons()
        {
            okButton.Left = keyTextBox.Right - okButton.Width;
            copyPasswordButton.Left = keyTextBox.Right - copyPasswordButton.Width;
        }

        private void UpdateIcons()
        {
            Icons.Show(lockPictureBox, AppIcon.LargeKey, lockPictureBox.BackColor, WindowTheme.ForeColor, Icons.LargeSize);
            Icons.Show(showKeyPictureBox, keyTextBox.UseSystemPasswordChar ? AppIcon.EyeOff : AppIcon.Eye);
            Icons.Show(passwordGeneratorButton, AppIcon.PasswordGenerator);
            Icons.Show(selectKeyFileButton, AppIcon.Open);
        }

        private void ShowKeyPictureBox_Click(object sender, EventArgs e)
        {
            keyTextBox.UseSystemPasswordChar = confirmKeyTextBox.UseSystemPasswordChar = !keyTextBox.UseSystemPasswordChar;
            UpdateIcons();
        }
        /*Enter key area*/


        /*Buttons*/
        private void OkButton_Click(object sender, EventArgs e)
        {
            if (confirmPassword && keyTextBox.Text != confirmKeyTextBox.Text)
            {
                SystemSounds.Hand.Play();
                confirmKeyTextBox.Text = "";
                confirmKeyTextBox.Focus();
                statusLabel.ForeColor = WindowTheme.GetReadable(Color.Red);
                statusLabel.Text = "Passwords do not match";
                return;
            }
            TypedPassword.Value = keyTextBox.Text;
            TypedPassword.KeyFile = keyFile;
            keyTextBox.Focus();
            PublicVar.okPressed = true;
            Hide();           
        }

        private void SelectKeyFileButton_Click(object sender, EventArgs e)
        {
            KeyFile selected = KeyFile.Select(this, confirmPassword);
            if (selected != null)
            {
                SetKeyFile(selected);
            }
            keyTextBox.Focus();
        }

        private void ClearKeyFileButton_Click(object sender, EventArgs e)
        {
            SetKeyFile(null);
            keyTextBox.Focus();
        }

        private void PasswordGeneratorButton_Click(object sender, EventArgs e)
        {
            string password = PasswordGeneratorFrom.ChoosePassword(this);
            if (password == null)
            {
                return;
            }
            keyTextBox.Text = password;
            confirmKeyTextBox.Text = password;
            if (keyTextBox.UseSystemPasswordChar)
            {
                ShowKeyPictureBox_Click(sender, e);
            }
            ShowSavePasswordPanel(true);
            okButton.Focus(); // typing must not replace the password
        }

        private void ShowSavePasswordPanel(bool show)
        {
            if (savePasswordPanel.Visible != show)
            {
                savePasswordPanel.Visible = show;
                ClientSize = new Size(ClientSize.Width, ClientSize.Height + (show ? savePasswordPanel.Height : -savePasswordPanel.Height));
            }
        }

        private void CopyPasswordButton_Click(object sender, EventArgs e)
        {
            if (!ClipboardHelper.TrySetText(keyTextBox.Text))
            {
                ClipboardHelper.ShowBusyMessage(this);
                return;
            }
            MainForm.StartClipboardTimer();
            enterKeyFormToolTip.Show("Copied", copyPasswordButton, 0, -copyPasswordButton.Height, 1000);
        }
        /*Buttons*/


    }
}
