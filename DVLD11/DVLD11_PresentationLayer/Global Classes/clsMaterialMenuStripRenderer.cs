using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Global_Classes
{
    public class MaterialMenuStripRenderer : ToolStripRenderer
    {
        public Color BackgroundColor { get; set; } = Color.White;
        public Color HoverColor { get; set; } = Color.FromArgb(230, 230, 230);
        public Color TextColor { get; set; } = Color.Black;
        public Color BorderColor { get; set; } = Color.FromArgb(200, 200, 200);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            e.Graphics.Clear(BackgroundColor);
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(BorderColor))
            {
                e.Graphics.DrawLine(p, 0, e.ToolStrip.Height - 1, e.ToolStrip.Width, e.ToolStrip.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            if (e.Item.Selected)
            {
                using (SolidBrush b = new SolidBrush(HoverColor))
                {
                    g.FillRectangle(b, r);
                }
            }
            else
            {
                using (SolidBrush b = new SolidBrush(BackgroundColor))
                {
                    g.FillRectangle(b, r);
                }
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = TextColor;
            base.OnRenderItemText(e);
        }
    }
}
