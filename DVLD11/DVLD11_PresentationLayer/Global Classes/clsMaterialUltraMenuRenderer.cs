using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Global_Classes
{
    public class MaterialUltraMenuRenderer : ToolStripRenderer
    {
        private ToolStrip _ownerStrip;
        private ToolStripItem _rippleItem;
        private float _rippleRadius;
        private Timer _rippleTimer;

        public MaterialUltraMenuRenderer(ToolStrip owner)
        {
            _ownerStrip = owner;
            _ownerStrip.Renderer = this;

            _ownerStrip.ItemClicked += OwnerStrip_ItemClicked;

            _rippleTimer = new Timer();
            _rippleTimer.Interval = 15;
            _rippleTimer.Tick += RippleTimer_Tick;
        }

        private void OwnerStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            StartRipple(e.ClickedItem);
        }

        private void StartRipple(ToolStripItem item)
        {
            _rippleItem = item;
            _rippleRadius = 0;
            _rippleTimer.Start();
        }

        private void RippleTimer_Tick(object sender, EventArgs e)
        {
            if (_rippleItem == null)
            {
                _rippleTimer.Stop();
                return;
            }

            _rippleRadius += 4f;
            _ownerStrip.Invalidate();

            if (_rippleRadius > Math.Max(_rippleItem.Bounds.Width, _rippleItem.Bounds.Height) * 1.5f)
                _rippleTimer.Stop();
        }

        protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
        {
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Rectangle rect = new Rectangle(Point.Empty, e.Item.Bounds.Size);

            // Hover
            if (e.Item.Selected && !e.Item.Pressed)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(20, 0, 0, 0)))
                    g.FillRectangle(b, rect);
            }

            // Pressed
            if (e.Item.Pressed)
            {
                using (SolidBrush b = new SolidBrush(Color.FromArgb(40, 0, 0, 0)))
                    g.FillRectangle(b, rect);
            }

            // Ripple
            if (_rippleItem == e.Item && _rippleRadius > 0)
            {
                using (SolidBrush rippleBrush = new SolidBrush(Color.FromArgb(60, 0, 0, 0)))
                {
                    float cx = rect.Width / 2f;
                    float cy = rect.Height / 2f;

                    float diameter = _rippleRadius * 2;
                    RectangleF r = new RectangleF(cx - _rippleRadius, cy - _rippleRadius, diameter, diameter);

                    g.FillEllipse(rippleBrush, r);
                }
            }
        }

        protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
        {
            using (SolidBrush b = new SolidBrush(Color.White))
                e.Graphics.FillRectangle(b, e.AffectedBounds);
        }

        protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
        {
            e.TextFont = new Font("Segoe UI", 10);
            e.TextColor = Color.Black;
            base.OnRenderItemText(e);
        }
    }
}
