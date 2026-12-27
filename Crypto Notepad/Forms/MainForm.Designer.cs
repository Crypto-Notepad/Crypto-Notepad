namespace Crypto_Notepad
{
    partial class MainForm
    {
        /// <summary>
        /// Требуется переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Обязательный метод для поддержки конструктора - не изменяйте
        /// содержимое данного метода при помощи редактора кода.
        /// </summary>
        public void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.mainMenu = new System.Windows.Forms.MenuStrip();
            this.fileMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.newMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.openMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.recentFilesMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.saveMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.saveAsMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.saveCloseFileMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.openFileLocationMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteFileMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.tryToDecryptMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.exitMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.editMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.undoMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.redoMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            this.cutMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            this.findMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.findNextMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.findPreviousMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.replaceMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            this.selectAllMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.clearClipboardMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.wordWrapMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.readOnlyMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.insertDateTimeMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            this.clearMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.viewMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.rightToLeftMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            this.toolsMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            this.mainMenuSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            this.alwaysOnTopMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.passwordGeneratorMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.changePasswordMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.lockMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.settingsMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteBoardMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.helpMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.documentationMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.checkForUpdatesMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.mainMenuSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            this.aboutMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.debugMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.variablesMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.insertMainMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.undoContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.redoContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.cutContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.copyContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.pasteContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.deleteContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.contextMenuSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.contextMenuSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            this.selectAllContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.rightToLeftContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.clearContextMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.saveFileDialog = new System.Windows.Forms.SaveFileDialog();
            this.searchPanel = new System.Windows.Forms.TableLayoutPanel();
            this.searchTextBox = new Crypto_Notepad.PrivateTextBox();
            this.searchTextPanel = new System.Windows.Forms.TableLayoutPanel();
            this.replaceTextBox = new Crypto_Notepad.PrivateTextBox();
            this.searchStatusLabel = new System.Windows.Forms.Label();
            this.searchFindPreviousButton = new System.Windows.Forms.Label();
            this.replaceButton = new System.Windows.Forms.Label();
            this.replaceAllButton = new System.Windows.Forms.Label();
            this.searchWholeWordCheckBox = new System.Windows.Forms.CheckBox();
            this.searchCaseSensitiveCheckBox = new System.Windows.Forms.CheckBox();
            this.searchCloseButton = new System.Windows.Forms.Label();
            this.searchFindNextButton = new System.Windows.Forms.Label();
            this.toolbarPanel = new System.Windows.Forms.TableLayoutPanel();
            this.closeToolbarButton = new System.Windows.Forms.Label();
            this.newToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.openToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.pasteToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.saveToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.copyToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.fileLocationToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.cutToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.deleteFileToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.tryToDecryptToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.changePasswordToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.lockToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.alwaysOnTopToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.settingsToolbarButton = new Crypto_Notepad.ScaledPictureBox();
            this.statusPanel = new System.Windows.Forms.StatusStrip();
            this.statusPanelLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelLengthLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelLinesLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelModifiedLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelSizeLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelReadonlyLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelWordwrapLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelPasteboardLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.statusPanelClipboardProgressBar = new System.Windows.Forms.ToolStripProgressBar();
            this.trayIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.trayMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.settingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.resetWindowLocationTrayMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.showWindowTrayMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.hideWindowTrayMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            this.toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            this.exitTrayMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.fileLockedPanel = new System.Windows.Forms.Panel();
            this.fileLockedCloseButton = new System.Windows.Forms.Button();
            this.fileLockedOkButton = new System.Windows.Forms.Button();
            this.fileLockedKeyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.fileLockedShowKey = new Crypto_Notepad.ScaledPictureBox();
            this.fileLockedLabel = new System.Windows.Forms.Label();
            this.toolTip = new Crypto_Notepad.ThemeToolTip(this.components);
            this.richTextBoxPanel = new System.Windows.Forms.Panel();
            this.richTextBox = new Crypto_Notepad.ExRichTextBox();
            this.statusPanelTimer = new System.Windows.Forms.Timer(this.components);
            this.lockTimer = new System.Windows.Forms.Timer(this.components);
            this.clipboardTimer = new System.Windows.Forms.Timer(this.components);
            this.pasteBoardTimer = new System.Windows.Forms.Timer(this.components);
            this.mainMenu.SuspendLayout();
            this.contextMenu.SuspendLayout();
            this.searchPanel.SuspendLayout();
            this.searchTextPanel.SuspendLayout();
            this.toolbarPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.openToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pasteToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.copyToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileLocationToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.cutToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.deleteFileToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tryToDecryptToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.changePasswordToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.lockToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.alwaysOnTopToolbarButton)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingsToolbarButton)).BeginInit();
            this.statusPanel.SuspendLayout();
            this.trayMenu.SuspendLayout();
            this.fileLockedPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileLockedShowKey)).BeginInit();
            this.richTextBoxPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainMenu
            // 
            this.mainMenu.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.mainMenu.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.mainMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fileMainMenu,
            this.editMainMenu,
            this.viewMainMenu,
            this.toolsMainMenu,
            this.helpMainMenu,
            this.debugMainMenu});
            this.mainMenu.Location = new System.Drawing.Point(0, 0);
            this.mainMenu.Name = "mainMenu";
            this.mainMenu.Padding = new System.Windows.Forms.Padding(0);
            this.mainMenu.Size = new System.Drawing.Size(593, 24);
            this.mainMenu.TabIndex = 0;
            this.mainMenu.Text = "menuStrip1";
            // 
            // fileMainMenu
            // 
            this.fileMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.newMainMenu,
            this.openMainMenu,
            this.recentFilesMainMenu,
            this.mainMenuSeparator1,
            this.saveMainMenu,
            this.saveAsMainMenu,
            this.saveCloseFileMainMenu,
            this.mainMenuSeparator2,
            this.openFileLocationMainMenu,
            this.deleteFileMainMenu,
            this.tryToDecryptMainMenu,
            this.mainMenuSeparator3,
            this.exitMainMenu});
            this.fileMainMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fileMainMenu.Name = "fileMainMenu";
            this.fileMainMenu.Size = new System.Drawing.Size(37, 24);
            this.fileMainMenu.Text = "&File";
            this.fileMainMenu.DropDownOpening += new System.EventHandler(this.FileMainMenu_DropDownOpening);
            // 
            // newMainMenu
            // 
            this.newMainMenu.Name = "newMainMenu";
            this.newMainMenu.ShortcutKeyDisplayString = "";
            this.newMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.N)));
            this.newMainMenu.Size = new System.Drawing.Size(248, 22);
            this.newMainMenu.Text = "&New";
            this.newMainMenu.Click += new System.EventHandler(this.NewMainMenu_Click);
            // 
            // openMainMenu
            // 
            this.openMainMenu.Name = "openMainMenu";
            this.openMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O)));
            this.openMainMenu.Size = new System.Drawing.Size(248, 22);
            this.openMainMenu.Text = "&Open...";
            this.openMainMenu.Click += new System.EventHandler(this.OpenMainMenu_Click);
            // 
            // recentFilesMainMenu
            // 
            this.recentFilesMainMenu.Name = "recentFilesMainMenu";
            this.recentFilesMainMenu.Size = new System.Drawing.Size(248, 22);
            this.recentFilesMainMenu.Text = "&Recent Files";
            // 
            // mainMenuSeparator1
            // 
            this.mainMenuSeparator1.Name = "mainMenuSeparator1";
            this.mainMenuSeparator1.Size = new System.Drawing.Size(245, 6);
            // 
            // saveMainMenu
            // 
            this.saveMainMenu.Name = "saveMainMenu";
            this.saveMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.S)));
            this.saveMainMenu.Size = new System.Drawing.Size(248, 22);
            this.saveMainMenu.Text = "&Save";
            this.saveMainMenu.Click += new System.EventHandler(this.SaveMainMenu_Click);
            // 
            // saveAsMainMenu
            // 
            this.saveAsMainMenu.Name = "saveAsMainMenu";
            this.saveAsMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveAsMainMenu.Size = new System.Drawing.Size(248, 22);
            this.saveAsMainMenu.Text = "Save &As...";
            this.saveAsMainMenu.Click += new System.EventHandler(this.SaveAsMainMenu_Click);
            // 
            // saveCloseFileMainMenu
            // 
            this.saveCloseFileMainMenu.Name = "saveCloseFileMainMenu";
            this.saveCloseFileMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Alt | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.S)));
            this.saveCloseFileMainMenu.Size = new System.Drawing.Size(248, 22);
            this.saveCloseFileMainMenu.Text = "Save && &Close File";
            this.saveCloseFileMainMenu.Click += new System.EventHandler(this.SaveCloseFileMainMenu_Click);
            // 
            // mainMenuSeparator2
            // 
            this.mainMenuSeparator2.Name = "mainMenuSeparator2";
            this.mainMenuSeparator2.Size = new System.Drawing.Size(245, 6);
            // 
            // openFileLocationMainMenu
            // 
            this.openFileLocationMainMenu.Name = "openFileLocationMainMenu";
            this.openFileLocationMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.O)));
            this.openFileLocationMainMenu.Size = new System.Drawing.Size(248, 22);
            this.openFileLocationMainMenu.Text = "Open File &Location";
            this.openFileLocationMainMenu.Click += new System.EventHandler(this.OpenFileLocationMainMenu_Click);
            // 
            // deleteFileMainMenu
            // 
            this.deleteFileMainMenu.Name = "deleteFileMainMenu";
            this.deleteFileMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.D)));
            this.deleteFileMainMenu.Size = new System.Drawing.Size(248, 22);
            this.deleteFileMainMenu.Text = "&Delete File";
            this.deleteFileMainMenu.Click += new System.EventHandler(this.DeleteFileToolStripMenuItem_Click);
            // 
            // tryToDecryptMainMenu
            // 
            this.tryToDecryptMainMenu.Name = "tryToDecryptMainMenu";
            this.tryToDecryptMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.E)));
            this.tryToDecryptMainMenu.Size = new System.Drawing.Size(248, 22);
            this.tryToDecryptMainMenu.Text = "&Try to Decrypt";
            this.tryToDecryptMainMenu.Click += new System.EventHandler(this.TryToDecryptMainMenu_Click);
            // 
            // mainMenuSeparator3
            // 
            this.mainMenuSeparator3.Name = "mainMenuSeparator3";
            this.mainMenuSeparator3.Size = new System.Drawing.Size(245, 6);
            // 
            // exitMainMenu
            // 
            this.exitMainMenu.Name = "exitMainMenu";
            this.exitMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Q)));
            this.exitMainMenu.Size = new System.Drawing.Size(248, 22);
            this.exitMainMenu.Text = "E&xit";
            this.exitMainMenu.Click += new System.EventHandler(this.ExitMainMenu_Click);
            // 
            // editMainMenu
            // 
            this.editMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.undoMainMenu,
            this.redoMainMenu,
            this.mainMenuSeparator4,
            this.cutMainMenu,
            this.copyMainMenu,
            this.pasteMainMenu,
            this.deleteMainMenu,
            this.clearClipboardMainMenu,
            this.mainMenuSeparator5,
            this.findMainMenu,
            this.findNextMainMenu,
            this.findPreviousMainMenu,
            this.replaceMainMenu,
            this.mainMenuSeparator6,
            this.selectAllMainMenu,
            this.insertDateTimeMainMenu,
            this.clearMainMenu,
            this.mainMenuSeparator7,
            this.readOnlyMainMenu});
            this.editMainMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.editMainMenu.Name = "editMainMenu";
            this.editMainMenu.Size = new System.Drawing.Size(39, 24);
            this.editMainMenu.Text = "&Edit";
            this.editMainMenu.DropDownOpening += new System.EventHandler(this.EditMainMenu_DropDownOpening);
            this.editMainMenu.DropDownOpened += new System.EventHandler(this.EditMainMenu_DropDownOpened);
            // 
            // undoMainMenu
            // 
            this.undoMainMenu.Name = "undoMainMenu";
            this.undoMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Z)));
            this.undoMainMenu.Size = new System.Drawing.Size(198, 22);
            this.undoMainMenu.Text = "&Undo";
            this.undoMainMenu.Click += new System.EventHandler(this.UndoMainMenu_Click);
            // 
            // redoMainMenu
            // 
            this.redoMainMenu.Name = "redoMainMenu";
            this.redoMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Y)));
            this.redoMainMenu.Size = new System.Drawing.Size(198, 22);
            this.redoMainMenu.Text = "&Redo";
            this.redoMainMenu.Click += new System.EventHandler(this.RedoMainMenu_Click);
            // 
            // mainMenuSeparator4
            // 
            this.mainMenuSeparator4.Name = "mainMenuSeparator4";
            this.mainMenuSeparator4.Size = new System.Drawing.Size(195, 6);
            // 
            // cutMainMenu
            // 
            this.cutMainMenu.Enabled = false;
            this.cutMainMenu.Name = "cutMainMenu";
            this.cutMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.X)));
            this.cutMainMenu.Size = new System.Drawing.Size(198, 22);
            this.cutMainMenu.Text = "Cu&t";
            this.cutMainMenu.Click += new System.EventHandler(this.CutMainMenu_Click);
            // 
            // copyMainMenu
            // 
            this.copyMainMenu.Enabled = false;
            this.copyMainMenu.Name = "copyMainMenu";
            this.copyMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.C)));
            this.copyMainMenu.Size = new System.Drawing.Size(198, 22);
            this.copyMainMenu.Text = "&Copy";
            this.copyMainMenu.Click += new System.EventHandler(this.CopyMainMenu_Click);
            // 
            // pasteMainMenu
            // 
            this.pasteMainMenu.Name = "pasteMainMenu";
            this.pasteMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.V)));
            this.pasteMainMenu.Size = new System.Drawing.Size(198, 22);
            this.pasteMainMenu.Text = "&Paste";
            this.pasteMainMenu.Click += new System.EventHandler(this.PasteMainMenu_Click);
            // 
            // deleteMainMenu
            // 
            this.deleteMainMenu.Enabled = false;
            this.deleteMainMenu.Name = "deleteMainMenu";
            this.deleteMainMenu.ShortcutKeyDisplayString = "Del";
            this.deleteMainMenu.Size = new System.Drawing.Size(198, 22);
            this.deleteMainMenu.Text = "&Delete";
            this.deleteMainMenu.Click += new System.EventHandler(this.DeleteMainMenu_Click);
            // 
            // mainMenuSeparator5
            // 
            this.mainMenuSeparator5.Name = "mainMenuSeparator5";
            this.mainMenuSeparator5.Size = new System.Drawing.Size(195, 6);
            // 
            // findMainMenu
            // 
            this.findMainMenu.Name = "findMainMenu";
            this.findMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.F)));
            this.findMainMenu.Size = new System.Drawing.Size(198, 22);
            this.findMainMenu.Text = "&Find...";
            this.findMainMenu.Click += new System.EventHandler(this.FindMainMenu_Click);
            // 
            // findNextMainMenu
            // 
            this.findNextMainMenu.Name = "findNextMainMenu";
            this.findNextMainMenu.ShortcutKeys = System.Windows.Forms.Keys.F3;
            this.findNextMainMenu.Size = new System.Drawing.Size(198, 22);
            this.findNextMainMenu.Text = "Find &Next";
            this.findNextMainMenu.Click += new System.EventHandler(this.FindNextMainMenu_Click);
            // 
            // findPreviousMainMenu
            // 
            this.findPreviousMainMenu.Name = "findPreviousMainMenu";
            this.findPreviousMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.F3)));
            this.findPreviousMainMenu.Size = new System.Drawing.Size(198, 22);
            this.findPreviousMainMenu.Text = "Find Pre&vious";
            this.findPreviousMainMenu.Click += new System.EventHandler(this.FindPreviousMainMenu_Click);
            // 
            // replaceMainMenu
            // 
            this.replaceMainMenu.Name = "replaceMainMenu";
            this.replaceMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.H)));
            this.replaceMainMenu.Size = new System.Drawing.Size(198, 22);
            this.replaceMainMenu.Text = "R&eplace...";
            this.replaceMainMenu.Click += new System.EventHandler(this.ReplaceMainMenu_Click);
            // 
            // mainMenuSeparator6
            // 
            this.mainMenuSeparator6.Name = "mainMenuSeparator6";
            this.mainMenuSeparator6.Size = new System.Drawing.Size(195, 6);
            // 
            // selectAllMainMenu
            // 
            this.selectAllMainMenu.Name = "selectAllMainMenu";
            this.selectAllMainMenu.ShortcutKeyDisplayString = "";
            this.selectAllMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.A)));
            this.selectAllMainMenu.Size = new System.Drawing.Size(198, 22);
            this.selectAllMainMenu.Text = "Select &All";
            this.selectAllMainMenu.Click += new System.EventHandler(this.SelectAllMainMenu_Click);
            // 
            // clearClipboardMainMenu
            // 
            this.clearClipboardMainMenu.Name = "clearClipboardMainMenu";
            this.clearClipboardMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.D)));
            this.clearClipboardMainMenu.Size = new System.Drawing.Size(198, 22);
            this.clearClipboardMainMenu.Text = "Clear Clip&board";
            this.clearClipboardMainMenu.Click += new System.EventHandler(this.ClearClipboardMainMenu_Click);
            // 
            // wordWrapMainMenu
            // 
            this.wordWrapMainMenu.Checked = true;
            this.wordWrapMainMenu.CheckOnClick = true;
            this.wordWrapMainMenu.CheckState = System.Windows.Forms.CheckState.Checked;
            this.wordWrapMainMenu.Name = "wordWrapMainMenu";
            this.wordWrapMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W)));
            this.wordWrapMainMenu.Size = new System.Drawing.Size(198, 22);
            this.wordWrapMainMenu.Text = "&Word Wrap";
            this.wordWrapMainMenu.Click += new System.EventHandler(this.WordWrapMainMenu_Click);
            // 
            // readOnlyMainMenu
            // 
            this.readOnlyMainMenu.CheckOnClick = true;
            this.readOnlyMainMenu.Name = "readOnlyMainMenu";
            this.readOnlyMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.R)));
            this.readOnlyMainMenu.Size = new System.Drawing.Size(198, 22);
            this.readOnlyMainMenu.Text = "Read-&Only";
            this.readOnlyMainMenu.Click += new System.EventHandler(this.ReadOnlyMainMenu_Click);
            // 
            // insertDateTimeMainMenu
            // 
            this.insertDateTimeMainMenu.Name = "insertDateTimeMainMenu";
            this.insertDateTimeMainMenu.ShortcutKeys = System.Windows.Forms.Keys.F5;
            this.insertDateTimeMainMenu.Size = new System.Drawing.Size(198, 22);
            this.insertDateTimeMainMenu.Text = "&Insert Date Time";
            this.insertDateTimeMainMenu.Click += new System.EventHandler(this.InsertDateTimeMainMenu_Click);
            // 
            // mainMenuSeparator7
            // 
            this.mainMenuSeparator7.Name = "mainMenuSeparator7";
            this.mainMenuSeparator7.Size = new System.Drawing.Size(195, 6);
            // 
            // clearMainMenu
            // 
            this.clearMainMenu.Name = "clearMainMenu";
            this.clearMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Delete)));
            this.clearMainMenu.Size = new System.Drawing.Size(198, 22);
            this.clearMainMenu.Text = "Clear Te&xt";
            this.clearMainMenu.Click += new System.EventHandler(this.ClearMainMenu_Click);
            // 
            // viewMainMenu
            // 
            this.viewMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.wordWrapMainMenu,
            this.rightToLeftMainMenu,
            this.mainMenuSeparator9,
            this.alwaysOnTopMainMenu});
            this.viewMainMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.viewMainMenu.Name = "viewMainMenu";
            this.viewMainMenu.Size = new System.Drawing.Size(44, 24);
            this.viewMainMenu.Text = "&View";
            // 
            // rightToLeftMainMenu
            // 
            this.rightToLeftMainMenu.Name = "rightToLeftMainMenu";
            this.rightToLeftMainMenu.Size = new System.Drawing.Size(198, 22);
            this.rightToLeftMainMenu.Text = "&Right-to-Left Reading";
            this.rightToLeftMainMenu.Click += new System.EventHandler(this.RightToLeftMainMenu_Click);
            // 
            // mainMenuSeparator9
            // 
            this.mainMenuSeparator9.Name = "mainMenuSeparator9";
            this.mainMenuSeparator9.Size = new System.Drawing.Size(195, 6);
            // 
            // toolsMainMenu
            // 
            this.toolsMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.passwordGeneratorMainMenu,
            this.changePasswordMainMenu,
            this.lockMainMenu,
            this.mainMenuSeparator10,
            this.pasteBoardMainMenu,
            this.mainMenuSeparator11,
            this.settingsMainMenu});
            this.toolsMainMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.toolsMainMenu.Name = "toolsMainMenu";
            this.toolsMainMenu.Size = new System.Drawing.Size(46, 24);
            this.toolsMainMenu.Text = "&Tools";
            this.toolsMainMenu.DropDownOpening += new System.EventHandler(this.ToolsMainMenu_DropDownOpening);
            // 
            // alwaysOnTopMainMenu
            // 
            this.alwaysOnTopMainMenu.CheckOnClick = true;
            this.alwaysOnTopMainMenu.Name = "alwaysOnTopMainMenu";
            this.alwaysOnTopMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.T)));
            this.alwaysOnTopMainMenu.Size = new System.Drawing.Size(245, 22);
            this.alwaysOnTopMainMenu.Text = "Always on &Top";
            this.alwaysOnTopMainMenu.Click += new System.EventHandler(this.AlwaysOnTopMainMenu_Click);
            // 
            // passwordGeneratorMainMenu
            // 
            this.passwordGeneratorMainMenu.Name = "passwordGeneratorMainMenu";
            this.passwordGeneratorMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.P)));
            this.passwordGeneratorMainMenu.Size = new System.Drawing.Size(245, 22);
            this.passwordGeneratorMainMenu.Text = "Password &Generator";
            this.passwordGeneratorMainMenu.Click += new System.EventHandler(this.PasswordGeneratorMainMenu_Click);
            // 
            // changePasswordMainMenu
            // 
            this.changePasswordMainMenu.Name = "changePasswordMainMenu";
            this.changePasswordMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.P)));
            this.changePasswordMainMenu.Size = new System.Drawing.Size(245, 22);
            this.changePasswordMainMenu.Text = "&Change Password...";
            this.changePasswordMainMenu.Click += new System.EventHandler(this.ChangePasswordMainMenu_Click);
            // 
            // lockMainMenu
            // 
            this.lockMainMenu.Name = "lockMainMenu";
            this.lockMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.L)));
            this.lockMainMenu.Size = new System.Drawing.Size(245, 22);
            this.lockMainMenu.Text = "&Lock";
            this.lockMainMenu.Click += new System.EventHandler(this.LockMainMenu_Click);
            // 
            // settingsMainMenu
            // 
            this.settingsMainMenu.Name = "settingsMainMenu";
            this.settingsMainMenu.ShortcutKeyDisplayString = "";
            this.settingsMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.T)));
            this.settingsMainMenu.Size = new System.Drawing.Size(245, 22);
            this.settingsMainMenu.Text = "&Settings";
            this.settingsMainMenu.Click += new System.EventHandler(this.SettingsMainMenu_Click);
            // 
            // pasteBoardMainMenu
            // 
            this.pasteBoardMainMenu.CheckOnClick = true;
            this.pasteBoardMainMenu.Name = "pasteBoardMainMenu";
            this.pasteBoardMainMenu.Size = new System.Drawing.Size(245, 22);
            this.pasteBoardMainMenu.Text = "Use as Paste &Board";
            this.pasteBoardMainMenu.Click += new System.EventHandler(this.PasteBoardMainMenu_Click);
            // 
            // mainMenuSeparator10
            // 
            this.mainMenuSeparator10.Name = "mainMenuSeparator10";
            this.mainMenuSeparator10.Size = new System.Drawing.Size(242, 6);
            // 
            // mainMenuSeparator11
            // 
            this.mainMenuSeparator11.Name = "mainMenuSeparator11";
            this.mainMenuSeparator11.Size = new System.Drawing.Size(242, 6);
            // 
            // helpMainMenu
            // 
            this.helpMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.documentationMainMenu,
            this.checkForUpdatesMainMenu,
            this.mainMenuSeparator8,
            this.aboutMainMenu});
            this.helpMainMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.helpMainMenu.Name = "helpMainMenu";
            this.helpMainMenu.Size = new System.Drawing.Size(44, 24);
            this.helpMainMenu.Text = "&Help";
            // 
            // documentationMainMenu
            // 
            this.documentationMainMenu.Name = "documentationMainMenu";
            this.documentationMainMenu.ShortcutKeys = System.Windows.Forms.Keys.F1;
            this.documentationMainMenu.Size = new System.Drawing.Size(222, 22);
            this.documentationMainMenu.Text = "&Documentation";
            this.documentationMainMenu.Click += new System.EventHandler(this.DocumentationMainMenu_Click);
            // 
            // checkForUpdatesMainMenu
            // 
            this.checkForUpdatesMainMenu.Name = "checkForUpdatesMainMenu";
            this.checkForUpdatesMainMenu.RightToLeftAutoMirrorImage = true;
            this.checkForUpdatesMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.U)));
            this.checkForUpdatesMainMenu.Size = new System.Drawing.Size(222, 22);
            this.checkForUpdatesMainMenu.Text = "&Check for Updates...";
            this.checkForUpdatesMainMenu.Click += new System.EventHandler(this.CheckForUpdatesMainMenu_Click);
            // 
            // mainMenuSeparator8
            // 
            this.mainMenuSeparator8.ForeColor = System.Drawing.SystemColors.ControlText;
            this.mainMenuSeparator8.Name = "mainMenuSeparator8";
            this.mainMenuSeparator8.Size = new System.Drawing.Size(219, 6);
            // 
            // aboutMainMenu
            // 
            this.aboutMainMenu.BackColor = System.Drawing.SystemColors.Control;
            this.aboutMainMenu.Name = "aboutMainMenu";
            this.aboutMainMenu.ShortcutKeyDisplayString = "";
            this.aboutMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)(((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift) 
            | System.Windows.Forms.Keys.A)));
            this.aboutMainMenu.Size = new System.Drawing.Size(222, 22);
            this.aboutMainMenu.Text = "&About";
            this.aboutMainMenu.Click += new System.EventHandler(this.AboutMainMenu_Click);
            // 
            // debugMainMenu
            // 
            this.debugMainMenu.Alignment = System.Windows.Forms.ToolStripItemAlignment.Right;
            this.debugMainMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.variablesMainMenu,
            this.insertMainMenu});
            this.debugMainMenu.Name = "debugMainMenu";
            this.debugMainMenu.Size = new System.Drawing.Size(54, 24);
            this.debugMainMenu.Text = "Debug";
            this.debugMainMenu.Visible = false;
            // 
            // variablesMainMenu
            // 
            this.variablesMainMenu.Name = "variablesMainMenu";
            this.variablesMainMenu.ShortcutKeys = ((System.Windows.Forms.Keys)((System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Space)));
            this.variablesMainMenu.Size = new System.Drawing.Size(215, 22);
            this.variablesMainMenu.Text = "Main variables";
            this.variablesMainMenu.Click += new System.EventHandler(this.VariablesMainMenu_Click);
            // 
            // insertMainMenu
            // 
            this.insertMainMenu.Name = "insertMainMenu";
            this.insertMainMenu.Size = new System.Drawing.Size(215, 22);
            this.insertMainMenu.Text = "Insert";
            this.insertMainMenu.Visible = false;
            // 
            // contextMenu
            // 
            this.contextMenu.BackColor = System.Drawing.SystemColors.Control;
            this.contextMenu.Font = new System.Drawing.Font("Tahoma", 9F);
            this.contextMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.undoContextMenu,
            this.redoContextMenu,
            this.contextMenuSeparator1,
            this.cutContextMenu,
            this.copyContextMenu,
            this.pasteContextMenu,
            this.deleteContextMenu,
            this.contextMenuSeparator2,
            this.selectAllContextMenu,
            this.clearContextMenu,
            this.contextMenuSeparator3,
            this.rightToLeftContextMenu});
            this.contextMenu.Name = "contextMenuStrip1";
            this.contextMenu.Size = new System.Drawing.Size(185, 214);
            this.contextMenu.Opening += new System.ComponentModel.CancelEventHandler(this.ContextMenu_Opening);
            // 
            // undoContextMenu
            // 
            this.undoContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.undoContextMenu.Name = "undoContextMenu";
            this.undoContextMenu.Size = new System.Drawing.Size(184, 22);
            this.undoContextMenu.Text = "&Undo";
            this.undoContextMenu.Click += new System.EventHandler(this.UndoContextMenu_Click);
            // 
            // redoContextMenu
            // 
            this.redoContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.redoContextMenu.Name = "redoContextMenu";
            this.redoContextMenu.Size = new System.Drawing.Size(184, 22);
            this.redoContextMenu.Text = "&Redo";
            this.redoContextMenu.Click += new System.EventHandler(this.RedoContextMenu_Click);
            // 
            // contextMenuSeparator1
            // 
            this.contextMenuSeparator1.Name = "contextMenuSeparator1";
            this.contextMenuSeparator1.Size = new System.Drawing.Size(181, 6);
            // 
            // cutContextMenu
            // 
            this.cutContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.cutContextMenu.Name = "cutContextMenu";
            this.cutContextMenu.Size = new System.Drawing.Size(184, 22);
            this.cutContextMenu.Text = "Cu&t";
            this.cutContextMenu.Click += new System.EventHandler(this.CutContextMenu_Click);
            // 
            // copyContextMenu
            // 
            this.copyContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.copyContextMenu.Name = "copyContextMenu";
            this.copyContextMenu.Size = new System.Drawing.Size(184, 22);
            this.copyContextMenu.Text = "&Copy";
            this.copyContextMenu.Click += new System.EventHandler(this.CopyContextMenu_Click);
            // 
            // pasteContextMenu
            // 
            this.pasteContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.pasteContextMenu.Name = "pasteContextMenu";
            this.pasteContextMenu.Size = new System.Drawing.Size(184, 22);
            this.pasteContextMenu.Text = "&Paste";
            this.pasteContextMenu.Click += new System.EventHandler(this.PasteContextMenu_Click);
            // 
            // deleteContextMenu
            // 
            this.deleteContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.deleteContextMenu.Name = "deleteContextMenu";
            this.deleteContextMenu.Size = new System.Drawing.Size(184, 22);
            this.deleteContextMenu.Text = "&Delete";
            this.deleteContextMenu.Click += new System.EventHandler(this.DeleteContextMenu_Click);
            // 
            // contextMenuSeparator2
            // 
            this.contextMenuSeparator2.Name = "contextMenuSeparator2";
            this.contextMenuSeparator2.Size = new System.Drawing.Size(181, 6);
            // 
            // contextMenuSeparator3
            // 
            this.contextMenuSeparator3.Name = "contextMenuSeparator3";
            this.contextMenuSeparator3.Size = new System.Drawing.Size(181, 6);
            // 
            // selectAllContextMenu
            // 
            this.selectAllContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.selectAllContextMenu.Name = "selectAllContextMenu";
            this.selectAllContextMenu.Size = new System.Drawing.Size(184, 22);
            this.selectAllContextMenu.Text = "Select &All";
            this.selectAllContextMenu.Click += new System.EventHandler(this.SelectAllContextMenu_Click);
            // 
            // rightToLeftContextMenu
            // 
            this.rightToLeftContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.rightToLeftContextMenu.Name = "rightToLeftContextMenu";
            this.rightToLeftContextMenu.Size = new System.Drawing.Size(184, 22);
            this.rightToLeftContextMenu.Text = "Right-to-&Left Reading";
            this.rightToLeftContextMenu.Click += new System.EventHandler(this.RightToLeftContextMenu_Click);
            // 
            // clearContextMenu
            // 
            this.clearContextMenu.ForeColor = System.Drawing.SystemColors.ControlText;
            this.clearContextMenu.Name = "clearContextMenu";
            this.clearContextMenu.Size = new System.Drawing.Size(184, 22);
            this.clearContextMenu.Text = "Clear Te&xt";
            this.clearContextMenu.Click += new System.EventHandler(this.ClearContextMenu_Click);
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Crypto Notepad (*.cnp)|*.cnp|All files (*.*)|*.*";
            // 
            // saveFileDialog
            // 
            this.saveFileDialog.Filter = "Crypto Notepad (*.cnp)|*.cnp|Normal text file (*.txt)|*.txt|All Files (*.*)|*.*";
            // 
            // searchPanel
            // 
            this.searchPanel.BackColor = System.Drawing.Color.White;
            this.searchPanel.ColumnCount = 6;
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 104F));
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 100F));
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 80F));
            this.searchPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 22F));
            this.searchPanel.Controls.Add(this.searchTextPanel, 0, 0);
            this.searchPanel.Controls.Add(this.searchCaseSensitiveCheckBox, 1, 0);
            this.searchPanel.Controls.Add(this.searchWholeWordCheckBox, 2, 0);
            this.searchPanel.Controls.Add(this.searchFindPreviousButton, 3, 0);
            this.searchPanel.Controls.Add(this.searchFindNextButton, 4, 0);
            this.searchPanel.Controls.Add(this.searchCloseButton, 5, 0);
            this.searchPanel.Controls.Add(this.replaceTextBox, 0, 1);
            this.searchPanel.Controls.Add(this.replaceButton, 3, 1);
            this.searchPanel.Controls.Add(this.replaceAllButton, 4, 1);
            this.searchPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.searchPanel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchPanel.ForeColor = System.Drawing.Color.Black;
            this.searchPanel.Location = new System.Drawing.Point(0, 318);
            this.searchPanel.Name = "searchPanel";
            this.searchPanel.RowCount = 1;
            this.searchPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchPanel.Size = new System.Drawing.Size(593, 25);
            this.searchPanel.TabIndex = 17;
            this.searchPanel.Visible = false;
            // 
            // searchTextPanel
            // 
            this.searchTextPanel.ColumnCount = 2;
            this.searchTextPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchTextPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.AutoSize));
            this.searchTextPanel.Controls.Add(this.searchTextBox, 0, 0);
            this.searchTextPanel.Controls.Add(this.searchStatusLabel, 1, 0);
            this.searchTextPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchTextPanel.Margin = new System.Windows.Forms.Padding(0);
            this.searchTextPanel.Name = "searchTextPanel";
            this.searchTextPanel.RowCount = 1;
            this.searchTextPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.searchTextPanel.TabIndex = 9;
            // 
            // searchTextBox
            // 
            this.searchTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.searchTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.searchTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.searchTextBox.ForeColor = System.Drawing.Color.Black;
            this.searchTextBox.Location = new System.Drawing.Point(3, 5);
            this.searchTextBox.Hint = "Find";
            this.searchTextBox.Name = "searchTextBox";
            this.searchTextBox.Size = new System.Drawing.Size(289, 15);
            this.searchTextBox.TabIndex = 9;
            this.searchTextBox.TextChanged += new System.EventHandler(this.SearchTextBox_TextChanged);
            this.searchTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.SearchTextBox_KeyDown);
            // 
            // replaceTextBox
            // 
            this.replaceTextBox.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right)));
            this.replaceTextBox.BackColor = System.Drawing.SystemColors.Control;
            this.replaceTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.replaceTextBox.ForeColor = System.Drawing.Color.Black;
            this.replaceTextBox.Location = new System.Drawing.Point(3, 30);
            this.replaceTextBox.Hint = "Replace with";
            this.replaceTextBox.Name = "replaceTextBox";
            this.replaceTextBox.Size = new System.Drawing.Size(289, 15);
            this.replaceTextBox.TabIndex = 10;
            this.replaceTextBox.Visible = false;
            this.replaceTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.ReplaceTextBox_KeyDown);
            // 
            // searchStatusLabel
            // 
            this.searchStatusLabel.AutoSize = true;
            this.searchStatusLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchStatusLabel.Name = "searchStatusLabel";
            this.searchStatusLabel.TabIndex = 18;
            this.searchStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // searchWholeWordCheckBox
            // 
            this.searchWholeWordCheckBox.AutoSize = true;
            this.searchWholeWordCheckBox.BackColor = System.Drawing.Color.Transparent;
            this.searchWholeWordCheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchWholeWordCheckBox.ForeColor = System.Drawing.Color.Black;
            this.searchWholeWordCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.searchWholeWordCheckBox.Location = new System.Drawing.Point(402, 3);
            this.searchWholeWordCheckBox.Name = "searchWholeWordCheckBox";
            this.searchWholeWordCheckBox.Size = new System.Drawing.Size(94, 19);
            this.searchWholeWordCheckBox.TabIndex = 12;
            this.searchWholeWordCheckBox.TabStop = false;
            this.searchWholeWordCheckBox.Text = "Whole word";
            this.searchWholeWordCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchWholeWordCheckBox.UseVisualStyleBackColor = false;
            this.searchWholeWordCheckBox.CheckedChanged += new System.EventHandler(this.SearchWholeWordCheckBox_CheckedChanged);
            // 
            // searchCaseSensitiveCheckBox
            // 
            this.searchCaseSensitiveCheckBox.AutoSize = true;
            this.searchCaseSensitiveCheckBox.BackColor = System.Drawing.Color.Transparent;
            this.searchCaseSensitiveCheckBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchCaseSensitiveCheckBox.ForeColor = System.Drawing.Color.Black;
            this.searchCaseSensitiveCheckBox.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.searchCaseSensitiveCheckBox.Location = new System.Drawing.Point(298, 3);
            this.searchCaseSensitiveCheckBox.Name = "searchCaseSensitiveCheckBox";
            this.searchCaseSensitiveCheckBox.Size = new System.Drawing.Size(98, 19);
            this.searchCaseSensitiveCheckBox.TabIndex = 11;
            this.searchCaseSensitiveCheckBox.TabStop = false;
            this.searchCaseSensitiveCheckBox.Text = "Case sensitive";
            this.searchCaseSensitiveCheckBox.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchCaseSensitiveCheckBox.UseVisualStyleBackColor = false;
            this.searchCaseSensitiveCheckBox.CheckedChanged += new System.EventHandler(this.SearchCaseSensitiveCheckBox_CheckedChanged);
            // 
            // searchCloseButton
            // 
            this.searchCloseButton.AutoSize = true;
            this.searchCloseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchCloseButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchCloseButton.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchCloseButton.ForeColor = System.Drawing.Color.DarkGray;
            this.searchCloseButton.Location = new System.Drawing.Point(574, 0);
            this.searchCloseButton.Name = "searchCloseButton";
            this.searchCloseButton.Size = new System.Drawing.Size(16, 25);
            this.searchCloseButton.TabIndex = 16;
            this.searchCloseButton.Text = "X";
            this.searchCloseButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchCloseButton.Click += new System.EventHandler(this.SearchCloseButton_Click);
            // 
            // searchFindNextButton
            // 
            this.searchFindNextButton.AutoSize = true;
            this.searchFindNextButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchFindNextButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchFindNextButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchFindNextButton.Location = new System.Drawing.Point(502, 0);
            this.searchFindNextButton.Name = "searchFindNextButton";
            this.searchFindNextButton.Size = new System.Drawing.Size(66, 25);
            this.searchFindNextButton.TabIndex = 17;
            this.searchFindNextButton.Text = "Find Next";
            this.searchFindNextButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchFindNextButton.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.SearchFindNextButton_MouseDoubleClick);
            this.searchFindNextButton.MouseEnter += new System.EventHandler(this.SearchFindNextButton_MouseEnter);
            this.searchFindNextButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.SearchFindNextButton_MouseUp);
            // 
            // searchFindPreviousButton
            // 
            this.searchFindPreviousButton.AutoSize = true;
            this.searchFindPreviousButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.searchFindPreviousButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.searchFindPreviousButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.searchFindPreviousButton.Name = "searchFindPreviousButton";
            this.searchFindPreviousButton.TabIndex = 19;
            this.searchFindPreviousButton.Text = "Find Prev";
            this.searchFindPreviousButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.searchFindPreviousButton.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.SearchFindNextButton_MouseDoubleClick);
            this.searchFindPreviousButton.MouseEnter += new System.EventHandler(this.SearchFindNextButton_MouseEnter);
            this.searchFindPreviousButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.SearchFindPreviousButton_MouseUp);
            // 
            // replaceButton
            // 
            this.replaceButton.AutoSize = true;
            this.replaceButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.replaceButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replaceButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.replaceButton.Name = "replaceButton";
            this.replaceButton.TabIndex = 20;
            this.replaceButton.Text = "Replace";
            this.replaceButton.Visible = false;
            this.replaceButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.replaceButton.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.SearchFindNextButton_MouseDoubleClick);
            this.replaceButton.MouseEnter += new System.EventHandler(this.SearchFindNextButton_MouseEnter);
            this.replaceButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ReplaceButton_MouseUp);
            // 
            // replaceAllButton
            // 
            this.replaceAllButton.AutoSize = true;
            this.replaceAllButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.replaceAllButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.replaceAllButton.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.replaceAllButton.Name = "replaceAllButton";
            this.replaceAllButton.TabIndex = 21;
            this.replaceAllButton.Text = "Replace All";
            this.replaceAllButton.Visible = false;
            this.replaceAllButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.replaceAllButton.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.SearchFindNextButton_MouseDoubleClick);
            this.replaceAllButton.MouseEnter += new System.EventHandler(this.SearchFindNextButton_MouseEnter);
            this.replaceAllButton.MouseUp += new System.Windows.Forms.MouseEventHandler(this.ReplaceAllButton_MouseUp);
            // 
            // toolbarPanel
            // 
            this.toolbarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.toolbarPanel.ColumnCount = 14;
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarPanel.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Absolute, 18F));
            this.toolbarPanel.Controls.Add(this.closeToolbarButton, 13, 0);
            this.toolbarPanel.Controls.Add(this.newToolbarButton, 0, 0);
            this.toolbarPanel.Controls.Add(this.openToolbarButton, 1, 0);
            this.toolbarPanel.Controls.Add(this.pasteToolbarButton, 7, 0);
            this.toolbarPanel.Controls.Add(this.saveToolbarButton, 2, 0);
            this.toolbarPanel.Controls.Add(this.copyToolbarButton, 6, 0);
            this.toolbarPanel.Controls.Add(this.fileLocationToolbarButton, 3, 0);
            this.toolbarPanel.Controls.Add(this.cutToolbarButton, 5, 0);
            this.toolbarPanel.Controls.Add(this.deleteFileToolbarButton, 4, 0);
            this.toolbarPanel.Controls.Add(this.tryToDecryptToolbarButton, 8, 0);
            this.toolbarPanel.Controls.Add(this.changePasswordToolbarButton, 9, 0);
            this.toolbarPanel.Controls.Add(this.lockToolbarButton, 10, 0);
            this.toolbarPanel.Controls.Add(this.alwaysOnTopToolbarButton, 11, 0);
            this.toolbarPanel.Controls.Add(this.settingsToolbarButton, 12, 0);
            this.toolbarPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.toolbarPanel.ForeColor = System.Drawing.SystemColors.Control;
            this.toolbarPanel.Location = new System.Drawing.Point(0, 24);
            this.toolbarPanel.Name = "toolbarPanel";
            this.toolbarPanel.RowCount = 1;
            this.toolbarPanel.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.toolbarPanel.Size = new System.Drawing.Size(593, 24);
            this.toolbarPanel.TabIndex = 17;
            this.toolbarPanel.MouseEnter += new System.EventHandler(this.ToolbarPanel_MouseEnter);
            // 
            // closeToolbarButton
            // 
            this.closeToolbarButton.AutoSize = true;
            this.closeToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.closeToolbarButton.Dock = System.Windows.Forms.DockStyle.Fill;
            this.closeToolbarButton.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.closeToolbarButton.ForeColor = System.Drawing.Color.DarkGray;
            this.closeToolbarButton.Location = new System.Drawing.Point(578, 0);
            this.closeToolbarButton.Name = "closeToolbarButton";
            this.closeToolbarButton.Size = new System.Drawing.Size(12, 24);
            this.closeToolbarButton.TabIndex = 17;
            this.closeToolbarButton.Text = "X";
            this.closeToolbarButton.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.closeToolbarButton.Click += new System.EventHandler(this.CloseToolbarButton_Click);
            this.closeToolbarButton.Paint += new System.Windows.Forms.PaintEventHandler(this.CloseToolbarButton_Paint);
            this.closeToolbarButton.MouseEnter += new System.EventHandler(this.CloseToolbarButton_MouseEnter);
            this.closeToolbarButton.MouseLeave += new System.EventHandler(this.CloseToolbarButton_MouseLeave);
            // 
            // newToolbarButton
            // 
            this.newToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.newToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("newToolbarButton.Image")));
            this.newToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.newToolbarButton.Location = new System.Drawing.Point(3, 3);
            this.newToolbarButton.Name = "newToolbarButton";
            this.newToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.newToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.newToolbarButton.TabIndex = 15;
            this.newToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.newToolbarButton, "New");
            this.newToolbarButton.Click += new System.EventHandler(this.NewToolbarButton_Click);
            // 
            // openToolbarButton
            // 
            this.openToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.openToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("openToolbarButton.Image")));
            this.openToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.openToolbarButton.Location = new System.Drawing.Point(27, 3);
            this.openToolbarButton.Name = "openToolbarButton";
            this.openToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.openToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.openToolbarButton.TabIndex = 15;
            this.openToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.openToolbarButton, "Open");
            this.openToolbarButton.Click += new System.EventHandler(this.OpenToolbarButton_Click);
            // 
            // pasteToolbarButton
            // 
            this.pasteToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.pasteToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("pasteToolbarButton.Image")));
            this.pasteToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.pasteToolbarButton.Location = new System.Drawing.Point(171, 3);
            this.pasteToolbarButton.Name = "pasteToolbarButton";
            this.pasteToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.pasteToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pasteToolbarButton.TabIndex = 15;
            this.pasteToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.pasteToolbarButton, "Paste");
            this.pasteToolbarButton.Click += new System.EventHandler(this.PasteToolbarButton_Click);
            // 
            // saveToolbarButton
            // 
            this.saveToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.saveToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("saveToolbarButton.Image")));
            this.saveToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.saveToolbarButton.Location = new System.Drawing.Point(51, 3);
            this.saveToolbarButton.Name = "saveToolbarButton";
            this.saveToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.saveToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.saveToolbarButton.TabIndex = 15;
            this.saveToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.saveToolbarButton, "Save");
            this.saveToolbarButton.Click += new System.EventHandler(this.SaveToolbarButton_Click);
            // 
            // copyToolbarButton
            // 
            this.copyToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.copyToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("copyToolbarButton.Image")));
            this.copyToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.copyToolbarButton.Location = new System.Drawing.Point(147, 3);
            this.copyToolbarButton.Name = "copyToolbarButton";
            this.copyToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.copyToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.copyToolbarButton.TabIndex = 15;
            this.copyToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.copyToolbarButton, "Copy");
            this.copyToolbarButton.Click += new System.EventHandler(this.CopyToolbarButton_Click);
            // 
            // fileLocationToolbarButton
            // 
            this.fileLocationToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fileLocationToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("fileLocationToolbarButton.Image")));
            this.fileLocationToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.fileLocationToolbarButton.Location = new System.Drawing.Point(75, 3);
            this.fileLocationToolbarButton.Name = "fileLocationToolbarButton";
            this.fileLocationToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.fileLocationToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.fileLocationToolbarButton.TabIndex = 15;
            this.fileLocationToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.fileLocationToolbarButton, "Open file folder");
            this.fileLocationToolbarButton.Click += new System.EventHandler(this.FileLocationToolbarButton_Click);
            // 
            // cutToolbarButton
            // 
            this.cutToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cutToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("cutToolbarButton.Image")));
            this.cutToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.cutToolbarButton.Location = new System.Drawing.Point(123, 3);
            this.cutToolbarButton.Name = "cutToolbarButton";
            this.cutToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.cutToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.cutToolbarButton.TabIndex = 15;
            this.cutToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.cutToolbarButton, "Cut");
            this.cutToolbarButton.Click += new System.EventHandler(this.CutToolbarButton_Click);
            // 
            // deleteFileToolbarButton
            // 
            this.deleteFileToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.deleteFileToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("deleteFileToolbarButton.Image")));
            this.deleteFileToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.deleteFileToolbarButton.Location = new System.Drawing.Point(99, 3);
            this.deleteFileToolbarButton.Name = "deleteFileToolbarButton";
            this.deleteFileToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.deleteFileToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.deleteFileToolbarButton.TabIndex = 15;
            this.deleteFileToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.deleteFileToolbarButton, "Delete file");
            this.deleteFileToolbarButton.Click += new System.EventHandler(this.DeleteFileToolbarButton_Click);
            // 
            // tryToDecryptToolbarButton
            // 
            this.tryToDecryptToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.tryToDecryptToolbarButton.Image = global::Crypto_Notepad.Properties.Resources.lock_pencil;
            this.tryToDecryptToolbarButton.Location = new System.Drawing.Point(195, 3);
            this.tryToDecryptToolbarButton.Name = "tryToDecryptToolbarButton";
            this.tryToDecryptToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.tryToDecryptToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.tryToDecryptToolbarButton.TabIndex = 18;
            this.tryToDecryptToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.tryToDecryptToolbarButton, "Try to decrypt");
            this.tryToDecryptToolbarButton.Click += new System.EventHandler(this.TryToDecryptToolbarButton_Click);
            // 
            // changePasswordToolbarButton
            // 
            this.changePasswordToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.changePasswordToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("changePasswordToolbarButton.Image")));
            this.changePasswordToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.changePasswordToolbarButton.Location = new System.Drawing.Point(219, 3);
            this.changePasswordToolbarButton.Name = "changePasswordToolbarButton";
            this.changePasswordToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.changePasswordToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.changePasswordToolbarButton.TabIndex = 15;
            this.changePasswordToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.changePasswordToolbarButton, "Change password");
            this.changePasswordToolbarButton.Click += new System.EventHandler(this.ChangePasswordToolbarButton_Click);
            // 
            // lockToolbarButton
            // 
            this.lockToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lockToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("lockToolbarButton.Image")));
            this.lockToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lockToolbarButton.Location = new System.Drawing.Point(243, 3);
            this.lockToolbarButton.Name = "lockToolbarButton";
            this.lockToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.lockToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lockToolbarButton.TabIndex = 15;
            this.lockToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.lockToolbarButton, "Lock");
            this.lockToolbarButton.Click += new System.EventHandler(this.LockToolbarButton_Click);
            // 
            // alwaysOnTopToolbarButton
            // 
            this.alwaysOnTopToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.alwaysOnTopToolbarButton.Image = global::Crypto_Notepad.Properties.Resources.applications_blue;
            this.alwaysOnTopToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.alwaysOnTopToolbarButton.Location = new System.Drawing.Point(267, 3);
            this.alwaysOnTopToolbarButton.Name = "alwaysOnTopToolbarButton";
            this.alwaysOnTopToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.alwaysOnTopToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.alwaysOnTopToolbarButton.TabIndex = 15;
            this.alwaysOnTopToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.alwaysOnTopToolbarButton, "Always on top");
            this.alwaysOnTopToolbarButton.Click += new System.EventHandler(this.AlwaysOnTopToolbarButton_Click);
            // 
            // settingsToolbarButton
            // 
            this.settingsToolbarButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.settingsToolbarButton.Image = ((System.Drawing.Image)(resources.GetObject("settingsToolbarButton.Image")));
            this.settingsToolbarButton.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.settingsToolbarButton.Location = new System.Drawing.Point(291, 3);
            this.settingsToolbarButton.Name = "settingsToolbarButton";
            this.settingsToolbarButton.Size = new System.Drawing.Size(16, 16);
            this.settingsToolbarButton.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.settingsToolbarButton.TabIndex = 15;
            this.settingsToolbarButton.TabStop = false;
            this.toolTip.SetToolTip(this.settingsToolbarButton, "Settings");
            this.settingsToolbarButton.Click += new System.EventHandler(this.SettingsToolbarButton_Click);
            // 
            // statusPanel
            // 
            this.statusPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.statusPanel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusPanel.ForeColor = System.Drawing.Color.Black;
            this.statusPanel.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.statusPanelLabel,
            this.statusPanelLengthLabel,
            this.statusPanelLinesLabel,
            this.statusPanelModifiedLabel,
            this.statusPanelSizeLabel,
            this.statusPanelReadonlyLabel,
            this.statusPanelWordwrapLabel,
            this.statusPanelPasteboardLabel,
            this.statusPanelClipboardProgressBar});
            this.statusPanel.LayoutStyle = System.Windows.Forms.ToolStripLayoutStyle.Flow;
            this.statusPanel.Location = new System.Drawing.Point(0, 343);
            this.statusPanel.Name = "statusPanel";
            this.statusPanel.ShowItemToolTips = true;
            this.statusPanel.Size = new System.Drawing.Size(593, 22);
            this.statusPanel.SizingGrip = false;
            this.statusPanel.TabIndex = 18;
            this.statusPanel.VisibleChanged += new System.EventHandler(this.StatusPanel_VisibleChanged);
            // 
            // statusPanelLabel
            // 
            this.statusPanelLabel.ActiveLinkColor = System.Drawing.Color.SteelBlue;
            this.statusPanelLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusPanelLabel.ImageTransparentColor = System.Drawing.SystemColors.Control;
            this.statusPanelLabel.LinkColor = System.Drawing.Color.SteelBlue;
            this.statusPanelLabel.Margin = new System.Windows.Forms.Padding(0, 3, 0, 2);
            this.statusPanelLabel.Name = "statusPanelLabel";
            this.statusPanelLabel.Size = new System.Drawing.Size(43, 17);
            this.statusPanelLabel.Text = "Ready";
            this.statusPanelLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.statusPanelLabel.VisitedLinkColor = System.Drawing.Color.SteelBlue;
            this.statusPanelLabel.Click += new System.EventHandler(this.StatusPanelLabel_Click);
            this.statusPanelLabel.TextChanged += new System.EventHandler(this.StatusPanelLabel_TextChanged);
            // 
            // statusPanelLengthLabel
            // 
            this.statusPanelLengthLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelLengthLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelLengthLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelLengthLabel.Margin = new System.Windows.Forms.Padding(-2, 3, 0, 2);
            this.statusPanelLengthLabel.Name = "statusPanelLengthLabel";
            this.statusPanelLengthLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelLengthLabel.Size = new System.Drawing.Size(64, 17);
            this.statusPanelLengthLabel.Text = "Length: 0";
            // 
            // statusPanelLinesLabel
            // 
            this.statusPanelLinesLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelLinesLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelLinesLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelLinesLabel.Margin = new System.Windows.Forms.Padding(-2, 3, 0, 2);
            this.statusPanelLinesLabel.Name = "statusPanelLinesLabel";
            this.statusPanelLinesLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelLinesLabel.Size = new System.Drawing.Size(54, 17);
            this.statusPanelLinesLabel.Text = "Lines: 1";
            // 
            // statusPanelModifiedLabel
            // 
            this.statusPanelModifiedLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelModifiedLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelModifiedLabel.Margin = new System.Windows.Forms.Padding(-2, 3, 0, 2);
            this.statusPanelModifiedLabel.Name = "statusPanelModifiedLabel";
            this.statusPanelModifiedLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelModifiedLabel.Size = new System.Drawing.Size(63, 17);
            this.statusPanelModifiedLabel.Text = "Modified";
            // 
            // statusPanelSizeLabel
            // 
            this.statusPanelSizeLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelSizeLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelSizeLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelSizeLabel.Margin = new System.Windows.Forms.Padding(-2, 3, 0, 2);
            this.statusPanelSizeLabel.Name = "statusPanelSizeLabel";
            this.statusPanelSizeLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelSizeLabel.Size = new System.Drawing.Size(36, 17);
            this.statusPanelSizeLabel.Text = "Size";
            this.statusPanelSizeLabel.TextDirection = System.Windows.Forms.ToolStripTextDirection.Horizontal;
            // 
            // statusPanelReadonlyLabel
            // 
            this.statusPanelReadonlyLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelReadonlyLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelReadonlyLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelReadonlyLabel.Margin = new System.Windows.Forms.Padding(0, 3, 0, 2);
            this.statusPanelReadonlyLabel.Name = "statusPanelReadonlyLabel";
            this.statusPanelReadonlyLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelReadonlyLabel.Size = new System.Drawing.Size(64, 17);
            this.statusPanelReadonlyLabel.Text = "Read-Only";
            // 
            // statusPanelWordwrapLabel
            // 
            this.statusPanelWordwrapLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelWordwrapLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelWordwrapLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelWordwrapLabel.Margin = new System.Windows.Forms.Padding(0, 3, 0, 2);
            this.statusPanelWordwrapLabel.Name = "statusPanelWordwrapLabel";
            this.statusPanelWordwrapLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelWordwrapLabel.Size = new System.Drawing.Size(76, 17);
            this.statusPanelWordwrapLabel.Text = "Word Wrap";
            // 
            // statusPanelPasteboardLabel
            // 
            this.statusPanelPasteboardLabel.BorderSides = System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;
            this.statusPanelPasteboardLabel.BorderStyle = System.Windows.Forms.Border3DStyle.Etched;
            this.statusPanelPasteboardLabel.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            this.statusPanelPasteboardLabel.Margin = new System.Windows.Forms.Padding(0, 3, 0, 2);
            this.statusPanelPasteboardLabel.Name = "statusPanelPasteboardLabel";
            this.statusPanelPasteboardLabel.Padding = new System.Windows.Forms.Padding(5, 0, 0, 0);
            this.statusPanelPasteboardLabel.Size = new System.Drawing.Size(76, 17);
            this.statusPanelPasteboardLabel.Text = "Paste Board";
            this.statusPanelPasteboardLabel.Visible = false;
            // 
            // statusPanelClipboardProgressBar
            // 
            this.statusPanelClipboardProgressBar.Name = "statusPanelClipboardProgressBar";
            this.statusPanelClipboardProgressBar.Size = new System.Drawing.Size(100, 16);
            this.statusPanelClipboardProgressBar.Value = 100;
            this.statusPanelClipboardProgressBar.Visible = false;
            // 
            // trayIcon
            // 
            this.trayIcon.ContextMenuStrip = this.trayMenu;
            this.trayIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("trayIcon.Icon")));
            this.trayIcon.Text = "Crypto Notepad";
            this.trayIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.TrayIcon_MouseDoubleClick);
            // 
            // trayMenu
            // 
            this.trayMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showWindowTrayMenu,
            this.hideWindowTrayMenu,
            this.resetWindowLocationTrayMenu,
            this.toolStripSeparator2,
            this.settingsToolStripMenuItem,
            this.toolStripSeparator1,
            this.exitTrayMenu});
            this.trayMenu.Name = "mnuTray";
            this.trayMenu.Size = new System.Drawing.Size(199, 120);
            this.trayMenu.Opening += new System.ComponentModel.CancelEventHandler(this.TrayMenu_Opening);
            // 
            // settingsToolStripMenuItem
            // 
            this.settingsToolStripMenuItem.Image = global::Crypto_Notepad.Properties.Resources.gear;
            this.settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            this.settingsToolStripMenuItem.Size = new System.Drawing.Size(198, 22);
            this.settingsToolStripMenuItem.Text = "S&ettings";
            this.settingsToolStripMenuItem.Click += new System.EventHandler(this.SettingsToolStripMenuItem_Click);
            // 
            // resetWindowLocationTrayMenu
            // 
            this.resetWindowLocationTrayMenu.Image = global::Crypto_Notepad.Properties.Resources.application_dock_180;
            this.resetWindowLocationTrayMenu.Name = "resetWindowLocationTrayMenu";
            this.resetWindowLocationTrayMenu.Size = new System.Drawing.Size(198, 22);
            this.resetWindowLocationTrayMenu.Text = "&Reset Window Location";
            this.resetWindowLocationTrayMenu.Click += new System.EventHandler(this.ResetWindowLocationTrayMenu_Click);
            // 
            // showWindowTrayMenu
            // 
            this.showWindowTrayMenu.Image = global::Crypto_Notepad.Properties.Resources.application_blue;
            this.showWindowTrayMenu.Name = "showWindowTrayMenu";
            this.showWindowTrayMenu.Size = new System.Drawing.Size(198, 22);
            this.showWindowTrayMenu.Text = "&Show Window";
            this.showWindowTrayMenu.Click += new System.EventHandler(this.ShowWindowTrayMenu_Click);
            // 
            // hideWindowTrayMenu
            // 
            this.hideWindowTrayMenu.Image = global::Crypto_Notepad.Properties.Resources.application;
            this.hideWindowTrayMenu.Name = "hideWindowTrayMenu";
            this.hideWindowTrayMenu.Size = new System.Drawing.Size(198, 22);
            this.hideWindowTrayMenu.Text = "&Hide Window";
            this.hideWindowTrayMenu.Click += new System.EventHandler(this.HideWindowTrayMenu_Click);
            // 
            // toolStripSeparator1
            // 
            this.toolStripSeparator1.Name = "toolStripSeparator1";
            this.toolStripSeparator1.Size = new System.Drawing.Size(195, 6);
            // 
            // toolStripSeparator2
            // 
            this.toolStripSeparator2.Name = "toolStripSeparator2";
            this.toolStripSeparator2.Size = new System.Drawing.Size(195, 6);
            // 
            // exitTrayMenu
            // 
            this.exitTrayMenu.Image = global::Crypto_Notepad.Properties.Resources.cross_button;
            this.exitTrayMenu.Name = "exitTrayMenu";
            this.exitTrayMenu.Size = new System.Drawing.Size(198, 22);
            this.exitTrayMenu.Text = "E&xit";
            this.exitTrayMenu.Click += new System.EventHandler(this.ExitTrayMenu_Click);
            // 
            // fileLockedPanel
            // 
            this.fileLockedPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.fileLockedPanel.BackColor = System.Drawing.SystemColors.Control;
            this.fileLockedPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fileLockedPanel.Controls.Add(this.fileLockedCloseButton);
            this.fileLockedPanel.Controls.Add(this.fileLockedOkButton);
            this.fileLockedPanel.Controls.Add(this.fileLockedKeyTextBox);
            this.fileLockedPanel.Controls.Add(this.fileLockedShowKey);
            this.fileLockedPanel.Controls.Add(this.fileLockedLabel);
            this.fileLockedPanel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fileLockedPanel.ForeColor = System.Drawing.SystemColors.ControlText;
            this.fileLockedPanel.Location = new System.Drawing.Point(160, 71);
            this.fileLockedPanel.Name = "fileLockedPanel";
            this.fileLockedPanel.Size = new System.Drawing.Size(261, 91);
            this.fileLockedPanel.TabIndex = 20;
            this.fileLockedPanel.Visible = false;
            this.fileLockedPanel.VisibleChanged += new System.EventHandler(this.FileLockedPanel_VisibleChanged);
            // 
            // fileLockedCloseButton
            // 
            this.fileLockedCloseButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fileLockedCloseButton.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.fileLockedCloseButton.FlatAppearance.MouseDownBackColor = System.Drawing.SystemColors.Control;
            this.fileLockedCloseButton.FlatAppearance.MouseOverBackColor = System.Drawing.SystemColors.Control;
            this.fileLockedCloseButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.fileLockedCloseButton.Font = new System.Drawing.Font("Segoe UI Black", 8.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fileLockedCloseButton.ForeColor = System.Drawing.Color.DimGray;
            this.fileLockedCloseButton.Location = new System.Drawing.Point(239, -2);
            this.fileLockedCloseButton.Name = "fileLockedCloseButton";
            this.fileLockedCloseButton.Size = new System.Drawing.Size(23, 23);
            this.fileLockedCloseButton.TabIndex = 11;
            this.fileLockedCloseButton.TabStop = false;
            this.fileLockedCloseButton.Text = "X";
            this.fileLockedCloseButton.UseVisualStyleBackColor = true;
            this.fileLockedCloseButton.MouseClick += new System.Windows.Forms.MouseEventHandler(this.FileLockedCloseButton_MouseClick);
            this.fileLockedCloseButton.MouseEnter += new System.EventHandler(this.FileLockedCloseButton_MouseEnter);
            this.fileLockedCloseButton.MouseLeave += new System.EventHandler(this.FileLockedCloseButton_MouseLeave);
            // 
            // fileLockedOkButton
            // 
            this.fileLockedOkButton.Enabled = false;
            this.fileLockedOkButton.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.fileLockedOkButton.Location = new System.Drawing.Point(6, 60);
            this.fileLockedOkButton.Name = "fileLockedOkButton";
            this.fileLockedOkButton.Size = new System.Drawing.Size(57, 23);
            this.fileLockedOkButton.TabIndex = 10;
            this.fileLockedOkButton.Text = "OK";
            this.fileLockedOkButton.UseVisualStyleBackColor = true;
            this.fileLockedOkButton.Click += new System.EventHandler(this.FileLockedOkButton_Click);
            // 
            // fileLockedKeyTextBox
            // 
            this.fileLockedKeyTextBox.Location = new System.Drawing.Point(6, 34);
            this.fileLockedKeyTextBox.Name = "fileLockedKeyTextBox";
            this.fileLockedKeyTextBox.Placeholder = "Password";
            this.fileLockedKeyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.fileLockedKeyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 8.25F);
            this.fileLockedKeyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.fileLockedKeyTextBox.Size = new System.Drawing.Size(231, 22);
            this.fileLockedKeyTextBox.TabIndex = 8;
            this.fileLockedKeyTextBox.UseSystemPasswordChar = true;
            this.fileLockedKeyTextBox.TextChanged += new System.EventHandler(this.FileLockedKeyTextBox_TextChanged);
            this.fileLockedKeyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FileLockedKeyTextBox_KeyDown);
            // 
            // fileLockedShowKey
            // 
            this.fileLockedShowKey.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.fileLockedShowKey.Cursor = System.Windows.Forms.Cursors.Hand;
            this.fileLockedShowKey.Image = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.fileLockedShowKey.InitialImage = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.fileLockedShowKey.Location = new System.Drawing.Point(239, 34);
            this.fileLockedShowKey.Name = "fileLockedShowKey";
            this.fileLockedShowKey.Size = new System.Drawing.Size(18, 22);
            this.fileLockedShowKey.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.fileLockedShowKey.TabIndex = 9;
            this.fileLockedShowKey.TabStop = false;
            this.fileLockedShowKey.Click += new System.EventHandler(this.FileLockedShowKey_Click);
            // 
            // fileLockedLabel
            // 
            this.fileLockedLabel.AutoEllipsis = true;
            this.fileLockedLabel.AutoSize = true;
            this.fileLockedLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fileLockedLabel.Location = new System.Drawing.Point(95, 3);
            this.fileLockedLabel.Name = "fileLockedLabel";
            this.fileLockedLabel.Size = new System.Drawing.Size(71, 17);
            this.fileLockedLabel.TabIndex = 7;
            this.fileLockedLabel.Text = "File locked";
            // 
            // toolTip
            // 
            this.toolTip.AutoPopDelay = 5000;
            this.toolTip.InitialDelay = 500;
            this.toolTip.ReshowDelay = 500;
            this.toolTip.ShowAlways = true;
            // 
            // richTextBoxPanel
            // 
            this.richTextBoxPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.richTextBoxPanel.Controls.Add(this.fileLockedPanel);
            this.richTextBoxPanel.Controls.Add(this.richTextBox);
            this.richTextBoxPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBoxPanel.Location = new System.Drawing.Point(0, 48);
            this.richTextBoxPanel.Name = "richTextBoxPanel";
            this.richTextBoxPanel.Size = new System.Drawing.Size(593, 270);
            this.richTextBoxPanel.TabIndex = 21;
            // 
            // richTextBox
            // 
            this.richTextBox.AcceptsTab = true;
            this.richTextBox.BackColor = System.Drawing.Color.Gainsboro;
            this.richTextBox.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.richTextBox.ContextMenuStrip = this.contextMenu;
            this.richTextBox.Dock = System.Windows.Forms.DockStyle.Fill;
            this.richTextBox.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.richTextBox.ForeColor = System.Drawing.Color.Black;
            this.richTextBox.Location = new System.Drawing.Point(0, 0);
            this.richTextBox.Name = "richTextBox";
            this.richTextBox.Size = new System.Drawing.Size(591, 268);
            this.richTextBox.TabIndex = 16;
            this.richTextBox.Text = "";
            this.richTextBox.HideSelection = false;
            this.richTextBox.ReadOnlyChanged += new System.EventHandler(this.RichTextBox_ReadOnlyChanged);
            this.richTextBox.LinkClicked += new System.Windows.Forms.LinkClickedEventHandler(this.RichTextBox_LinkClicked);
            this.richTextBox.SelectionChanged += new System.EventHandler(this.RichTextBox_SelectionChanged);
            this.richTextBox.ModifiedChanged += new System.EventHandler(this.RichTextBox_ModifiedChanged);
            this.richTextBox.TextChanged += new System.EventHandler(this.RichTextBox_TextChanged);
            this.richTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.RichTextBox_KeyDown);
            // 
            // statusPanelTimer
            // 
            this.statusPanelTimer.Interval = 1;
            this.statusPanelTimer.Tick += new System.EventHandler(this.StatusPanelTimer_Tick);
            // 
            // lockTimer
            // 
            this.lockTimer.Enabled = true;
            this.lockTimer.Interval = 1000;
            this.lockTimer.Tick += new System.EventHandler(this.LockTimer_Tick);
            // 
            // clipboardTimer
            // 
            this.clipboardTimer.Interval = 50;
            this.clipboardTimer.Tick += new System.EventHandler(this.ClipboardTimer_Tick);
            // 
            // pasteBoardTimer
            // 
            this.pasteBoardTimer.Tick += new System.EventHandler(this.PasteBoardTimer_Tick);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(593, 365);
            this.Controls.Add(this.richTextBoxPanel);
            this.Controls.Add(this.searchPanel);
            this.Controls.Add(this.toolbarPanel);
            this.Controls.Add(this.mainMenu);
            this.Controls.Add(this.statusPanel);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 8.25F);
            this.ForeColor = System.Drawing.Color.Black;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MainMenuStrip = this.mainMenu;
            this.MinimumSize = new System.Drawing.Size(500, 300);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Crypto Notepad";
            this.Activated += new System.EventHandler(this.MainWindow_Activated);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainWindow_FormClosing);
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.MainForm_FormClosed);
            this.Load += new System.EventHandler(this.MainWindow_Load);
            this.Shown += new System.EventHandler(this.MainForm_Shown);
            this.Resize += new System.EventHandler(this.MainForm_Resize);
            this.mainMenu.ResumeLayout(false);
            this.mainMenu.PerformLayout();
            this.contextMenu.ResumeLayout(false);
            this.searchTextPanel.ResumeLayout(false);
            this.searchTextPanel.PerformLayout();
            this.searchPanel.ResumeLayout(false);
            this.searchPanel.PerformLayout();
            this.toolbarPanel.ResumeLayout(false);
            this.toolbarPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.newToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.openToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pasteToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saveToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.copyToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.fileLocationToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.cutToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.deleteFileToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tryToDecryptToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.changePasswordToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.lockToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.alwaysOnTopToolbarButton)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.settingsToolbarButton)).EndInit();
            this.statusPanel.ResumeLayout(false);
            this.statusPanel.PerformLayout();
            this.trayMenu.ResumeLayout(false);
            this.fileLockedPanel.ResumeLayout(false);
            this.fileLockedPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.fileLockedShowKey)).EndInit();
            this.richTextBoxPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        protected internal System.Windows.Forms.ToolStripMenuItem editMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem helpMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem recentFilesMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem saveAsMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem exitMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem aboutMainMenu;
        protected internal System.Windows.Forms.OpenFileDialog openFileDialog;
        protected internal System.Windows.Forms.SaveFileDialog saveFileDialog;
        protected internal System.Windows.Forms.ToolStripMenuItem toolsMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem viewMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem rightToLeftMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator9;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator10;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator11;
        protected internal System.Windows.Forms.ToolStripMenuItem clearMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem openMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator3;
        protected internal System.Windows.Forms.ToolStripMenuItem saveMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem selectAllMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator4;
        protected internal System.Windows.Forms.ToolStripMenuItem cutMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem copyMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem pasteMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator6;
        protected internal System.Windows.Forms.ToolStripMenuItem deleteFileMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator2;
        protected internal System.Windows.Forms.ToolStripMenuItem openFileLocationMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem wordWrapMainMenu;
        protected internal System.Windows.Forms.ContextMenuStrip contextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem undoContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem undoMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator7;
        protected internal System.Windows.Forms.ToolStripSeparator contextMenuSeparator2;
        protected internal System.Windows.Forms.ToolStripSeparator contextMenuSeparator3;
        protected internal System.Windows.Forms.ToolStripMenuItem cutContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem copyContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem pasteContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem deleteMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem deleteContextMenu;
        protected internal System.Windows.Forms.ToolStripSeparator contextMenuSeparator1;
        protected internal System.Windows.Forms.ToolStripMenuItem selectAllContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem rightToLeftContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem clearContextMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator1;
        protected internal System.Windows.Forms.ToolStripMenuItem changePasswordMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem checkForUpdatesMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem documentationMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem settingsMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator5;
        protected internal System.Windows.Forms.ToolStripMenuItem findMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem findNextMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem findPreviousMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem replaceMainMenu;
        protected internal Crypto_Notepad.ScaledPictureBox openToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox saveToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox fileLocationToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox deleteFileToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox cutToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox copyToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox pasteToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox changePasswordToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox settingsToolbarButton;
        protected internal Crypto_Notepad.ScaledPictureBox lockToolbarButton;
        protected internal System.Windows.Forms.ToolStripMenuItem lockMainMenu;
        protected internal System.Windows.Forms.ToolStripSeparator mainMenuSeparator8;
        protected internal System.Windows.Forms.ToolStripMenuItem redoMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem redoContextMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem debugMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem variablesMainMenu;
        protected internal System.Windows.Forms.TableLayoutPanel toolbarPanel;
        protected internal ExRichTextBox richTextBox;
        protected internal System.Windows.Forms.ToolStripMenuItem insertMainMenu;
        protected internal System.Windows.Forms.StatusStrip statusPanel;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelLabel;
        protected internal Crypto_Notepad.PrivateTextBox searchTextBox;
        private System.Windows.Forms.TableLayoutPanel searchTextPanel;
        private Crypto_Notepad.PrivateTextBox replaceTextBox;
        private System.Windows.Forms.Label searchStatusLabel;
        private System.Windows.Forms.Label searchFindPreviousButton;
        private System.Windows.Forms.Label replaceButton;
        private System.Windows.Forms.Label replaceAllButton;
        protected internal System.Windows.Forms.CheckBox searchCaseSensitiveCheckBox;
        protected internal System.Windows.Forms.CheckBox searchWholeWordCheckBox;
        protected internal System.Windows.Forms.TableLayoutPanel searchPanel;
        protected internal System.Windows.Forms.MenuStrip mainMenu;
        protected internal System.Windows.Forms.NotifyIcon trayIcon;
        protected internal System.Windows.Forms.Panel fileLockedPanel;
        protected internal System.Windows.Forms.Label fileLockedLabel;
        protected internal Crypto_Notepad.ScaledPictureBox fileLockedShowKey;
        protected internal System.Windows.Forms.Button fileLockedOkButton;
        protected internal System.Windows.Forms.Button fileLockedCloseButton;
        protected internal System.Windows.Forms.ToolStripMenuItem alwaysOnTopMainMenu;
        protected internal Crypto_Notepad.ScaledPictureBox alwaysOnTopToolbarButton;
        protected internal System.Windows.Forms.ToolTip toolTip;
        protected internal System.Windows.Forms.ContextMenuStrip trayMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem showWindowTrayMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem exitTrayMenu;
        protected internal System.Windows.Forms.PlaceholderTextBox fileLockedKeyTextBox;
        protected internal System.Windows.Forms.Panel richTextBoxPanel;
        protected internal System.Windows.Forms.Label searchFindNextButton;
        protected internal System.Windows.Forms.Label searchCloseButton;
        protected internal System.Windows.Forms.Label closeToolbarButton;
        protected internal System.Windows.Forms.Timer statusPanelTimer;
        protected internal System.Windows.Forms.ToolStripMenuItem saveCloseFileMainMenu;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelLengthLabel;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelLinesLabel;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelModifiedLabel;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelSizeLabel;
        protected internal System.Windows.Forms.ToolStripMenuItem passwordGeneratorMainMenu;
        protected internal Crypto_Notepad.ScaledPictureBox newToolbarButton;
        protected internal System.Windows.Forms.ToolStripMenuItem newMainMenu;
        protected internal System.Windows.Forms.ToolStripMenuItem fileMainMenu;
        protected internal System.Windows.Forms.Timer lockTimer;
        private System.Windows.Forms.ToolStripMenuItem readOnlyMainMenu;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelReadonlyLabel;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelWordwrapLabel;
        private System.Windows.Forms.ToolStripProgressBar statusPanelClipboardProgressBar;
        private System.Windows.Forms.Timer clipboardTimer;
        private System.Windows.Forms.ToolStripMenuItem clearClipboardMainMenu;
        private System.Windows.Forms.ToolStripMenuItem tryToDecryptMainMenu;
        private Crypto_Notepad.ScaledPictureBox tryToDecryptToolbarButton;
        private System.Windows.Forms.ToolStripMenuItem settingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripMenuItem resetWindowLocationTrayMenu;
        private System.Windows.Forms.ToolStripMenuItem hideWindowTrayMenu;
        private System.Windows.Forms.ToolStripMenuItem pasteBoardMainMenu;
        private System.Windows.Forms.Timer pasteBoardTimer;
        protected internal System.Windows.Forms.ToolStripStatusLabel statusPanelPasteboardLabel;
        private System.Windows.Forms.ToolStripMenuItem insertDateTimeMainMenu;
    }
}
