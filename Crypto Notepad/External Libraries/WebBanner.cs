using System;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A thin message above the text with a link and a close button. It never takes the focus from the text
    /// </summary>
    public class WebBanner : Panel
    {
        public const string Message = "Crypto Notepad is now on the web. Open your notes in a browser on any device.";

        // A label that is not selected by a click, so the text keeps the focus
        private sealed class ClickLabel : Label
        {
            public ClickLabel()
            {
                SetStyle(ControlStyles.Selectable, false);
                Cursor = Cursors.Hand;
                TextAlign = ContentAlignment.MiddleCenter;
            }
        }

        private readonly Label message = new Label { Name = "webBannerMessage", Text = Message, AutoEllipsis = true, TextAlign = ContentAlignment.MiddleLeft };
        private readonly ClickLabel link = new ClickLabel { Name = "webBannerLink", Text = "Try it", TextAlign = ContentAlignment.MiddleLeft };
        private readonly ClickLabel close = new ClickLabel { Name = "webBannerClose", Text = "X" };
        private Font underlined;

        public event EventHandler LinkClicked;

        public event EventHandler Closed;

        public WebBanner()
        {
            TabStop = false;
            underlined = new Font(Font, FontStyle.Underline);
            close.Font = new Font("Segoe UI Black", Font.Size - 0.75f, FontStyle.Bold, Font.Unit);
            Controls.AddRange(new Control[] { message, link, close });
            link.Click += (sender, e) => LinkClicked?.Invoke(this, e);
            close.Click += (sender, e) => Closed?.Invoke(this, e);
            link.MouseEnter += (sender, e) => link.Font = underlined;
            link.MouseLeave += (sender, e) => link.ResetFont();
            close.MouseEnter += (sender, e) => close.ForeColor = ForeColor;
            close.MouseLeave += (sender, e) => close.ForeColor = Theme.Blend(BackColor, ForeColor, 0.6);
        }

        /// <param name="back">The color of the toolbar</param>
        /// <param name="fore">The color of the text of the toolbar</param>
        /// <param name="linkColor">The same as the links in the other places</param>
        public void SetColors(Color back, Color fore, Color linkColor)
        {
            BackColor = Theme.Blend(back, linkColor, 0.12);
            ForeColor = message.ForeColor = fore;
            link.ForeColor = linkColor;
            close.ForeColor = Theme.Blend(BackColor, fore, 0.6);
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            underlined?.Dispose();
            underlined = new Font(Font, FontStyle.Underline);
            close.Font = new Font("Segoe UI Black", Font.Size - 0.75f, FontStyle.Bold, Font.Unit); // the same cross as in the toolbar
        }

        protected override void OnLayout(LayoutEventArgs levent)
        {
            base.OnLayout(levent);
            int space = HighDpi.Scale(14, HighDpi.StandardDpi, DeviceDpi);
            int gap = HighDpi.Scale(8, HighDpi.StandardDpi, DeviceDpi);
            int height = ClientSize.Height - 1; // the last line is the border
            int closeWidth = HighDpi.Scale(24, HighDpi.StandardDpi, DeviceDpi);
            close.SetBounds(ClientSize.Width - closeWidth - gap / 2, 0, closeWidth, height);
            link.Width = link.GetPreferredSize(Size.Empty).Width;
            link.SetBounds(close.Left - gap - link.Width, 0, link.Width, height);
            // A narrow window cuts the message, the link stays visible
            int messageWidth = Math.Min(message.GetPreferredSize(Size.Empty).Width, link.Left - space - gap);
            message.SetBounds(space, 0, Math.Max(0, messageWidth), height);
            link.Left = Math.Min(link.Left, message.Right + gap);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            using (Pen pen = new Pen(Theme.Blend(BackColor, ForeColor, 0.2)))
            {
                e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            }
        }
    }
}
