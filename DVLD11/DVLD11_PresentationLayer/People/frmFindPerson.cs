using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.People
{
    public partial class frmFindPerson : Form
    {
        public delegate void DataBackEventHandler(object sender, int personID);
        public event DataBackEventHandler DataBack;

        public frmFindPerson()
        {
            InitializeComponent();
        }     

        private void btnClose_Click(object sender, EventArgs e)
        {
            int PersonID = ctrlPersonDetailsWithFilter1.PersonID;

            DataBack?.Invoke(this, PersonID);
            this.Close();
        }
    }
}
