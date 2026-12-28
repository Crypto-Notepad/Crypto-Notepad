using System;
using System.Drawing;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A button inside the right end of a text field, see PrivateTextBox.AddButtons. It takes the colors of the field
    /// </summary>
    public class FieldButton : ScaledButton
    {
        public FieldButton()
        {
            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            UseVisualStyleBackColor = false;
            Cursor = Cursors.Hand;
        }

        // A button that is not in the Tab order, like the eye, doesn't take the focus from the field when it is clicked
        protected override void OnTabStopChanged(EventArgs e)
        {
            base.OnTabStopChanged(e);
            SetStyle(ControlStyles.Selectable, TabStop);
        }

        public void SetColors(Color back, Color fore)
        {
            BackColor = back;
            ForeColor = fore;
            FlatAppearance.MouseOverBackColor = Theme.Blend(back, fore, 0.12);
            FlatAppearance.MouseDownBackColor = Theme.Blend(back, fore, 0.22);
        }
    }
}
