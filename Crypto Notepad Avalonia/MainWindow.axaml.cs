using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Platform.Storage;
using Avalonia.Threading;
using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace Crypto_Notepad
{
    public partial class MainWindow : Window
    {
        private static readonly FilePickerFileType encryptedFiles = new FilePickerFileType("Crypto Notepad files") { Patterns = new[] { "*.cnp" } };

        private string filePath;
        private PasswordInMemory password;
        private KeyFile keyFile;
        private FileSnapshot snapshot;
        private bool busy;
        private bool closing;

        public MainWindow()
        {
            InitializeComponent();
            Editor.Options.EnableHyperlinks = false;
            Editor.Options.EnableEmailHyperlinks = false;
            CreateMenu();
            Editor.TextChanged += (sender, e) => UpdateStatus();
            Editor.TextArea.Caret.PositionChanged += (sender, e) => UpdateStatus();
            AES.ConfirmMissingMetadata = () => Dispatcher.UIThread.InvokeAsync(() => MessageWindow.Ask(this,
                "Unable to parse file metadata.\nAttempt to open anyway?", "Open", "Cancel")).GetAwaiter().GetResult() == "Open";
            Opened += (sender, e) => Editor.TextArea.Focus();
            SetFile(null, null, null, null, "");
        }

        private void CreateMenu()
        {
            KeyModifiers command = OperatingSystem.IsMacOS() ? KeyModifiers.Meta : KeyModifiers.Control;
            NativeMenu file = new NativeMenu();
            void Add(string header, Key key, KeyModifiers modifiers, Func<Task> action)
            {
                KeyGesture gesture = new KeyGesture(key, modifiers);
                NativeMenuItem item = new NativeMenuItem(header) { Gesture = gesture };
                item.Click += async (sender, e) => await Run(action);
                file.Add(item);
                // Only macOS runs the commands of the menu by their keys, a menu in the window just shows the keys
                if (!OperatingSystem.IsMacOS())
                {
                    KeyDown += async (sender, e) =>
                    {
                        if (gesture.Matches(e))
                        {
                            e.Handled = true;
                            await Run(action);
                        }
                    };
                }
            }
            Add("New", Key.N, command, NewFile);
            Add("Open…", Key.O, command, SelectAndOpenFile);
            Add("Save", Key.S, command, Save);
            Add("Save As…", Key.S, command | KeyModifiers.Shift, SaveAs);
            NativeMenu menu = new NativeMenu();
            menu.Add(new NativeMenuItem("File") { Menu = file });
            NativeMenu.SetMenu(this, menu);
        }

        // The menu of macOS works also while a dialog is open
        private async Task Run(Func<Task> action)
        {
            if (busy)
            {
                return;
            }
            busy = true;
            try
            {
                await action();
            }
            catch (Exception ex)
            {
                await MessageWindow.Ask(this, ex.Message, "OK");
            }
            finally
            {
                busy = false;
                Editor.TextArea.Focus();
            }
        }

        // The same line ends as in the files of the other versions, in every system
        private static string NormalizeLineEnds(string text)
        {
            return text.Replace("\r\n", "\n").Replace('\r', '\n');
        }

        private void SetFile(string path, PasswordInMemory newPassword, KeyFile newKeyFile, FileSnapshot newSnapshot, string text)
        {
            filePath = path;
            password = newPassword;
            keyFile = newKeyFile;
            snapshot = newSnapshot;
            if (text != null)
            {
                Editor.Text = NormalizeLineEnds(text);
                Editor.Document.UndoStack.ClearAll();
                Editor.CaretOffset = 0;
            }
            Editor.IsModified = false;
            UpdateStatus();
        }

        private void UpdateStatus()
        {
            string name = filePath == null ? "Untitled" : Path.GetFileName(filePath);
            Title = (Editor.IsModified ? "• " : "") + name + " – " + PublicVar.appName;
            StatusText.Text = (filePath == null ? "Not saved" : Editor.IsModified ? "Modified" : "Encrypted") +
                "   Ln " + Editor.TextArea.Caret.Line + ", Col " + Editor.TextArea.Caret.Column +
                "   Lines: " + Editor.Document.LineCount + "   Length: " + Editor.Document.TextLength;
        }

        /// <summary>
        /// False if the user wants to stay in the current file
        /// </summary>
        private async Task<bool> CanLeaveFile()
        {
            if (!Editor.IsModified)
            {
                return true;
            }
            string answer = await MessageWindow.Ask(this, "Save the changes?", "Save", "Don't Save", "Cancel");
            if (answer == "Save")
            {
                await Save();
                return !Editor.IsModified;
            }
            return answer == "Don't Save";
        }

        private async Task NewFile()
        {
            if (await CanLeaveFile())
            {
                SetFile(null, null, null, null, "");
            }
        }

        private async Task SelectAndOpenFile()
        {
            if (!await CanLeaveFile())
            {
                return;
            }
            var files = await StorageProvider.OpenFilePickerAsync(new FilePickerOpenOptions { FileTypeFilter = new[] { encryptedFiles, FilePickerFileTypes.All } });
            string path = files.FirstOrDefault()?.TryGetLocalPath();
            if (path != null)
            {
                await Open(path);
            }
        }

        internal Task OpenFile(string path)
        {
            return Run(() => Open(path));
        }

        private async Task Open(string path)
        {
            byte[] bytes = await File.ReadAllBytesAsync(path);
            string encryptedText = new StreamReader(new MemoryStream(bytes)).ReadToEnd();
            string error = null;
            while (true)
            {
                PasswordWindow window = new PasswordWindow(Path.GetFileName(path), false, AES.UsesKeyFile(encryptedText), error);
                if (!await window.ShowDialog<bool>(this))
                {
                    return;
                }
                try
                {
                    // The parameters after the key file are the default ones of 1.8.0, they are used only for its files
                    string text = await AES.Decrypt(encryptedText, window.Password, window.KeyFile, "SHA1", 1000, 256, "Kosher");
                    if (PublicVar.metadataCorrupt)
                    {
                        PublicVar.metadataCorrupt = false;
                        return;
                    }
                    SetFile(path, new PasswordInMemory(window.Password), window.KeyFile, new FileSnapshot(path, bytes), text ?? "");
                    return;
                }
                catch (CryptographicException)
                {
                    error = window.KeyFile == null ? "Wrong password" : "Wrong password or key file";
                }
            }
        }

        private async Task Save()
        {
            if (filePath == null)
            {
                await SaveAs();
                return;
            }
            if (snapshot.GetChange() == FileChange.Changed &&
                await MessageWindow.Ask(this, "Another program has changed the file. Replace it?", "Replace", "Cancel") != "Replace")
            {
                return;
            }
            await SaveTo(filePath, password, keyFile);
        }

        private async Task SaveAs()
        {
            IStorageFile file = await StorageProvider.SaveFilePickerAsync(new FilePickerSaveOptions
            {
                SuggestedFileName = filePath == null ? "Untitled.cnp" : Path.GetFileName(filePath),
                DefaultExtension = "cnp",
                FileTypeChoices = new[] { encryptedFiles }
            });
            string path = file?.TryGetLocalPath();
            if (path == null)
            {
                return;
            }
            PasswordWindow window = new PasswordWindow(Path.GetFileName(path), true, false, null);
            if (await window.ShowDialog<bool>(this))
            {
                await SaveTo(path, new PasswordInMemory(window.Password), null);
            }
        }

        internal async Task SaveTo(string path, PasswordInMemory newPassword, KeyFile newKeyFile)
        {
            string text = NormalizeLineEnds(Editor.Text);
            // Text typed during the encryption would be marked as saved
            Editor.IsReadOnly = true;
            try
            {
                string encryptedText = await AES.Encrypt(text, newPassword.Get(), newKeyFile);
                byte[] content = await Task.Run(() => SafeFile.WriteAllText(path, encryptedText, new UTF8Encoding(false)));
                SetFile(path, newPassword, newKeyFile, new FileSnapshot(path, content), null);
            }
            finally
            {
                Editor.IsReadOnly = false;
            }
        }

        protected override async void OnClosing(WindowClosingEventArgs e)
        {
            base.OnClosing(e);
            if (closing || (!Editor.IsModified && !busy))
            {
                return;
            }
            e.Cancel = true;
            await Run(async () =>
            {
                if (await CanLeaveFile())
                {
                    closing = true;
                }
            });
            if (closing)
            {
                Close();
            }
        }
    }
}
