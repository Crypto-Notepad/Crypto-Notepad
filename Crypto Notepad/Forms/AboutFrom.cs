using JCS;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    public partial class AboutFrom : ScaledForm
    {
        private const string repository = "https://github.com/Crypto-Notepad/Crypto-Notepad";

        private readonly Random rnd = new Random();
        private readonly Color defaultLinkColor;

        public AboutFrom()
        {
            InitializeComponent();
            defaultLinkColor = appLinksLabel.LinkColor;
            SetLinks(appLinksLabel, "     ",
                ("Website", "https://crypto-notepad.github.io/"),
                ("GitHub", repository),
                ("Documentation", repository + "/wiki/Documentation"),
                ("Release notes", repository + "/wiki/Release-Notes"),
                ("Donate", repository + "/wiki/Support-the-project"));
            SetLinks(contributorsLinksLabel, ", ",
                ("smaragdus", "https://github.com/smaragdus"),
                ("h5p9sl", "https://github.com/h5p9sl"));
            // The pages of FatCow and CodeProject are gone, so these are the copies in the Internet Archive
            SetLinks(iconsLinksLabel, ", ",
                ("Fluent UI", "https://github.com/microsoft/fluentui-system-icons"),
                ("Tabler", "https://github.com/tabler/tabler-icons"),
                ("Fugue", "https://p.yusukekamiyamane.com/"),
                ("Farm-Fresh", "https://web.archive.org/web/20210115231939/https://www.fatcow.com/free-icons"));
            SetLinks(librariesLinksLabel, ", ",
                ("Argon2", "https://github.com/kmaragon/Konscious.Security.Cryptography"),
                ("Fody", "https://github.com/Fody/Fody"),
                ("Settings provider", "https://web.archive.org/web/20241210064558/https://www.codeproject.com/Articles/20917/Creating-a-Custom-Settings-Provider"),
                ("Watermark", "https://web.archive.org/web/20250114095644/https://www.codeproject.com/Articles/319910/Custom-TextBox-with-watermark"),
                ("OS version", "https://web.archive.org/web/20241113095403/https://www.codeproject.com/Articles/73000/Getting-Operating-System-Version-Info-Even-for-Win"));
            SetLinks(wordsLinksLabel, ", ", ("EFF word list", "https://www.eff.org/dice"));
        }

        #region Methods
        private static void SetLinks(LinkLabel label, string separator, params (string Name, string Address)[] links)
        {
            StringBuilder text = new StringBuilder();
            label.Links.Clear();
            foreach ((string name, string address) in links)
            {
                text.Append(text.Length > 0 ? separator : "");
                label.Links.Add(text.Length, name.Length, address);
                text.Append(name.Replace(' ', '\u00A0')); // a name is not divided between two lines
            }
            label.Text = text.ToString();
        }

        internal override void ApplyTheme()
        {
            base.ApplyTheme();
            foreach (LinkLabel label in new[] { appLinksLabel, contributorsLinksLabel, iconsLinksLabel, librariesLinksLabel, wordsLinksLabel })
            {
                label.LinkColor = WindowTheme.IsDark ? Color.LightSkyBlue : defaultLinkColor;
            }
            foreach (Label label in new[] { appVersionLabel, contributorsLabel, iconsLabel, librariesLabel, wordsLabel })
            {
                label.ForeColor = Theme.Blend(WindowTheme.BackColor, WindowTheme.ForeColor, 0.65);
            }
            UpdateAppIcon();
        }

        protected override void OnScaled()
        {
            base.OnScaled();
            UpdateAppIcon();
        }

        // The largest picture of the icon is reduced, because the icon has no pictures for every scaling
        private void UpdateAppIcon()
        {
            int size = HighDpi.Scale(48, HighDpi.StandardDpi, DeviceDpi);
            Bitmap image = new Bitmap(size, size);
            using (Icon icon = new Icon((Icon)new ComponentResourceManager(typeof(MainForm)).GetObject("$this.Icon"), 256, 256))
            using (Bitmap original = icon.ToBitmap())
            using (Graphics graphics = Graphics.FromImage(image))
            {
                HighDpi.DrawImage(graphics, original, new Rectangle(0, 0, size, size));
            }
            appIconPictureBox.Image = image;
        }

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
            aboutToolTip.Show("Copied", copyInfoButton, 0, -copyInfoButton.Height, 1000);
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
        #endregion


        #region Event Handlers
        private void AboutWindow_Load(object sender, EventArgs e)
        {
            appVersionLabel.Text = "Version " + new Version(Application.ProductVersion).ToString(3);
        }

        private void LinksLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                Process.Start((string)e.Link.LinkData);
            }
        }

        private void CopyInfoButton_Click(object sender, EventArgs e)
        {
            GetDebugInfo();
        }

        private void RandomColorTimer_Tick(object sender, EventArgs e)
        {
            appNameLabel.ForeColor = Color.FromArgb(rnd.Next(256), rnd.Next(256), rnd.Next(256));
        }

        private void AppNameLabel_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                randomColorTimer.Enabled = !randomColorTimer.Enabled;
            }
        }
        #endregion
    }
}
