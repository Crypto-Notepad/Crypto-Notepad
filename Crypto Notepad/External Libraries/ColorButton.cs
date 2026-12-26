using System;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// Shows a color. It can be selected with the keyboard too
    /// </summary>
    class ColorButton : Button
    {
        public ColorButton()
        {
            FlatStyle = FlatStyle.Flat;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            FlatAppearance.MouseOverBackColor = FlatAppearance.MouseDownBackColor = BackColor;
            FlatAppearance.BorderColor = Color.Gray;
        }
    }
}
