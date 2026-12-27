using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Shows buttons one after another. If there is not enough space, it adds rows
    /// </summary>
    public class ToolbarPanel : Panel
    {
        private const int buttonSize = 24;

        /// <summary>
        /// Is always at the right side of the first row
        /// </summary>
        public Control CloseButton { get; set; }

        internal IEnumerable<ScaledPictureBox> Buttons => Controls.OfType<ScaledPictureBox>();

        internal void SetButtons(IEnumerable<ScaledPictureBox> buttons)
        {
            SuspendLayout();
            foreach (ScaledPictureBox button in Buttons.ToList())
            {
                Controls.Remove(button);
            }
            Controls.AddRange(buttons.ToArray());
            ResumeLayout();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int size = HighDpi.Scale(buttonSize, HighDpi.StandardDpi, DeviceDpi);
            int space = HighDpi.Scale(1, HighDpi.StandardDpi, DeviceDpi);
            int closeWidth = HighDpi.Scale(18, HighDpi.StandardDpi, DeviceDpi);
            CloseButton?.SetBounds(ClientSize.Width - closeWidth, 0, closeWidth, Math.Min(size, ClientSize.Height));
            int count = 0;
            int rowLength = Math.Max(1, (ClientSize.Width - closeWidth) / size);
            foreach (ScaledPictureBox button in Buttons)
            {
                button.SetBounds(count % rowLength * size, count / rowLength * size, size - 2 * space, size - 2 * space);
                count++;
            }
            int height = Math.Max(1, (count + rowLength - 1) / rowLength) * size;
            if (Height != height && ClientSize.Width > 0)
            {
                Height = height;
            }
        }
    }
}
