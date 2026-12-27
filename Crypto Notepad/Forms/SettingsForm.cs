using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class SettingsForm : ScaledForm
    {
        // The saved values, the lists show other names in the same order
        private static readonly string[] openLinksValues = { "LMB Click", "Shift+LMB", "Control+LMB" };
        private static readonly string[] editorBorderValues = { "None", "FixedSingle", "Fixed3D" };

        internal override AppIcon? TitleIcon => AppIcon.Settings;

        Properties.Settings settings = Properties.Settings.Default;
        readonly string initialPasswordIterations = Properties.Settings.Default.PasswordIterations;
        readonly List<ColorButton> colorButtons = new List<ColorButton>();
        bool isSaving;
        bool isSelectingColor; // the colors are saved when the window is closed

        public SettingsForm()
        {
            InitializeComponent();
            CreateColorButtons();
            settingsNavigation.ItemIcons = new[] { AppIcon.General, AppIcon.ShowWindow, AppIcon.Themes, AppIcon.Editor, AppIcon.Security, AppIcon.Lock };
            iconSetComboBox.Items.AddRange(Icons.Sets);
        }


        #region Methods
        // Something else can be pasted or saved by an older version. Returns true if the text was changed, and TextChanged was raised again
        private static bool RemoveNonDigits(TextBox textBox)
        {
            string digits = new string(textBox.Text.Where(c => c >= '0' && c <= '9').ToArray());
            if (digits == textBox.Text)
            {
                return false;
            }
            textBox.Text = digits;
            textBox.SelectionStart = digits.Length;
            return true;
        }

        private void LoadSettings()
        {
            editorInsertKeyComboBox.Text = settings.insertKey;
            clearClipboardTextBox.Text = settings.clipboardClearTime == "" ? "" : settings.clipboardClearTime.Remove(settings.clipboardClearTime.Length - 1);
            editorPaddingLeftTextBox.Text = settings.editorPaddingLeft;
            editorTabWidthComboBox.Text = settings.editorTabWidth;
            editorOpenLinksWithComboBox.SelectedIndex = Array.IndexOf(openLinksValues, settings.openLinks);
            editorBorderComboBox.SelectedIndex = Array.IndexOf(editorBorderValues, settings.editorBorder);
            fontDialog.Font = settings.editorFont;
            editorFontLabel.Text = settings.editorFont.Name.ToString() + " " + settings.editorFont.Size.ToString();
            lockTimeoutTextBox.Text = settings.lockTimeout;
            autoLockOnMinimizeCheckBox.Checked = settings.autoLock;
            autoCheckUpdatesCheckBox.Checked = settings.autoCheckUpdate;
            mainMenuCheckBox.Checked = settings.mainMenuVisible;
            menuIconsCheckBox.Checked = settings.menuIcons;
            shortcutKeysCheckBox.Checked = settings.shortcutKeys;
            minimizeToTrayCheckBox.Checked = settings.minimizeToTray;
            closeToTrayCheckBox.Checked = settings.closeToTray;
            singleInstanceCheckBox.Checked = settings.singleInstance;
            clearClipboardCheckBox.Checked = settings.clearClipboardAtClose;
            trayMenuCheckBox.Checked = settings.trayMenu;
            integrateCheckBox.Checked = settings.explorerIntegrate;
            associateCheckBox.Checked = settings.explorerAssociate;
            sendToCheckBox.Checked = settings.explorerSendTo;
            hashAlgorithmComboBox.Text = settings.HashAlgorithm;
            keySizeComboBox.Text = settings.KeySize;
            passwordIterationsTextBox.Text = settings.PasswordIterations;
            openTxtUnencryptedCheckBox.Checked = settings.openTxtUnencrypted;
            saveUnencryptedCheckBox.Checked = settings.saveUnencrypted;
            openFromAppFolderCheckBox.Checked = settings.openFromAppFolder;
            openLastFileCheckBox.Checked = settings.openLastFile;
            hideFromScreenshotsCheckBox.Checked = settings.hideFromScreenshots;
            rememberKeyFileCheckBox.Checked = settings.rememberKeyFile;
            searchBorderComboBox.Text = settings.searchPanelBorder;
            toolbarBorderCheckBox.Checked = settings.toolbarBorder;
            toolbarVisibleCheckBox.Checked = settings.toolbarVisible;
            iconSetComboBox.SelectedItem = settings.iconSet;
            toolbarCloseButtonCheckBox.Checked = settings.toolbarCloseButton;
            statusPanelVisibleCheckBox.Checked = settings.statusPanelVisible;
            statusPanelLengthCheckBox.Checked = settings.statusPanelLength;
            statusPanelLinesCheckBox.Checked = settings.statusPanelLines;
            statusPanelModifiedCheckBox.Checked = settings.statusPanelModified;
            statusPanelSizeCheckBox.Checked = settings.statusPanelSize;
            statusPanelReadonlyCheckBox.Checked = settings.statusPanelReadonly;
            statusPanelWordwrapCheckBox.Checked = settings.statusPanelWordWrap;
            statusPanelPasteboardCheckBox.Checked = settings.statusPanelPasteboard;
            statusPanelClipboardCheckBox.Checked = settings.statusPanelClipboard;
            encryptionHintLabel.Visible = settings.encryptionHint;
            ShowTheme();
        }

        internal override void ApplyTheme()
        {
            base.ApplyTheme();
            if (WindowTheme.IsDark)
            {
                BackColor = Theme.Blend(WindowTheme.BackColor, Color.Black, 0.16);
            }
            settingsNavigation.BackColor = BackColor;
            ShowIcons();
        }

        protected override void OnScaled()
        {
            base.OnScaled();
            FitPages();
            ShowIcons();
        }

        // The tab control has a border and a row for the hidden tabs, so it's bigger than the space for the pages
        private void FitPages()
        {
            int left = HighDpi.Scale(150, HighDpi.StandardDpi, DeviceDpi);
            Rectangle page = settingsTabControl.DisplayRectangle;
            settingsTabControl.SetBounds(left - page.X, -page.Y, settingsTabControl.Width + ClientSize.Width - left - page.Width, settingsTabControl.Height + ClientSize.Height - page.Height);
        }

        // The pages in the list and an example of the selected set
        private void ShowIcons()
        {
            settingsNavigation.Invalidate();
            AppIcon[] icons = { AppIcon.New, AppIcon.Open, AppIcon.Save, AppIcon.Cut, AppIcon.Copy, AppIcon.Paste, AppIcon.Lock, AppIcon.Settings };
            int size = HighDpi.Scale(Icons.StandardSize, HighDpi.StandardDpi, DeviceDpi);
            Bitmap image = new Bitmap(iconsPictureBox.Width, iconsPictureBox.Height);
            using (Graphics graphics = Graphics.FromImage(image))
            {
                for (int i = 0; i < icons.Length; i++)
                {
                    using (Image icon = Icons.Get(settings.iconSet, icons[i], size, WindowTheme.BackColor, WindowTheme.ForeColor))
                    {
                        HighDpi.DrawImage(graphics, icon, new Rectangle(i * (image.Width - size) / (icons.Length - 1), (image.Height - size) / 2, size, size));
                    }
                }
            }
            iconsPictureBox.Image?.Dispose();
            iconsPictureBox.Image = image;
        }

        private void ResetSettings()
        {
            // These settings are also stored in Windows
            if (integrateCheckBox.Checked)
            {
                integrateCheckBox.Checked = false;
                IntegrateCheckBox_Click(this, EventArgs.Empty);
            }
            if (associateCheckBox.Checked)
            {
                associateCheckBox.Checked = false;
                AssociateCheckBox_Click(this, EventArgs.Empty);
            }
            if (sendToCheckBox.Checked)
            {
                sendToCheckBox.Checked = false;
                SendToCheckBox_Click(this, EventArgs.Empty);
            }
            DefaultSettings.Restore(settings);
            LoadSettings();
            MainForm main = Owner as MainForm;
            main.ApplySettings();
            main.StatusPanelTextInfo();
            main.StatusPanelFileInfo();
            PrivateForm.UpdateOpenForms();
            UpdateTheme();
        }

        // Rows of the table: the background color and the font color
        private void CreateColorButtons()
        {
            (string, ThemeColor?, ThemeColor?)[] rows =
            {
                ("Windows", ThemeColor.WindowBack, ThemeColor.WindowFore),
                ("Text fields", ThemeColor.FieldBack, null),
                ("Buttons", ThemeColor.ButtonBack, null),
                ("Editor", ThemeColor.EditorBack, ThemeColor.EditorFore),
                ("Menu and toolbar", ThemeColor.MenuBack, ThemeColor.MenuFore),
                ("Search panel", ThemeColor.SearchBack, ThemeColor.SearchFore),
                ("Status bar", ThemeColor.StatusBack, ThemeColor.StatusFore)
            };
            const int backLeft = 192, foreLeft = 286, width = 84;
            AddLabel("Background", backLeft, 6, width, ContentAlignment.MiddleCenter);
            AddLabel("Text", foreLeft, 6, width, ContentAlignment.MiddleCenter);
            int top = 32;
            foreach ((string text, ThemeColor? back, ThemeColor? fore) in rows)
            {
                AddLabel(text, -2, top, 180, ContentAlignment.MiddleLeft);
                AddColorButton(back, text + ": background", backLeft, top, width);
                AddColorButton(fore, text + ": text", foreLeft, top, width);
                top += 28;
            }
        }

        // The window is already scaled when these controls are added
        private Rectangle GetScaledBounds(int left, int top, int width)
        {
            return new Rectangle(new Point(HighDpi.Scale(new Size(left, top), HighDpi.StandardDpi, DeviceDpi)), HighDpi.Scale(new Size(width, 23), HighDpi.StandardDpi, DeviceDpi));
        }

        private void AddLabel(string text, int left, int top, int width, ContentAlignment alignment)
        {
            themeColorsGroupBox.Controls.Add(new Label { Text = text, Bounds = GetScaledBounds(left, top, width), TextAlign = alignment });
        }

        private void AddColorButton(ThemeColor? color, string description, int left, int top, int width)
        {
            if (color == null)
            {
                return;
            }
            ColorButton button = new ColorButton
            {
                Name = color + "Button",
                AccessibleName = description,
                Tag = color,
                Bounds = GetScaledBounds(left, top, width),
                TabIndex = colorButtons.Count
            };
            button.Click += ColorButton_Click;
            colorButtons.Add(button);
            themeColorsGroupBox.Controls.Add(button);
        }

        private void ShowTheme()
        {
            Theme current = Theme.GetCurrent(settings);
            foreach (ColorButton button in colorButtons)
            {
                button.BackColor = current[(ThemeColor)button.Tag];
            }
            string[] names = Theme.GetAll(settings).Select(theme => theme.Name).ToArray();
            if (!names.SequenceEqual(themeComboBox.Items.Cast<string>()))
            {
                themeComboBox.Items.Clear();
                themeComboBox.Items.AddRange(names);
            }
            themeComboBox.SelectedItem = current.Name;
            newThemeButton.Enabled = Theme.CanAdd(settings);
            renameThemeButton.Enabled = deleteThemeButton.Enabled = current.IsCustom;
        }

        private void UpdateTheme(bool onlyChanged = false)
        {
            WindowTheme.UpdateOpenForms(settings, onlyChanged);
            (Owner as MainForm).UpdateEditorPadding();
            ShowTheme();
        }

        private void SaveSettings()
        {
            isSaving = false;
            settings.Save();
            autoSaveLabel.Text = PortableSettingsProvider.IsSaved ? "Changes are saved automatically" : "Changes can't be saved to the file";
            autoSaveLabel.ForeColor = WindowTheme.GetReadable(PortableSettingsProvider.IsSaved ? Color.DimGray : Color.Firebrick);
        }

        #endregion


        #region Event Handlers
        private void SettingsForm_Load(object sender, EventArgs e)
        {
            settingsTabControl.Appearance = TabAppearance.FlatButtons;
            settingsTabControl.ItemSize = new Size(0, 1);
            settingsTabControl.SizeMode = TabSizeMode.Fixed;
            FitPages();
            settingsNavigation.SelectedIndex = 0;
            TopMost = settings.alwaysOnTop;
            settingsTabControl.TabStop = false;
            LoadSettings();
            settings.PropertyChanged += Settings_PropertyChanged;
        }

        // One action can change several settings, they are saved together after it
        private void Settings_PropertyChanged(object sender, PropertyChangedEventArgs e)
        {
            if (!isSaving && !isSelectingColor)
            {
                isSaving = true;
                BeginInvoke(new Action(SaveSettings));
            }
        }

        private void ResetLinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            using (new CenterWinDialog(this))
            {
                if (MsgBox.Show(this, "Reset all settings of this window to the default values?\n\nYour own themes and the list of recent files are kept.",
                    PublicVar.appName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                {
                    ResetSettings();
                }
            }
        }

        private void EditorPaddingLeftTextBox_Click(object sender, EventArgs e)
        {
            editorPaddingLeftTextBox.SelectAll();
        }

        private void SettingsForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            settings.PropertyChanged -= Settings_PropertyChanged;
            MainForm main = Owner as MainForm;
            if (!int.TryParse(passwordIterationsTextBox.Text, out int iterations) || iterations < 1)
            {
                settings.PasswordIterations = int.TryParse(initialPasswordIterations, out iterations) && iterations > 0 ? initialPasswordIterations : "1000";
            }
            if (string.IsNullOrWhiteSpace(editorPaddingLeftTextBox.Text))
            {
                settings.editorPaddingLeft = "0";
                main.UpdateEditorPadding();
            }
            settings.Save();
        }

        private void EditorPaddingLeftTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        private void PasswordIterationsTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void LockTimeoutTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
        #endregion


        #region Settings Events
        private void EncryptionHintLabel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                encryptionHintLabel.Visible = false;
                settings.encryptionHint = false;
            }
        }
        // The tabs are in the same order as in the list
        private void SettingsNavigation_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (settingsNavigation.SelectedIndex < 0)
            {
                return;
            }
            bool focused = settingsNavigation.Focused;
            settingsTabControl.SelectedIndex = settingsNavigation.SelectedIndex;
            if (focused)
            {
                settingsNavigation.Focus(); // the tab control moves the focus to the opened page
            }
        }

        private void SettingsTabControl_SelectedIndexChanged(object sender, EventArgs e)
        {
            settingsNavigation.SelectedIndex = settingsTabControl.SelectedIndex;
        }

        private void ToolbarVisibleCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.toolbarPanel.Visible = toolbarVisibleCheckBox.Checked;
            main.UpdateEditorPadding();
            settings.toolbarVisible = toolbarVisibleCheckBox.Checked;
        }

        private void AssociateCheckBox_Click(object sender, EventArgs e)
        {
            if (associateCheckBox.Checked)
            {
                Methods.AssociateExtension(Assembly.GetEntryAssembly().Location, "cnp");
            }
            else
            {
                Methods.DissociateExtension("cnp");
            }
            settings.explorerAssociate = associateCheckBox.Checked;
        }

        private void IntegrateCheckBox_Click(object sender, EventArgs e)
        {
            if (integrateCheckBox.Checked)
            {
                Methods.MenuIntegrate("enable");
            }
            else
            {
                Methods.MenuIntegrate("disable");
            }
            settings.explorerIntegrate = integrateCheckBox.Checked;
        }

        private void EditorPaddingLeftTextBox_TextChanged(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (RemoveNonDigits(editorPaddingLeftTextBox))
            {
                return;
            }
            if (editorPaddingLeftTextBox.Text.Length >= 1)
            {
                if (settings.editorPaddingLeft != editorPaddingLeftTextBox.Text)
                {
                    settings.editorPaddingLeft = editorPaddingLeftTextBox.Text;
                    main.UpdateEditorPadding();
                    main.richTextBox.Refresh();
                }
            }
        }

        private void LockTimeoutTextBox_TextChanged(object sender, EventArgs e)
        {
            if (RemoveNonDigits(lockTimeoutTextBox))
            {
                return;
            }
            if (lockTimeoutTextBox.Text != settings.lockTimeout)
            {
                settings.lockTimeout = lockTimeoutTextBox.Text;
            }
        }

        private void SendToCheckBox_Click(object sender, EventArgs e)
        {
            if (sendToCheckBox.Checked)
            {
                Methods.SendToShortcut();
            }
            else
            {
                string shortcutPath = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData) + @"\Microsoft\Windows\SendTo\Crypto Notepad.lnk";
                if (System.IO.File.Exists(shortcutPath))
                {
                    System.IO.File.Delete(shortcutPath);
                }
            }
            settings.explorerSendTo = sendToCheckBox.Checked;
        }

        private void EditorInsertKeyComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (settings.insertKey != editorInsertKeyComboBox.Text)
            {
                if (editorInsertKeyComboBox.Text == "Disable")
                {
                    main.insertMainMenu.ShortcutKeys = Keys.Insert;
                }
                else
                {
                    main.insertMainMenu.ShortcutKeys = Keys.None;
                }
                settings.insertKey = editorInsertKeyComboBox.Text;
            }
        }

        private void MenuIconsCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            settings.menuIcons = menuIconsCheckBox.Checked;
            main.UpdateIcons();
        }

        private void EditorFontLabel_Click(object sender, EventArgs e)
        {
            using (new CenterWinDialog(this))
            {
                if (fontDialog.ShowDialog() == DialogResult.OK)
                {
                    MainForm main = Owner as MainForm;
                    settings.editorFont = fontDialog.Font;
                    main.UpdateEditorPadding();
                    main.UpdateEditorFont();
                    editorFontLabel.Text = settings.editorFont.Name.ToString() + " " + settings.editorFont.Size.ToString();
                }
            }
        }

        private void EditorTabWidthComboBox_SelectionChangeCommitted(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            settings.editorTabWidth = editorTabWidthComboBox.SelectedItem.ToString();
            int.TryParse(settings.editorTabWidth, out int tabWidth);
            main.richTextBox.TabWidth = tabWidth;
        }

        private void KeySizeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (keySizeComboBox.Text != settings.KeySize)
            {
                settings.KeySize = keySizeComboBox.Text;
            }
        }

        private void HashAlgorithmComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (hashAlgorithmComboBox.Text != settings.HashAlgorithm)
            {
                settings.HashAlgorithm = hashAlgorithmComboBox.Text;
            }
        }

        private void FontDialog_Apply(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            settings.editorFont = fontDialog.Font;
            main.UpdateEditorPadding();
            main.UpdateEditorFont();
        }

        private void StatusPanelVisibleCheckBox_Click(object sender, EventArgs e)
        {
            Application.DoEvents();
            MainForm main = Owner as MainForm;
            main.statusPanel.Visible = statusPanelVisibleCheckBox.Checked;
            settings.statusPanelVisible = statusPanelVisibleCheckBox.Checked;
        }

        private void ToolbarBorderCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (toolbarBorderCheckBox.Checked)
            {
                main.toolbarPanel.BorderStyle = BorderStyle.FixedSingle;
            }
            else
            {
                main.toolbarPanel.BorderStyle = BorderStyle.None;
            }
            settings.toolbarBorder = toolbarBorderCheckBox.Checked;
        }

        private void MainMenuCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (mainMenuCheckBox.Checked)
            {
                main.mainMenu.Visible = true;
            }
            else
            {
                main.mainMenu.Visible = false;
            }
            settings.mainMenuVisible = mainMenuCheckBox.Checked;
        }

        private void IconSetComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string iconSet = iconSetComboBox.SelectedItem as string;
            if (iconSet != null && iconSet != settings.iconSet)
            {
                settings.iconSet = iconSet;
                (Owner as MainForm).UpdateIcons();
                UpdateTitleIcon();
                ShowIcons();
            }
        }

        private void EditorOpenLinksWithComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (editorOpenLinksWithComboBox.SelectedIndex >= 0)
            {
                settings.openLinks = openLinksValues[editorOpenLinksWithComboBox.SelectedIndex];
            }
        }

        private void AutoLockOnMinimizeCheckBox_Click(object sender, EventArgs e)
        {
            settings.autoLock = autoLockOnMinimizeCheckBox.Checked;
        }

        private void AutoCheckUpdatesCheckBox_Click(object sender, EventArgs e)
        {
            settings.autoCheckUpdate = autoCheckUpdatesCheckBox.Checked;

        }

        private void PasswordIterationsTextBox_TextChanged(object sender, EventArgs e)
        {
            // An invalid number is replaced when the window is closed
            if (int.TryParse(passwordIterationsTextBox.Text, out int iterations) && iterations > 0)
            {
                settings.PasswordIterations = passwordIterationsTextBox.Text;
            }
        }


        private void MinimizeToTrayCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (closeToTrayCheckBox.Checked == false & minimizeToTrayCheckBox.Checked == false & trayMenuCheckBox.Checked == false)
            {
                main.trayIcon.Visible = false;
            }
            if (minimizeToTrayCheckBox.Checked == true)
            {
                main.trayIcon.Visible = true;
            }
            settings.minimizeToTray = minimizeToTrayCheckBox.Checked;
        }

        private void CloseToTrayCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (closeToTrayCheckBox.Checked == false & minimizeToTrayCheckBox.Checked == false & trayMenuCheckBox.Checked == false)
            {
                main.trayIcon.Visible = false;
            }
            if (closeToTrayCheckBox.Checked == true)
            {
                main.trayIcon.Visible = true;
            }
            settings.closeToTray = closeToTrayCheckBox.Checked;
        }

        private void EditorBorderComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (editorBorderComboBox.SelectedIndex < 0)
            {
                return;
            }
            MainForm main = Owner as MainForm;
            settings.editorBorder = editorBorderValues[editorBorderComboBox.SelectedIndex];
            main.richTextBoxPanel.BorderStyle = (BorderStyle)Enum.Parse(typeof(BorderStyle), settings.editorBorder);
        }

        private void ThemeComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            string name = themeComboBox.SelectedItem as string;
            if (name != null && name != settings.theme)
            {
                Theme.Select(settings, name);
                UpdateTheme();
            }
        }

        private void NewThemeButton_Click(object sender, EventArgs e)
        {
            string name = ThemeNameForm.GetName(this, "New theme", Theme.GetFreeName(settings), null);
            if (name != null)
            {
                Theme.Add(settings, name);
                UpdateTheme();
            }
        }

        private void RenameThemeButton_Click(object sender, EventArgs e)
        {
            string name = ThemeNameForm.GetName(this, "Rename theme", settings.theme, settings.theme);
            if (name != null)
            {
                Theme.Rename(settings, name);
                ShowTheme();
            }
        }

        private void DeleteThemeButton_Click(object sender, EventArgs e)
        {
            using (new CenterWinDialog(this))
            {
                if (MsgBox.Show(this, "Delete the theme \"" + settings.theme + "\"?", PublicVar.appName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
                {
                    return;
                }
            }
            Theme.Delete(settings);
            UpdateTheme();
        }

        private void ColorButton_Click(object sender, EventArgs e)
        {
            using (new CenterWinDialog(this))
            {
                if (!Theme.GetCurrent(settings).IsCustom && !Theme.CanAdd(settings))
                {
                    MsgBox.Show(this, "The standard themes can't be changed, and you already have " + Theme.MaxCustomCount + " themes of your own.\n\nSelect one of them to change its colors, or delete one.",
                        PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ColorButton button = (ColorButton)sender;
                ThemeColor themeColor = (ThemeColor)button.Tag;
                Action undo = Theme.GetUndo(settings);
                isSelectingColor = true;
                Color? color = ColorForm.GetColor(this, button.AccessibleName, button.BackColor, newColor =>
                {
                    undo();
                    Theme.SetColor(settings, themeColor, newColor);
                    UpdateTheme(true);
                });
                undo();
                if (color != null)
                {
                    Theme.SetColor(settings, themeColor, color.Value);
                }
                UpdateTheme(true);
                isSelectingColor = false;
                SaveSettings();
            }
        }

        private void SearchBorderComboBox_SelectedIndexChanged(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.searchPanel.CellBorderStyle = (TableLayoutPanelCellBorderStyle)Enum.Parse(typeof(TableLayoutPanelCellBorderStyle), searchBorderComboBox.Text);
            settings.searchPanelBorder = searchBorderComboBox.Text;
        }

        private void ToolbarCloseButtonCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.closeToolbarButton.Visible = toolbarCloseButtonCheckBox.Checked;
            settings.toolbarCloseButton = toolbarCloseButtonCheckBox.Checked;
        }

        private void OpenFromAppFolderCheckBox_Click(object sender, EventArgs e)
        {
            settings.openFromAppFolder = openFromAppFolderCheckBox.Checked;
        }

        private void OpenLastFileCheckBox_Click(object sender, EventArgs e)
        {
            settings.openLastFile = openLastFileCheckBox.Checked;
        }

        private void HideFromScreenshotsCheckBox_Click(object sender, EventArgs e)
        {
            settings.hideFromScreenshots = hideFromScreenshotsCheckBox.Checked;
            if (!PrivateForm.UpdateOpenForms() && settings.hideFromScreenshots)
            {
                settings.hideFromScreenshots = hideFromScreenshotsCheckBox.Checked = false;
                PrivateForm.UpdateOpenForms();
                PublicVar.messageBoxCenterParent = true;
                using (new CenterWinDialog(this))
                {
                    MsgBox.Show(this, "The app can't be hidden from screenshots on this computer.", PublicVar.appName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
        }

        private void RememberKeyFileCheckBox_Click(object sender, EventArgs e)
        {
            settings.rememberKeyFile = rememberKeyFileCheckBox.Checked;
            settings.keyFilePath = settings.rememberKeyFile && PublicVar.keyFile != null ? PublicVar.keyFile.FilePath : "";
        }

        private void SingleInstanceCheckBox_Click(object sender, EventArgs e)
        {
            settings.singleInstance = singleInstanceCheckBox.Checked;
        }

        private void StatusPanelLengthCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelLengthLabel.Visible = statusPanelLengthCheckBox.Checked;
            settings.statusPanelLength = statusPanelLengthCheckBox.Checked;
            main.StatusPanelTextInfo();
        }

        private void StatusPanelLinesCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelLinesLabel.Visible = statusPanelLinesCheckBox.Checked;
            settings.statusPanelLines = statusPanelLinesCheckBox.Checked;
            main.StatusPanelTextInfo();
        }

        private void StatusPanelModifiedCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelModifiedLabel.Visible = statusPanelModifiedCheckBox.Checked;
            settings.statusPanelModified = statusPanelModifiedCheckBox.Checked;
            main.StatusPanelFileInfo();
        }

        private void StatusPanelSizeCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelSizeLabel.Visible = statusPanelSizeCheckBox.Checked;
            settings.statusPanelSize = statusPanelSizeCheckBox.Checked;
            main.StatusPanelFileInfo();
        }

        #endregion

        private void StatusPanelReadonlyCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelReadonlyLabel.Visible = statusPanelReadonlyCheckBox.Checked;
            settings.statusPanelReadonly = statusPanelReadonlyCheckBox.Checked;
            main.StatusPanelFileInfo();
        }

        private void StatusPanelWordwrapCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelWordwrapLabel.Visible = statusPanelWordwrapCheckBox.Checked;
            settings.statusPanelWordWrap = statusPanelWordwrapCheckBox.Checked;
            main.StatusPanelFileInfo();
        }

        private void StatusPanelPasteboardCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            main.statusPanelPasteboardLabel.Visible = statusPanelPasteboardCheckBox.Checked;
            settings.statusPanelPasteboard = statusPanelPasteboardCheckBox.Checked;
            main.StatusPanelFileInfo();
        }

        private void StatusPanelClipboardCheckBox_Click(object sender, EventArgs e)
        {
            settings.statusPanelClipboard = statusPanelClipboardCheckBox.Checked;
        }

        private void ClearClipboardTextBox_TextChanged(object sender, EventArgs e)
        {
            if (RemoveNonDigits(clearClipboardTextBox))
            {
                return;
            }
            settings.clipboardClearTime = int.TryParse(clearClipboardTextBox.Text + "0", out int interval) && interval > 0 ? interval.ToString() : "";
        }

        private void ClearClipboardTextBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }

        private void ClearClipboardCheckBox_Click(object sender, EventArgs e)
        {
            settings.clearClipboardAtClose = clearClipboardCheckBox.Checked;
        }

        private void TrayMenuCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            if (closeToTrayCheckBox.Checked == false & minimizeToTrayCheckBox.Checked == false & trayMenuCheckBox.Checked == false)
            {
                main.trayIcon.Visible = false;
            }
            if (trayMenuCheckBox.Checked == true)
            {
                main.trayIcon.Visible = true;
            }
            settings.trayMenu = trayMenuCheckBox.Checked;
        }

        private void ShortcutKeysCheckBox_Click(object sender, EventArgs e)
        {
            MainForm main = Owner as MainForm;
            settings.shortcutKeys = shortcutKeysCheckBox.Checked;
            main.ShortcutKeys(settings.shortcutKeys);
        }

        private void OpenTxtUnencryptedCheckBox_Click(object sender, EventArgs e)
        {
            settings.openTxtUnencrypted = openTxtUnencryptedCheckBox.Checked;
        }

        private void SaveUnencryptedCheckBox_Click(object sender, EventArgs e)
        {
            settings.saveUnencrypted = saveUnencryptedCheckBox.Checked;
        }


    }
}