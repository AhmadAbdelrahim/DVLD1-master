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
    public class ModernGlassMenuStripRenderer : ToolStripProfessionalRenderer
    {
        public ModernGlassMenuStripRenderer()
            : base(new ProfessionalColorTable())
        { }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            Rectangle r = e.AffectedBounds;

            using (LinearGradientBrush brush = new LinearGradientBrush(
                r,
                Color.FromArgb(220, 240, 255),
                Color.FromArgb(180, 210, 230),
                90f))
            {
                e.Graphics.FillRectangle(brush, r);
            }
        }

        protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
        {
            Rectangle r = e.AffectedBounds;
            using (Pen p = new Pen(Color.FromArgb(120, 160, 190)))
            {
                e.Graphics.DrawRectangle(p, 0, 0, r.Width - 1, r.Height - 1);
            }
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            Rectangle r = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            if (e.Item.Selected && !e.Item.IsOnDropDown)
            {
                using (LinearGradientBrush brush = new LinearGradientBrush(
                    r,
                    Color.FromArgb(255, 255, 255),
                    Color.FromArgb(210, 230, 250),
                    90f))
                {
                    g.FillRectangle(brush, r);
                }

                using (Pen p = new Pen(Color.FromArgb(100, 140, 180)))
                {
                    g.DrawRectangle(p, 1, 1, r.Width - 3, r.Height - 3);
                }
            }
            else
            {
                base.OnRenderMenuItemBackground(e);
            }
        }
    }
}
