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
    public class FluentAcrylicRenderer : ToolStripRenderer
    {
        public Color BaseColor { get; set; } = Color.FromArgb(240, 244, 248);
        public Color HoverColor { get; set; } = Color.FromArgb(225, 230, 240);
        public Color BorderColor { get; set; } = Color.FromArgb(210, 215, 225);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = e.AffectedBounds;

            // Acrylic Simulation: Fog gradient
            using (LinearGradientBrush br = new LinearGradientBrush(
                r,
                Color.FromArgb(180, Color.White),
                BaseColor,
                90f))
            {
                g.FillRectangle(br, r);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = e.AffectedBounds;
            using (Pen p = new Pen(BorderColor))
            {
                e.Graphics.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            if (e.Item.Selected)
            {
                using (GraphicsPath gp = Rounded(r, 6))
                using (SolidBrush b = new SolidBrush(HoverColor))
                    g.FillPath(b, gp);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Color.Black;
            e.TextFont = new Font("Segoe UI Variable Display", 11f);
            base.OnRenderItemText(e);
        }

        private GraphicsPath Rounded(Rectangle r, int radius)
        {
            GraphicsPath p = new GraphicsPath();
            int d = radius * 2;

            p.AddArc(r.X, r.Y, d, d, 180, 90);
            p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            p.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            p.CloseFigure();

            return p;
        }
    }
}
