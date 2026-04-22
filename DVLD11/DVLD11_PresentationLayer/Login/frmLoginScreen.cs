using System;
using System.Windows.Forms;
using System.Diagnostics;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_BusinessLayer;

namespace DVLD11_PresentationLayer
{
    public partial class frmLoginScreen : Form
    {
        public frmLoginScreen()
        {
            InitializeComponent();     
        }
      
        private void frmLoginScreen_Load(object sender, EventArgs e)
        {
            LoadStoredCredentials();
        }

        #region Utility Methods

        /// <summary>
        /// Load saved credentials if "Remember Me" was checked
        /// </summary>
        private void LoadStoredCredentials()
        {
            string username = "", password = "";


            if (clsGlobal.GetStoredCredential(ref username, ref password))
            {
                txtbUsername.Text = username;
                txtbPassword.Text = password;
                ckbRememberMe.Checked = true;
            }
            else
            {
                ckbRememberMe.Checked = false;
            }
        }

        /// <summary>
        /// Attempt to login with provided credentials
        /// </summary>
        private void AttemptLogin()
        {

            string username = txtbUsername.Text.Trim();
            string password = txtbPassword.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Please enter both Username and Password.", "Login Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsUsersB user = clsUsersB.FindByUsernameAndPassword(username, password);

            if (user == null)
            {
                MessageBox.Show("Invalid Username or Password.", "Login Failed", MessageBoxButtons.OK, MessageBoxIcon.Error);

                clsEventLog.AppEventLog("Invalid Username or Password to login to the system", EventLogEntryType.Error);

                txtbUsername.Focus();
                txtbPassword.Clear();
                return;
            }

            if (!user.IsActive)
            {
                MessageBox.Show("Your account is not active. Please contact the administrator.", "Inactive Account", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                clsEventLog.AppEventLog("This Account is not Active to login to the system", EventLogEntryType.Error);

                txtbUsername.Focus();
                return;
            }

            // Set session
            
            clsAppSession.CurrentUser = user;

            // Handle Remember Me
            if (ckbRememberMe.Checked)
            {
                clsGlobal.RememberUsernameAndPassword(username, password);
            }
            else
                clsGlobal.RememberUsernameAndPassword("", "");


            clsEventLog.AppEventLog($"This user: {username} is login to system", EventLogEntryType.Information);
            
            OpenMainScreen();
        }

        /// <summary>
        /// Opens MainScreen and hides Login
        /// </summary>
        private void OpenMainScreen()
        {
            frmMainScreen mainScreen = new frmMainScreen(this);
            this.Hide(); // Important: hide login, do not close
            mainScreen.Show();
        }
        #endregion


        #region Event Handlers
        private void btnLogin_Click(object sender, EventArgs e)
        {
            AttemptLogin();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            // If user closes Login manually, exit application completely
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }

            base.OnFormClosing(e);
        }
        #endregion
    }
}