namespace Crypto_Notepad
{
    partial class AboutFrom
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(AboutFrom));
            this.randomColorTimer = new System.Windows.Forms.Timer(this.components);
            this.aboutToolTip = new Crypto_Notepad.ThemeToolTip(this.components);
            this.appIconPictureBox = new System.Windows.Forms.PictureBox();
            this.appNameLabel = new System.Windows.Forms.Label();
            this.appVersionLabel = new System.Windows.Forms.Label();
            this.copyInfoButton = new System.Windows.Forms.Button();
            this.descriptionLabel = new System.Windows.Forms.Label();
            this.webLinkLabel = new System.Windows.Forms.LinkLabel();
            this.appLinksLabel = new System.Windows.Forms.LinkLabel();
            this.thanksGroupBox = new Crypto_Notepad.HeadingGroupBox();
            this.contributorsLabel = new System.Windows.Forms.Label();
            this.contributorsLinksLabel = new System.Windows.Forms.LinkLabel();
            this.iconsLabel = new System.Windows.Forms.Label();
            this.iconsLinksLabel = new System.Windows.Forms.LinkLabel();
            this.librariesLabel = new System.Windows.Forms.Label();
            this.librariesLinksLabel = new System.Windows.Forms.LinkLabel();
            this.wordsLabel = new System.Windows.Forms.Label();
            this.wordsLinksLabel = new System.Windows.Forms.LinkLabel();
            ((System.ComponentModel.ISupportInitialize)(this.appIconPictureBox)).BeginInit();
            this.thanksGroupBox.SuspendLayout();
            this.SuspendLayout();
            // 
            // randomColorTimer
            // 
            this.randomColorTimer.Interval = 200;
            this.randomColorTimer.Tick += new System.EventHandler(this.RandomColorTimer_Tick);
            // 
            // appIconPictureBox
            // 
            this.appIconPictureBox.Location = new System.Drawing.Point(16, 14);
            this.appIconPictureBox.Name = "appIconPictureBox";
            this.appIconPictureBox.Size = new System.Drawing.Size(48, 48);
            this.appIconPictureBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.appIconPictureBox.TabIndex = 0;
            this.appIconPictureBox.TabStop = false;
            // 
            // appNameLabel
            // 
            this.appNameLabel.AutoSize = true;
            this.appNameLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 15.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.appNameLabel.Location = new System.Drawing.Point(74, 12);
            this.appNameLabel.Name = "appNameLabel";
            this.appNameLabel.Size = new System.Drawing.Size(160, 30);
            this.appNameLabel.TabIndex = 1;
            this.appNameLabel.Text = "Crypto Notepad";
            this.appNameLabel.MouseClick += new System.Windows.Forms.MouseEventHandler(this.AppNameLabel_MouseClick);
            // 
            // appVersionLabel
            // 
            this.appVersionLabel.AutoSize = true;
            this.appVersionLabel.Location = new System.Drawing.Point(77, 43);
            this.appVersionLabel.Name = "appVersionLabel";
            this.appVersionLabel.Size = new System.Drawing.Size(75, 15);
            this.appVersionLabel.TabIndex = 2;
            this.appVersionLabel.Text = "Version 1.0.0";
            // 
            // copyInfoButton
            // 
            this.copyInfoButton.Location = new System.Drawing.Point(270, 24);
            this.copyInfoButton.Name = "copyInfoButton";
            this.copyInfoButton.Size = new System.Drawing.Size(124, 25);
            this.copyInfoButton.TabIndex = 0;
            this.copyInfoButton.Text = "Copy version info";
            this.copyInfoButton.UseVisualStyleBackColor = true;
            this.copyInfoButton.Click += new System.EventHandler(this.CopyInfoButton_Click);
            // 
            // descriptionLabel
            // 
            this.descriptionLabel.Location = new System.Drawing.Point(14, 76);
            this.descriptionLabel.Name = "descriptionLabel";
            this.descriptionLabel.Size = new System.Drawing.Size(380, 34);
            this.descriptionLabel.TabIndex = 3;
            this.descriptionLabel.Text = "Simple notepad that saves files encrypted with a password.\r\nFree and open source app by Sigmanor, MIT license.";
            // 
            // webLinkLabel
            // 
            this.webLinkLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.webLinkLabel.Location = new System.Drawing.Point(14, 116);
            this.webLinkLabel.Name = "webLinkLabel";
            this.webLinkLabel.Size = new System.Drawing.Size(380, 20);
            this.webLinkLabel.TabIndex = 4;
            this.webLinkLabel.TabStop = true;
            this.webLinkLabel.Text = "Links";
            this.webLinkLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // appLinksLabel
            // 
            this.appLinksLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.appLinksLabel.Location = new System.Drawing.Point(14, 142);
            this.appLinksLabel.Name = "appLinksLabel";
            this.appLinksLabel.Size = new System.Drawing.Size(380, 20);
            this.appLinksLabel.TabIndex = 5;
            this.appLinksLabel.TabStop = true;
            this.appLinksLabel.Text = "Links";
            this.appLinksLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // thanksGroupBox
            // 
            this.thanksGroupBox.Controls.Add(this.contributorsLabel);
            this.thanksGroupBox.Controls.Add(this.contributorsLinksLabel);
            this.thanksGroupBox.Controls.Add(this.iconsLabel);
            this.thanksGroupBox.Controls.Add(this.iconsLinksLabel);
            this.thanksGroupBox.Controls.Add(this.librariesLabel);
            this.thanksGroupBox.Controls.Add(this.librariesLinksLabel);
            this.thanksGroupBox.Controls.Add(this.wordsLabel);
            this.thanksGroupBox.Controls.Add(this.wordsLinksLabel);
            this.thanksGroupBox.Location = new System.Drawing.Point(17, 170);
            this.thanksGroupBox.Name = "thanksGroupBox";
            this.thanksGroupBox.Size = new System.Drawing.Size(378, 130);
            this.thanksGroupBox.TabIndex = 6;
            this.thanksGroupBox.TabStop = false;
            this.thanksGroupBox.Text = "Thanks to";
            // 
            // contributorsLabel
            // 
            this.contributorsLabel.Location = new System.Drawing.Point(-3, 34);
            this.contributorsLabel.Name = "contributorsLabel";
            this.contributorsLabel.Size = new System.Drawing.Size(80, 20);
            this.contributorsLabel.TabIndex = 0;
            this.contributorsLabel.Text = "Contributors";
            // 
            // contributorsLinksLabel
            // 
            this.contributorsLinksLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.contributorsLinksLabel.Location = new System.Drawing.Point(84, 34);
            this.contributorsLinksLabel.Name = "contributorsLinksLabel";
            this.contributorsLinksLabel.Size = new System.Drawing.Size(294, 20);
            this.contributorsLinksLabel.TabIndex = 1;
            this.contributorsLinksLabel.TabStop = true;
            this.contributorsLinksLabel.Text = "Links";
            this.contributorsLinksLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // iconsLabel
            // 
            this.iconsLabel.Location = new System.Drawing.Point(-3, 56);
            this.iconsLabel.Name = "iconsLabel";
            this.iconsLabel.Size = new System.Drawing.Size(80, 20);
            this.iconsLabel.TabIndex = 2;
            this.iconsLabel.Text = "Icons";
            // 
            // iconsLinksLabel
            // 
            this.iconsLinksLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.iconsLinksLabel.Location = new System.Drawing.Point(84, 56);
            this.iconsLinksLabel.Name = "iconsLinksLabel";
            this.iconsLinksLabel.Size = new System.Drawing.Size(294, 20);
            this.iconsLinksLabel.TabIndex = 3;
            this.iconsLinksLabel.TabStop = true;
            this.iconsLinksLabel.Text = "Links";
            this.iconsLinksLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // librariesLabel
            // 
            this.librariesLabel.Location = new System.Drawing.Point(-3, 78);
            this.librariesLabel.Name = "librariesLabel";
            this.librariesLabel.Size = new System.Drawing.Size(80, 20);
            this.librariesLabel.TabIndex = 4;
            this.librariesLabel.Text = "Libraries";
            // 
            // librariesLinksLabel
            // 
            this.librariesLinksLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.librariesLinksLabel.Location = new System.Drawing.Point(84, 78);
            this.librariesLinksLabel.Name = "librariesLinksLabel";
            this.librariesLinksLabel.Size = new System.Drawing.Size(294, 20);
            this.librariesLinksLabel.TabIndex = 5;
            this.librariesLinksLabel.TabStop = true;
            this.librariesLinksLabel.Text = "Links";
            this.librariesLinksLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // wordsLabel
            // 
            this.wordsLabel.Location = new System.Drawing.Point(-3, 100);
            this.wordsLabel.Name = "wordsLabel";
            this.wordsLabel.Size = new System.Drawing.Size(80, 20);
            this.wordsLabel.TabIndex = 6;
            this.wordsLabel.Text = "Words";
            // 
            // wordsLinksLabel
            // 
            this.wordsLinksLabel.LinkBehavior = System.Windows.Forms.LinkBehavior.HoverUnderline;
            this.wordsLinksLabel.Location = new System.Drawing.Point(84, 100);
            this.wordsLinksLabel.Name = "wordsLinksLabel";
            this.wordsLinksLabel.Size = new System.Drawing.Size(294, 20);
            this.wordsLinksLabel.TabIndex = 7;
            this.wordsLinksLabel.TabStop = true;
            this.wordsLinksLabel.Text = "Links";
            this.wordsLinksLabel.LinkClicked += new System.Windows.Forms.LinkLabelLinkClickedEventHandler(this.LinksLabel_LinkClicked);
            // 
            // AboutFrom
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(408, 310);
            this.Controls.Add(this.thanksGroupBox);
            this.Controls.Add(this.appLinksLabel);
            this.Controls.Add(this.webLinkLabel);
            this.Controls.Add(this.descriptionLabel);
            this.Controls.Add(this.copyInfoButton);
            this.Controls.Add(this.appVersionLabel);
            this.Controls.Add(this.appNameLabel);
            this.Controls.Add(this.appIconPictureBox);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(204)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "AboutFrom";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "About";
            this.Load += new System.EventHandler(this.AboutWindow_Load);
            ((System.ComponentModel.ISupportInitialize)(this.appIconPictureBox)).EndInit();
            this.thanksGroupBox.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Timer randomColorTimer;
        private Crypto_Notepad.ThemeToolTip aboutToolTip;
        private System.Windows.Forms.PictureBox appIconPictureBox;
        private System.Windows.Forms.Label appNameLabel;
        private System.Windows.Forms.Label appVersionLabel;
        private System.Windows.Forms.Button copyInfoButton;
        private System.Windows.Forms.Label descriptionLabel;
        private System.Windows.Forms.LinkLabel webLinkLabel;
        private System.Windows.Forms.LinkLabel appLinksLabel;
        private Crypto_Notepad.HeadingGroupBox thanksGroupBox;
        private System.Windows.Forms.Label contributorsLabel;
        private System.Windows.Forms.LinkLabel contributorsLinksLabel;
        private System.Windows.Forms.Label iconsLabel;
        private System.Windows.Forms.LinkLabel iconsLinksLabel;
        private System.Windows.Forms.Label librariesLabel;
        private System.Windows.Forms.LinkLabel librariesLinksLabel;
        private System.Windows.Forms.Label wordsLabel;
        private System.Windows.Forms.LinkLabel wordsLinksLabel;
    }
}
