using JCS;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class AboutFrom : ScaledForm
    {
        private Random rnd = new Random();

        // These pages are gone from their sites, so their names are links to the copies in the Internet Archive
        private static readonly Dictionary<string, string> archivedPages = new Dictionary<string, string>
        {
            ["Creating a Custom Settings Provider"] = "https://web.archive.org/web/20241210064558/https://www.codeproject.com/Articles/20917/Creating-a-Custom-Settings-Provider",
            ["Custom TextBox with Watermark"] = "https://web.archive.org/web/20250114095644/https://www.codeproject.com/Articles/319910/Custom-TextBox-with-watermark",
            ["Getting Operating System Version Info"] = "https://web.archive.org/web/20241113095403/https://www.codeproject.com/Articles/73000/Getting-Operating-System-Version-Info-Even-for-Win",
            ["Free icons by FatCow"] = "https://web.archive.org/web/20210115231939/https://www.fatcow.com/free-icons"
        };

        public AboutFrom()
        {
            InitializeComponent();
        }

        #region Methods     
        private void GetDebugInfo() 
        {
            Version vrs = new Version(Application.ProductVersion);
            StringBuilder sb = new StringBuilder(string.Empty);
            sb.AppendLine("App version = " + vrs);
            sb.AppendLine(string.Format("OS name = {0}", OSVersionInfo.Name));
            sb.AppendLine(string.Format("OS version = {0}", OSVersionInfo.VersionString));
            sb.AppendLine(".Net Framework = " + Methods.GetDotNetVersion());
            if (!ClipboardHelper.TrySetText(sb.ToString()))
            {
                ClipboardHelper.ShowBusyMessage(this);
                return;
            }
            aboutToolTip.AutoPopDelay = 1000;
            aboutToolTip.SetToolTip(appVersionLabel, "Copied");
        }
        #endregion


        #region Event Handlers
        private void AboutWindow_Load(object sender, EventArgs e)
        {
            Version vrs = new Version(Application.ProductVersion);
            appVersionLabel.Text = string.Format(PublicVar.appName + " {0}.{1}.{2}", vrs.Major, vrs.Minor, vrs.Build);
        }

        protected override void OnShown(EventArgs e)
        {
            appInfoRichTextBox.SetLinks(archivedPages.Keys);
            base.OnShown(e);
        }

        protected override bool ProcessDialogKey(Keys keyData)
        {
            if (ModifierKeys == Keys.None && keyData == Keys.Escape)
            {
                Close();
                return true;
            }
            return base.ProcessDialogKey(keyData);
        }

        private void RandomColorTimer_Tick(object sender, EventArgs e)
        {
            Color randomColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
            appVersionLabel.ForeColor = randomColor;
        }

        private void AppVersionLabel_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                GetDebugInfo();
            }
        }

        private void AppInfoRichTextBox_LinkClicked(object sender, LinkClickedEventArgs e)
        {
            Process.Start(archivedPages.TryGetValue(e.LinkText, out string address) ? address : e.LinkText);
        }

        private void AppVersionLabel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                GetDebugInfo();
            }

            if (e.Button == MouseButtons.Right)
            {
                if (randomColorTimer.Enabled)
                {
                    randomColorTimer.Stop();
                }
                else
                {
                    randomColorTimer.Start();
                }
            }
        }

        private void appVersionLabel_MouseEnter(object sender, EventArgs e)
        {
            aboutToolTip.AutoPopDelay = 5000;
            aboutToolTip.SetToolTip(appVersionLabel, "Left click for copy debug info to the clipboard");
        }
        #endregion


    }
}
