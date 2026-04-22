using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Global_Classes
{
    public class MaterialProMenuStripRenderer : ToolStripRenderer
    {
        public Color PrimaryColor { get; set; } = Color.FromArgb(33, 150, 243);   // Blue 500
        public Color SurfaceColor { get; set; } = Color.White;
        public Color HoverColor { get; set; } = Color.FromArgb(245, 245, 245);
        public Color TextColor { get; set; } = Color.Black;

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(SurfaceColor);

            // Shadow (Elevation Level 2)
            Rectangle shadow = new Rectangle(0, e.ToolStrip.Height - 2, e.ToolStrip.Width, 4);
            using (LinearGradientBrush b = new LinearGradientBrush(shadow,
                Color.FromArgb(80, Color.Black),
                Color.Transparent,
                90f))
            {
                g.FillRectangle(b, shadow);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            if (e.Item.Selected)
            {
                using (SolidBrush b = new SolidBrush(HoverColor))
                    g.FillRectangle(b, r);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            // Material Design = لا حدود (borderless)
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = TextColor;
            base.OnRenderItemText(e);
        }
    }
}
