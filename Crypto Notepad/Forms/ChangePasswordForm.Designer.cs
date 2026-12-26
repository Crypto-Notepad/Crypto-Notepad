namespace Crypto_Notepad
{
    partial class ChangePasswordForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ChangePasswordForm));
            this.acceptButton = new System.Windows.Forms.Button();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lockPictureBox = new Crypto_Notepad.ScaledPictureBox();
            this.showNewKeyPictureBox = new Crypto_Notepad.ScaledPictureBox();
            this.showOldKeyPictureBox = new Crypto_Notepad.ScaledPictureBox();
            this.keyFileTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.selectKeyFileButton = new System.Windows.Forms.Button();
            this.clearKeyFileButton = new System.Windows.Forms.Button();
            this.statusLabel = new System.Windows.Forms.Label();
            this.changeKeyFormToolTip = new System.Windows.Forms.ToolTip(this.components);
            this.passwordGeneratorButton = new Crypto_Notepad.ScaledButton();
            this.oldKeyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.newKeyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.confirmKeyTextBox = new System.Windows.Forms.PlaceholderTextBox();
            this.savePasswordPanel = new System.Windows.Forms.Panel();
            this.savePasswordLabel = new System.Windows.Forms.Label();
            this.copyPasswordButton = new System.Windows.Forms.Button();
            this.mainPanel.SuspendLayout();
            this.savePasswordPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lockPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.showNewKeyPictureBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.showOldKeyPictureBox)).BeginInit();
            this.SuspendLayout();
            // 
            // acceptButton
            // 
            this.acceptButton.Enabled = false;
            this.acceptButton.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.acceptButton.Location = new System.Drawing.Point(211, 130);
            this.acceptButton.Name = "acceptButton";
            this.acceptButton.Size = new System.Drawing.Size(53, 25);
            this.acceptButton.TabIndex = 5;
            this.acceptButton.Text = "Accept";
            this.acceptButton.UseVisualStyleBackColor = true;
            this.acceptButton.Click += new System.EventHandler(this.AcceptButton_Click);
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.Controls.Add(this.lockPictureBox);
            this.mainPanel.Controls.Add(this.showNewKeyPictureBox);
            this.mainPanel.Controls.Add(this.showOldKeyPictureBox);
            this.mainPanel.Controls.Add(this.oldKeyTextBox);
            this.mainPanel.Controls.Add(this.newKeyTextBox);
            this.mainPanel.Controls.Add(this.confirmKeyTextBox);
            this.mainPanel.Controls.Add(this.keyFileTextBox);
            this.mainPanel.Controls.Add(this.selectKeyFileButton);
            this.mainPanel.Controls.Add(this.clearKeyFileButton);
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.mainPanel.Location = new System.Drawing.Point(0, 0);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(295, 125);
            this.mainPanel.TabIndex = 6;
            // 
            // lockPictureBox
            // 
            this.lockPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lockPictureBox.Cursor = System.Windows.Forms.Cursors.Default;
            this.lockPictureBox.Image = global::Crypto_Notepad.Properties.Resources.gnupg_keys;
            this.lockPictureBox.Location = new System.Drawing.Point(8, 14);
            this.lockPictureBox.Name = "lockPictureBox";
            this.lockPictureBox.Size = new System.Drawing.Size(48, 48);
            this.lockPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.lockPictureBox.TabIndex = 7;
            this.lockPictureBox.TabStop = false;
            // 
            // showNewKeyPictureBox
            // 
            this.showNewKeyPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.showNewKeyPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.showNewKeyPictureBox.Image = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.showNewKeyPictureBox.Location = new System.Drawing.Point(269, 39);
            this.showNewKeyPictureBox.Name = "showNewKeyPictureBox";
            this.showNewKeyPictureBox.Size = new System.Drawing.Size(19, 23);
            this.showNewKeyPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.showNewKeyPictureBox.TabIndex = 5;
            this.showNewKeyPictureBox.TabStop = false;
            this.showNewKeyPictureBox.Click += new System.EventHandler(this.ShowNewKeyPictureBox_Click);
            // 
            // showOldKeyPictureBox
            // 
            this.showOldKeyPictureBox.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.showOldKeyPictureBox.Cursor = System.Windows.Forms.Cursors.Hand;
            this.showOldKeyPictureBox.Image = global::Crypto_Notepad.Properties.Resources.eye_half;
            this.showOldKeyPictureBox.Location = new System.Drawing.Point(269, 14);
            this.showOldKeyPictureBox.Name = "showOldKeyPictureBox";
            this.showOldKeyPictureBox.Size = new System.Drawing.Size(19, 23);
            this.showOldKeyPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.showOldKeyPictureBox.TabIndex = 5;
            this.showOldKeyPictureBox.TabStop = false;
            this.showOldKeyPictureBox.Click += new System.EventHandler(this.ShowOldKeyPictureBox_Click);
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
            this.selectKeyFileButton.TabIndex = 3;
            this.selectKeyFileButton.Text = "...";
            this.changeKeyFormToolTip.SetToolTip(this.selectKeyFileButton, "Select a key file");
            this.selectKeyFileButton.UseVisualStyleBackColor = true;
            this.selectKeyFileButton.Click += new System.EventHandler(this.SelectKeyFileButton_Click);
            //
            // clearKeyFileButton
            //
            this.clearKeyFileButton.Location = new System.Drawing.Point(261, 89);
            this.clearKeyFileButton.Name = "clearKeyFileButton";
            this.clearKeyFileButton.Size = new System.Drawing.Size(28, 23);
            this.clearKeyFileButton.TabIndex = 4;
            this.clearKeyFileButton.Text = "X";
            this.changeKeyFormToolTip.SetToolTip(this.clearKeyFileButton, "Don't use a key file");
            this.clearKeyFileButton.UseVisualStyleBackColor = true;
            this.clearKeyFileButton.Click += new System.EventHandler(this.ClearKeyFileButton_Click);
            //
            // statusLabel
            // 
            this.statusLabel.AutoSize = true;
            this.statusLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.statusLabel.ForeColor = System.Drawing.Color.Black;
            this.statusLabel.Location = new System.Drawing.Point(2, 135);
            this.statusLabel.Name = "statusLabel";
            this.statusLabel.Size = new System.Drawing.Size(38, 15);
            this.statusLabel.TabIndex = 7;
            this.statusLabel.Text = "status";
            // 
            // passwordGeneratorButton
            // 
            this.passwordGeneratorButton.Image = global::Crypto_Notepad.Properties.Resources.key_plus;
            this.passwordGeneratorButton.Location = new System.Drawing.Point(266, 130);
            this.passwordGeneratorButton.Name = "passwordGeneratorButton";
            this.passwordGeneratorButton.Size = new System.Drawing.Size(25, 25);
            this.passwordGeneratorButton.TabIndex = 9;
            this.changeKeyFormToolTip.SetToolTip(this.passwordGeneratorButton, "Password Generator");
            this.passwordGeneratorButton.UseVisualStyleBackColor = true;
            this.passwordGeneratorButton.Click += new System.EventHandler(this.PasswordGeneratorButton_Click);
            // 
            // oldKeyTextBox
            // 
            this.oldKeyTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.oldKeyTextBox.Location = new System.Drawing.Point(64, 14);
            this.oldKeyTextBox.Name = "oldKeyTextBox";
            this.oldKeyTextBox.Placeholder = "Old password";
            this.oldKeyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.oldKeyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.oldKeyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.oldKeyTextBox.Size = new System.Drawing.Size(206, 23);
            this.oldKeyTextBox.TabIndex = 0;
            this.oldKeyTextBox.UseSystemPasswordChar = true;
            this.oldKeyTextBox.TextChanged += new System.EventHandler(this.OldKeyTextBox_TextChanged);
            this.oldKeyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.OldKeyTextBox_KeyDown);
            // 
            // newKeyTextBox
            // 
            this.newKeyTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newKeyTextBox.Location = new System.Drawing.Point(64, 39);
            this.newKeyTextBox.Name = "newKeyTextBox";
            this.newKeyTextBox.Placeholder = "New password";
            this.newKeyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.newKeyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.newKeyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.newKeyTextBox.Size = new System.Drawing.Size(206, 23);
            this.newKeyTextBox.TabIndex = 1;
            this.newKeyTextBox.UseSystemPasswordChar = true;
            this.newKeyTextBox.TextChanged += new System.EventHandler(this.NewKeyTextBox_TextChanged);
            this.newKeyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NewKeyTextBox_KeyDown);
            //
            // confirmKeyTextBox
            //
            this.confirmKeyTextBox.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.confirmKeyTextBox.Location = new System.Drawing.Point(64, 64);
            this.confirmKeyTextBox.Name = "confirmKeyTextBox";
            this.confirmKeyTextBox.Placeholder = "Confirm new password";
            this.confirmKeyTextBox.PlaceholderActiveForeColor = System.Drawing.Color.DarkGray;
            this.confirmKeyTextBox.PlaceholderFont = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.confirmKeyTextBox.PlaceholderForeColor = System.Drawing.Color.DarkGray;
            this.confirmKeyTextBox.Size = new System.Drawing.Size(206, 23);
            this.confirmKeyTextBox.TabIndex = 2;
            this.confirmKeyTextBox.UseSystemPasswordChar = true;
            this.confirmKeyTextBox.TextChanged += new System.EventHandler(this.NewKeyTextBox_TextChanged);
            this.confirmKeyTextBox.KeyDown += new System.Windows.Forms.KeyEventHandler(this.NewKeyTextBox_KeyDown);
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
            // ChangePasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(295, 160);
            this.Controls.Add(this.passwordGeneratorButton);
            this.Controls.Add(this.statusLabel);
            this.Controls.Add(this.acceptButton);
            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.savePasswordPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChangePasswordForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change Password";
            this.savePasswordPanel.ResumeLayout(false);
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.lockPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.showNewKeyPictureBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.showOldKeyPictureBox)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PlaceholderTextBox oldKeyTextBox;
        private System.Windows.Forms.PlaceholderTextBox newKeyTextBox;
        private System.Windows.Forms.PlaceholderTextBox confirmKeyTextBox;
        private System.Windows.Forms.Button acceptButton;
        private Crypto_Notepad.ScaledPictureBox showOldKeyPictureBox;
        private Crypto_Notepad.ScaledPictureBox showNewKeyPictureBox;
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel savePasswordPanel;
        private System.Windows.Forms.Label savePasswordLabel;
        private System.Windows.Forms.Button copyPasswordButton;
        private Crypto_Notepad.ScaledPictureBox lockPictureBox;
        private System.Windows.Forms.PlaceholderTextBox keyFileTextBox;
        private System.Windows.Forms.Button selectKeyFileButton;
        private System.Windows.Forms.Button clearKeyFileButton;
        private System.Windows.Forms.Label statusLabel;
        private System.Windows.Forms.ToolTip changeKeyFormToolTip;
        private Crypto_Notepad.ScaledButton passwordGeneratorButton;
    }
}