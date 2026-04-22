using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Z_Tests
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void btnShowDialog_Click(object sender, EventArgs e)
        {
            frmChild child = new frmChild();
            child.Text = "نافذة Model (ShowDialog)";
            child.ShowDialog();

            MessageBox.Show("تم اغلاق نافذة ال ShowDialog, والكود رجع يشتغل الآن");
        }

        private void btnShow_Click(object sender, EventArgs e)
        {
            frmChild child = new frmChild();
            child.Text = "نافذة عادية (Show)";
            child.Show();

            MessageBox.Show("نافذة Show انفتحت والكود كمل عادي");
        }
    }
}
