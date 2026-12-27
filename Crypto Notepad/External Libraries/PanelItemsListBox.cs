using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace Crypto_Notepad
{
    /// <summary>
    /// A list with check boxes, the items can be moved with the mouse or with Alt+Up and Alt+Down
    /// </summary>
    class PanelItemsListBox : ListBox
    {
        private const int itemHeight = 21;
        private const int checkWidth = 21;
        private int draggedIndex = -1;

        /// <summary>
        /// The user has moved, shown or hidden an item
        /// </summary>
        public event EventHandler ItemsChanged;

        public PanelItemsListBox()
        {
            DrawMode = DrawMode.OwnerDrawFixed;
            IntegralHeight = false;
        }

        internal List<PanelItem> GetItems()
        {
            return Items.Cast<PanelItem>().ToList();
        }

        internal void SetItems(IEnumerable<PanelItem> items)
        {
            BeginUpdate();
            Items.Clear();
            Items.AddRange(items.ToArray());
            EndUpdate();
        }

        /// <param name="step">-1 to move up, 1 to move down</param>
        public void MoveSelected(int step)
        {
            if (SelectedIndex != -1)
            {
                MoveItem(SelectedIndex, SelectedIndex + step);
            }
        }

        private void MoveItem(int index, int newIndex)
        {
            if (newIndex < 0 || newIndex >= Items.Count || newIndex == index)
            {
                return;
            }
            object item = Items[index];
            int top = TopIndex;
            BeginUpdate();
            Items.RemoveAt(index);
            Items.Insert(newIndex, item);
            TopIndex = top;
            SelectedIndex = newIndex;
            EndUpdate();
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void ToggleItem(int index)
        {
            PanelItem item = (PanelItem)Items[index];
            item.IsVisible = !item.IsVisible;
            Invalidate(GetItemRectangle(index));
            ItemsChanged?.Invoke(this, EventArgs.Empty);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            int index = IndexFromPoint(e.Location);
            if (e.Button != MouseButtons.Left || index < 0 || index >= Items.Count)
            {
                return;
            }
            if (e.X < Scaled(checkWidth))
            {
                ToggleItem(index);
            }
            else
            {
                draggedIndex = index;
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button != MouseButtons.Left || draggedIndex == -1)
            {
                return;
            }
            int index = Math.Max(0, Math.Min(Items.Count - 1, TopIndex + (int)Math.Floor((double)e.Y / ItemHeight)));
            if (index != draggedIndex)
            {
                MoveItem(draggedIndex, index);
                draggedIndex = index;
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            draggedIndex = -1;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (e.KeyData == Keys.Space && SelectedIndex != -1)
            {
                ToggleItem(SelectedIndex);
                e.Handled = e.SuppressKeyPress = true;
            }
            if (e.KeyData == (Keys.Alt | Keys.Up) || e.KeyData == (Keys.Alt | Keys.Down))
            {
                MoveSelected(e.KeyCode == Keys.Up ? -1 : 1);
                e.Handled = e.SuppressKeyPress = true;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ItemHeight = Scaled(itemHeight);
        }

        protected override void OnDpiChangedAfterParent(EventArgs e)
        {
            base.OnDpiChangedAfterParent(e);
            ItemHeight = Scaled(itemHeight);
        }

        private int Scaled(int value)
        {
            return HighDpi.Scale(value, HighDpi.StandardDpi, DeviceDpi);
        }

        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            if (e.Index < 0 || e.Index >= Items.Count)
            {
                return;
            }
            PanelItem item = (PanelItem)Items[e.Index];
            bool selected = (e.State & DrawItemState.Selected) != 0;
            bool highContrast = SystemInformation.HighContrast;
            Color background = !selected ? BackColor : highContrast ? SystemColors.Highlight : Theme.Blend(BackColor, SystemColors.Highlight, Theme.IsDark(BackColor) ? 0.3 : 0.14);
            Color font = selected && highContrast ? SystemColors.HighlightText : item.IsVisible ? ForeColor : Theme.Blend(BackColor, ForeColor, 0.6);
            using (SolidBrush brush = new SolidBrush(background))
            {
                e.Graphics.FillRectangle(brush, e.Bounds);
            }
            int checkSize = Scaled(13);
            WindowTheme.DrawCheckBox(e.Graphics, new Rectangle(e.Bounds.X + Scaled(4), e.Bounds.Y + (e.Bounds.Height - checkSize) / 2, checkSize, checkSize), item.IsVisible, background, ForeColor);
            int left = e.Bounds.X + Scaled(checkWidth);
            if (item.Icon != null)
            {
                int size = Scaled(Icons.StandardSize);
                using (Image icon = Icons.Get(Properties.Settings.Default.iconSet, item.Icon.Value, size, background, font))
                {
                    HighDpi.DrawImage(e.Graphics, icon, new Rectangle(left + Scaled(2), e.Bounds.Y + (e.Bounds.Height - size) / 2, size, size));
                }
                left += Scaled(22);
            }
            TextRenderer.DrawText(e.Graphics, item.Text, Font, Rectangle.FromLTRB(left, e.Bounds.Y, e.Bounds.Right, e.Bounds.Bottom), font,
                TextFormatFlags.VerticalCenter | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
            if ((e.State & DrawItemState.Focus) != 0 && (e.State & DrawItemState.NoFocusRect) == 0)
            {
                ControlPaint.DrawFocusRectangle(e.Graphics, e.Bounds, font, background);
            }
        }
    }
}
