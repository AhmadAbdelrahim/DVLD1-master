using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.Licenses;
using DVLD11_PresentationLayer.Licenses.Local_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD11_BusinessLayer.clsLicenseB;

namespace DVLD11_PresentationLayer.Appliction.ReplaceLostOrDamagedLicense
{
    public partial class frmReplaceLostOrDamagedLicenseApplication : Form
    {
        private int _NewLicenseID = -1;

        public frmReplaceLostOrDamagedLicenseApplication()
        {
            InitializeComponent();
        }

        private int _GetApplicationTypeID()
        {
            //this will decide which application type to use accirding 
            // to user selection.
            if (rbDamagedLicense.Checked)
            {
                return (int)clsApplicationB.enApplicationTypes.ReplaceDamagedDrivingLicense;
            }
            else
            {
                return (int)clsApplicationB.enApplicationTypes.ReplaceLostDrivingLicense;
            }
        }

        private enIssueReason _GetIssueReason()
        {
            //this will decide which reason to issue a replacement for
            if (rbDamagedLicense.Checked)
            {
                return enIssueReason.DamagedReplacement;
            }
            else
            {
                return enIssueReason.LostReplacement;
            }
        }

        private void frmReplaceLostOrDamagedLicenseApplication_Load(object sender, EventArgs e)
        {
            lblApplicationDate.Text = clsFormat.DateToShortWithoutClock(DateTime.Now);
            lblCreatedBy.Text = clsAppSession.CurrentUser.Username;
            rbDamagedLicense.Checked = true;
        }

        private void rbDamagedLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Damaged License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationTypeB.FindApplicationType(_GetApplicationTypeID()).ApplicationTypeFees.ToString();
        }

        private void rbLostLicense_CheckedChanged(object sender, EventArgs e)
        {
            lblTitle.Text = "Replacement For Lost License";
            this.Text = lblTitle.Text;
            lblApplicationFees.Text = clsApplicationTypeB.FindApplicationType(_GetApplicationTypeID()).ApplicationTypeFees.ToString();
        }

        private void frmReplaceLostOrDamagedLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlDriverLicenseInfoWithFilter1.txtbLicenseIDFocus();
        }

        private void ctrlDriverLicenseInfoWithFilter1_OnLicenseSelected(int obj)
        {
            int SelectedLicenseID = obj;
            lblOldLicenseID.Text = SelectedLicenseID.ToString();
            lnklShowLicensesHistory.Enabled = (SelectedLicenseID != -1);
            if (SelectedLicenseID == -1)
            {
                return;
            }
            //don't allow a replacement if license is not Active.
            if (!ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.IsActive)
            {
                MessageBox.Show("The selected license is not active. You cannot proceed with replacement application for an inactive license.", "Inactive License Selected", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnIssueReplacement.Enabled = false;
                return;
            }
            btnIssueReplacement.Enabled = true;
        }

        private void btnIssueReplacement_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to issue replacement license?", "Confirm Replacement License Issuance", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
            {
                return;
            }

            clsLicenseB NewLicense = ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.ReplaceLicense(_GetIssueReason(), clsAppSession.CurrentUser.UserID);

            if (NewLicense == null)
            {
                MessageBox.Show("An error occurred while issuing the replacement license. Please try again.", "Error Issuing Replacement License", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            lblLRAppID.Text = NewLicense.ApplicationID.ToString();
            _NewLicenseID = NewLicense.LicenseID;
            lblReplacedLicenseID.Text = _NewLicenseID.ToString();
            MessageBox.Show("Replacement license issued successfully.", "Replacement License Issued", MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnIssueReplacement.Enabled = false;
            gbReplacementFor.Enabled = false;
            ctrlDriverLicenseInfoWithFilter1.FilterEnabled = false;
            lnklShowNewLicenseInfo.Enabled = true;
        }

        private void lnklShowLicensesHistory_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(ctrlDriverLicenseInfoWithFilter1.SelectedLicenseInfo.DriverInfo.PersonID);
            frm.ShowDialog();
        }

        private void lnklShowNewLicenseInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo(_NewLicenseID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}