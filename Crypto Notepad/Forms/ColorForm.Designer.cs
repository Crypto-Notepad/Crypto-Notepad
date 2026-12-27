namespace Crypto_Notepad
{
    partial class ColorForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.shadePicker = new Crypto_Notepad.ShadePicker();
            this.huePicker = new Crypto_Notepad.HuePicker();
            this.newLabel = new System.Windows.Forms.Label();
            this.newColorButton = new Crypto_Notepad.ColorButton();
            this.currentLabel = new System.Windows.Forms.Label();
            this.currentColorButton = new Crypto_Notepad.ColorButton();
            this.formatComboBox = new Crypto_Notepad.ThemeComboBox();
            this.codeTextBox = new System.Windows.Forms.TextBox();
            this.standardGroupBox = new Crypto_Notepad.HeadingGroupBox();
            this.savedGroupBox = new Crypto_Notepad.HeadingGroupBox();
            this.saveLinkLabel = new System.Windows.Forms.LinkLabel();
            this.hintLabel = new System.Windows.Forms.Label();
            this.okButton = new System.Windows.Forms.Button();
            this.cancelButton = new System.Windows.Forms.Button();
            this.colorToolTip = new Crypto_Notepad.ThemeToolTip(this.components);
            this.showTimer = new System.Windows.Forms.Timer(this.components);
            this.mainPanel.SuspendLayout();
            this.savedGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.mainPanel.Controls.Add(this.shadePicker);
            this.mainPanel.Controls.Add(this.huePicker);
            this.mainPanel.Controls.Add(this.newLabel);
            this.mainPanel.Controls.Add(this.newColorButton);
            this.mainPanel.Controls.Add(this.currentLabel);
            this.mainPanel.Controls.Add(this.currentColorButton);
            this.mainPanel.Controls.Add(this.formatComboBox);
            this.mainPanel.Controls.Add(this.codeTextBox);
            this.mainPanel.Controls.Add(this.standardGroupBox);
            this.mainPanel.Controls.Add(this.savedGroupBox);
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(382, 388);
            this.mainPanel.TabIndex = 0;
            // 
            // shadePicker
            // 
            this.shadePicker.AccessibleName = "Shade";
            this.shadePicker.Cursor = System.Windows.Forms.Cursors.Cross;
            this.shadePicker.Location = new System.Drawing.Point(18, 16);
            this.shadePicker.Name = "shadePicker";
            this.shadePicker.Size = new System.Drawing.Size(206, 184);
            this.shadePicker.TabIndex = 1;
            this.shadePicker.ColorSelected += new System.EventHandler(this.Picker_ColorSelected);
            // 
            // huePicker
            // 
            this.huePicker.AccessibleName = "Hue";
            this.huePicker.Cursor = System.Windows.Forms.Cursors.Hand;
            this.huePicker.Location = new System.Drawing.Point(233, 13);
            this.huePicker.Name = "huePicker";
            this.huePicker.Size = new System.Drawing.Size(24, 190);
            this.huePicker.TabIndex = 2;
            this.huePicker.ColorSelected += new System.EventHandler(this.Picker_ColorSelected);
            // 
            // newLabel
            // 
            this.newLabel.Location = new System.Drawing.Point(263, 13);
            this.newLabel.Name = "newLabel";
            this.newLabel.Size = new System.Drawing.Size(91, 17);
            this.newLabel.TabIndex = 3;
            this.newLabel.Text = "New";
            // 
            // newColorButton
            // 
            this.newColorButton.AccessibleName = "New color";
            this.newColorButton.Cursor = System.Windows.Forms.Cursors.Default;
            this.newColorButton.Location = new System.Drawing.Point(266, 33);
            this.newColorButton.Name = "newColorButton";
            this.newColorButton.Size = new System.Drawing.Size(98, 34);
            this.newColorButton.TabIndex = 4;
            this.newColorButton.TabStop = false;
            // 
            // currentLabel
            // 
            this.currentLabel.Location = new System.Drawing.Point(263, 74);
            this.currentLabel.Name = "currentLabel";
            this.currentLabel.Size = new System.Drawing.Size(91, 17);
            this.currentLabel.TabIndex = 5;
            this.currentLabel.Text = "Current";
            // 
            // currentColorButton
            // 
            this.currentColorButton.AccessibleName = "Current color";
            this.currentColorButton.Location = new System.Drawing.Point(266, 94);
            this.currentColorButton.Name = "currentColorButton";
            this.currentColorButton.Size = new System.Drawing.Size(98, 34);
            this.currentColorButton.TabIndex = 6;
            this.currentColorButton.Click += new System.EventHandler(this.ColorButton_Click);
            // 
            // formatComboBox
            // 
            this.formatComboBox.AccessibleName = "Format";
            this.formatComboBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.formatComboBox.FormattingEnabled = true;
            this.formatComboBox.Location = new System.Drawing.Point(266, 141);
            this.formatComboBox.Name = "formatComboBox";
            this.formatComboBox.Size = new System.Drawing.Size(98, 23);
            this.formatComboBox.TabIndex = 7;
            this.formatComboBox.SelectedIndexChanged += new System.EventHandler(this.FormatComboBox_SelectedIndexChanged);
            // 
            // codeTextBox
            // 
            this.codeTextBox.AccessibleName = "Code";
            this.codeTextBox.Location = new System.Drawing.Point(266, 171);
            this.codeTextBox.Name = "codeTextBox";
            this.codeTextBox.Size = new System.Drawing.Size(98, 23);
            this.codeTextBox.TabIndex = 0;
            this.codeTextBox.TextChanged += new System.EventHandler(this.CodeTextBox_TextChanged);
            // 
            // standardGroupBox
            // 
            this.standardGroupBox.Location = new System.Drawing.Point(18, 202);
            this.standardGroupBox.Name = "standardGroupBox";
            this.standardGroupBox.Size = new System.Drawing.Size(346, 84);
            this.standardGroupBox.TabIndex = 8;
            this.standardGroupBox.TabStop = false;
            this.standardGroupBox.Text = "Standard colors";
            // 
            // savedGroupBox
            // 
            this.savedGroupBox.Controls.Add(this.saveLinkLabel);
            this.savedGroupBox.Location = new System.Drawing.Point(18, 288);
            this.savedGroupBox.Name = "savedGroupBox";
            this.savedGroupBox.Size = new System.Drawing.Size(346, 84);
            this.savedGroupBox.TabIndex = 9;
            this.savedGroupBox.TabStop = false;
            this.savedGroupBox.Text = "Saved colors";
            // 
            // saveLinkLabel
            // 
            this.saveLinkLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.saveLinkLabel.Location = new System.Drawing.Point(200, 9);
            this.saveLinkLabel.Name = "saveLinkLabel";
            this.saveLinkLabel.Size = new System.Drawing.Size(149, 17);
            this.saveLinkLabel.TabIndex = 20;
            this.saveLinkLabel.TabStop = true;
            this.saveLinkLabel.Text = "Save this color";
            this.saveLinkLabel.TextAlign = System.Drawing.ContentAlignment.TopRight;
            this.saveLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.SaveLinkLabel_LinkClicked);
            // 
            // hintLabel
            // 
            this.hintLabel.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.hintLabel.Location = new System.Drawing.Point(15, 403);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(180, 17);
            this.hintLabel.TabIndex = 1;
            this.hintLabel.Text = "The app shows the color at once";
            // 
            // okButton
            // 
            this.okButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            this.okButton.Location = new System.Drawing.Point(198, 398);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(80, 26);
            this.okButton.TabIndex = 2;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            // 
            // cancelButton
            // 
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Location = new System.Drawing.Point(284, 398);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(80, 26);
            this.cancelButton.TabIndex = 3;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.UseVisualStyleBackColor = true;
            // 
            // showTimer
            // 
            this.showTimer.Interval = 40;
            this.showTimer.Tick += new System.EventHandler(this.ShowTimer_Tick);
            // 
            // ColorForm
            // 
            this.AcceptButton = this.okButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(382, 434);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.okButton);
            this.Controls.Add(this.cancelButton);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ColorForm";
            this.ShowIcon = false;
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Load += new System.EventHandler(this.ColorForm_Load);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.savedGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private Crypto_Notepad.ShadePicker shadePicker;
        private Crypto_Notepad.HuePicker huePicker;
        private System.Windows.Forms.Label newLabel;
        private Crypto_Notepad.ColorButton newColorButton;
        private System.Windows.Forms.Label currentLabel;
        private Crypto_Notepad.ColorButton currentColorButton;
        private Crypto_Notepad.ThemeComboBox formatComboBox;
        private System.Windows.Forms.TextBox codeTextBox;
        private Crypto_Notepad.HeadingGroupBox standardGroupBox;
        private Crypto_Notepad.HeadingGroupBox savedGroupBox;
        private System.Windows.Forms.LinkLabel saveLinkLabel;
        private System.Windows.Forms.Label hintLabel;
        private System.Windows.Forms.Button okButton;
        private System.Windows.Forms.Button cancelButton;
        private Crypto_Notepad.ThemeToolTip colorToolTip;
        private System.Windows.Forms.Timer showTimer;
    }
}
