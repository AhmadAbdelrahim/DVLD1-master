using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.AppDialog
{
    public partial class frmAppDialog : Form
    {
        public DialogResult DialogResultValue { get; private set; }

        public frmAppDialog()
        {
            InitializeComponent();
        }
        
        public frmAppDialog(
            string message,
            string title = "Message",
            Image icon = null,
            bool showCancel = true)
        {
            InitializeComponent();

            lblTitle.Text = title;
            lblMessage.Text = message;

            if (icon != null)
                picIcon.Image = icon;
            else
                picIcon.Visible = false;

            btnNo.Visible = showCancel;

            ApplyShadow();
            RoundCorners(12);
        }

        private void btnYes_Click(object sender, EventArgs e)
        {
            DialogResultValue = DialogResult.Yes;
            Close();
        }

        private void btnNo_Click(object sender, EventArgs e)
        {
            DialogResultValue = DialogResult.No;
            Close();
        }

        private void frmAppDialog_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
                DragMove(this.Handle);
        }

        // Rounded Corners
        private void RoundCorners(int radius)
        {
            Region = Region.FromHrgn(CreateRoundRectRgn(0, 0, Width, Height, radius, radius));
        }

        // Shadow Effect
        private void ApplyShadow()
        {
            MARGINS margins = new MARGINS() { cxLeftWidth = 1 };
            DwmExtendFrameIntoClientArea(this.Handle, ref margins);
        }

        // Native Functions
        [DllImport("gdi32.dll")]
        public static extern IntPtr CreateRoundRectRgn(
            int nLeftRect, int nTopRect, int nRightRect, int nBottomRect,
            int nWidthEllipse, int nHeightEllipse);

        [DllImport("dwmapi.dll")]
        public static extern int DwmExtendFrameIntoClientArea(IntPtr hWnd, ref MARGINS pMarInset);

        [StructLayout(LayoutKind.Sequential)]
        public struct MARGINS
        {
            public int cxLeftWidth;
            public int cxRightWidth;
            public int cyTopHeight;
            public int cyBottomHeight;
        }

        [DllImport("user32.dll")]
        private static extern bool ReleaseCapture();

        [DllImport("user32.dll")]
        private static extern IntPtr SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        public static void DragMove(IntPtr handle)
        {
            ReleaseCapture();
            SendMessage(handle, 0xA1, 0x2, 0);
        }
    }
}
