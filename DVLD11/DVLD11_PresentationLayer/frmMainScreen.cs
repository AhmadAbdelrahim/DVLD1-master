using System;
using System.Drawing;
using System.Windows.Forms;
using DVLD11_PresentationLayer.Appliction;
using DVLD11_PresentationLayer.Appliction.International_License;
using DVLD11_PresentationLayer.Appliction.Local_Driving_License;
using DVLD11_PresentationLayer.Appliction.Renew_Local_License;
using DVLD11_PresentationLayer.Appliction.ReplaceLostOrDamagedLicense;
using DVLD11_PresentationLayer.Appliction.Rlease_Detained_License;
using DVLD11_PresentationLayer.Licenses.Detain_License;
using DVLD11_PresentationLayer.User;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.People;

namespace DVLD11_PresentationLayer
{
    public partial class frmMainScreen : Form
    {
        frmLoginScreen _frmLoginScreen;

        private MaterialUltraMenuRenderer _renderer;

        private bool _isLogout = false;

        public frmMainScreen(frmLoginScreen frmLogin)
        {
            InitializeComponent();
            _frmLoginScreen = frmLogin;

            _renderer = new MaterialUltraMenuRenderer(menuStrip1);
        }

        private void frmMainScreen_Load(object sender, EventArgs e)
        {
            UpdateUserLabels();
        }

        #region Utility Methods
        /// <summary>
        /// Updates welcome and logged-in user labels
        /// </summary>
        private void UpdateUserLabels()
        {
            if (clsAppSession.CurrentUser == null)
            {
                MessageBox.Show("No user session found!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            lblWelcome.Text = "Driving License Management";
            lblLoggedInUser.Text = $"Logged in as: {clsAppSession.CurrentUser.Username}";
        }

        /// <summary>
        /// Helper to open a form as dialog
        /// </summary>
        private void OpenFormDialog(Form frm)
        {
            if (frm == null) return;
            frm.ShowDialog();
        }
        #endregion


        #region Menu Item Click Handlers

        private void localLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {          
            OpenFormDialog(new frmAddUpdateLocalDrivingLicenseApplication());
        }

        private void peopleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmManagePeople());
        }      

        private void internationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmNewInternationalLicenseApplication());
        }

        private void renewDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmRenewLocalDrivingLicenseApplication());
        }

        private void replacementForLostOrDamagedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmReplaceLostOrDamagedLicenseApplication());
        }

        private void releaseDetainedDrivingLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmReleaseDetainedLicenseApplication());
        }

        private void retakeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListLocalDrivingLicenseApplication frm5 = new frmListLocalDrivingLicenseApplication();
            frm5.ShowDialog();
        }

        private void localDrivingLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {          
            OpenFormDialog(new frmListLocalDrivingLicenseApplication());
        }

        private void internationalLicenseApplicationsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmListInternationalLicenseApplication());
        }

        private void manageDetainedLicensesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmListDetainedLicenses());
        }

        private void detainLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmDetainLicenseApplication());
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmReleaseDetainedLicenseApplication());
        }

        private void manageApplicationTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmManageApplictionTypes());
        }

        private void manageTestTypesToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmManageTestTypes());
        }

        private void driversToolStripMenuItem_Click(object sender, EventArgs e)
        {           
            OpenFormDialog(new frmManageDrivers());
        }

        private void usersToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmManageUsers());
        }

        private void currentUserInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmUserInfo(clsAppSession.CurrentUser.UserID));
        }

        private void ChangePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFormDialog(new frmChangePassword(clsAppSession.CurrentUser.UserID));
        }
        #endregion

        #region Logout / Exit
        private void signOutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Delete Session
            clsAppSession.Logout();
            _isLogout = true;
            this.Close();   // Will return to login form
        }

        private void LogoutToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _isLogout = false;
            this.Close();   // Will exit application
        }
        #endregion

        #region Form Closing Handling
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // Protect against accidental close by user
            if (e.CloseReason == CloseReason.UserClosing && !_isLogout)
            {
                DialogResult dr = MessageBox.Show(
                    "Are you sure you want to exit?",
                    "Exit",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Exclamation
                );
                if (dr == DialogResult.No)
                {
                    e.Cancel = true;
                    return;
                }
            }

            base.OnFormClosing(e);

            if (_isLogout)
            {
                // Show original login form instead of creating new instance
                _frmLoginScreen.Show();
            }
            else
            {
                // Exit application entirely
                Application.Exit();
            }           
        }
        #endregion
    }
}