namespace Crypto_Notepad
{
    partial class EnterPasswordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(EnterPasswordForm));
            this.okButton = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lockPictureBox = new Crypto_Notepad.ScaledPictureBox();
            this.fileNameLabel = new System.Windows.Forms.Label();
            this.keyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.confirmKeyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.showKeyPictureBox = new Crypto_Notepad.ScaledPictureBox();
            this.keyFileTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.selectKeyFileButton = new System.Windows.Forms.Button();
            this.clearKeyFileButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.enterKeyFormToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.passwordGeneratorButton = new Crypto_Notepad.ScaledButton();
            this.savePasswordPanel = new System.Windows.Forms.Panel();
            this.savePasswordLabel = new System.Windows.Forms.Label();
            this.copyPasswordButton = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.savePasswordPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lockPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.showKeyPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // okButton
            // 
            this.okButton.Enabled = false;
            this.okButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.okButton.Location = new System.Drawing.Point(211, 130);
            this.okButton.Name = "okButton";
            this.okButton.Size = new System.Drawing.Size(53, 25);
            this.okButton.TabIndex = 1;
            this.okButton.Text = "OK";
            this.okButton.UseVisualStyleBackColor = true;
            this.okButton.Click += new System.EventHandler(this.OkButton_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.lockPictureBox);
            this.mainPanel.Controls.Add(this.fileNameLabel);
            this.mainPanel.Controls.Add(this.keyTextBox);
            this.mainPanel.Controls.Add(this.confirmKeyTextBox);
            this.mainPanel.Controls.Add(this.showKeyPictureBox);
            this.mainPanel.Controls.Add(this.keyFileTextBox);
            this.mainPanel.Controls.Add(this.selectKeyFileButton);
            this.mainPanel.Controls.Add(this.clearKeyFileButton);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(295, 125);
            this.mainPanel.TabIndex = 5;
            // 
            // lockPictureBox
            // 
            this.lockPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lockPictureBox.Cursor = System.Windows.Forms.Cursors.Default;
            this.lockPictureBox.Image = global::Crypto_Notepad.Properties.Resources.key_solid;
            this.lockPictureBox.Location = new System.Drawing.Point(8, 14);
            this.lockPictureBox.Name = "lockPictureBox";
            this.lockPictureBox.Size = new System.Drawing.Size(48, 48);
            this.lockPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lockPictureBox.TabIndex = 6;
            this.lockPictureBox.TabStop = false;
            // 
            // fileNameLabel
            // 
            this.fileNameLabel.AutoEllipsis = true;
            this.fileNameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.fileNameLabel.Location = new System.Drawing.Point(61, 14);
            this.fileNameLabel.Name = "fileNameLabel";
            this.fileNameLabel.Size = new System.Drawing.Size(221, 16);
            this.fileNameLabel.TabIndex = 6;
            this.fileNameLabel.Text = "File name";
            this.fileNameLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // keyTextBox
            // 
            this.keyTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.keyTextBox.Location = new System.Drawing.Point(64, 39);
            this.keyTextBox.Name = "keyTextBox";
            this.keyTextBox.Placeholder = "Password";
            this.keyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.keyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.keyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.keyTextBox.Size = new System.Drawing.Size(206, 23);
            this.keyTextBox.TabIndex = 0;
            this.keyTextBox.UseSystemPasswordChar = true;
            this.keyTextBox.TextChanged += new System.EventHandler(this.KeyTextBox_TextChanged);
            this.keyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyTextBox_KeyDown);
            // 
            // confirmKeyTextBox
            // 
            this.confirmKeyTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.confirmKeyTextBox.Location = new System.Drawing.Point(64, 64);
            this.confirmKeyTextBox.Name = "confirmKeyTextBox";
            this.confirmKeyTextBox.Placeholder = "Confirm password";
            this.confirmKeyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.confirmKeyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.confirmKeyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.confirmKeyTextBox.Size = new System.Drawing.Size(224, 23);
            this.confirmKeyTextBox.TabIndex = 1;
            this.confirmKeyTextBox.UseSystemPasswordChar = true;
            this.confirmKeyTextBox.TextChanged += new System.EventHandler(this.KeyTextBox_TextChanged);
            this.confirmKeyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.KeyTextBox_KeyDown);
            // 
            // showKeyPictureBox
            // 
            this.showKeyPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.showKeyPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.showKeyPictureBox.Image = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.showKeyPictureBox.InitialImage = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.showKeyPictureBox.Location = new System.Drawing.Point(269, 39);
            this.showKeyPictureBox.Name = "showKeyPictureBox";
            this.showKeyPictureBox.Size = new System.Drawing.Size(19, 23);
            this.showKeyPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.showKeyPictureBox.TabIndex = 3;
            this.showKeyPictureBox.TabStop = false;
            this.showKeyPictureBox.Click += new System.EventHandler(this.ShowKeyPictureBox_Click);
            // 
            // keyFileTextBox
            //
            this.keyFileTextBox.BackColor = System.Drawing.SystemColors.Window;
            this.keyFileTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.keyFileTextBox.Location = new System.Drawing.Point(64, 89);
            this.keyFileTextBox.Name = "keyFileTextBox";
            this.keyFileTextBox.Placeholder = "Key file (optional)";
            this.keyFileTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.keyFileTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.keyFileTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.keyFileTextBox.ReadOnly = true;
            this.keyFileTextBox.Size = new System.Drawing.Size(168, 23);
            this.keyFileTextBox.TabStop = false;
            //
            // selectKeyFileButton
            //
            this.selectKeyFileButton.Location = new System.Drawing.Point(233, 89);
            this.selectKeyFileButton.Name = "selectKeyFileButton";
            this.selectKeyFileButton.Size = new System.Drawing.Size(28, 23);
            this.selectKeyFileButton.TabIndex = 2;
            this.selectKeyFileButton.Text = "...";
            this.enterKeyFormToolTip.SetToolTip(this.selectKeyFileButton, "Select a key file");
            this.selectKeyFileButton.UseVisualStyleBackColor = true;
            this.selectKeyFileButton.Click += new System.EventHandler(this.SelectKeyFileButton_Click);
            //
            // clearKeyFileButton
            //
            this.clearKeyFileButton.Location = new System.Drawing.Point(261, 89);
            this.clearKeyFileButton.Name = "clearKeyFileButton";
            this.clearKeyFileButton.Size = new System.Drawing.Size(28, 23);
            this.clearKeyFileButton.TabIndex = 3;
            this.clearKeyFileButton.Text = "X";
            this.enterKeyFormToolTip.SetToolTip(this.clearKeyFileButton, "Don't use a key file");
            this.clearKeyFileButton.UseVisualStyleBackColor = true;
            this.clearKeyFileButton.Click += new System.EventHandler(this.ClearKeyFileButton_Click);
            //
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.Red;
            this.statusLabel.Location = new System.Drawing.Point(2, 135);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(0, 15);
            this.statusLabel.TabIndex = 11;
            // 
            // passwordGeneratorButton
            // 
            this.passwordGeneratorButton.Image = global::Crypto_Notepad.Properties.Resources.key_plus;
            this.passwordGeneratorButton.Location = new System.Drawing.Point(266, 130);
            this.passwordGeneratorButton.Name = "passwordGeneratorButton";
            this.passwordGeneratorButton.Size = new System.Drawing.Size(25, 25);
            this.passwordGeneratorButton.TabIndex = 10;
            this.enterKeyFormToolTip.SetToolTip(this.passwordGeneratorButton, "Password Generator");
            this.passwordGeneratorButton.UseVisualStyleBackColor = true;
            this.passwordGeneratorButton.Click += new System.EventHandler(this.PasswordGeneratorButton_Click);
            // 
            // savePasswordPanel
            // 
            this.savePasswordPanel.BackColor = System.Drawing.SystemColors.Info;
            this.savePasswordPanel.Controls.Add(this.savePasswordLabel);
            this.savePasswordPanel.Controls.Add(this.copyPasswordButton);
            this.savePasswordPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.savePasswordPanel.Location = new System.Drawing.Point(0, 160);
            this.savePasswordPanel.Name = "savePasswordPanel";
            this.savePasswordPanel.Size = new System.Drawing.Size(295, 40);
            this.savePasswordPanel.TabIndex = 20;
            this.savePasswordPanel.Visible = false;
            // 
            // savePasswordLabel
            // 
            this.savePasswordLabel.ForeColor = System.Drawing.SystemColors.InfoText;
            this.savePasswordLabel.Location = new System.Drawing.Point(5, 5);
            this.savePasswordLabel.Name = "savePasswordLabel";
            this.savePasswordLabel.Size = new System.Drawing.Size(222, 30);
            this.savePasswordLabel.TabIndex = 0;
            this.savePasswordLabel.Text = "Save the new password in a safe place,\r\nit can't be recovered.";
            // 
            // copyPasswordButton
            // 
            this.copyPasswordButton.Location = new System.Drawing.Point(232, 8);
            this.copyPasswordButton.Name = "copyPasswordButton";
            this.copyPasswordButton.Size = new System.Drawing.Size(56, 24);
            this.copyPasswordButton.TabIndex = 1;
            this.copyPasswordButton.Text = "Copy";
            this.copyPasswordButton.UseVisualStyleBackColor = true;
            this.copyPasswordButton.Click += new System.EventHandler(this.CopyPasswordButton_Click);
            // 
            // EnterPasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(295, 160);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.passwordGeneratorButton);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.savePasswordPanel);
            this.Controls.Add(this.okButton);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "EnterPasswordForm";
            this.Text = "Crypto Notepad";
            this.FormClosed += new System.Windows.Forms.FormClosedEventHandler(this.EnterPasswordForm_FormClosed);
            this.Load += new System.EventHandler(this.EnterPasswordForm_Load);
            this.Shown += new System.EventHandler(this.EnterPasswordForm_Shown);
            this.savePasswordPanel.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lockPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.showKeyPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button okButton;
        private Crypto_Notepad.ScaledPictureBox showKeyPictureBox;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel savePasswordPanel;
        private System.Windows.Forms.Label savePasswordLabel;
        private System.Windows.Forms.Button copyPasswordButton;
        private System.Windows.Forms.Label fileNameLabel;
        private Crypto_Notepad.ScaledPictureBox lockPictureBox;
        public System.Windows.Forms.PlaceholderTextBox keyTextBox;
        private System.Windows.Forms.PlaceholderTextBox confirmKeyTextBox;
        private System.Windows.Forms.PlaceholderTextBox keyFileTextBox;
        private System.Windows.Forms.Button selectKeyFileButton;
        private System.Windows.Forms.Button clearKeyFileButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ToolTip enterKeyFormToolTip;
        private Crypto_Notepad.ScaledButton passwordGeneratorButton;
    }
}