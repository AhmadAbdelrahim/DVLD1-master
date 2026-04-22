using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.Licenses.Local_Licenses.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Appliction.Renew_Local_License
{
    public partial class ctrlApplicationNewLicenseInfo : UserControl
    {
        private int _LicenseID;
        public int LicenseID
        {
            get { return _LicenseID; }
        }

        private clsLicenseB _License;
        public clsLicenseB SelectedLicenseInfo
        {
            get { return _License; }
        }

        public ctrlApplicationNewLicenseInfo()
        {
            InitializeComponent();
        }


        public void LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicenseB.FindLicenseInfoByID(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show("No License information for License ID: " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblApplicationDate.Text = clsFormat.DateToShortWithoutClock(DateTime.Now);
            lblIssueDate.Text = lblApplicationDate.Text;

            lblExpirationDate.Text = "[N/A]";

            lblApplicationFees.Text = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.RenewDrivingLicense).ApplicationTypeFees.ToString();

            lblCreatedBy.Text = clsAppSession.CurrentUser.Username;

            lblOldLicenseID.Text = LicenseID.ToString();
            
            int DefaultValidityLength = _License.LicenseClassInfo.DefaultValidityLength;

            lblExpirationDate.Text = clsFormat.DateToShortWithoutClock(DateTime.Now.AddYears(DefaultValidityLength));
            lblLicenseFees.Text = _License.LicenseClassInfo.ClassFees.ToString();
            lblTotalFees.Text = (Convert.ToSingle(lblLicenseFees.Text) + Convert.ToSingle(lblApplicationFees.Text)).ToString();
            txtbNotes.Text = _License.Notes == "" ? "No Notes" : "_License.Notes";

            clsLicenseB objNewLicense = _License.RenewLicense(txtbNotes.Text.Trim(), clsAppSession.CurrentUser.UserID);

            lblRLAppID.Text = objNewLicense.ApplicationID.ToString();
            _LicenseID = objNewLicense.LicenseID;
            lblRenewedLicenseID.Text = _LicenseID.ToString();
        }
    }
}
