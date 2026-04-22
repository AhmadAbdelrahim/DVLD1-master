using System;
using System.Drawing;
using System.Windows.Forms;


namespace DVLD11_PresentationLayer.Global_Classes
{    
    public class UniformMenuStripRenderer : ToolStripProfessionalRenderer
    {
        private readonly int _itemWidth;
        private readonly int _itemHeight;
        private readonly Color _backColor;
        private readonly Color _hoverColor;
        private readonly Color _selectedColor;
        private readonly Color _textColor;

        public UniformMenuStripRenderer(int width, int height, Color backColor, Color hoverColor, Color selectedColor, Color textColor)
        {
            _itemWidth = width;
            _itemHeight = height;

            _backColor = backColor;
            _hoverColor = hoverColor;
            _selectedColor = selectedColor;
            _textColor = textColor;
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // إزالة الحدود القبيحة الافتراضية


            using (Pen p = new Pen(Color.Gray))
            {
                e.Graphics.DrawLine(p, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Rectangle rect = new Rectangle(Point.Empty, e.Item.Size);

            if (e.Item.Selected)
            {
                using (SolidBrush b = new SolidBrush(_hoverColor))
                    e.Graphics.FillRectangle(b, rect);
            }
            else if (e.Item.Pressed)
            {
                using (SolidBrush b = new SolidBrush(_selectedColor))
                    e.Graphics.FillRectangle(b, rect);
            }
            else
            {
                using (SolidBrush b = new SolidBrush(_backColor))
                    e.Graphics.FillRectangle(b, rect);
            }
        }

        protected override void InitializeItem(ToolStripItem item)
        {
            base.InitializeItem(item);

            if (item is ToolStripMenuItem)
            {
                item.AutoSize = false;
                item.Width = _itemWidth;
                item.Height = _itemHeight;
                item.ForeColor = _textColor;
            }
        }
    }
}