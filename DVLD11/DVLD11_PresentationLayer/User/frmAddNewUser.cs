using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public partial class frmAddNewUser : Form
    {
        public delegate void UserAddedEventHandler(object sender, int PersonID);
        public event UserAddedEventHandler UserAdded;

        public frmAddNewUser()
        {
            InitializeComponent();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            tabControl1.SelectedTab = LoginInfo;
        }
    }
}
