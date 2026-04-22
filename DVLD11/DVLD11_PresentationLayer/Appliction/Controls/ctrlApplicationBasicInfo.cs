using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Appliction.Controls
{
    public partial class ctrlApplicationBasicInfo : UserControl
    {
        private clsApplicationB _ApplicationInfo;

        private int _ApplicationID = -1;

        public int ApplicationID
        {
            get { return _ApplicationID; }
        }

        public ctrlApplicationBasicInfo()
        {
            InitializeComponent();
        }

        public void LoadApplicationInfo(int ApplicationID)
        {
            _ApplicationInfo = clsApplicationB.FindBaseApplication(ApplicationID);
            if (_ApplicationInfo == null)
            {
                RestApplicationInfo();
                MessageBox.Show("No Application with ApplicationID = " + ApplicationID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            else
                _FillApplicationInfo();
        }

        private void _FillApplicationInfo()
        {   
            _ApplicationID = _ApplicationInfo.ApplicationID;
            lblID.Text = _ApplicationInfo.ApplicationID.ToString();
            lblStatus.Text = _ApplicationInfo.StatusText;
            lblType.Text = _ApplicationInfo.ApplicationTypeInfo.ApplicationTypeTitle;
            lblFees.Text = _ApplicationInfo.PaidFees.ToString();
            lblApplicant.Text = _ApplicationInfo.ApplicantFullName;
            lblDate.Text = clsFormat.DateToShortWithoutClock(_ApplicationInfo.ApplicationDate);
            lblStatusDate.Text = clsFormat.DateToShortWithoutClock(_ApplicationInfo.LastStatusDate);
            lblCreatedBy.Text = _ApplicationInfo.CreatedByUserInfo.Username;
        }

        public void RestApplicationInfo()
        {
            _ApplicationID = -1;

            lblID.Text = "[N/A]";
            lblStatus.Text = "[N/A]";
            lblType.Text = "[N/A]";
            lblFees.Text = "[N/A]";
            lblApplicant.Text = "[N/A]";
            lblDate.Text = "[N/A]";
            lblStatusDate.Text = "[N/A]";
            lblCreatedBy.Text = "[N/A]";
        }

        private void lnkLViewPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonDetails frm = new frmShowPersonDetails(_ApplicationInfo.ApplicantPersonID);
            frm.ShowDialog();

            //Refresh
            LoadApplicationInfo(_ApplicationID);
        }
    }
}