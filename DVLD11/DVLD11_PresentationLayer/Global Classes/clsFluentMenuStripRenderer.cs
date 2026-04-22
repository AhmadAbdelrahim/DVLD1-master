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
    public class FluentMenuStripRenderer : ToolStripRenderer
    {
        public Color BaseColor { get; set; } = Color.FromArgb(245, 245, 250);
        public Color BorderColor { get; set; } = Color.FromArgb(220, 220, 230);
        public Color HoverColor { get; set; } = Color.FromArgb(230, 235, 245);

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = e.AffectedBounds;

            // Gradient شبه Mica
            using (LinearGradientBrush b = new LinearGradientBrush(
                r,
                Color.FromArgb(255, 255, 255),
                BaseColor,
                90f))
            {
                g.FillRectangle(b, r);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            using (Pen p = new Pen(BorderColor))
            {
                Rectangle r = e.AffectedBounds;
                e.Graphics.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            if (e.Item.Selected)
            {
                GraphicsPath gp = RoundedRect(r, 6);
                using (SolidBrush b = new SolidBrush(HoverColor))
                    g.FillPath(b, gp);
            }
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextColor = Color.Black;
            e.TextFont = new Font("Segoe UI", 10F);
            base.OnRenderItemText(e);
        }

        private GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            int d = radius * 2;

            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
