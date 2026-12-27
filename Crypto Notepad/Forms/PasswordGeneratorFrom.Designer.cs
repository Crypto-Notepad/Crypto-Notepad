namespace Crypto_Notepad
{
    partial class PasswordGeneratorFrom
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(PasswordGeneratorFrom));
            this.mainPanel = new System.Windows.Forms.Panel();
            this.passwordRadioButton = new System.Windows.Forms.RadioButton();
            this.passphraseRadioButton = new System.Windows.Forms.RadioButton();
            this.passwordPanel = new System.Windows.Forms.Panel();
            this.passphrasePanel = new System.Windows.Forms.Panel();
            this.lengthLabel = new System.Windows.Forms.Label();
            this.lengthUpDown = new System.Windows.Forms.NumericUpDown();
            this.uppercaseCheckBox = new System.Windows.Forms.CheckBox();
            this.lowercaseCheckBox = new System.Windows.Forms.CheckBox();
            this.numericCheckBox = new System.Windows.Forms.CheckBox();
            this.specialCheckBox = new System.Windows.Forms.CheckBox();
            this.minNumericLabel = new System.Windows.Forms.Label();
            this.minNumericUpDown = new System.Windows.Forms.NumericUpDown();
            this.minSpecialLabel = new System.Windows.Forms.Label();
            this.minSpecialUpDown = new System.Windows.Forms.NumericUpDown();
            this.ambiguousCheckBox = new System.Windows.Forms.CheckBox();
            this.wordsLabel = new System.Windows.Forms.Label();
            this.wordsUpDown = new System.Windows.Forms.NumericUpDown();
            this.separatorLabel = new System.Windows.Forms.Label();
            this.separatorTextBox = new System.Windows.Forms.TextBox();
            this.capitalizeCheckBox = new System.Windows.Forms.CheckBox();
            this.addDigitCheckBox = new System.Windows.Forms.CheckBox();
            this.numberOfStringsLabel = new System.Windows.Forms.Label();
            this.numberOfStringsUpDown = new System.Windows.Forms.NumericUpDown();
            this.strengthLabel = new System.Windows.Forms.Label();
            this.passwordsListBox = new System.Windows.Forms.ListBox();
            this.generateButton = new System.Windows.Forms.Button();
            this.copyButton = new System.Windows.Forms.Button();
            this.copyAllButton = new System.Windows.Forms.Button();
            this.useButton = new System.Windows.Forms.Button();
            this.passwordGeneratorToolTip = new Crypto_Notepad.ThemeToolTip(this.components);
            this.passwordPanel.SuspendLayout();
            this.passphrasePanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lengthUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minNumericUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.minSpecialUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.wordsUpDown)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberOfStringsUpDown)).BeginInit();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.passwordRadioButton);
            this.mainPanel.Controls.Add(this.passphraseRadioButton);
            this.mainPanel.Controls.Add(this.passwordPanel);
            this.mainPanel.Controls.Add(this.passphrasePanel);
            this.mainPanel.Controls.Add(this.numberOfStringsLabel);
            this.mainPanel.Controls.Add(this.numberOfStringsUpDown);
            this.mainPanel.Controls.Add(this.strengthLabel);
            this.mainPanel.Controls.Add(this.passwordsListBox);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(360, 434);
            this.mainPanel.TabIndex = 0;
            // 
            // passwordRadioButton
            // 
            this.passwordRadioButton.Location = new System.Drawing.Point(18, 14);
            this.passwordRadioButton.Name = "passwordRadioButton";
            this.passwordRadioButton.Size = new System.Drawing.Size(90, 20);
            this.passwordRadioButton.TabIndex = 0;
            this.passwordRadioButton.Text = "Password";
            this.passwordRadioButton.UseVisualStyleBackColor = true;
            this.passwordRadioButton.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // passphraseRadioButton
            // 
            this.passphraseRadioButton.Location = new System.Drawing.Point(114, 14);
            this.passphraseRadioButton.Name = "passphraseRadioButton";
            this.passphraseRadioButton.Size = new System.Drawing.Size(100, 20);
            this.passphraseRadioButton.TabIndex = 1;
            this.passphraseRadioButton.Text = "Passphrase";
            this.passphraseRadioButton.UseVisualStyleBackColor = true;
            this.passphraseRadioButton.CheckedChanged += new System.EventHandler(this.RadioButton_CheckedChanged);
            // 
            // passwordPanel
            // 
            this.passwordPanel.Controls.Add(this.lengthLabel);
            this.passwordPanel.Controls.Add(this.lengthUpDown);
            this.passwordPanel.Controls.Add(this.uppercaseCheckBox);
            this.passwordPanel.Controls.Add(this.lowercaseCheckBox);
            this.passwordPanel.Controls.Add(this.numericCheckBox);
            this.passwordPanel.Controls.Add(this.specialCheckBox);
            this.passwordPanel.Controls.Add(this.minNumericLabel);
            this.passwordPanel.Controls.Add(this.minNumericUpDown);
            this.passwordPanel.Controls.Add(this.minSpecialLabel);
            this.passwordPanel.Controls.Add(this.minSpecialUpDown);
            this.passwordPanel.Controls.Add(this.ambiguousCheckBox);
            this.passwordPanel.Location = new System.Drawing.Point(18, 44);
            this.passwordPanel.Name = "passwordPanel";
            this.passwordPanel.Size = new System.Drawing.Size(324, 146);
            this.passwordPanel.TabIndex = 2;
            // 
            // passphrasePanel
            // 
            this.passphrasePanel.Controls.Add(this.wordsLabel);
            this.passphrasePanel.Controls.Add(this.wordsUpDown);
            this.passphrasePanel.Controls.Add(this.separatorLabel);
            this.passphrasePanel.Controls.Add(this.separatorTextBox);
            this.passphrasePanel.Controls.Add(this.capitalizeCheckBox);
            this.passphrasePanel.Controls.Add(this.addDigitCheckBox);
            this.passphrasePanel.Location = new System.Drawing.Point(18, 44);
            this.passphrasePanel.Name = "passphrasePanel";
            this.passphrasePanel.Size = new System.Drawing.Size(324, 146);
            this.passphrasePanel.TabIndex = 3;
            // 
            // lengthLabel
            // 
            this.lengthLabel.Location = new System.Drawing.Point(-3, 3);
            this.lengthLabel.Name = "lengthLabel";
            this.lengthLabel.Size = new System.Drawing.Size(240, 17);
            this.lengthLabel.TabIndex = 0;
            this.lengthLabel.Text = "Length";
            // 
            // lengthUpDown
            // 
            this.lengthUpDown.Location = new System.Drawing.Point(252, 0);
            this.lengthUpDown.Name = "lengthUpDown";
            this.lengthUpDown.Size = new System.Drawing.Size(72, 23);
            this.lengthUpDown.TabIndex = 1;
            this.lengthUpDown.Minimum = new decimal(new int[] { 4, 0, 0, 0 });
            this.lengthUpDown.Maximum = new decimal(new int[] { 256, 0, 0, 0 });
            this.lengthUpDown.Value = new decimal(new int[] { 40, 0, 0, 0 });
            this.lengthUpDown.ValueChanged += new System.EventHandler(this.Rules_Changed);
            this.lengthUpDown.TextChanged += new System.EventHandler(this.UpDown_TextChanged);
            // 
            // uppercaseCheckBox
            // 
            this.uppercaseCheckBox.Location = new System.Drawing.Point(0, 32);
            this.uppercaseCheckBox.Name = "uppercaseCheckBox";
            this.uppercaseCheckBox.Size = new System.Drawing.Size(60, 19);
            this.uppercaseCheckBox.TabIndex = 2;
            this.uppercaseCheckBox.AutoSize = true;
            this.uppercaseCheckBox.Text = "A-Z";
            this.uppercaseCheckBox.UseVisualStyleBackColor = true;
            this.uppercaseCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // lowercaseCheckBox
            // 
            this.lowercaseCheckBox.Location = new System.Drawing.Point(60, 32);
            this.lowercaseCheckBox.Name = "lowercaseCheckBox";
            this.lowercaseCheckBox.Size = new System.Drawing.Size(60, 19);
            this.lowercaseCheckBox.TabIndex = 3;
            this.lowercaseCheckBox.AutoSize = true;
            this.lowercaseCheckBox.Text = "a-z";
            this.lowercaseCheckBox.UseVisualStyleBackColor = true;
            this.lowercaseCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // numericCheckBox
            // 
            this.numericCheckBox.Location = new System.Drawing.Point(120, 32);
            this.numericCheckBox.Name = "numericCheckBox";
            this.numericCheckBox.Size = new System.Drawing.Size(60, 19);
            this.numericCheckBox.TabIndex = 4;
            this.numericCheckBox.AutoSize = true;
            this.numericCheckBox.Text = "0-9";
            this.numericCheckBox.UseVisualStyleBackColor = true;
            this.numericCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // specialCheckBox
            // 
            this.specialCheckBox.Location = new System.Drawing.Point(180, 32);
            this.specialCheckBox.Name = "specialCheckBox";
            this.specialCheckBox.Size = new System.Drawing.Size(80, 19);
            this.specialCheckBox.TabIndex = 5;
            this.specialCheckBox.AutoSize = true;
            this.specialCheckBox.Text = "!@#$%^&*";
            this.specialCheckBox.UseVisualStyleBackColor = true;
            this.specialCheckBox.UseMnemonic = false;
            this.specialCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // minNumericLabel
            // 
            this.minNumericLabel.Location = new System.Drawing.Point(-3, 63);
            this.minNumericLabel.Name = "minNumericLabel";
            this.minNumericLabel.Size = new System.Drawing.Size(240, 17);
            this.minNumericLabel.TabIndex = 6;
            this.minNumericLabel.Text = "Minimum number of digits";
            // 
            // minNumericUpDown
            // 
            this.minNumericUpDown.Location = new System.Drawing.Point(252, 60);
            this.minNumericUpDown.Name = "minNumericUpDown";
            this.minNumericUpDown.Size = new System.Drawing.Size(72, 23);
            this.minNumericUpDown.TabIndex = 7;
            this.minNumericUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.minNumericUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.minNumericUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.minNumericUpDown.ValueChanged += new System.EventHandler(this.Rules_Changed);
            this.minNumericUpDown.TextChanged += new System.EventHandler(this.UpDown_TextChanged);
            // 
            // minSpecialLabel
            // 
            this.minSpecialLabel.Location = new System.Drawing.Point(-3, 93);
            this.minSpecialLabel.Name = "minSpecialLabel";
            this.minSpecialLabel.Size = new System.Drawing.Size(240, 17);
            this.minSpecialLabel.TabIndex = 8;
            this.minSpecialLabel.Text = "Minimum number of special characters";
            // 
            // minSpecialUpDown
            // 
            this.minSpecialUpDown.Location = new System.Drawing.Point(252, 90);
            this.minSpecialUpDown.Name = "minSpecialUpDown";
            this.minSpecialUpDown.Size = new System.Drawing.Size(72, 23);
            this.minSpecialUpDown.TabIndex = 9;
            this.minSpecialUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.minSpecialUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.minSpecialUpDown.Value = new decimal(new int[] { 1, 0, 0, 0 });
            this.minSpecialUpDown.ValueChanged += new System.EventHandler(this.Rules_Changed);
            this.minSpecialUpDown.TextChanged += new System.EventHandler(this.UpDown_TextChanged);
            // 
            // ambiguousCheckBox
            // 
            this.ambiguousCheckBox.Location = new System.Drawing.Point(0, 122);
            this.ambiguousCheckBox.Name = "ambiguousCheckBox";
            this.ambiguousCheckBox.Size = new System.Drawing.Size(220, 19);
            this.ambiguousCheckBox.TabIndex = 10;
            this.ambiguousCheckBox.AutoSize = true;
            this.ambiguousCheckBox.Text = "Avoid similar characters: I l 1 | O o 0";
            this.ambiguousCheckBox.UseVisualStyleBackColor = true;
            this.ambiguousCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // wordsLabel
            // 
            this.wordsLabel.Location = new System.Drawing.Point(-3, 3);
            this.wordsLabel.Name = "wordsLabel";
            this.wordsLabel.Size = new System.Drawing.Size(240, 17);
            this.wordsLabel.TabIndex = 0;
            this.wordsLabel.Text = "Number of words";
            // 
            // wordsUpDown
            // 
            this.wordsUpDown.Location = new System.Drawing.Point(252, 0);
            this.wordsUpDown.Name = "wordsUpDown";
            this.wordsUpDown.Size = new System.Drawing.Size(72, 23);
            this.wordsUpDown.TabIndex = 1;
            this.wordsUpDown.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            this.wordsUpDown.Maximum = new decimal(new int[] { 20, 0, 0, 0 });
            this.wordsUpDown.Value = new decimal(new int[] { 6, 0, 0, 0 });
            this.wordsUpDown.ValueChanged += new System.EventHandler(this.Rules_Changed);
            this.wordsUpDown.TextChanged += new System.EventHandler(this.UpDown_TextChanged);
            // 
            // separatorLabel
            // 
            this.separatorLabel.Location = new System.Drawing.Point(-3, 33);
            this.separatorLabel.Name = "separatorLabel";
            this.separatorLabel.Size = new System.Drawing.Size(240, 17);
            this.separatorLabel.TabIndex = 2;
            this.separatorLabel.Text = "Separator";
            // 
            // separatorTextBox
            // 
            this.separatorTextBox.Location = new System.Drawing.Point(252, 30);
            this.separatorTextBox.Name = "separatorTextBox";
            this.separatorTextBox.Size = new System.Drawing.Size(72, 23);
            this.separatorTextBox.TabIndex = 3;
            this.separatorTextBox.MaxLength = 5;
            this.separatorTextBox.TextChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // capitalizeCheckBox
            // 
            this.capitalizeCheckBox.Location = new System.Drawing.Point(0, 62);
            this.capitalizeCheckBox.Name = "capitalizeCheckBox";
            this.capitalizeCheckBox.Size = new System.Drawing.Size(100, 19);
            this.capitalizeCheckBox.TabIndex = 4;
            this.capitalizeCheckBox.AutoSize = true;
            this.capitalizeCheckBox.Text = "Capital letters";
            this.capitalizeCheckBox.UseVisualStyleBackColor = true;
            this.capitalizeCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // addDigitCheckBox
            // 
            this.addDigitCheckBox.Location = new System.Drawing.Point(0, 88);
            this.addDigitCheckBox.Name = "addDigitCheckBox";
            this.addDigitCheckBox.Size = new System.Drawing.Size(100, 19);
            this.addDigitCheckBox.TabIndex = 5;
            this.addDigitCheckBox.AutoSize = true;
            this.addDigitCheckBox.Text = "Add a digit";
            this.addDigitCheckBox.UseVisualStyleBackColor = true;
            this.addDigitCheckBox.CheckedChanged += new System.EventHandler(this.Rules_Changed);
            // 
            // numberOfStringsLabel
            // 
            this.numberOfStringsLabel.Location = new System.Drawing.Point(15, 203);
            this.numberOfStringsLabel.Name = "numberOfStringsLabel";
            this.numberOfStringsLabel.Size = new System.Drawing.Size(240, 17);
            this.numberOfStringsLabel.TabIndex = 4;
            this.numberOfStringsLabel.Text = "Number of passwords";
            // 
            // numberOfStringsUpDown
            // 
            this.numberOfStringsUpDown.Location = new System.Drawing.Point(270, 200);
            this.numberOfStringsUpDown.Name = "numberOfStringsUpDown";
            this.numberOfStringsUpDown.Size = new System.Drawing.Size(72, 23);
            this.numberOfStringsUpDown.TabIndex = 5;
            this.numberOfStringsUpDown.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            this.numberOfStringsUpDown.Maximum = new decimal(new int[] { 1000, 0, 0, 0 });
            this.numberOfStringsUpDown.Value = new decimal(new int[] { 10, 0, 0, 0 });
            this.numberOfStringsUpDown.ValueChanged += new System.EventHandler(this.Rules_Changed);
            this.numberOfStringsUpDown.TextChanged += new System.EventHandler(this.UpDown_TextChanged);
            // 
            // strengthLabel
            // 
            this.strengthLabel.Location = new System.Drawing.Point(15, 232);
            this.strengthLabel.Name = "strengthLabel";
            this.strengthLabel.Size = new System.Drawing.Size(327, 17);
            this.strengthLabel.TabIndex = 6;
            // 
            // passwordsListBox
            // 
            this.passwordsListBox.Location = new System.Drawing.Point(18, 254);
            this.passwordsListBox.Name = "passwordsListBox";
            this.passwordsListBox.Size = new System.Drawing.Size(324, 164);
            this.passwordsListBox.TabIndex = 7;
            this.passwordsListBox.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.passwordsListBox.HorizontalScrollbar = true;
            this.passwordsListBox.IntegralHeight = false;
            this.passwordsListBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.PasswordsListBox_KeyDown);
            // 
            // generateButton
            // 
            this.generateButton.Location = new System.Drawing.Point(18, 444);
            this.generateButton.Name = "generateButton";
            this.generateButton.Size = new System.Drawing.Size(76, 26);
            this.generateButton.TabIndex = 8;
            this.generateButton.Text = "Generate";
            this.generateButton.UseVisualStyleBackColor = true;
            this.generateButton.Click += new System.EventHandler(this.GenerateButton_Click);
            // 
            // copyButton
            // 
            this.copyButton.Location = new System.Drawing.Point(100, 444);
            this.copyButton.Name = "copyButton";
            this.copyButton.Size = new System.Drawing.Size(60, 26);
            this.copyButton.TabIndex = 9;
            this.copyButton.Text = "Copy";
            this.copyButton.UseVisualStyleBackColor = true;
            this.copyButton.Click += new System.EventHandler(this.CopyButton_Click);
            // 
            // copyAllButton
            // 
            this.copyAllButton.Location = new System.Drawing.Point(166, 444);
            this.copyAllButton.Name = "copyAllButton";
            this.copyAllButton.Size = new System.Drawing.Size(70, 26);
            this.copyAllButton.TabIndex = 10;
            this.copyAllButton.Text = "Copy all";
            this.copyAllButton.UseVisualStyleBackColor = true;
            this.copyAllButton.Click += new System.EventHandler(this.CopyAllButton_Click);
            // 
            // useButton
            // 
            this.useButton.Location = new System.Drawing.Point(242, 444);
            this.useButton.Name = "useButton";
            this.useButton.Size = new System.Drawing.Size(100, 26);
            this.useButton.TabIndex = 11;
            this.useButton.Text = "Use password";
            this.useButton.UseVisualStyleBackColor = true;
            this.useButton.DialogResult = System.Windows.Forms.DialogResult.OK;
            // 
            // PasswordGeneratorFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(360, 480);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.generateButton);
            this.Controls.Add(this.copyButton);
            this.Controls.Add(this.copyAllButton);
            this.Controls.Add(this.useButton);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PasswordGeneratorFrom";
            this.ShowInTaskbar = false;
            this.SizeGripStyle = System.Windows.Forms.SizeGripStyle.Hide;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Password Generator";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PasswordGeneratorFrom_FormClosing);
            this.passwordPanel.ResumeLayout(false);
            this.passwordPanel.PerformLayout();
            this.passphrasePanel.ResumeLayout(false);
            this.passphrasePanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lengthUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minNumericUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.minSpecialUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.wordsUpDown)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numberOfStringsUpDown)).EndInit();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.RadioButton passwordRadioButton;
        private System.Windows.Forms.RadioButton passphraseRadioButton;
        private System.Windows.Forms.Panel passwordPanel;
        private System.Windows.Forms.Panel passphrasePanel;
        private System.Windows.Forms.Label lengthLabel;
        private System.Windows.Forms.NumericUpDown lengthUpDown;
        private System.Windows.Forms.CheckBox uppercaseCheckBox;
        private System.Windows.Forms.CheckBox lowercaseCheckBox;
        private System.Windows.Forms.CheckBox numericCheckBox;
        private System.Windows.Forms.CheckBox specialCheckBox;
        private System.Windows.Forms.Label minNumericLabel;
        private System.Windows.Forms.NumericUpDown minNumericUpDown;
        private System.Windows.Forms.Label minSpecialLabel;
        private System.Windows.Forms.NumericUpDown minSpecialUpDown;
        private System.Windows.Forms.CheckBox ambiguousCheckBox;
        private System.Windows.Forms.Label wordsLabel;
        private System.Windows.Forms.NumericUpDown wordsUpDown;
        private System.Windows.Forms.Label separatorLabel;
        private System.Windows.Forms.TextBox separatorTextBox;
        private System.Windows.Forms.CheckBox capitalizeCheckBox;
        private System.Windows.Forms.CheckBox addDigitCheckBox;
        private System.Windows.Forms.Label numberOfStringsLabel;
        private System.Windows.Forms.NumericUpDown numberOfStringsUpDown;
        private System.Windows.Forms.Label strengthLabel;
        private System.Windows.Forms.ListBox passwordsListBox;
        private System.Windows.Forms.Button generateButton;
        private System.Windows.Forms.Button copyButton;
        private System.Windows.Forms.Button copyAllButton;
        private System.Windows.Forms.Button useButton;
        private System.Windows.Forms.ToolTip passwordGeneratorToolTip;
    }
}
