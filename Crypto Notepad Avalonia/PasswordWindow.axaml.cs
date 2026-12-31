using Avalonia.Controls;
using Avalonia.Platform.Storage;
using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace Crypto_Notepad
{
    public partial class PasswordWindow : Window
    {
        private readonly bool confirm;
        private readonly bool keyFileRequired;

        // Needed only for the XAML loader
        public PasswordWindow() : this("", false, false, null)
        {
        }

        internal PasswordWindow(string fileName, bool confirm, bool keyFileRequired, string error)
        {
            InitializeComponent();
            this.confirm = confirm;
            this.keyFileRequired = keyFileRequired;
            FileNameText.Text = fileName;
            ConfirmBox.IsVisible = confirm;
            KeyFileButton.IsVisible = keyFileRequired;
            ShowError(error);
            PasswordBox.TextChanged += (sender, e) => UpdateOkButton();
            ConfirmBox.TextChanged += (sender, e) => UpdateOkButton();
            KeyFileButton.Click += async (sender, e) => await SelectKeyFile();
            OkButton.Click += (sender, e) => Accept();
            CancelButton.Click += (sender, e) => Close(false);
            Opened += (sender, e) => PasswordBox.Focus();
            UpdateOkButton();
        }

        internal string Password { get; private set; }

        internal KeyFile KeyFile { get; private set; }

        private void ShowError(string error)
        {
            ErrorText.Text = error;
            ErrorText.IsVisible = error != null;
        }

        private void UpdateOkButton()
        {
            OkButton.IsEnabled = !string.IsNullOrEmpty(PasswordBox.Text) && (!confirm || !string.IsNullOrEmpty(ConfirmBox.Text)) &&
                (!keyFileRequired || KeyFile != null);
        }

        private async Task SelectKeyFile()
        {
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { Title = "Select a key file" });
            string path = files.FirstOrDefault()?.TryGetLocalPath();
            if (path == null)
            {
                return;
            }
            try
            {
                KeyFile = new KeyFile(path);
                KeyFileButton.Content = Path.GetFileName(path);
                ShowError(null);
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
            UpdateOkButton();
        }

        private void Accept()
        {
            if (confirm && PasswordBox.Text != ConfirmBox.Text)
            {
                ShowError("The passwords are different");
                return;
            }
            Password = PasswordBox.Text;
            Close(true);
        }
    }
}
