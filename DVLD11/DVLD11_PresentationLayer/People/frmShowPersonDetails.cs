using System;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.People
{
    public partial class frmShowPersonDetails : Form
    {
        private int _PersonID = -1;
        private string _NationalNo = "";

        public frmShowPersonDetails(int PersonID)
        {
            InitializeComponent();
            _PersonID = PersonID;
        }

        public frmShowPersonDetails(string NationalNo)
        {
            InitializeComponent();
            _NationalNo = NationalNo;
        }
        
        private void frmShowPersonDetails_Load(object sender, EventArgs e)
        {
            if(_PersonID != -1)
                ctrPersonCard1.LoadPersonInfo(_PersonID);

            if(!string.IsNullOrEmpty(_NationalNo))
                ctrPersonCard1.LoadPersonInfo(_NationalNo);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}