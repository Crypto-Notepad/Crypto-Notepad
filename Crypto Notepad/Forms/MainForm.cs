using Crypto_Notepad.Properties;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class MainForm : PrivateForm
    {
        Settings settings = Settings.Default;
        private bool webBannerWanted; // a file was opened
        private readonly Dictionary<string, ScaledPictureBox> toolbarButtons = new Dictionary<string, ScaledPictureBox>();
        // The names, the texts for the user and the settings that show them
        internal static readonly Dictionary<string, (string Text, string Setting)> StatusPanelParts = new Dictionary<string, (string, string)>
        {
            ["Position"] = ("Line and column", nameof(Properties.Settings.statusPanelPosition)),
            ["Length"] = ("Length", nameof(Properties.Settings.statusPanelLength)),
            ["Lines"] = ("Lines", nameof(Properties.Settings.statusPanelLines)),
            ["Modified"] = ("Modified", nameof(Properties.Settings.statusPanelModified)),
            ["Size"] = ("Size", nameof(Properties.Settings.statusPanelSize)),
            ["ReadOnly"] = ("Read-Only", nameof(Properties.Settings.statusPanelReadonly)),
            ["WordWrap"] = ("Word Wrap", nameof(Properties.Settings.statusPanelWordWrap)),
            ["PasteBoard"] = ("Paste Board", nameof(Properties.Settings.statusPanelPasteboard)),
            ["Clipboard"] = ("Clipboard timer", nameof(Properties.Settings.statusPanelClipboard))
        };
        readonly string[] args = Environment.GetCommandLineArgs();
        string filePath = "";
        FileSnapshot fileSnapshot; // content of the current file when it was opened or saved
        string argsPath = "";
        string lockedKeyFilePath;
        Encoding plainTextEncoding; // null if the current file is not a plain text one
        string plainTextNewLine = "\r\n";
        string unreadableFilePath; // opened as text, but contains something that can't be shown as text
        const int maxRecentFiles = 10;

        /// <summary>
        /// The app must start even if the last file is not opened
        /// </summary>
        internal bool OpeningLastFile { get; private set; }
        bool cancelPressed = false;
        const int bigTextLength = 200000;
        bool exitConfirmed = false;
        bool windowShown; // before that it doesn't have the state from the settings
        readonly Color defaultLinkColor;
        Version newVersion; // null if there is no new version or it was not checked
        int caretPos;
        FormWindowState currentWindowState;
        readonly int currentProcessId = Process.GetCurrentProcess().Id;
        uint lastActivityTime = unchecked((uint)Environment.TickCount);
        bool lockInProgress;
        bool lockPending; // the file will be locked when the open window or operation is finished
        string lockPendingFilePath;
        bool textHidden;

        [StructLayout(LayoutKind.Sequential)]
        private struct LASTINPUTINFO
        {
            public uint cbSize;
            public uint dwTime;
        }

        [DllImport("user32.dll")]
        private static extern bool GetLastInputInfo(ref LASTINPUTINFO info);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr window, out int processId);

        [DllImport("user32.dll")]
        private static extern bool IsWindowEnabled(IntPtr window);

        public MainForm()
        {
            InitializeComponent();
            fileLockedKeyTextBox.AddButtons(fileLockedShowKey);
            defaultLinkColor = statusPanelLabel.LinkColor;
            richTextBox.HandleCreated += (sender, e) => WindowTheme.SetDarkMode(richTextBox, Theme.IsDark(settings.editorBackColor));
            trayIcon.BalloonTipClicked += ShowWindowTrayMenu_Click;
            richTextBox.DragDrop += new DragEventHandler(RichTextBox_DragDrop);
            richTextBox.AllowDrop = true;
            SystemEvents.SessionSwitch += SystemEvents_SessionSwitch;
            SystemEvents.PowerModeChanged += SystemEvents_PowerModeChanged;
        }

        protected override void WndProc(ref Message m)
        {
            if (Program.WM_SHOWME != 0 && m.Msg == Program.WM_SHOWME)
            {
                RestoreWindow();
                return;
            }

            const int WM_SYSCOMMAND = 0x112;
            const int SC_MINIMIZE = 0xF020;
            const int SC_MAXIMIZE = 0xF030;
            const int SC_RESTORE = 0xF120;
            if (m.Msg == WM_SYSCOMMAND)
            {
                int command = (int)(m.WParam.ToInt64() & 0xFFF0);
                if (command == SC_MINIMIZE)
                {
                    richTextBox.Visible = false;
                    currentWindowState = WindowState;
                }
                else if ((command == SC_RESTORE || command == SC_MAXIMIZE) && !fileLockedPanel.Visible)
                {
                    richTextBox.Visible = true;
                }
            }
            base.WndProc(ref m);
        }

        #region Methods
        private Task<string> DecryptText(string encryptedText, string password, KeyFile keyFile)
        {
            if (!AES.IsOldFormat(encryptedText))
            {
                return AES.Decrypt(encryptedText, password, keyFile);
            }
            return AES.Decrypt(encryptedText, password, null, settings.HashAlgorithm, Convert.ToInt32(settings.PasswordIterations),
                Convert.ToInt32(settings.KeySize), string.IsNullOrEmpty(settings.TheSalt) ? "Kosher" : settings.TheSalt);
        }

        private static bool UsesKeyFile(string path)
        {
            try
            {
                using (StreamReader reader = File.OpenText(path))
                {
                    char[] buffer = new char[64];
                    return AES.UsesKeyFile(new string(buffer, 0, reader.ReadBlock(buffer, 0, buffer.Length)));
                }
            }
            catch (Exception)
            {
                return false; // the reason is shown when the file is opened
            }
        }

        private static string ReadEncryptedText(string path, out FileSnapshot snapshot)
        {
            byte[] bytes = File.ReadAllBytes(path);
            snapshot = new FileSnapshot(path, bytes);
            using (StreamReader reader = new StreamReader(new MemoryStream(bytes)))
            {
                return reader.ReadToEnd();
            }
        }

        private async Task DecryptAES(KeyFile previousKeyFile = null)
        {
            string path = openFileDialog.FileName;
            bool usesKeyFile = UsesKeyFile(path);
            EnterPasswordForm enterPasswordForm = new EnterPasswordForm(false, usesKeyFile,
                previousKeyFile ?? (usesKeyFile && settings.rememberKeyFile ? KeyFile.TryLoad(settings.keyFilePath) : null));
            enterPasswordForm.Owner = this;
            enterPasswordForm.ShowDialog();
            if (!PublicVar.okPressed)
            {
                CancelOpening();
                return;
            }
            if (searchPanel.Visible)
            {
                CloseSearchPanel();
            }
            string password = TypedPassword.Value;
            KeyFile keyFile = TypedPassword.KeyFile;
            string decryptedText = null;
            bool oldFormat = false;
            FileSnapshot snapshot = null;
            Exception error = null;
            TypedPassword.Value = null;
            TypedPassword.KeyFile = null;
            richTextBox.SuspendDrawing();
            UseWaitCursor = true;
            mainMenu.Enabled = false;
            toolbarPanel.Enabled = false;
            settingsToolStripMenuItem.Enabled = false;
            richTextBox.ReadOnly = true;
            try
            {
                string encryptedText = ReadEncryptedText(path, out snapshot);
                oldFormat = AES.IsOldFormat(encryptedText);
                decryptedText = await DecryptText(encryptedText, password, keyFile);
            }
            catch (Exception ex)
            {
                error = ex;
            }
            mainMenu.Enabled = true;
            toolbarPanel.Enabled = true;
            settingsToolStripMenuItem.Enabled = true;
            richTextBox.ReadOnly = readOnlyMainMenu.Checked;
            UseWaitCursor = false;
            richTextBox.ResumeDrawing();
            if (PublicVar.metadataCorrupt)
            {
                PublicVar.metadataCorrupt = false;
                CancelOpening();
                return;
            }
            if (error != null)
            {
                bool invalidKey = error is FormatException || error is CryptographicException;
                DialogResult dialogResult;
                PublicVar.messageBoxCenterParent = Visible;
                using (new CenterWinDialog(this))
                {
                    dialogResult = MsgBox.Show(this, !invalidKey ? "Unable to open the file:\n" + error.Message : keyFile == null ? "Invalid key!" : "Invalid password or key file!",
                        PublicVar.appName, invalidKey ? MessageBoxButtons.RetryCancel : MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                if (dialogResult == DialogResult.Retry)
                {
                    await DecryptAES(keyFile);
                    return;
                }
                CancelOpening();
                if (!Visible && !OpeningLastFile)
                {
                    Application.Exit();
                }
                return;
            }
            richTextBox.Text = decryptedText;
            PublicVar.SetPassword(password, keyFile);
            plainTextEncoding = null;
            unreadableFilePath = null;
            fileSnapshot = snapshot;
            FileOpened(path);
            if (oldFormat && !settings.oldFormatMessageShown)
            {
                settings.oldFormatMessageShown = true;
                PublicVar.messageBoxCenterParent = Visible;
                using (new CenterWinDialog(this))
                {
                    MsgBox.Show(this, "This file was saved by an older version of " + PublicVar.appName + ".\n\nWhen you save or lock it, it will be converted to the new format, " +
                        "and versions older than 2.0.0 will not be able to open it. The same applies to your other files.\n\nThis message is shown only once.",
                        PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
        }

        private void FileOpened(string path)
        {
            richTextBox.Modified = false;
            PublicVar.passwordChanged = false;
            PublicVar.openFileName = Path.GetFileName(path);
            Text = PublicVar.openFileName + " – " + PublicVar.appName;
            filePath = path;
            AddRecentFile(filePath);
            StatusPanelFileInfo();
            webBannerWanted = true;
            UpdateWebBanner();
        }

        // The current file stays open with its password
        private void CancelOpening()
        {
            PublicVar.openFileName = Path.GetFileName(filePath);
            openFileDialog.FileName = filePath;
        }

        private async Task TryToDecryptMessage(string openedFilePath)
        {
            if (Visible)
            {
                PublicVar.messageBoxCenterParent = true;
            }

            if (Path.GetExtension(openedFilePath) != ".cnp")
            {
                if (settings.openTxtUnencrypted)
                {
                    OpenPlainTextFile(openedFilePath);
                }
                else
                {
                    using (new CenterWinDialog(this))
                    {
                        DialogResult res = MsgBox.Show(this, "Try to decrypt \"" + PublicVar.openFileName + "\" file?", PublicVar.appName,
                            MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                        if (res == DialogResult.No)
                        {
                            OpenPlainTextFile(openedFilePath);
                        }
                        else
                        {
                            await DecryptAES();
                        }
                    }
                }
            }
            else
            {
                await DecryptAES();
            }
        }

        private void OpenPlainTextFile(string path)
        {
            byte[] bytes;
            try
            {
                bytes = File.ReadAllBytes(path);
            }
            catch (Exception ex)
            {
                PublicVar.messageBoxCenterParent = Visible;
                using (new CenterWinDialog(this))
                {
                    MsgBox.Show(this, "Unable to open the file:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                CancelOpening();
                return;
            }
            bool lossless = LoadPlainText(bytes, out string text, out Encoding encoding);
            plainTextNewLine = text.Contains("\r\n") ? "\r\n" : text.Contains("\n") ? "\n" : text.Contains("\r") ? "\r" : "\r\n";
            // Saving must not damage a file that can't be shown as text without losses
            plainTextEncoding = lossless ? encoding : null;
            unreadableFilePath = lossless ? null : path;
            PublicVar.SetPassword(null, null);
            fileSnapshot = new FileSnapshot(path, bytes);
            FileOpened(path);
        }

        // Returns false if the file can't be shown as text without losses
        private bool LoadPlainText(byte[] bytes, out string text, out Encoding encoding)
        {
            text = PlainText.Decode(bytes, out encoding);
            richTextBox.Text = text;
            return text.Replace("\r\n", "\n").Replace('\r', '\n') == richTextBox.Text
                && PlainText.IsLossless(bytes, text, encoding);
        }

        private static bool IsEncryptedExtension(string path)
        {
            return Path.GetExtension(path).Equals(".cnp", StringComparison.OrdinalIgnoreCase);
        }

        private bool IsPlainTextFile()
        {
            return settings.saveUnencrypted && plainTextEncoding != null && !string.IsNullOrEmpty(filePath)
                && !IsEncryptedExtension(filePath) && string.IsNullOrEmpty(PublicVar.password.Get());
        }

        private bool SavePlainTextFile(string path, string text)
        {
            text = text.Replace("\n", plainTextNewLine);
            Encoding encoding = plainTextEncoding;
            if (encoding == null || !PlainText.CanEncode(encoding, text))
            {
                encoding = new UTF8Encoding(false);
            }
            try
            {
                fileSnapshot = new FileSnapshot(path, SafeFile.WriteAllText(path, text, encoding));
            }
            catch (Exception ex)
            {
                ShowSaveError("Unable to save the file:", ex);
                return false;
            }
            filePath = path;
            plainTextEncoding = encoding;
            PublicVar.SetPassword(null, null);
            PublicVar.passwordChanged = false;
            PublicVar.openFileName = Path.GetFileName(path);
            AddRecentFile(path);
            richTextBox.Modified = false;
            Text = PublicVar.openFileName + " – " + PublicVar.appName;
            StatusPanelMessage("save");
            StatusPanelFileInfo();
            return true;
        }

        private void ShowSaveError(string message, Exception ex)
        {
            PublicVar.messageBoxCenterParent = Visible && WindowState != FormWindowState.Minimized;
            using (new CenterWinDialog(this))
            {
                MsgBox.Show(this, message + "\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Yes - save as plain text, No - encrypt, Cancel - don't save
        private DialogResult ConfirmSaveUnencrypted(string path)
        {
            if (!settings.saveUnencrypted || IsEncryptedExtension(path))
            {
                return DialogResult.No;
            }
            bool encryptedFileOpened = !string.IsNullOrEmpty(filePath) && plainTextEncoding == null;
            if (!encryptedFileOpened)
            {
                return DialogResult.Yes;
            }
            string warning = filePath == unreadableFilePath
                ? "The opened file contains data that can't be shown as text. This data will be lost."
                : "Anyone with access to the file will be able to read it.";
            PublicVar.messageBoxCenterParent = Visible;
            using (new CenterWinDialog(this))
            {
                return MsgBox.Show(this, "Save \"" + Path.GetFileName(path) + "\" without encryption?\n" + warning,
                    PublicVar.appName, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2);
            }
        }

        private bool ShowSaveFileDialog(string fileName)
        {
            saveFileDialog.FileName = fileName;
            if (settings.saveUnencrypted)
            {
                string extension = Path.GetExtension(fileName).ToLowerInvariant();
                saveFileDialog.FilterIndex = extension == ".cnp" ? 1 : extension == ".txt" ? 2 : 3;
            }
            return saveFileDialog.ShowDialog() == DialogResult.OK;
        }

        private async void OpenAsotiations()
        {
            PublicVar.openFileName = Path.GetFileName(args[1]);
            openFileDialog.FileName = Path.GetFullPath(args[1]);
            await TryToDecryptMessage(args[1]);
        }

        private async void SendTo()
        {
            PublicVar.openFileName = Path.GetFileName(argsPath);
            openFileDialog.FileName = Path.GetFullPath(argsPath);
            await TryToDecryptMessage(argsPath);
        }

        private async void ContextMenuEncryptReplace()
        {
            string sourceFile = Path.GetFullPath(args[1]);
            string newFileName = Path.ChangeExtension(sourceFile, ".cnp");
            PublicVar.openFileName = Path.GetFileName(sourceFile);
            try
            {
                if (IsEncryptedExtension(sourceFile))
                {
                    throw new InvalidDataException("\"" + PublicVar.openFileName + "\" is already a .cnp file.");
                }
                if (!LoadPlainText(File.ReadAllBytes(sourceFile), out string text, out _) || text.Any(c => char.IsControl(c) && !char.IsWhiteSpace(c)))
                {
                    throw new InvalidDataException("\"" + PublicVar.openFileName + "\" is not a text file.");
                }
                if (MsgBox.Show(this, "This action will delete the source file and replace it with encrypted version.", PublicVar.appName,
                    MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.Cancel)
                {
                    ExitWithoutSaving();
                    return;
                }
                if (File.Exists(newFileName) && MsgBox.Show(this, "\"" + Path.GetFileName(newFileName) + "\" already exists.\nDo you want to replace it?",
                    PublicVar.appName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) == DialogResult.No)
                {
                    ExitWithoutSaving();
                    return;
                }
                EnterPasswordForm enterPasswordForm = new EnterPasswordForm(true)
                {
                    Owner = this
                };
                enterPasswordForm.ShowDialog();
                if (!PublicVar.okPressed)
                {
                    ExitWithoutSaving();
                    return;
                }
                if (TypedPassword.KeyFile != null && TypedPassword.KeyFile.IsSameFile(sourceFile))
                {
                    throw new InvalidDataException("The source file can't be the key file, because it will be deleted.");
                }
                string encryptedText = await AES.Encrypt(richTextBox.Text, TypedPassword.Value, TypedPassword.KeyFile);
                fileSnapshot = new FileSnapshot(newFileName, SafeFile.WriteAllText(newFileName, encryptedText, new UTF8Encoding(false)));
            }
            catch (Exception ex)
            {
                MsgBox.Show(this, "The file is not encrypted:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                ExitWithoutSaving();
                return;
            }
            try
            {
                File.Delete(sourceFile);
            }
            catch (Exception ex)
            {
                MsgBox.Show(this, "The file is encrypted, but the source file can't be deleted:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            PublicVar.SetPassword(TypedPassword.Value, TypedPassword.KeyFile);
            TypedPassword.Value = null;
            filePath = newFileName;
            plainTextEncoding = null;
            AddRecentFile(filePath);
            PublicVar.openFileName = Path.GetFileName(newFileName);
            Text = PublicVar.openFileName + " – " + PublicVar.appName;
            StatusPanelFileInfo();
            richTextBox.Modified = false;
        }

        private List<string> GetRecentFiles()
        {
            return settings.recentFiles.Split(new[] { '|' }, StringSplitOptions.RemoveEmptyEntries).ToList();
        }

        private void AddRecentFile(string path)
        {
            path = Path.GetFullPath(path);
            List<string> files = GetRecentFiles();
            files.RemoveAll(file => file.Equals(path, StringComparison.OrdinalIgnoreCase));
            files.Insert(0, path);
            settings.recentFiles = string.Join("|", files.Take(maxRecentFiles));
        }

        private void RemoveRecentFile(string path)
        {
            List<string> files = GetRecentFiles();
            files.RemoveAll(file => file.Equals(Path.GetFullPath(path), StringComparison.OrdinalIgnoreCase));
            settings.recentFiles = string.Join("|", files);
        }

        private void UpdateRecentFilesMenu()
        {
            const int maxLength = 60;
            List<string> files = GetRecentFiles();
            recentFilesMainMenu.DropDownItems.Clear();
            recentFilesMainMenu.Enabled = files.Count > 0;
            if (files.Count == 0)
            {
                return;
            }
            foreach (string file in files)
            {
                string text = file.Length > maxLength ? file.Substring(0, 15) + "..." + file.Substring(file.Length - maxLength + 18) : file;
                ToolStripMenuItem item = new ToolStripMenuItem(text.Replace("&", "&&"), null, RecentFile_Click)
                {
                    Tag = file,
                    ToolTipText = file
                };
                recentFilesMainMenu.DropDownItems.Add(item);
            }
            recentFilesMainMenu.DropDownItems.Add(new ToolStripSeparator());
            recentFilesMainMenu.DropDownItems.Add("&Clear List", null, ClearRecentFiles_Click);
        }

        private void SaveConfirm()
        {
            string messageBoxText;
            if (richTextBox.Modified)
            {
                if (string.IsNullOrEmpty(PublicVar.openFileName))
                {
                    PublicVar.openFileName = "Unnamed.cnp";
                }
                if (!PublicVar.passwordChanged)
                {
                    messageBoxText = "Save file: " + "\"" + PublicVar.openFileName + "\"?";
                }
                else
                {
                    messageBoxText = "Save file: " + "\"" + PublicVar.openFileName + "\" with a new password or key file?";
                }
                if (Visible)
                {
                    PublicVar.messageBoxCenterParent = true;
                }
                using (new CenterWinDialog(this))
                {
                    DialogResult res = MsgBox.Show(this, messageBoxText, PublicVar.appName, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                    if (res == DialogResult.Yes)
                    {
                        cancelPressed = !SaveFile();
                    }
                    if (res == DialogResult.Cancel)
                    {
                        cancelPressed = true;
                    }
                }
            }
        }

        private async Task CheckForUpdates(bool manualCheck)
        {
            Version version;
            try
            {
                version = await AppUpdate.GetLatestVersion();
            }
            catch
            {
                if (manualCheck)
                {
                    ShowUpdateMessage("Checking for updates failed:\nConnection lost or the server is busy.", MessageBoxIcon.Error);
                }
                return;
            }
            if (version <= new Version(Application.ProductVersion))
            {
                if (manualCheck)
                {
                    ShowUpdateMessage("Crypto Notepad is up to date.", MessageBoxIcon.Information);
                }
                return;
            }
            newVersion = version;
            if (statusPanel.Visible)
            {
                StatusPanelMessage("update-needed");
            }
            if (manualCheck || !statusPanel.Visible)
            {
                InstallUpdate();
            }
        }

        private void InstallUpdate()
        {
            string version = newVersion.ToString(3);
            PublicVar.messageBoxCenterParent = true;
            using (new CenterWinDialog(this))
            {
                if (MsgBox.Show(this, "Version " + version + " is available. Install it now?", PublicVar.appName,
                    MessageBoxButtons.YesNo, MessageBoxIcon.Information) != DialogResult.Yes)
                {
                    return;
                }
            }
            string appPath = Application.ExecutablePath;
            using (UpdateForm updateForm = new UpdateForm(version))
            {
                if (updateForm.ShowDialog(this) != DialogResult.OK)
                {
                    if (updateForm.Error != null)
                    {
                        ShowUpdateMessage(AppUpdate.GetErrorMessage(updateForm.Error, appPath), MessageBoxIcon.Error);
                    }
                    return;
                }
            }
            // The window stays open, because the new version may fail to be installed
            if (!SaveBeforeExit(false))
            {
                AppUpdate.Cancel(appPath);
                return;
            }
            try
            {
                AppUpdate.Install(appPath);
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException)
            {
                AppUpdate.Cancel(appPath);
                ShowUpdateMessage(AppUpdate.GetErrorMessage(ex, appPath), MessageBoxIcon.Error);
                return;
            }
            AppUpdate.RestartNeeded = true;
            ExitWithoutSaving();
        }

        private void ShowUpdateMessage(string text, MessageBoxIcon icon)
        {
            PublicVar.messageBoxCenterParent = true;
            using (new CenterWinDialog(this))
            {
                MsgBox.Show(this, text, PublicVar.appName, MessageBoxButtons.OK, icon);
            }
        }

        private async void StatusPanelMessage(string type)
        {
            string ready = "Ready";
            if (statusPanelLabel.Text == "New version is available")
            {
                ready = "New version is available";
            }
            switch (type)
            {
                case "save":
                    if (statusPanelLabel.Text != "File Saved")
                    {
                        statusPanelLabel.Text = "File Saved";
                        await Task.Delay(3000);
                        statusPanelLabel.Text = ready;
                    }
                    break;
                case "update-needed":
                    statusPanelLabel.Text = "New version is available";
                    break;
                case "always-top-on":
                    if (statusPanelLabel.Text != "Always on top ON")
                    {
                        statusPanelLabel.Text = "Always on top ON";
                        await Task.Delay(3000);
                        statusPanelLabel.Text = ready;
                    }
                    break;
                case "always-top-off":
                    if (statusPanelLabel.Text != "Always on top OFF")
                    {
                        statusPanelLabel.Text = "Always on top OFF";
                        await Task.Delay(3000);
                        statusPanelLabel.Text = ready;
                    }
                    break;
                case "clipboard-clear":
                    if (statusPanelLabel.Text != "Clipboard cleared")
                    {
                        statusPanelLabel.Text = "Clipboard cleared";
                        await Task.Delay(3000);
                        statusPanelLabel.Text = ready;
                    }
                    break;
            }
        }

        protected internal void StatusPanelFileInfo()
        {
            if (statusPanel.Visible)
            {
                if (statusPanelModifiedLabel.Visible)
                {
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        DateTime creation = File.GetLastWriteTime(filePath);
                        statusPanelModifiedLabel.Text = "Modified: " + creation.ToString("dd.MM.yyyy");
                        statusPanelModifiedLabel.ToolTipText = creation.ToString();
                    }
                }
                if (statusPanelSizeLabel.Visible)
                {
                    if (!string.IsNullOrEmpty(filePath))
                    {
                        long length = new FileInfo(filePath).Length;
                        statusPanelSizeLabel.Text = "Size: " + Methods.SizeSuffix(length).ToString();
                        StatusPanelTextInfo();
                    }
                }
                statusPanelReadonlyLabel.Text = "Read-Only: " + readOnlyMainMenu.Checked.ToString();
                statusPanelWordwrapLabel.Text = "Word Wrap: " + wordWrapMainMenu.Checked.ToString();
            }
        }

        protected internal void StatusPanelTextInfo()
        {
            if (statusPanel.Visible)
            {
                if (statusPanelLinesLabel.Visible)
                {
                    statusPanelLinesLabel.Text = "Lines: " + richTextBox.GetLineCount();
                }
                if (statusPanelLengthLabel.Visible)
                {
                    statusPanelLengthLabel.Text = "Length: " + richTextBox.TextLength;
                }
                StatusPanelCaretInfo();
            }
        }

        private void StatusPanelCaretInfo()
        {
            if (statusPanel.Visible && statusPanelPositionLabel.Visible)
            {
                (int line, int column) = richTextBox.GetCaretPosition();
                statusPanelPositionLabel.Text = $"Ln {line}, Col {column}";
            }
        }

        /// <summary>
        /// All parts of the status bar, in the order of the user
        /// </summary>
        internal List<PanelItem> GetStatusPanelItems()
        {
            string standard = (string)settings.Properties[nameof(settings.statusPanelItems)].DefaultValue;
            // The standard order of the previous versions, the user has not changed it
            bool isOldStandard = settings.statusPanelItems == "Length,Lines,Modified,Size,ReadOnly,WordWrap,PasteBoard,Clipboard";
            List<PanelItem> items = PanelItem.Parse(isOldStandard ? standard : settings.statusPanelItems, standard);
            foreach (PanelItem item in items)
            {
                item.Text = StatusPanelParts[item.Name].Text;
                item.IsVisible = (bool)settings[StatusPanelParts[item.Name].Setting];
            }
            return items;
        }

        internal void SetStatusPanelItems(List<PanelItem> items)
        {
            foreach (PanelItem item in items)
            {
                settings[StatusPanelParts[item.Name].Setting] = item.IsVisible;
            }
            settings.statusPanelItems = string.Join(",", items.Select(item => item.Name));
            UpdateStatusPanelItems();
            StatusPanelTextInfo();
            StatusPanelFileInfo();
        }

        private void UpdateStatusPanelItems()
        {
            List<ToolStripItem> parts = new List<ToolStripItem> { statusPanelLabel };
            foreach (PanelItem item in GetStatusPanelItems())
            {
                ToolStripItem part = GetStatusPanelPart(item.Name);
                if (part != statusPanelClipboardProgressBar) // it's visible only while the clipboard has the copied text
                {
                    part.Visible = item.IsVisible;
                }
                parts.Add(part);
            }
            if (!statusPanel.Items.Cast<ToolStripItem>().SequenceEqual(parts))
            {
                statusPanel.SuspendLayout();
                statusPanel.Items.Clear();
                statusPanel.Items.AddRange(parts.ToArray());
                statusPanel.ResumeLayout();
            }
        }

        private ToolStripItem GetStatusPanelPart(string name)
        {
            switch (name)
            {
                case "Position":
                    return statusPanelPositionLabel;
                case "Length":
                    return statusPanelLengthLabel;
                case "Lines":
                    return statusPanelLinesLabel;
                case "Modified":
                    return statusPanelModifiedLabel;
                case "Size":
                    return statusPanelSizeLabel;
                case "ReadOnly":
                    return statusPanelReadonlyLabel;
                case "WordWrap":
                    return statusPanelWordwrapLabel;
                case "PasteBoard":
                    return statusPanelPasteboardLabel;
                default:
                    return statusPanelClipboardProgressBar;
            }
        }

        // The lines of a big text are counted when the typing stops
        private void StartStatusPanelTimer()
        {
            statusPanelTimer.Stop();
            statusPanelTimer.Interval = richTextBox.TextLength > bigTextLength ? 300 : 1;
            statusPanelTimer.Start();
        }

        private void StatusPanelTimer_Tick(object sender, EventArgs e)
        {
            StatusPanelTextInfo();
            statusPanelTimer.Stop();
        }

        private void LockTimer_Tick(object sender, EventArgs e)
        {
            long timeout = GetLockTimeout() * 60000L;
            // Checked first, because after sleep the last input is the one that woke up the computer
            bool timeoutExpired = timeout > 0 && unchecked((uint)Environment.TickCount - lastActivityTime) >= timeout;
            GetWindowThreadProcessId(GetForegroundWindow(), out int activeProcessId);
            if (activeProcessId == currentProcessId)
            {
                LASTINPUTINFO info = new LASTINPUTINFO { cbSize = (uint)Marshal.SizeOf(typeof(LASTINPUTINFO)) };
                if (GetLastInputInfo(ref info))
                {
                    lastActivityTime = info.dwTime;
                }
            }
            if (timeoutExpired || lockPending)
            {
                LockAutomatically();
            }
        }

        // 0 if the file must not be locked because of inactivity
        private int GetLockTimeout()
        {
            return int.TryParse(settings.lockTimeout, out int minutes) && minutes > 0 ? minutes : 0;
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            SetTitleBar();
        }

        // The title bar is next to the menu and has to match it
        private void SetTitleBar()
        {
            WindowTheme.SetTitleBar(this, Theme.IsDark(settings.toolbarBackColor) && !SystemInformation.HighContrast);
        }

        internal override void ApplyTheme()
        {
            Theme theme = Theme.GetCurrent(settings);
            bool modified = richTextBox.Modified;
            richTextBox.ForeColor = settings.editorForeColor;
            richTextBox.BackColor = settings.editorBackColor;
            richTextBox.Modified = modified;
            BackColor = settings.editorBackColor;
            UpdateSearchPanelColors();
            statusPanel.ForeColor = settings.statusPanelFontColor;
            statusPanel.BackColor = settings.statusPanelBackColor;
            statusPanelLabel.LinkColor = Theme.IsDark(settings.statusPanelBackColor) ? Color.LightSkyBlue : defaultLinkColor;
            toolbarPanel.BackColor = settings.toolbarBackColor;
            webBanner.SetColors(settings.toolbarBackColor, settings.menuForeColor, Theme.IsDark(settings.toolbarBackColor) ? Color.LightSkyBlue : defaultLinkColor);
            if (theme.HasSameColors(Theme.Light, ThemeColor.StatusBack, ThemeColor.StatusFore))
            {
                statusPanel.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            }
            else
            {
                statusPanel.Renderer = new ThemeStatusRenderer(settings.statusPanelBackColor, settings.statusPanelFontColor);
            }

            bool standardMenu = SystemInformation.HighContrast || theme.HasSameColors(Theme.Light, ThemeColor.MenuBack, ThemeColor.MenuFore);
            foreach (ToolStrip menu in new ToolStrip[] { mainMenu, contextMenu, trayMenu })
            {
                if (standardMenu)
                {
                    menu.RenderMode = ToolStripRenderMode.ManagerRenderMode;
                }
                else
                {
                    menu.Renderer = new ThemeMenuRenderer(settings.toolbarBackColor, settings.menuForeColor);
                }
            }
            mainMenu.BackColor = standardMenu ? Color.FromArgb(240, 240, 240) : settings.toolbarBackColor;
            contextMenu.BackColor = trayMenu.BackColor = standardMenu ? Color.Empty : settings.toolbarBackColor;
            SetTitleBar();
            WindowTheme.SetDarkMode(richTextBox, Theme.IsDark(settings.editorBackColor));
            WindowTheme.Apply(fileLockedPanel);
            UpdateIcons();
        }

        protected internal void UpdateSearchPanelColors()
        {
            bool isStandard = SystemInformation.HighContrast || Theme.GetCurrent(settings).HasSameColors(Theme.Light, ThemeColor.SearchBack, ThemeColor.SearchFore);
            searchPanel.BackColor = settings.searchPanelBackColor;
            searchPanel.ForeColor = settings.searchPanelForeColor;
            foreach (Control control in searchPanel.Controls.Cast<Control>().Concat(searchTextPanel.Controls.Cast<Control>()))
            {
                WindowTheme.ApplyOwnColors(control, isStandard, settings.searchPanelBackColor, settings.searchPanelForeColor);
            }
        }

        protected internal void UpdateEditorPadding()
        {
            int.TryParse(settings.editorPaddingLeft, out int padding);
            // The editor itself converts it if the window is on a display with another scaling
            richTextBox.SetInnerMargins(HighDpi.Scale(Math.Max(padding, 0), HighDpi.StandardDpi, HighDpi.SystemDpi), 0, 0, 0);
        }

        protected internal void UpdateEditorFont()
        {
            richTextBox.Font = HighDpi.ScaleFont(settings.editorFont, (float)DeviceDpi / HighDpi.SystemDpi);
        }

        protected override void OnScaled()
        {
            base.OnScaled();
            MinimumSize = HighDpi.Scale(new Size(500, 300), HighDpi.StandardDpi, DeviceDpi);
            statusPanelLabel.Font = new Font(statusPanel.Font, FontStyle.Bold); // fonts of separate items are not scaled
            UpdateIcons();
            BeginInvoke(new Action(UpdateEditorPadding)); // the editor resets it while the window is being resized
        }

        private void SystemEvents_SessionSwitch(object sender, SessionSwitchEventArgs e)
        {
            if (e.Reason == SessionSwitchReason.SessionLock && (settings.autoLock || GetLockTimeout() > 0))
            {
                LockAutomatically();
            }
        }

        private void SystemEvents_PowerModeChanged(object sender, PowerModeChangedEventArgs e)
        {
            if (e.Mode == PowerModes.Suspend && (settings.autoLock || GetLockTimeout() > 0))
            {
                LockAutomatically();
            }
        }

        private void LockAutomatically()
        {
            if (lockInProgress)
            {
                return;
            }
            bool otherFileOpened = lockPending && lockPendingFilePath != filePath;
            if (string.IsNullOrEmpty(PublicVar.password.Get()) || otherFileOpened)
            {
                lockPending = false;
                ShowHiddenText();
                return;
            }
            if (richTextBox.Visible)
            {
                richTextBox.Visible = false;
                textHidden = true;
            }
            // The text must not disappear while a window that can use it is open, or while another file is being opened
            lockPending = !IsWindowEnabled(Handle) || !mainMenu.Enabled;
            lockPendingFilePath = filePath;
            if (lockPending)
            {
                return;
            }
            lockInProgress = true;
            if (LockFile())
            {
                textHidden = false;
            }
            else
            {
                lastActivityTime = unchecked((uint)Environment.TickCount);
                ShowHiddenText();
            }
            lockInProgress = false;
        }

        private void ShowHiddenText()
        {
            if (textHidden)
            {
                textHidden = false;
                richTextBox.Visible = true;
            }
        }

        // The title and the close button stay enabled, because they are almost invisible on the dark background when disabled
        private void EnableFileLockedPanel(bool enable)
        {
            fileLockedOkButton.Enabled = enable && fileLockedKeyTextBox.Text.Length > 0;
            fileLockedShowKey.Enabled = enable;
            fileLockedKeyTextBox.Enabled = enable;
        }

        private async Task UnlockFile()
        {
            KeyFile keyFile = null;
            try
            {
                richTextBox.SuspendDrawing();
                UseWaitCursor = true;
                EnableFileLockedPanel(false);
                TypedPassword.Value = fileLockedKeyTextBox.Text;
                mainMenu.Enabled = false;
                settingsToolStripMenuItem.Enabled = false;
                toolbarPanel.Enabled = false;
                string openedFileText = ReadEncryptedText(filePath, out FileSnapshot snapshot);
                if (AES.UsesKeyFile(openedFileText))
                {
                    // A file on a removable disk may be not available any more
                    keyFile = KeyFile.TryLoad(lockedKeyFilePath) ?? KeyFile.Select(this, false);
                }
                string decryptedText = await DecryptText(openedFileText, TypedPassword.Value, keyFile);
                if (PublicVar.metadataCorrupt)
                {
                    PublicVar.metadataCorrupt = false;
                    throw new InvalidDataException("The file is damaged.");
                }
                richTextBox.Text = decryptedText;
                fileSnapshot = snapshot;
                richTextBox.Modified = false;
                fileLockedPanel.Visible = false;
                richTextBox.SelectionStart = caretPos;
                PublicVar.SetPassword(TypedPassword.Value, keyFile);
                TypedPassword.Value = null;
                richTextBox.Focus();
                StatusPanelFileInfo();
                richTextBox.ResumeDrawing();
                UseWaitCursor = false;
                EnableFileLockedPanel(true);
                mainMenu.Enabled = true;
                settingsToolStripMenuItem.Enabled = true;
                toolbarPanel.Enabled = true;
            }
            catch (Exception ex)
            {
                if (ex is CryptographicException)
                {
                    TypedPassword.Value = null;
                    PublicVar.messageBoxCenterParent = true;
                    using (new CenterWinDialog(this))
                    {
                        DialogResult dialogResult = MsgBox.Show(this, keyFile == null ? "Invalid key!" : "Invalid password or key file!", PublicVar.appName,
                            MessageBoxButtons.RetryCancel, MessageBoxIcon.Error);
                        if (dialogResult == DialogResult.Retry)
                        {
                            UseWaitCursor = false;
                            richTextBox.ResumeDrawing();
                            EnableFileLockedPanel(true);
                            fileLockedKeyTextBox.Text = "";
                            fileLockedKeyTextBox.Focus();
                        }
                        if (dialogResult == DialogResult.Cancel)
                        {
                            fileLockedPanel.Visible = false;
                            Text = PublicVar.appName;
                            filePath = "";
                            PublicVar.openFileName = "";
                            UseWaitCursor = false;
                            richTextBox.ResumeDrawing();
                            EnableFileLockedPanel(true);
                        }
                    }
                }
                else
                {
                    TypedPassword.Value = null;
                    UseWaitCursor = false;
                    richTextBox.ResumeDrawing();
                    PublicVar.messageBoxCenterParent = true;
                    using (new CenterWinDialog(this))
                    {
                        MsgBox.Show(this, "Unable to unlock the file:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    EnableFileLockedPanel(true);
                    fileLockedKeyTextBox.Text = "";
                    fileLockedKeyTextBox.Focus();
                }
            }
        }

        private void LoadSettings()
        {
            richTextBox.RightToLeft = settings.editorRightToLeft ? RightToLeft.Yes : RightToLeft.No;
            if (settings.windowLocation.ToString() != "{X=0,Y=0}")
            {
                Location = settings.windowLocation;
            }
            if (!Methods.IsOnScreen(this))
            {
                Location = new Point(1, 1);
            }

            Size = HighDpi.Scale(settings.windowSize, HighDpi.StandardDpi, DeviceDpi);
            TopMost = settings.alwaysOnTop;
            alwaysOnTopMainMenu.Checked = settings.alwaysOnTop;
            wordWrapMainMenu.Checked = settings.editorWrap;
            rightToLeftMainMenu.Checked = rightToLeftContextMenu.Checked = settings.editorRightToLeft;
            richTextBox.WordWrap = settings.editorWrap;
            ApplySettings();

            RegistryKey explorerAssociate = Registry.CurrentUser.OpenSubKey(@"Software\Classes\.cnp\", true);
            if (settings.explorerAssociate && explorerAssociate == null)
            {
                Methods.AssociateExtension(Assembly.GetEntryAssembly().Location, "cnp");
            }

            RegistryKey explorerIntegrate = Registry.CurrentUser.OpenSubKey(@"Software\Classes\*\shell\Crypto Notepad\", true);
            if (settings.explorerIntegrate && explorerIntegrate == null)
            {
                Methods.MenuIntegrate("enable");
            }

            string shortcutPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Microsoft\Windows\SendTo\Crypto Notepad.lnk";
            if (settings.explorerSendTo && !File.Exists(shortcutPath))
            {
                Methods.SendToShortcut();
            }
        }

        /// <summary>
        /// Applies everything that can be changed in the settings window, except the theme
        /// </summary>
        protected internal void ApplySettings()
        {
            insertMainMenu.ShortcutKeys = settings.insertKey == "Disable" ? Keys.Insert : Keys.None;
            if (settings.toolbarBorder)
            {
                toolbarPanel.BorderStyle = BorderStyle.FixedSingle;
            }
            else
            {
                toolbarPanel.BorderStyle = BorderStyle.None;
            }
            trayIcon.Visible = settings.closeToTray || settings.minimizeToTray || settings.trayMenu;
            richTextBoxPanel.BorderStyle = (BorderStyle)Enum.Parse(typeof(BorderStyle), settings.editorBorder);
            toolbarPanel.Visible = settings.toolbarVisible;
            closeToolbarButton.Visible = settings.toolbarCloseButton;
            mainMenu.Visible = settings.mainMenuVisible;
            statusPanel.Visible = settings.statusPanelVisible;
            UpdateToolbarItems();
            UpdateStatusPanelItems();
            UpdateEditorFont();
            int.TryParse(settings.editorTabWidth, out int tabWidth);
            richTextBox.TabWidth = tabWidth;
            searchPanel.CellBorderStyle = (TableLayoutPanelCellBorderStyle)Enum.Parse(typeof(TableLayoutPanelCellBorderStyle), settings.searchPanelBorder);
            ShortcutKeys(settings.shortcutKeys);
        }

        private Dictionary<ToolStripItem, AppIcon> GetMenuIcons()
        {
            return new Dictionary<ToolStripItem, AppIcon>
            {
                [newMainMenu] = AppIcon.New,
                [openMainMenu] = AppIcon.Open,
                [saveMainMenu] = AppIcon.Save,
                [saveAsMainMenu] = AppIcon.SaveAs,
                [saveCloseFileMainMenu] = AppIcon.SaveAndClose,
                [openFileLocationMainMenu] = AppIcon.FileLocation,
                [deleteFileMainMenu] = AppIcon.DeleteFile,
                [tryToDecryptMainMenu] = AppIcon.Decrypt,
                [exitMainMenu] = AppIcon.Exit,
                [undoMainMenu] = AppIcon.Undo,
                [redoMainMenu] = AppIcon.Redo,
                [cutMainMenu] = AppIcon.Cut,
                [copyMainMenu] = AppIcon.Copy,
                [pasteMainMenu] = AppIcon.Paste,
                [deleteMainMenu] = AppIcon.Delete,
                [clearClipboardMainMenu] = AppIcon.ClearClipboard,
                [findMainMenu] = AppIcon.Find,
                [selectAllMainMenu] = AppIcon.SelectAll,
                [insertDateTimeMainMenu] = AppIcon.DateTime,
                [clearMainMenu] = AppIcon.ClearText,
                [readOnlyMainMenu] = AppIcon.ReadOnly,
                [wordWrapMainMenu] = AppIcon.WordWrap,
                [alwaysOnTopMainMenu] = AppIcon.AlwaysOnTop,
                [passwordGeneratorMainMenu] = AppIcon.PasswordGenerator,
                [changePasswordMainMenu] = AppIcon.Key,
                [lockMainMenu] = AppIcon.Lock,
                [pasteBoardMainMenu] = AppIcon.PasteBoard,
                [settingsMainMenu] = AppIcon.Settings,
                [undoContextMenu] = AppIcon.Undo,
                [redoContextMenu] = AppIcon.Redo,
                [cutContextMenu] = AppIcon.Cut,
                [copyContextMenu] = AppIcon.Copy,
                [pasteContextMenu] = AppIcon.Paste,
                [deleteContextMenu] = AppIcon.Delete,
                [selectAllContextMenu] = AppIcon.SelectAll,
                [clearContextMenu] = AppIcon.ClearText,
                [documentationMainMenu] = AppIcon.Documentation,
                [checkForUpdatesMainMenu] = AppIcon.Update,
                [aboutMainMenu] = AppIcon.About
            };
        }

        private Dictionary<ToolStripItem, AppIcon> GetTrayIcons()
        {
            return new Dictionary<ToolStripItem, AppIcon>
            {
                [showWindowTrayMenu] = AppIcon.ShowWindow,
                [hideWindowTrayMenu] = AppIcon.HideWindow,
                [resetWindowLocationTrayMenu] = AppIcon.ResetLocation,
                [settingsToolStripMenuItem] = AppIcon.Settings,
                [exitTrayMenu] = AppIcon.Exit
            };
        }

        /// <summary>
        /// The modern icons depend on the theme and on the scaling
        /// </summary>
        protected internal void UpdateIcons()
        {
            Icons.Show(fileLockedPictureBox, AppIcon.Lock, fileLockedPanel.BackColor, WindowTheme.ForeColor);
            Icons.Show(fileLockedShowKey, fileLockedKeyTextBox.UseSystemPasswordChar ? AppIcon.EyeOff : AppIcon.Eye);
            int size = HighDpi.Scale(Icons.StandardSize, HighDpi.StandardDpi, DeviceDpi);
            string menuSet = settings.iconSet == Icons.Old ? Icons.Classic : settings.iconSet; // the menus never had the old icons
            foreach (ScaledPictureBox button in toolbarPanel.Buttons)
            {
                Icons.Show(button, (AppIcon)button.Tag, settings.toolbarBackColor, settings.menuForeColor);
            }
            foreach (KeyValuePair<ToolStripItem, AppIcon> item in GetMenuIcons())
            {
                item.Key.Image = settings.menuIcons ? Icons.Get(menuSet, item.Value, size, settings.toolbarBackColor, settings.menuForeColor) : null;
            }
            foreach (KeyValuePair<ToolStripItem, AppIcon> item in GetTrayIcons())
            {
                item.Key.Image = Icons.Get(menuSet, item.Value, size, settings.toolbarBackColor, settings.menuForeColor);
            }
        }

        protected internal void ShortcutKeys(bool shortcutKeys)
        {
            if (shortcutKeys)
            {
                newMainMenu.ShortcutKeys = Keys.Control | Keys.N;
                openMainMenu.ShortcutKeys = Keys.Control | Keys.O;
                saveMainMenu.ShortcutKeys = Keys.Control | Keys.S;
                saveAsMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.S;
                saveCloseFileMainMenu.ShortcutKeys = Keys.Alt | Keys.Shift | Keys.S;
                openFileLocationMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.O;
                deleteFileMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.D;
                tryToDecryptMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.E;
                exitMainMenu.ShortcutKeys = Keys.Control | Keys.Q;
                undoMainMenu.ShortcutKeys = Keys.Control | Keys.Z;
                redoMainMenu.ShortcutKeys = Keys.Control | Keys.Y;
                cutMainMenu.ShortcutKeys = Keys.Control | Keys.X;
                copyMainMenu.ShortcutKeys = Keys.Control | Keys.C;
                pasteMainMenu.ShortcutKeys = Keys.Control | Keys.V;
                // The editor handles this key itself, a real shortcut would intercept it
                deleteMainMenu.ShortcutKeyDisplayString = "Del";
                findMainMenu.ShortcutKeys = Keys.Control | Keys.F;
                findNextMainMenu.ShortcutKeys = Keys.F3;
                findPreviousMainMenu.ShortcutKeys = Keys.Shift | Keys.F3;
                replaceMainMenu.ShortcutKeys = Keys.Control | Keys.H;
                selectAllMainMenu.ShortcutKeys = Keys.Control | Keys.A;
                clearClipboardMainMenu.ShortcutKeys = Keys.Control | Keys.D;
                wordWrapMainMenu.ShortcutKeys = Keys.Control | Keys.W;
                readOnlyMainMenu.ShortcutKeys = Keys.Control | Keys.R;
                clearMainMenu.ShortcutKeys = Keys.Control | Keys.Delete;
                alwaysOnTopMainMenu.ShortcutKeys = Keys.Control | Keys.T;
                passwordGeneratorMainMenu.ShortcutKeys = Keys.Control | Keys.P;
                changePasswordMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.P;
                lockMainMenu.ShortcutKeys = Keys.Control | Keys.L;
                settingsMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.T;
                documentationMainMenu.ShortcutKeys = Keys.Control | Keys.F1;
                checkForUpdatesMainMenu.ShortcutKeys = Keys.Control | Keys.U;
                aboutMainMenu.ShortcutKeys = Keys.Control | Keys.Shift | Keys.A;
            }
            else
            {
                newMainMenu.ShortcutKeys = Keys.None;
                openMainMenu.ShortcutKeys = Keys.None;
                saveMainMenu.ShortcutKeys = Keys.None;
                saveAsMainMenu.ShortcutKeys = Keys.None;
                saveCloseFileMainMenu.ShortcutKeys = Keys.None;
                openFileLocationMainMenu.ShortcutKeys = Keys.None;
                deleteFileMainMenu.ShortcutKeys = Keys.None;
                tryToDecryptMainMenu.ShortcutKeys = Keys.None;
                exitMainMenu.ShortcutKeys = Keys.None;
                undoMainMenu.ShortcutKeys = Keys.None;
                redoMainMenu.ShortcutKeys = Keys.None;
                cutMainMenu.ShortcutKeys = Keys.None;
                copyMainMenu.ShortcutKeys = Keys.None;
                pasteMainMenu.ShortcutKeys = Keys.None;
                deleteMainMenu.ShortcutKeyDisplayString = "";
                findMainMenu.ShortcutKeys = Keys.None;
                findNextMainMenu.ShortcutKeys = Keys.None;
                findPreviousMainMenu.ShortcutKeys = Keys.None;
                replaceMainMenu.ShortcutKeys = Keys.None;
                selectAllMainMenu.ShortcutKeys = Keys.None;
                clearClipboardMainMenu.ShortcutKeys = Keys.None;
                wordWrapMainMenu.ShortcutKeys = Keys.None;
                readOnlyMainMenu.ShortcutKeys = Keys.None;
                clearMainMenu.ShortcutKeys = Keys.None;
                alwaysOnTopMainMenu.ShortcutKeys = Keys.None;
                passwordGeneratorMainMenu.ShortcutKeys = Keys.None;
                changePasswordMainMenu.ShortcutKeys = Keys.None;
                lockMainMenu.ShortcutKeys = Keys.None;
                settingsMainMenu.ShortcutKeys = Keys.None;
                documentationMainMenu.ShortcutKeys = Keys.None;
                checkForUpdatesMainMenu.ShortcutKeys = Keys.None;
                aboutMainMenu.ShortcutKeys = Keys.None;
            }
        }

        public void ClipboardProgressbar()
        {
            if (richTextBox.SelectionLength != 0)
            {
                ClearClipboardLater();
            }
        }

        private void ClearClipboardLater()
        {
            if (int.TryParse(settings.clipboardClearTime, out int interval) && interval > 0)
            {
                statusPanelClipboardProgressBar.Value = 100;
                clipboardTimer.Interval = interval;
                clipboardTimer.Start();
            }
        }

        /// <summary>
        /// For passwords copied in other windows
        /// </summary>
        public static void StartClipboardTimer()
        {
            Application.OpenForms.OfType<MainForm>().FirstOrDefault()?.ClearClipboardLater();
        }
        #endregion


        #region Event Handlers
        private void RichTextBox_ModifiedChanged(object sender, EventArgs e)
        {
            if (richTextBox.Modified == false)
            {
                if (Text.Contains("*"))
                {
                    Text = Text.Replace("*", string.Empty);
                }
            }
            //if (richTextBox.Modified == true)
            //{
            //    if (!Text.Contains("*"))
            //    {
            //        Text = Text.Insert(0, "*");
            //        if (string.IsNullOrEmpty(PublicVar.openFileName) & richTextBox.TextLength > 0)
            //        {
            //            Text = "Unnamed.cnp" + " – " + PublicVar.appName;
            //            Text = Text.Insert(0, "*");
            //        }
            //    }
            //}
        }
        private void StatusPanel_VisibleChanged(object sender, EventArgs e)
        {
            if (statusPanel.Visible)
            {
                StatusPanelTextInfo();
            }
        }

        private void MainForm_Resize(object sender, EventArgs e)
        {
            if (WindowState == FormWindowState.Minimized & settings.minimizeToTray)
            {
                HideToTray();
            }
            if (WindowState == FormWindowState.Minimized)
            {
                AutoLock();
            }
            if (WindowState == FormWindowState.Normal)
            {
                if (fileLockedPanel.Visible)
                {
                    fileLockedKeyTextBox.Focus();
                }
            }
        }

        private void MainWindow_Activated(object sender, EventArgs e)
        {
            richTextBox.Focus();
            if (PublicVar.passwordChanged)
            {
                richTextBox.Modified = true;
            }
        }

        private void MainWindow_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (windowShown)
            {
                if (WindowState == FormWindowState.Normal)
                {
                    settings.windowSize = HighDpi.Scale(Size, DeviceDpi, HighDpi.StandardDpi);
                    settings.windowLocation = Location;
                    settings.windowState = WindowState;
                }
                if (WindowState == FormWindowState.Maximized)
                {
                    settings.windowState = WindowState;
                }
                settings.Save();
            }
            if (settings.closeToTray)
            {
                if (e.CloseReason == CloseReason.UserClosing)
                {
                    e.Cancel = true;
                    if (AutoLock())
                    {
                        HideToTray();
                    }
                    return;
                }
            }
            if (!exitConfirmed && !SaveBeforeExit())
            {
                e.Cancel = true;
            }
        }

        // The window disappears without a question about saving, so it looks like the app was closed
        private void HideToTray()
        {
            Hide();
            if (!settings.trayHintShown)
            {
                settings.trayHintShown = true;
                settings.Save();
                trayIcon.ShowBalloonTip(10000, PublicVar.appName + " is still running",
                    "Click here or double-click the icon in the tray to open the window. To close the app, right-click the icon and select Exit.", ToolTipIcon.Info);
            }
        }

        private bool AutoLock()
        {
            if (!settings.autoLock || string.IsNullOrEmpty(PublicVar.password.Get()))
            {
                return true;
            }
            return LockFile();
        }

        private bool LockFile(bool saveUnchanged = false)
        {
            // If only the file was changed, its new content is shown after unlocking. If it was deleted, the text exists only in the editor
            FileChange fileChange = GetFileChange();
            bool save = richTextBox.Modified || PublicVar.passwordChanged || fileChange == FileChange.Deleted
                || saveUnchanged && fileChange == FileChange.None;
            if (save && !SaveBeforeLock())
            {
                return false;
            }
            settingsToolStripMenuItem.Enabled = false;
            fileLockedPanel.Visible = true;
            return true;
        }

        // Locking clears the editor, so the text has to be saved first
        private bool SaveBeforeLock()
        {
            switch (ConfirmReplacing())
            {
                case DialogResult.Cancel:
                    return false;
                case DialogResult.No:
                    // A file saved without encryption can't be locked
                    return SaveFileAs() && !string.IsNullOrEmpty(PublicVar.password.Get());
            }
            return SaveEncryptedFile(filePath, PublicVar.password.Get(), PublicVar.keyFile, "The file is not locked because the changes can't be saved:");
        }

        private FileChange GetFileChange()
        {
            return fileSnapshot != null && !string.IsNullOrEmpty(filePath) && fileSnapshot.IsSameFile(filePath) ? fileSnapshot.GetChange() : FileChange.None;
        }

        // Yes: save the current file, No: save the text to another one. Changes made by another program must not be replaced silently
        private DialogResult ConfirmReplacing()
        {
            FileChange change = GetFileChange();
            if (change == FileChange.None)
            {
                return DialogResult.Yes;
            }
            using (FileChangedForm form = new FileChangedForm(Path.GetFileName(filePath), change == FileChange.Deleted))
            {
                if (!Visible || WindowState == FormWindowState.Minimized)
                {
                    form.StartPosition = FormStartPosition.CenterScreen;
                    form.ShowInTaskbar = true;
                }
                return form.ShowDialog(this);
            }
        }

        private void WriteEncryptedFile(string path, string text, string password, KeyFile keyFile)
        {
            if (keyFile != null && keyFile.IsSameFile(path))
            {
                throw new InvalidDataException("The encrypted file can't replace its key file.");
            }
            if (keyFile != null && keyFile.IsChanged())
            {
                // The text would be impossible to recover if the old content of the key file is lost
                throw new InvalidDataException("The key file \"" + Path.GetFileName(keyFile.FilePath) + "\" was changed after it had been selected.\n" +
                    "Restore it, or select a key file again in the Change Password window.");
            }
            string encryptedText = Task.Run(() => AES.Encrypt(text, password, keyFile)).GetAwaiter().GetResult();
            fileSnapshot = new FileSnapshot(path, SafeFile.WriteAllText(path, encryptedText, new UTF8Encoding(false)));
        }

        private bool SaveEncryptedFile(string path, string password, KeyFile keyFile, string errorMessage = "Unable to save the file:")
        {
            try
            {
                Cursor.Current = Cursors.WaitCursor;
                WriteEncryptedFile(path, richTextBox.Text, password, keyFile);
            }
            catch (Exception ex)
            {
                ShowSaveError(errorMessage, ex);
                return false;
            }
            richTextBox.Modified = false;
            PublicVar.passwordChanged = false;
            return true;
        }

        private bool SaveFile()
        {
            if (!IsPlainTextFile() && (string.IsNullOrEmpty(filePath) || string.IsNullOrEmpty(PublicVar.password.Get())))
            {
                return SaveFileAs();
            }
            switch (ConfirmReplacing())
            {
                case DialogResult.Cancel:
                    return false;
                case DialogResult.No:
                    return SaveFileAs();
            }
            if (IsPlainTextFile())
            {
                return SavePlainTextFile(filePath, richTextBox.Text);
            }
            if (!SaveEncryptedFile(filePath, PublicVar.password.Get(), PublicVar.keyFile))
            {
                return false;
            }
            StatusPanelMessage("save");
            StatusPanelFileInfo();
            return true;
        }

        private bool SaveFileAs()
        {
            if (!ShowSaveFileDialog(string.IsNullOrEmpty(filePath) ? "Unnamed.cnp" : Path.GetFileName(filePath)))
            {
                return false;
            }
            string path = saveFileDialog.FileName;
            DialogResult unencrypted = ConfirmSaveUnencrypted(path);
            if (unencrypted == DialogResult.Cancel)
            {
                return false;
            }
            if (unencrypted == DialogResult.Yes)
            {
                return SavePlainTextFile(path, richTextBox.Text);
            }
            PublicVar.openFileName = Path.GetFileName(path);
            string password = PublicVar.password.Get();
            KeyFile keyFile = PublicVar.keyFile;
            if (string.IsNullOrEmpty(password))
            {
                EnterPasswordForm enterKeyForm = new EnterPasswordForm(true)
                {
                    Owner = this
                };
                enterKeyForm.ShowDialog();
                password = PublicVar.okPressed ? TypedPassword.Value : null;
                keyFile = TypedPassword.KeyFile;
                TypedPassword.Value = null;
            }
            if (string.IsNullOrEmpty(password) || !SaveEncryptedFile(path, password, keyFile))
            {
                PublicVar.openFileName = Path.GetFileName(filePath);
                return false;
            }
            PublicVar.SetPassword(password, keyFile);
            filePath = path;
            plainTextEncoding = null;
            AddRecentFile(filePath);
            Text = PublicVar.openFileName + " – " + PublicVar.appName;
            StatusPanelMessage("save");
            StatusPanelFileInfo();
            return true;
        }

        private void ExitApp()
        {
            // Application.Exit() throws if a form is opened while it is closing the others, so offer to save before calling it
            if (SaveBeforeExit())
            {
                ExitWithoutSaving();
            }
        }

        internal void ExitWithoutSaving()
        {
            exitConfirmed = true;
            trayIcon.Visible = false;
            if (!Visible && !IsDisposed)
            {
                BeginInvoke(new Action(() =>
                {
                    if (!IsDisposed)
                    {
                        Application.Exit();
                    }
                }));
                return;
            }
            Application.Exit();
            exitConfirmed = false;
        }

        private bool SaveBeforeExit(bool hide = true)
        {
            if (richTextBox.Modified)
            {
                if (string.IsNullOrEmpty(PublicVar.openFileName))
                {
                    PublicVar.openFileName = "Unnamed.cnp";
                }
                // An empty text matters if it replaces the text of an open file
                if (!string.IsNullOrEmpty(richTextBox.Text) || !string.IsNullOrEmpty(filePath))
                {
                    string messageBoxText;
                    if (!PublicVar.passwordChanged)
                    {
                        messageBoxText = "Save file: " + "\"" + PublicVar.openFileName + "\"?";
                    }
                    else
                    {
                        messageBoxText = "Save file: " + "\"" + PublicVar.openFileName + "\" with a new password or key file?";
                    }
                    if (Visible)
                    {
                        PublicVar.messageBoxCenterParent = true;
                    }
                    else
                    {
                        PublicVar.messageBoxCenterParent = false;
                    }
                    using (new CenterWinDialog(this))
                    {
                        DialogResult res = MsgBox.Show(this, messageBoxText, PublicVar.appName, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
                        if (res == DialogResult.Yes)
                        {
                            if (!SaveFile())
                            {
                                return false;
                            }
                            if (hide)
                            {
                                settings.Save();
                                Hide();
                                trayIcon.Visible = false;
                                if (settings.clearClipboardAtClose)
                                {
                                    ClipboardHelper.TryClear();
                                }
                            }
                        }
                        if (res == DialogResult.Cancel)
                        {
                            return false;
                        }
                    }
                }
            }
            return true;
        }

        private void MainForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            SystemEvents.SessionSwitch -= SystemEvents_SessionSwitch;
            SystemEvents.PowerModeChanged -= SystemEvents_PowerModeChanged;
            if (settings.clearClipboardAtClose && !ClipboardHelper.TryClear() && e.CloseReason != CloseReason.WindowsShutDown)
            {
                MsgBox.Show("The clipboard is not cleared, because it is being used by another program.", PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void MainForm_Shown(object sender, EventArgs e)
        {
            if (exitConfirmed)
            {
                return;
            }
            Visible = true;
            UpdateEditorPadding();
            richTextBox.Modified = false;

            if (!File.Exists(AppDomain.CurrentDomain.BaseDirectory + "Crypto Notepad.settings"))
            {
                if (Visible)
                {
                    PublicVar.messageBoxCenterParent = true;
                }
                using (new CenterWinDialog(this))
                {
                    DialogResult res = MsgBox.Show(this, "Enable automatic update check at startup?\nThis action can be undone in settings.", PublicVar.appName, MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                    if (res == DialogResult.Yes)
                    {
                        settings.autoCheckUpdate = true;
                    }
                }
            }
            WindowState = settings.windowState;
            windowShown = true;
        }

        private async void MainWindow_Load(object sender, EventArgs e)
        {
            Visible = false;
            LoadSettings();
            _ = AppUpdate.DeletePreviousVersion(Application.ExecutablePath);
            statusPanelReadonlyLabel.Text = "Read-Only: " + readOnlyMainMenu.Checked.ToString();
            statusPanelWordwrapLabel.Text = "Word Wrap: " + wordWrapMainMenu.Checked.ToString();
            statusPanelPasteboardLabel.Text = "Paste Board: " + pasteBoardMainMenu.Checked.ToString();
            if (args.Length == 1 && settings.openLastFile && GetRecentFiles().FirstOrDefault() is string lastFile)
            {
                OpeningLastFile = true;
                await OpenRecentFile(lastFile);
                OpeningLastFile = false;
            }
            if (args.Length == 2) /*drag & drop to executable*/
            {
                OpenAsotiations();
            }
            if (args.Contains("/s")) /*send to*/
            {
                foreach (var arg in args)
                {
                    argsPath = arg;
                }
                SendTo();
            }
            if (args.Contains("/o"))  /*decrypt & open*/
            {
                PublicVar.openFileName = Path.GetFileName(args[1]);
                openFileDialog.FileName = Path.GetFullPath(args[1]);
                await DecryptAES();
            }
            if (args.Contains("/er")) /*encrypt and replace*/
            {
                ContextMenuEncryptReplace();
            }
            if (exitConfirmed || IsDisposed || Disposing)
            {
                return;
            }
            if (settings.autoCheckUpdate)
            {
                await CheckForUpdates(false);
            }

        }

        private void RichTextBox_SelectionChanged(object sender, EventArgs e)
        {
            UpdateToolbarButtons();
            if (richTextBox.TextLength > bigTextLength)
            {
                StartStatusPanelTimer();
            }
            else
            {
                StatusPanelCaretInfo();
            }
        }

        private void RichTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            SearchPanelKeyDown(e);

            if (e.Control && (e.KeyCode == Keys.C || e.KeyCode == Keys.X || e.KeyCode == Keys.Insert) || e.Shift && e.KeyCode == Keys.Delete)
            {
                ClipboardProgressbar();
            }
        }

        private void RichTextBox_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            bool shouldOpen = settings.openLinks == "LMB Click"
                || (settings.openLinks == "Shift+LMB" && (ModifierKeys & Keys.Shift) != 0)
                || (settings.openLinks == "Control+LMB" && (ModifierKeys & Keys.Control) != 0);
            if (!shouldOpen || string.IsNullOrWhiteSpace(e.LinkText))
            {
                return;
            }
            string address = Methods.GetLinkAddress(e.LinkText);
            if (!Methods.IsSafeLinkScheme(address))
            {
                PublicVar.messageBoxCenterParent = true;
                using (new CenterWinDialog(this))
                {
                    if (MsgBox.Show(this, "Open this link?\n\n" + e.LinkText, PublicVar.appName,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
                    {
                        return;
                    }
                }
            }
            try
            {
                Process.Start(address);
            }
            catch (Exception ex)
            {
                PublicVar.messageBoxCenterParent = true;
                using (new CenterWinDialog(this))
                {
                    MsgBox.Show(this, "Unable to open the link:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private async void RichTextBox_DragDrop(object sender, DragEventArgs e)
        {
            if (!(e.Data.GetData(DataFormats.FileDrop, false) is string[] fileList) || fileList.Length == 0)
            {
                return;
            }
            SaveConfirm();
            if (cancelPressed)
            {
                cancelPressed = false;
                return;
            }
            foreach (string file in fileList) openFileDialog.FileName = file;
            PublicVar.openFileName = Path.GetFileName(openFileDialog.FileName);
            if (!string.IsNullOrWhiteSpace(fileList[0]))
            {
                await TryToDecryptMessage(openFileDialog.FileName);
            }
        }

        private void RichTextBox_TextChanged(object sender, EventArgs e)
        {
            StartStatusPanelTimer();
            if (richTextBox.Modified)
            {
                if (!Text.Contains("*"))
                {
                    Text = Text.Insert(0, "*");
                    if (string.IsNullOrEmpty(PublicVar.openFileName) & richTextBox.TextLength > 0)
                    {
                        Text = "Unnamed.cnp" + " – " + PublicVar.appName;
                        Text = Text.Insert(0, "*");
                    }
                }
            }
        }

        private void StatusPanelLabel_TextChanged(object sender, EventArgs e)
        {
            if (statusPanelLabel.Text == "New version is available")
            {
                statusPanelLabel.IsLink = true;
            }
            else
            {
                statusPanelLabel.IsLink = false;
            }
        }

        private void StatusPanelLabel_Click(object sender, EventArgs e)
        {
            if (statusPanelLabel.Text == "New version is available")
            {
                InstallUpdate();
            }
        }

        private void ClipboardTimer_Tick(object sender, EventArgs e)
        {
            if (settings.statusPanelClipboard)
            {
                statusPanelClipboardProgressBar.Visible = true;
            }
            if (statusPanelClipboardProgressBar.Value > 0)
            {
                statusPanelClipboardProgressBar.Value--;
            }
            if (statusPanelClipboardProgressBar.Value == 0)
            {
                // If the clipboard is busy, the next tick tries again
                if (ClipboardHelper.IsBusy(this) || !ClipboardHelper.TryClear())
                {
                    return;
                }
                if (settings.statusPanelClipboard)
                {
                    statusPanelClipboardProgressBar.Visible = false;
                }
                clipboardTimer.Stop();
            }
        }
        #endregion


        #region Main Menu
        /*File*/
        private void NewMainMenu_Click(object sender, EventArgs e)
        {
            SaveConfirm();
            if (cancelPressed)
            {
                cancelPressed = false;
                return;
            }
            PublicVar.openFileName = "Unnamed.cnp";
            // The file name shows whether a password is needed
            bool fileSelected = settings.saveUnencrypted;
            if (fileSelected)
            {
                if (!ShowSaveFileDialog("Unnamed.cnp"))
                {
                    PublicVar.openFileName = Path.GetFileName(filePath);
                    return;
                }
                if (!IsEncryptedExtension(saveFileDialog.FileName))
                {
                    Encoding previousEncoding = plainTextEncoding;
                    plainTextEncoding = null;
                    if (SavePlainTextFile(saveFileDialog.FileName, ""))
                    {
                        plainTextNewLine = "\r\n";
                        richTextBox.Clear();
                        richTextBox.Modified = false;
                    }
                    else
                    {
                        plainTextEncoding = previousEncoding;
                    }
                    return;
                }
                PublicVar.openFileName = Path.GetFileName(saveFileDialog.FileName);
            }
            EnterPasswordForm enterKeyForm = new EnterPasswordForm(true)
            {
                Owner = this
            };
            enterKeyForm.ShowDialog();

            if (!PublicVar.okPressed)
            {
                PublicVar.openFileName = "";
                if (!string.IsNullOrEmpty(filePath))
                {
                    PublicVar.openFileName = Path.GetFileName(filePath);
                }
                TypedPassword.Value = null;
                PublicVar.okPressed = false;
            }
            else
            {
                if (!fileSelected && !ShowSaveFileDialog("Unnamed.cnp"))
                {
                    TypedPassword.Value = null;
                    return;
                }
                try
                {
                    WriteEncryptedFile(saveFileDialog.FileName, "", TypedPassword.Value, TypedPassword.KeyFile);
                }
                catch (Exception ex)
                {
                    ShowSaveError("Unable to create the file:", ex);
                    TypedPassword.Value = null;
                    PublicVar.openFileName = Path.GetFileName(filePath);
                    return;
                }
                richTextBox.Clear();
                PublicVar.SetPassword(TypedPassword.Value, TypedPassword.KeyFile);
                Text = Path.GetFileName(saveFileDialog.FileName) + " – " + PublicVar.appName;
                filePath = saveFileDialog.FileName;
                plainTextEncoding = null;
                AddRecentFile(filePath);
                PublicVar.openFileName = Path.GetFileName(saveFileDialog.FileName);
            }
            TypedPassword.Value = null;
        }

        private async void OpenMainMenu_Click(object sender, EventArgs e)
        {
            SaveConfirm();
            if (cancelPressed)
            {
                cancelPressed = false;
                return;
            }
            openFileDialog.FileName = "";
            openFileDialog.InitialDirectory = settings.openFromAppFolder ? AppDomain.CurrentDomain.BaseDirectory : "";
            if (openFileDialog.ShowDialog() != DialogResult.OK) return;
            {
                PublicVar.openFileName = Path.GetFileName(openFileDialog.FileName);
                await TryToDecryptMessage(openFileDialog.FileName);
            }
        }

        private async void RecentFile_Click(object sender, EventArgs e)
        {
            await OpenRecentFile((string)((ToolStripMenuItem)sender).Tag);
        }

        private async Task OpenRecentFile(string path)
        {
            if (!File.Exists(path))
            {
                PublicVar.messageBoxCenterParent = Visible;
                using (new CenterWinDialog(this))
                {
                    if (MsgBox.Show(this, "File not found: " + "\"" + path + "\"" + "\nRemove it from the list?", PublicVar.appName,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                    {
                        RemoveRecentFile(path);
                    }
                }
                return;
            }
            SaveConfirm();
            if (cancelPressed)
            {
                cancelPressed = false;
                return;
            }
            openFileDialog.FileName = path;
            PublicVar.openFileName = Path.GetFileName(path);
            await TryToDecryptMessage(path);
        }

        private void ClearRecentFiles_Click(object sender, EventArgs e)
        {
            settings.recentFiles = "";
            settings.Save();
        }

        private void SaveMainMenu_Click(object sender, EventArgs e)
        {
            SaveFile();
        }

        private void SaveAsMainMenu_Click(object sender, EventArgs e)
        {
            SaveFileAs();
        }

        private void SaveCloseFileMainMenu_Click(object sender, EventArgs e)
        {
            // The shortcut works even if the menu item has not been disabled yet
            if (!IsPlainTextFile() && (string.IsNullOrEmpty(PublicVar.password.Get()) || string.IsNullOrEmpty(filePath)))
            {
                return;
            }
            if (!SaveFile())
            {
                return;
            }
            plainTextEncoding = null;
            PublicVar.SetPassword(null, null);
            richTextBox.Clear();
            PublicVar.openFileName = "";
            filePath = "";
            Text = PublicVar.appName;
            statusPanelModifiedLabel.Text = "Modified";
            statusPanelModifiedLabel.ToolTipText = null;
            statusPanelSizeLabel.Text = "Size";
        }

        private void OpenFileLocationMainMenu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                try
                {
                    Process.Start("explorer.exe", Methods.ExplorerSelectArguments(filePath));
                }
                catch (Exception ex)
                {
                    PublicVar.messageBoxCenterParent = true;
                    using (new CenterWinDialog(this))
                    {
                        MsgBox.Show(this, "Unable to open file location:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void DeleteFileToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                PublicVar.messageBoxCenterParent = true;
                using (new CenterWinDialog(this))
                {
                    if (MsgBox.Show(this, "Delete file: " + "\"" + filePath + "\"" + " ?", PublicVar.appName,
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        try
                        {
                            File.Delete(filePath);
                        }
                        catch (Exception ex)
                        {
                            MsgBox.Show(this, "Unable to delete the file:\n" + ex.Message, PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                        RemoveRecentFile(filePath);
                        richTextBox.Clear();
                        PublicVar.SetPassword(null, null);
                        plainTextEncoding = null;
                        filePath = "";
                        UpdateToolbarButtons();
                        PublicVar.openFileName = "";
                        Text = PublicVar.appName;
                        StatusPanelTextInfo();
                        statusPanelModifiedLabel.Text = "Modified";
                        statusPanelSizeLabel.Text = "Size";
                        statusPanelModifiedLabel.ToolTipText = null;
                    }
                }
            }
        }

        private async void TryToDecryptMainMenu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(filePath))
            {
                openFileDialog.FileName = Path.GetFullPath(filePath);
                await DecryptAES();
            }
        }

        private void ExitMainMenu_Click(object sender, EventArgs e)
        {
            ExitApp();
        }
        /*File*/

        /*Edit*/
        private void EditMainMenu_DropDownOpened(object sender, EventArgs e)
        {

        }

        private void FileMainMenu_DropDownOpening(object sender, EventArgs e)
        {
            UpdateRecentFilesMenu();

            if (!string.IsNullOrEmpty(filePath))
            {
                deleteFileMainMenu.Enabled = true;
                openFileLocationMainMenu.Enabled = true;
            }
            else
            {
                deleteFileMainMenu.Enabled = false;
                openFileLocationMainMenu.Enabled = false;
            }

            if (!string.IsNullOrEmpty(PublicVar.password.Get()) && !string.IsNullOrEmpty(filePath) || IsPlainTextFile())
            {
                saveCloseFileMainMenu.Enabled = true;
            }
            else
            {
                saveCloseFileMainMenu.Enabled = false;
            }

            if (string.IsNullOrEmpty(PublicVar.password.Get()) && richTextBox.TextLength > 0 && !string.IsNullOrEmpty(filePath))
            {
                tryToDecryptMainMenu.Enabled = true;
            }
            else
            {
                tryToDecryptMainMenu.Enabled = false;
            }
        }

        private void EditMainMenu_DropDownOpening(object sender, EventArgs e)
        {
            replaceMainMenu.Enabled = !richTextBox.ReadOnly;
            if ((GetFocusedSearchTextBox()?.SelectionLength ?? richTextBox.SelectionLength) != 0)
            {
                cutMainMenu.Enabled = true;
                copyMainMenu.Enabled = true;
                deleteMainMenu.Enabled = true;
            }
            else
            {
                cutMainMenu.Enabled = false;
                copyMainMenu.Enabled = false;
                deleteMainMenu.Enabled = false;
            }
        }

        private void ToolsMainMenu_DropDownOpening(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(PublicVar.password.Get()))
            {
                changePasswordMainMenu.Enabled = false;
                lockMainMenu.Enabled = false;
            }
            else
            {
                changePasswordMainMenu.Enabled = true;
                lockMainMenu.Enabled = true;

            }
        }

        private void UndoMainMenu_Click(object sender, EventArgs e)
        {
            if (GetFocusedSearchTextBox() is TextBox textBox)
            {
                textBox.Undo();
                return;
            }
            richTextBox.Undo();
            richTextBox.DeselectAll();
        }

        public void RedoMainMenu_Click(object sender, EventArgs e)
        {
            richTextBox.Redo();
        }

        private void CutMainMenu_Click(object sender, EventArgs e)
        {
            if (GetFocusedSearchTextBox() is TextBox textBox)
            {
                textBox.Cut();
                return;
            }
            if (!richTextBox.ReadOnly)
            {
                ClipboardProgressbar(); // needs the selected text, which is deleted by cutting
                richTextBox.Cut();
            }
        }

        private void CopyMainMenu_Click(object sender, EventArgs e)
        {
            if (GetFocusedSearchTextBox() is TextBox textBox)
            {
                textBox.Copy();
                return;
            }
            richTextBox.Copy();
            ClipboardProgressbar();
        }

        private void PasteMainMenu_Click(object sender, EventArgs e)
        {
            if (richTextBox.Focused)
            {
                richTextBox.Paste(DataFormats.GetFormat(DataFormats.Text));
            }
            GetFocusedSearchTextBox()?.Paste();
        }

        private void DeleteMainMenu_Click(object sender, EventArgs e)
        {
            if (GetFocusedSearchTextBox() is TextBox textBox)
            {
                textBox.SelectedText = "";
                return;
            }
            if (!richTextBox.ReadOnly)
            {
                richTextBox.SelectedText = "";
            }
        }

        private void FindMainMenu_Click(object sender, EventArgs e)
        {
            ToggleSearchPanel(false);
        }

        private void FindNextMainMenu_Click(object sender, EventArgs e)
        {
            FindText(false);
        }

        private void FindPreviousMainMenu_Click(object sender, EventArgs e)
        {
            FindText(true);
        }

        private void ReplaceMainMenu_Click(object sender, EventArgs e)
        {
            if (!richTextBox.ReadOnly)
            {
                ToggleSearchPanel(true);
            }
        }

        private void SelectAllMainMenu_Click(object sender, EventArgs e)
        {
            if (richTextBox.Focused)
            {
                richTextBox.SelectAll();
            }
            GetFocusedSearchTextBox()?.SelectAll();
        }

        private void ClearClipboardMainMenu_Click(object sender, EventArgs e)
        {
            if (ClipboardHelper.TryGetText(out string clipboardText) && clipboardText == "")
            {
                return;
            }

            if (!ClipboardHelper.TryClear())
            {
                ClipboardHelper.ShowBusyMessage(this);
                return;
            }
            if (statusPanelClipboardProgressBar.Visible)
            {
                statusPanelClipboardProgressBar.Visible = false;
                clipboardTimer.Stop();
            }
            StatusPanelMessage("clipboard-clear");
        }

        private void ReadOnlyMainMenu_Click(object sender, EventArgs e)
        {
            richTextBox.ReadOnly = readOnlyMainMenu.Checked;
            statusPanelReadonlyLabel.Text = "Read-Only: " + readOnlyMainMenu.Checked.ToString();
        }

        private void InsertDateTimeMainMenu_Click(object sender, EventArgs e)
        {
            if (richTextBox.ReadOnly)
            {
                return;
            }
            DateTime now = DateTime.Now;
            richTextBox.SelectedText = now.ToString();
            richTextBox.Modified = true;
            if (!Text.Contains("*"))
            {
                Text = Text.Insert(0, "*");
                if (string.IsNullOrEmpty(PublicVar.openFileName) & richTextBox.TextLength > 0)
                {
                    Text = "Unnamed.cnp" + " – " + PublicVar.appName;
                    Text = Text.Insert(0, "*");
                }
            }
        }

        private void WordWrapMainMenu_Click(object sender, EventArgs e)
        {
            richTextBox.WordWrap = wordWrapMainMenu.Checked;
            settings.menuWrap = wordWrapMainMenu.Checked;
            settings.editorWrap = richTextBox.WordWrap;
            settings.Save();
            statusPanelWordwrapLabel.Text = "Word Wrap: " + wordWrapMainMenu.Checked.ToString();
        }

        private void ClearMainMenu_Click(object sender, EventArgs e)
        {
            if (!readOnlyMainMenu.Checked)
            {
                richTextBox.SelectAll();
                richTextBox.DeleteSelectedText();
            }
        }
        /*Edit*/

        /*Tools*/
        private void AlwaysOnTopMainMenu_Click(object sender, EventArgs e)
        {
            if (alwaysOnTopMainMenu.Checked)
            {
                settings.alwaysOnTop = true;
                TopMost = true;
                StatusPanelMessage("always-top-on");
            }
            else
            {
                settings.alwaysOnTop = false;
                TopMost = false;
                StatusPanelMessage("always-top-off");
            }

        }

        private void PasswordGeneratorMainMenu_Click(object sender, EventArgs e)
        {
            using (PasswordGeneratorFrom passwordGeneratorFrom = new PasswordGeneratorFrom())
            {
                passwordGeneratorFrom.ShowDialog(this);
            }
        }

        private void ChangePasswordMainMenu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(PublicVar.password.Get()))
            {
                ChangePasswordForm changePasswordForm = new ChangePasswordForm();
                changePasswordForm.ShowDialog(this);
            }
        }

        private void LockMainMenu_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(PublicVar.password.Get()))
            {
                LockFile(true);
            }
        }

        private void SettingsMainMenu_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm
            {
                Owner = this
            };
            settingsForm.ShowDialog();
        }
        /*Tools*/

        /*Paste Board*/
        string clipboardLastText = "";
        private void PasteBoardTimer_Tick(object sender, EventArgs e)
        {
            // If the clipboard is busy, the next tick tries again
            if (ClipboardHelper.IsBusy(this) || !ClipboardHelper.TryGetText(out string clipboardText))
            {
                return;
            }
            if (!string.IsNullOrEmpty(clipboardText) && clipboardLastText != clipboardText)
            {
                clipboardLastText = clipboardText;
                if (richTextBox.ReadOnly || fileLockedPanel.Visible)
                {
                    return;
                }
                if (richTextBox.Text.Length > 0)
                {
                    richTextBox.AppendText("\n\n" + clipboardText);
                    richTextBox.SelectionStart = richTextBox.Text.Length;
                    richTextBox.ScrollToCaret();
                }
                else
                {
                    richTextBox.AppendText(clipboardText);
                }
            }
        }

        private void PasteBoardMainMenu_Click(object sender, EventArgs e)
        {
            if (pasteBoardMainMenu.Checked)
            {
                // The text copied before turning on the mode must not be added
                if (!ClipboardHelper.TryClear())
                {
                    pasteBoardMainMenu.Checked = false;
                    ClipboardHelper.ShowBusyMessage(this);
                    return;
                }
                pasteBoardTimer.Start();
                statusPanelPasteboardLabel.Text = "Paste Board: " + pasteBoardMainMenu.Checked.ToString();
            }
            else
            {
                pasteBoardTimer.Stop();
                statusPanelPasteboardLabel.Text = "Paste Board: " + pasteBoardMainMenu.Checked.ToString();
            }
        }
        /*Paste Board*/

        /*Help*/
        private void DocumentationMainMenu_Click(object sender, EventArgs e)
        {
            Process.Start("https://github.com/Crypto-Notepad/Crypto-Notepad/wiki/Documentation");
        }

        private async void CheckForUpdatesMainMenu_Click(object sender, EventArgs e)
        {
            await CheckForUpdates(true);
        }

        private void AboutMainMenu_Click(object sender, EventArgs e)
        {
            AboutFrom aboutFrom = new AboutFrom();
            aboutFrom.Owner = this;
            aboutFrom.ShowDialog(this);
        }
        /*Help*/
        #endregion


        #region Editor Menu
        private void ContextMenu_Opening(object sender, CancelEventArgs e)
        {
            if (richTextBox.SelectionLength != 0)
            {
                cutContextMenu.Enabled = true;
                copyContextMenu.Enabled = true;
                deleteContextMenu.Enabled = true;
            }
            else
            {
                cutContextMenu.Enabled = false;
                copyContextMenu.Enabled = false;
                deleteContextMenu.Enabled = false;
            }
        }

        private void UndoContextMenu_Click(object sender, EventArgs e)
        {
            UndoMainMenu_Click(this, new EventArgs());
        }

        private void RedoContextMenu_Click(object sender, EventArgs e)
        {
            RedoMainMenu_Click(this, new EventArgs());
        }

        private void CutContextMenu_Click(object sender, EventArgs e)
        {
            CutMainMenu_Click(this, new EventArgs());
        }

        private void CopyContextMenu_Click(object sender, EventArgs e)
        {
            CopyMainMenu_Click(this, new EventArgs());
        }

        private void PasteContextMenu_Click(object sender, EventArgs e)
        {
            PasteMainMenu_Click(this, new EventArgs());
        }

        private void DeleteContextMenu_Click(object sender, EventArgs e)
        {
            DeleteMainMenu_Click(this, new EventArgs());
        }

        private void SelectAllContextMenu_Click(object sender, EventArgs e)
        {
            SelectAllMainMenu_Click(this, new EventArgs());
        }

        private void RightToLeftContextMenu_Click(object sender, EventArgs e)
        {
            RightToLeftMainMenu_Click(this, new EventArgs());
        }

        private void RightToLeftMainMenu_Click(object sender, EventArgs e)
        {
            bool modified = richTextBox.Modified;
            string title = Text;
            bool rightToLeft = !settings.editorRightToLeft;
            rightToLeftMainMenu.Checked = rightToLeftContextMenu.Checked = rightToLeft;
            if (rightToLeft)
            {
                string rtbTxt = richTextBox.Text;
                richTextBox.Clear();
                richTextBox.RightToLeft = RightToLeft.Yes;
                Application.DoEvents();
                richTextBox.Text = rtbTxt;
            }
            else
            {
                richTextBox.RightToLeft = RightToLeft.No;
            }
            UpdateEditorPadding(); // the editor is created again and loses it
            settings.editorRightToLeft = rightToLeft;
            richTextBox.Modified = modified;
            Text = title;
            settings.Save();
        }

        private void ClearContextMenu_Click(object sender, EventArgs e)
        {
            if (!readOnlyMainMenu.Checked)
            {
                ClearMainMenu_Click(this, new EventArgs());
            }
        }
        #endregion


        #region Toolbar
        private Dictionary<string, ToolStripMenuItem> GetToolbarCommands()
        {
            return new[]
            {
                newMainMenu, openMainMenu, saveMainMenu, saveAsMainMenu, saveCloseFileMainMenu, openFileLocationMainMenu, deleteFileMainMenu, tryToDecryptMainMenu,
                undoMainMenu, redoMainMenu, cutMainMenu, copyMainMenu, pasteMainMenu, findMainMenu, selectAllMainMenu, clearClipboardMainMenu,
                insertDateTimeMainMenu, clearMainMenu, readOnlyMainMenu, wordWrapMainMenu, alwaysOnTopMainMenu, passwordGeneratorMainMenu,
                changePasswordMainMenu, lockMainMenu, pasteBoardMainMenu, settingsMainMenu
            }.ToDictionary(item => GetMenuIcons()[item].ToString());
        }

        /// <summary>
        /// All buttons that can be shown in the toolbar, in the order of the user
        /// </summary>
        internal List<PanelItem> GetToolbarItems()
        {
            Dictionary<string, ToolStripMenuItem> commands = GetToolbarCommands();
            List<PanelItem> items = PanelItem.Parse(settings.toolbarItems, (string)settings.Properties[nameof(settings.toolbarItems)].DefaultValue);
            foreach (PanelItem item in items)
            {
                item.Text = commands[item.Name].Text.Replace("&&", "\n").Replace("&", "").Replace("\n", "&").TrimEnd('.');
                item.Icon = (AppIcon)Enum.Parse(typeof(AppIcon), item.Name);
            }
            return items;
        }

        internal void UpdateToolbarItems()
        {
            toolbarPanel.SetButtons(GetToolbarItems().Where(item => item.IsVisible).Select(GetToolbarButton));
            UpdateIcons();
            UpdateToolbarButtons();
        }

        // The buttons are not created again, because one of them can be the one that has opened the settings
        private ScaledPictureBox GetToolbarButton(PanelItem item)
        {
            if (!toolbarButtons.TryGetValue(item.Name, out ScaledPictureBox button))
            {
                button = new ScaledPictureBox
                {
                    Name = char.ToLowerInvariant(item.Name[0]) + item.Name.Substring(1) + "ToolbarButton",
                    AccessibleName = item.Text,
                    Cursor = Cursors.Hand,
                    SizeMode = PictureBoxSizeMode.CenterImage,
                    Tag = item.Icon
                };
                ToolStripMenuItem command = GetToolbarCommands()[item.Name];
                button.Click += (sender, e) =>
                {
                    command.Enabled = true; // it's updated only when the menu is opened
                    command.PerformClick();
                };
                button.MouseEnter += ToolbarPanel_MouseEnter;
                toolTip.SetToolTip(button, item.Text);
                toolbarButtons.Add(item.Name, button);
            }
            return button;
        }

        private void UpdateToolbarButtons()
        {
            foreach (ScaledPictureBox button in toolbarPanel.Buttons)
            {
                button.Enabled = IsCommandAvailable((AppIcon)button.Tag);
            }
        }

        private bool IsCommandAvailable(AppIcon command)
        {
            bool hasPassword = !string.IsNullOrEmpty(PublicVar.password.Get());
            bool hasFile = !string.IsNullOrEmpty(filePath);
            switch (command)
            {
                case AppIcon.Cut:
                case AppIcon.Copy:
                    return (GetFocusedSearchTextBox()?.SelectionLength ?? richTextBox.SelectionLength) != 0;
                case AppIcon.FileLocation:
                case AppIcon.DeleteFile:
                    return hasFile;
                case AppIcon.Key:
                case AppIcon.Lock:
                    return hasPassword;
                case AppIcon.SaveAndClose:
                    return hasPassword && hasFile || IsPlainTextFile();
                case AppIcon.Decrypt:
                    return !hasPassword && hasFile && richTextBox.TextLength > 0;
                default:
                    return true;
            }
        }

        private void CloseToolbarButton_Click(object sender, EventArgs e)
        {
            toolbarPanel.Visible = false;
            settings.toolbarVisible = false;
        }

        private void CloseToolbarButton_MouseEnter(object sender, EventArgs e)
        {
            closeToolbarButton.ForeColor = Theme.IsDark(closeToolbarButton.BackColor) ? Color.White : Color.DimGray;
        }

        // The standard color of the disabled text is black on a dark background
        private void CloseToolbarButton_Paint(object sender, PaintEventArgs e)
        {
            if (!closeToolbarButton.Enabled && Theme.IsDark(closeToolbarButton.BackColor))
            {
                e.Graphics.Clear(closeToolbarButton.BackColor);
                TextRenderer.DrawText(e.Graphics, closeToolbarButton.Text, closeToolbarButton.Font, closeToolbarButton.ClientRectangle, Color.FromArgb(110, 110, 110),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
        }

        private void CloseToolbarButton_MouseLeave(object sender, EventArgs e)
        {
            closeToolbarButton.ForeColor = Color.DarkGray;
        }

        private void ToolbarPanel_MouseEnter(object sender, EventArgs e)
        {
            UpdateToolbarButtons();
        }
        #endregion


        #region Web banner
        // It is not shown over the locked file, and never again after it is closed or the link is pressed
        private void UpdateWebBanner()
        {
            webBanner.Visible = webBannerWanted && !settings.webBannerClosed && !fileLockedPanel.Visible;
        }

        private void WebBanner_LinkClicked(object sender, EventArgs e)
        {
            Process.Start(PublicVar.webAddress);
            WebBanner_Closed(sender, e);
        }

        private void WebBanner_Closed(object sender, EventArgs e)
        {
            settings.webBannerClosed = true;
            settings.Save();
            UpdateWebBanner();
        }
        #endregion


        #region Search Panel
        private TextBox GetFocusedSearchTextBox()
        {
            return searchTextBox.Focused ? searchTextBox : replaceTextBox.Focused ? replaceTextBox : null;
        }

        private void ToggleSearchPanel(bool replace)
        {
            if (!richTextBox.Visible)
            {
                return;
            }
            if (searchPanel.Visible && replaceTextBox.Visible == replace)
            {
                CloseSearchPanel();
                return;
            }
            const int maxSearchLength = 1000;
            string selectedText = richTextBox.SelectionLength > 0 && richTextBox.SelectionLength <= maxSearchLength ? richTextBox.SelectedText : "";
            if (!searchPanel.Visible && selectedText.Length > 0 && !selectedText.Contains("\n"))
            {
                searchTextBox.Text = selectedText;
            }
            ShowReplaceControls(replace);
            searchPanel.Visible = true;
            searchTextBox.Focus();
            searchTextBox.SelectAll();
        }

        private void ShowReplaceControls(bool show)
        {
            if (replaceTextBox.Visible == show && searchPanel.Visible)
            {
                return;
            }
            int rowHeight = searchPanel.Height / searchPanel.RowCount;
            searchPanel.SuspendLayout();
            replaceTextBox.Visible = replaceButton.Visible = replaceAllButton.Visible = show;
            searchPanel.RowCount = show ? 2 : 1;
            searchPanel.Height = rowHeight * searchPanel.RowCount;
            searchPanel.ResumeLayout();
        }

        private void CloseSearchPanel()
        {
            searchTextBox.Text = "";
            replaceTextBox.Text = "";
            searchPanel.Visible = false;
            richTextBox.Focus();
            richTextBox.DeselectAll();
        }

        private void SearchPanelKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape)
            {
                CloseSearchPanel();
                e.Handled = e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter && searchPanel.Visible && !string.IsNullOrEmpty(searchTextBox.Text))
            {
                if (replaceTextBox.Focused)
                {
                    ReplaceText();
                    replaceTextBox.Focus();
                }
                else
                {
                    FindText(e.Shift);
                }
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        private void SearchTextBox_TextChanged(object sender, EventArgs e)
        {
            searchStatusLabel.Text = "";
        }

        private void SearchTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            SearchPanelKeyDown(e);
        }

        private void ReplaceTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            SearchPanelKeyDown(e);
        }

        private void SearchCloseButton_Click(object sender, EventArgs e)
        {
            CloseSearchPanel();
        }

        private void SearchCaseSensitiveCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SearchOptionsChanged();
        }

        private void SearchWholeWordCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            SearchOptionsChanged();
        }

        private void SearchRegexCheckBox_CheckedChanged(object sender, EventArgs e)
        {
            searchWholeWordCheckBox.Enabled = !searchRegexCheckBox.Checked;
            SearchOptionsChanged();
        }

        private void GoToLineMainMenu_Click(object sender, EventArgs e)
        {
            if (!richTextBox.Visible)
            {
                return;
            }
            int maxLine = richTextBox.GetLineCount();
            (int currentLine, _) = richTextBox.GetCaretPosition();
            using (Font dialogFont = new Font("Segoe UI", 9F))
            using (Form dialog = new PrivateForm
            {
                Text = "Go To Line",
                FormBorderStyle = FormBorderStyle.FixedDialog,
                StartPosition = FormStartPosition.CenterParent,
                MinimizeBox = false,
                MaximizeBox = false,
                ShowInTaskbar = false,
                AutoScaleDimensions = new SizeF(96F, 96F),
                AutoScaleMode = AutoScaleMode.Dpi,
                Font = dialogFont,
                ClientSize = new Size(260, 108)
            })
            {
                dialog.SuspendLayout();
                Label prompt = new Label
                {
                    AutoSize = true,
                    Location = new Point(12, 12),
                    Text = $"Line number (1 - {maxLine}):"
                };
                TextBox lineInput = new TextBox
                {
                    Name = "goToLineTextBox",
                    Location = new Point(12, 34),
                    Width = 236,
                    Text = currentLine.ToString()
                };
                lineInput.SelectAll();
                Button ok = new Button
                {
                    Name = "goToLineOkButton",
                    Text = "Go To",
                    DialogResult = DialogResult.OK,
                    Location = new Point(88, 68),
                    Size = new Size(76, 26)
                };
                Button cancel = new Button
                {
                    Text = "Cancel",
                    DialogResult = DialogResult.Cancel,
                    Location = new Point(172, 68),
                    Size = new Size(76, 26)
                };
                dialog.Controls.AddRange(new Control[] { prompt, lineInput, ok, cancel });
                dialog.AcceptButton = ok;
                dialog.CancelButton = cancel;
                dialog.ResumeLayout(false);
                dialog.PerformLayout();
                if (dialog.ShowDialog(this) == DialogResult.OK)
                {
                    if (int.TryParse(lineInput.Text.Trim(), out int targetLine) && richTextBox.GoToLine(targetLine))
                    {
                        richTextBox.Focus();
                        StatusPanelCaretInfo();
                    }
                    else
                    {
                        PublicVar.messageBoxCenterParent = true;
                        using (new CenterWinDialog(this))
                        {
                            MsgBox.Show(this, $"Line number must be between 1 and {maxLine}.", PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
            }
        }

        private void SearchOptionsChanged()
        {
            searchStatusLabel.Text = "";
            richTextBox.DeselectAll();
            searchTextBox.Focus();
        }

        private RichTextBoxFinds GetSearchOptions()
        {
            return (searchCaseSensitiveCheckBox.Checked ? RichTextBoxFinds.MatchCase : RichTextBoxFinds.None)
                | (searchWholeWordCheckBox.Checked ? RichTextBoxFinds.WholeWord : RichTextBoxFinds.None);
        }

        private void FindText(bool backward)
        {
            if (!searchPanel.Visible)
            {
                ToggleSearchPanel(false);
                if (searchTextBox.Text.Length == 0)
                {
                    return;
                }
            }
            if (searchTextBox.Text.Length == 0)
            {
                searchTextBox.Focus();
                return;
            }
            bool useRegex = searchRegexCheckBox.Checked;
            bool found;
            bool wrapped;
            try
            {
                found = useRegex
                    ? richTextBox.FindRegex(searchTextBox.Text, searchCaseSensitiveCheckBox.Checked, backward, out wrapped)
                    : richTextBox.FindText(searchTextBox.Text, GetSearchOptions(), backward, out wrapped);
            }
            catch (ArgumentException)
            {
                searchStatusLabel.Text = Strings.SearchInvalidRegex;
                searchTextBox.Focus();
                return;
            }
            catch (RegexMatchTimeoutException)
            {
                searchStatusLabel.Text = Strings.SearchRegexTimedOut;
                searchTextBox.Focus();
                return;
            }
            if (!found)
            {
                searchStatusLabel.Text = Strings.SearchNotFound;
                searchTextBox.Focus();
                return;
            }
            if (wrapped)
            {
                searchStatusLabel.Text = backward ? "From the end" : "From the start";
            }
            else
            {
                (int current, int total) = richTextBox.GetMatchStats(searchTextBox.Text, GetSearchOptions(), useRegex);
                searchStatusLabel.Text = total > 0 ? $"{current} / {total}" : "";
            }
            richTextBox.Focus();
        }

        private void ReplaceText()
        {
            if (richTextBox.ReadOnly || searchTextBox.Text.Length == 0)
            {
                searchTextBox.Focus();
                return;
            }
            bool replaced;
            try
            {
                replaced = searchRegexCheckBox.Checked
                    ? richTextBox.ReplaceRegexMatch(searchTextBox.Text, replaceTextBox.Text, searchCaseSensitiveCheckBox.Checked)
                    : richTextBox.ReplaceMatch(searchTextBox.Text, replaceTextBox.Text, GetSearchOptions());
            }
            catch (ArgumentException)
            {
                searchStatusLabel.Text = Strings.SearchInvalidRegex;
                searchTextBox.Focus();
                return;
            }
            catch (RegexMatchTimeoutException)
            {
                searchStatusLabel.Text = Strings.SearchRegexTimedOut;
                searchTextBox.Focus();
                return;
            }
            FindText(false);
            if (replaced && searchStatusLabel.Text == Strings.SearchNotFound)
            {
                searchStatusLabel.Text = "No more matches";
                richTextBox.Focus();
            }
        }

        private void ReplaceAll()
        {
            if (richTextBox.ReadOnly || searchTextBox.Text.Length == 0)
            {
                searchTextBox.Focus();
                return;
            }
            int count;
            try
            {
                count = searchRegexCheckBox.Checked
                    ? richTextBox.ReplaceAllRegex(searchTextBox.Text, replaceTextBox.Text, searchCaseSensitiveCheckBox.Checked)
                    : richTextBox.ReplaceAll(searchTextBox.Text, replaceTextBox.Text, GetSearchOptions());
            }
            catch (ArgumentException)
            {
                searchStatusLabel.Text = Strings.SearchInvalidRegex;
                searchTextBox.Focus();
                return;
            }
            catch (RegexMatchTimeoutException)
            {
                searchStatusLabel.Text = Strings.SearchRegexTimedOut;
                searchTextBox.Focus();
                return;
            }
            searchStatusLabel.Text = count == 0 ? Strings.SearchNotFound : "Replaced: " + count;
            richTextBox.Focus(); // Ctrl+Z has to restore the text, not the search fields
        }

        private void RichTextBox_ReadOnlyChanged(object sender, EventArgs e)
        {
            replaceTextBox.Enabled = replaceButton.Enabled = replaceAllButton.Enabled = !richTextBox.ReadOnly;
        }

        private void SearchFindNextButton_Click(object sender, EventArgs e)
        {
            FindText(false);
        }

        private void SearchFindPreviousButton_Click(object sender, EventArgs e)
        {
            FindText(true);
        }

        private void ReplaceButton_Click(object sender, EventArgs e)
        {
            ReplaceText();
        }

        private void ReplaceAllButton_Click(object sender, EventArgs e)
        {
            ReplaceAll();
        }
        #endregion


        #region AutoLock
        private void FileLockedKeyTextBox_TextChanged(object sender, EventArgs e)
        {
            if (fileLockedKeyTextBox.Text.Length > 0)
            {
                fileLockedOkButton.Enabled = true;
            }
            else
            {
                fileLockedOkButton.Enabled = false;
            }
        }

        private void FileLockedPanel_VisibleChanged(object sender, EventArgs e)
        {
            UpdateWebBanner();
            if (fileLockedPanel.Visible)
            {
                fileLockedOkButton.Left = fileLockedKeyTextBox.Right - fileLockedOkButton.Width; // scaling rounds the positions on their own
                foreach (ToolStripItem item in mainMenu.Items)
                {
                    if (item is ToolStripDropDownItem)
                        foreach (ToolStripItem dropDownItem in ((ToolStripDropDownItem)item).DropDownItems)
                        {
                            dropDownItem.Enabled = false;
                        }
                }
                if (searchPanel.Visible)
                {
                    searchTextBox.Text = "";
                    replaceTextBox.Text = "";
                    searchPanel.Visible = false;
                }
                lockedKeyFilePath = PublicVar.keyFile?.FilePath;
                PublicVar.SetPassword(null, null);
                plainTextEncoding = null;
                caretPos = richTextBox.SelectionStart;
                richTextBox.Visible = false;
                settingsToolStripMenuItem.Enabled = false;
                toolbarPanel.Enabled = false;
                mainMenu.Enabled = false;
                richTextBox.Clear();
                richTextBox.Modified = false;
                StatusPanelTextInfo();
                statusPanelModifiedLabel.Text = "Modified";
                statusPanelModifiedLabel.ToolTipText = null;
                statusPanelSizeLabel.Text = "Size";
                fileLockedKeyTextBox.Focus();
            }
            else
            {
                foreach (ToolStripItem item in mainMenu.Items)
                {
                    if (item is ToolStripDropDownItem)
                        foreach (ToolStripItem dropDownItem in ((ToolStripDropDownItem)item).DropDownItems)
                        {
                            dropDownItem.Enabled = true;
                        }
                }

                richTextBox.Visible = true;
                toolbarPanel.Enabled = true;
                searchPanel.Enabled = true;
                mainMenu.Enabled = true;
                fileLockedKeyTextBox.Text = "";
            }
        }

        private async void FileLockedOkButton_Click(object sender, EventArgs e)
        {
            await UnlockFile();
        }

        private void FileLockedCloseButton_MouseClick(object sender, MouseEventArgs e)
        {
            if (!fileLockedKeyTextBox.Enabled)
            {
                return; // the password is being checked
            }
            settingsToolStripMenuItem.Enabled = true;
            fileLockedPanel.Visible = false;
            Text = PublicVar.appName;
            filePath = "";
            PublicVar.openFileName = "";
        }

        private void FileLockedShowKey_Click(object sender, EventArgs e)
        {
            fileLockedKeyTextBox.UseSystemPasswordChar = !fileLockedKeyTextBox.UseSystemPasswordChar;
            UpdateIcons();
        }

        private void FileLockedKeyTextBox_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
            }
            if (e.KeyCode == Keys.Enter & fileLockedOkButton.Enabled)
            {
                FileLockedOkButton_Click(sender, e);
            }
        }

        private void FileLockedCloseButton_MouseEnter(object sender, EventArgs e)
        {
            fileLockedCloseButton.ForeColor = fileLockedPanel.ForeColor;
        }

        private void FileLockedCloseButton_MouseLeave(object sender, EventArgs e)
        {
            fileLockedCloseButton.ForeColor = WindowTheme.GetReadable(Color.DimGray);
        }
        #endregion


        #region Tray
        private void ResetWindowLocationTrayMenu_Click(object sender, EventArgs e)
        {
            Location = new Point(1, 1);
        }
        private void SettingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SettingsForm settingsForm = new SettingsForm
            {
                Owner = this,
                StartPosition = FormStartPosition.CenterScreen
            };
            settingsForm.ShowDialog();
        }
        private void TrayIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                if (!Visible)
                {
                    Show();
                    WindowState = currentWindowState;
                    if (!fileLockedPanel.Visible)
                    {
                        richTextBox.Visible = true;
                    }
                }
            }
        }
        private void HideWindowTrayMenu_Click(object sender, EventArgs e)
        {
            currentWindowState = WindowState;
            WindowState = FormWindowState.Minimized;
            Hide();
        }
        private void RestoreWindow()
        {
            if (!windowShown)
            {
                // The app asks for the password of the file and will be closed if it's canceled
                OwnedForms.FirstOrDefault(form => form.Visible)?.Activate();
                return;
            }
            if (!Visible)
            {
                Show();
                WindowState = currentWindowState == FormWindowState.Minimized ? FormWindowState.Normal : currentWindowState;
            }
            else if (WindowState == FormWindowState.Minimized)
            {
                WindowState = currentWindowState == FormWindowState.Minimized ? FormWindowState.Normal : currentWindowState;
            }
            if (!fileLockedPanel.Visible)
            {
                richTextBox.Visible = true;
            }
            Activate();
        }
        private void ShowWindowTrayMenu_Click(object sender, EventArgs e)
        {
            RestoreWindow();
        }
        private void ExitTrayMenu_Click(object sender, EventArgs e)
        {
            ExitApp();
        }
        private void TrayMenu_Opening(object sender, CancelEventArgs e)
        {
            if (Visible)
            {
                showWindowTrayMenu.Enabled = false;
            }
            else
            {
                showWindowTrayMenu.Enabled = true;
            }

            if (!Visible)
            {
                hideWindowTrayMenu.Enabled = false;
            }
            else
            {
                hideWindowTrayMenu.Enabled = true;
            }
        }
        #endregion


        #region Debug Menu
        private void VariablesMainMenu_Click(object sender, EventArgs e)
        {
#if DEBUG
            string formattedTime = DateTime.Now.ToString("yyyy.MM.dd hh:mm:ss");
            Debug.WriteLine("\nTime: " + formattedTime);
            Debug.WriteLine("PublicVar.openFileName: " + PublicVar.openFileName);
            Debug.WriteLine("openFileDialog.FileName " + openFileDialog.FileName);
            Debug.WriteLine("filePath: " + filePath);
            Debug.WriteLine("encryptionKey: " + PublicVar.password.Get());
            Debug.WriteLine("TypedPassword: " + TypedPassword.Value);
            Debug.WriteLine("keyChanged: " + PublicVar.passwordChanged);
            Debug.WriteLine("okPressed: " + PublicVar.okPressed);
            Debug.WriteLine("RichTextBox.Modified: " + richTextBox.Modified);
            Debug.WriteLine("EditorMenuStrip: " + contextMenu.Enabled);
            Debug.WriteLine("metadataCorrupt: " + PublicVar.metadataCorrupt);
#endif
        }







        #endregion

    }
}