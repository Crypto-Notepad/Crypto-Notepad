using System;
using System.Drawing;
using System.IO;
using System.Media;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class ChangePasswordForm : PrivateForm
    {
        internal override AppIcon? TitleIcon => AppIcon.Key;

        private KeyFile keyFile;
        private bool transientStatusActive;
        private int transientStatusVersion;

        public ChangePasswordForm()
        {
            InitializeComponent();
            KeyPreview = true;
            oldKeyTextBox.AddButtons(showOldKeyPictureBox);
            newKeyTextBox.AddButtons(showNewKeyPictureBox, passwordGeneratorButton);
            keyFileTextBox.AddButtons(selectKeyFileButton, clearKeyFileButton);
            statusLabel.Text = "";
            SetKeyFile(PublicVar.keyFile);
            UpdatePasswordHint();
        }

        #region Methods
        private void SetKeyFile(KeyFile newKeyFile)
        {
            keyFile = newKeyFile;
            keyFileTextBox.Text = keyFile == null ? "" : Path.GetFileName(keyFile.FilePath);
            changeKeyFormToolTip.SetToolTip(keyFileTextBox, keyFile?.FilePath);
            UpdateAcceptButton();
        }

        // The new password can be left empty to change only the key file
        private void UpdateAcceptButton()
        {
            bool newPassword = newKeyTextBox.Text.Length > 0 && confirmKeyTextBox.Text.Length > 0;
            bool onlyKeyFile = newKeyTextBox.Text.Length == 0 && confirmKeyTextBox.Text.Length == 0 && keyFile != PublicVar.keyFile;
            acceptButton.Enabled = oldKeyTextBox.Text.Length > 0 && (newPassword || onlyKeyFile);
        }

        private void UpdatePasswordHint()
        {
            if (transientStatusActive)
            {
                return;
            }
            bool capsLock = Control.IsKeyLocked(Keys.CapsLock);
            if (newKeyTextBox.Text.Length > 0)
            {
                string strength = PasswordStrength.Describe(newKeyTextBox.Text, out Color color);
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

        private async void ChangePasswordStatus(string message, Color color, bool clearPasswords = true, bool keepNewPassword = false)
        {
            int version = ++transientStatusVersion;
            transientStatusActive = true;
            statusLabel.ForeColor = WindowTheme.GetReadable(color);
            statusLabel.Text = message;
            if (clearPasswords)
            {
                oldKeyTextBox.Text = "";
            }
            if (clearPasswords && !keepNewPassword)
            {
                newKeyTextBox.Text = "";
            }
            if (!keepNewPassword)
            {
                confirmKeyTextBox.Text = "";
            }
            await Task.Delay(2500);
            if (version != transientStatusVersion)
            {
                return;
            }
            transientStatusActive = false;
            if (!IsDisposed)
            {
                UpdatePasswordHint();
            }
        }
        #endregion


        #region Event Handlers
        private void AcceptButton_Click(object sender, EventArgs e)
        {
            oldKeyTextBox.Focus();
            if (oldKeyTextBox.Text != PublicVar.password.Get())
            {
                SystemSounds.Hand.Play();
                // The generated password can already be saved somewhere
                ChangePasswordStatus("Invalid old password", Color.Red, true, savePasswordPanel.Visible);
            }
            else if (newKeyTextBox.Text != confirmKeyTextBox.Text)
            {
                SystemSounds.Hand.Play();
                ChangePasswordStatus("Passwords do not match", Color.Red, false);
                confirmKeyTextBox.Focus();
            }
            else if (keyFile == PublicVar.keyFile && oldKeyTextBox.Text == newKeyTextBox.Text)
            {
                SystemSounds.Hand.Play();
                ChangePasswordStatus("New password is the same as old", Color.Red);
            }
            else
            {
                bool newPassword = newKeyTextBox.Text.Length > 0 && newKeyTextBox.Text != oldKeyTextBox.Text;
                PublicVar.SetPassword(newPassword ? newKeyTextBox.Text : oldKeyTextBox.Text, keyFile);
                PublicVar.passwordChanged = true;
                ChangePasswordStatus(newPassword ? "Password changed. Save the file to apply." : "Key file changed. Save the file to apply.", Color.Green);
            }
        }

        private void SelectKeyFileButton_Click(object sender, EventArgs e)
        {
            KeyFile selected = KeyFile.Select(this, true);
            if (selected != null)
            {
                SetKeyFile(selected);
            }
        }

        private void ClearKeyFileButton_Click(object sender, EventArgs e)
        {
            SetKeyFile(null);
        }

        private void PasswordGeneratorButton_Click(object sender, EventArgs e)
        {
            string password = PasswordGeneratorFrom.ChoosePassword(this);
            if (password == null)
            {
                return;
            }
            newKeyTextBox.Text = password;
            confirmKeyTextBox.Text = password;
            if (newKeyTextBox.UseSystemPasswordChar)
            {
                ShowNewKeyPictureBox_Click(sender, e);
            }
            ShowSavePasswordPanel(true);
            oldKeyTextBox.Focus(); // typing must not replace the new password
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
            if (!ClipboardHelper.TrySetText(newKeyTextBox.Text))
            {
                ClipboardHelper.ShowBusyMessage(this);
                return;
            }
            MainForm.StartClipboardTimer();
            changeKeyFormToolTip.Show("Copied", copyPasswordButton, 0, -copyPasswordButton.Height, 1000);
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

        internal override void ApplyTheme()
        {
            base.ApplyTheme();
            UpdateIcons();
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            AlignButtons();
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

        protected override void OnScaled()
        {
            base.OnScaled();
            UpdateIcons();
            AlignButtons();
        }

        // Scaling rounds every position on its own, so the right edges can differ by some pixels
        private void AlignButtons()
        {
            acceptButton.Left = newKeyTextBox.Right - acceptButton.Width;
            copyPasswordButton.Left = newKeyTextBox.Right - copyPasswordButton.Width;
        }

        private void UpdateIcons()
        {
            Icons.Show(lockPictureBox, AppIcon.LargeKeys, lockPictureBox.BackColor, WindowTheme.ForeColor, Icons.LargeSize);
            Icons.Show(showOldKeyPictureBox, oldKeyTextBox.UseSystemPasswordChar ? AppIcon.EyeOff : AppIcon.Eye);
            Icons.Show(showNewKeyPictureBox, newKeyTextBox.UseSystemPasswordChar ? AppIcon.EyeOff : AppIcon.Eye);
            Icons.Show(passwordGeneratorButton, AppIcon.PasswordGenerator);
            Icons.Show(selectKeyFileButton, AppIcon.Open);
        }

        private void ShowOldKeyPictureBox_Click(object sender, EventArgs e)
        {
            oldKeyTextBox.UseSystemPasswordChar = !oldKeyTextBox.UseSystemPasswordChar;
            UpdateIcons();
        }

        private void ShowNewKeyPictureBox_Click(object sender, EventArgs e)
        {
            newKeyTextBox.UseSystemPasswordChar = confirmKeyTextBox.UseSystemPasswordChar = !newKeyTextBox.UseSystemPasswordChar;
            UpdateIcons();
        }

        private void OldKeyTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateAcceptButton();
        }

        private void NewKeyTextBox_TextChanged(object sender, EventArgs e)
        {
            UpdateAcceptButton();
            UpdatePasswordHint();
            if (newKeyTextBox.Text.Length == 0)
            {
                ShowSavePasswordPanel(false);
            }
        }

        private void NewKeyTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter & acceptButton.Enabled)
            {
                AcceptButton_Click(sender, e);
            }
            else if (e.KeyCode == Keys.Enter & newKeyTextBox.Text.Length > 0)
            {
                confirmKeyTextBox.Focus();
            }
        }

        private void OldKeyTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter & acceptButton.Enabled)
            {
                AcceptButton_Click(sender, e);
            }
        }
        #endregion


    }
}
