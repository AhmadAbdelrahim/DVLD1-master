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

namespace DVLD11_PresentationLayer
{
    public partial class frmAddUpdateUser : Form
    {
        public bool IsSaved { get; private set; }

        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _UserID = -1;
        clsUsersB _currentUser;

        public frmAddUpdateUser()
        {
            InitializeComponent();

            _Mode = enMode.AddNew;
        }

        public frmAddUpdateUser(int UserID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _UserID = UserID;
        }

        private void _ResetDefualtValues()
        {
            txtbUsername.Clear();
            txtbPassword.Clear();
            txtbConfirmPassword.Clear();
            cbIsActive.Checked = true;

            if (_Mode == enMode.AddNew)
            {
                lblTitle.Text = Text = "Add New User";
                //this.Text = "Add New User";
                _currentUser = new clsUsersB();
                tpLoginInfo.Enabled = false;

                ctrlPersonDetailsWithFilter1.FilterFocus();
            }
            else
            {
                lblTitle.Text = Text = "Update User";
                //this.Text = "Update User";
                tpLoginInfo.Enabled = true;
                btnSave.Enabled = true;
            }           
        }

        private void _LoadData()
        {
            _currentUser = clsUsersB.FindByUserID(_UserID);
            ctrlPersonDetailsWithFilter1.FilterEnabled = false;

            if (_currentUser == null)
            {
                MessageBox.Show("No User with ID = " + _UserID.ToString(), "User Not Found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }
            //the following code will not be executed if the person was not found
            lblUserID.Text = _currentUser.UserID.ToString();
            txtbUsername.Text = _currentUser.Username;
            txtbPassword.Text = _currentUser.PasswordHash;
            txtbConfirmPassword.Text = _currentUser.PasswordHash;
            cbIsActive.Checked = _currentUser.IsActive;
            ctrlPersonDetailsWithFilter1.LoadPersonInfo(_currentUser.PersonID);
        }

        private void frmAddUpdateUser_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
                _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Here we dont continue becuase the form is not valid
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!, Hover over the red icon(s) to see the error", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentUser.PersonID = ctrlPersonDetailsWithFilter1.PersonID;
            _currentUser.Username = txtbUsername.Text.Trim();
            _currentUser.PasswordHash = clsPasswordHasher.HashPassword(txtbPassword.Text.Trim());
            _currentUser.IsActive = cbIsActive.Checked;

            if (_currentUser.Save())
            {
                lblUserID.Text = _currentUser.UserID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update User";
                this.Text = "Update User";
                
                IsSaved = true;

                MessageBox.Show("Data Saved Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error!, Data is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtbUsername_Validating(object sender, CancelEventArgs e)
        {
            string username = txtbUsername.Text.Trim();

            if (string.IsNullOrEmpty(username))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbUsername, "Username cannot be blank");
                return;
            }
      
            if (_Mode == enMode.AddNew || _currentUser.Username != username)
            {
                if (clsUsersB.IsUserExist(username))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtbUsername, "Username is used by another user");
                    return;
                }               
            }
            
            errorProvider1.SetError(txtbUsername, null);            
        }

        private void txtbPassword_Validating(object sender, CancelEventArgs e)
        {
            string pass = txtbPassword.Text.Trim();

            if (_Mode == enMode.AddNew)
            {
                if (string.IsNullOrEmpty(pass))
                {
                    e.Cancel = true;
                    errorProvider1.SetError(txtbPassword, "كلمة السر مطلوبة");
                    return;
                }
            }
            // في حالة Update: لو فارغة → يعني ما غيّرش الباسورد → مسموح
            errorProvider1.SetError(txtbPassword, null);
        }

        private void txtbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtbPassword.Text.Trim() != txtbConfirmPassword.Text.Trim())
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbConfirmPassword, "يجب أن تكون كلمة المرور وتأكيد كلمة المرور متطابقتين");
            }
            else
            {
                errorProvider1.SetError(txtbConfirmPassword, null);
            }
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpLoginInfo.Enabled = true;
                tcUserInfo.SelectedTab = tcUserInfo.TabPages["tpLoginInfo"];
                return;
            }
            //incase of add new mode
            int PersonID = ctrlPersonDetailsWithFilter1.PersonID;
            if (PersonID == -1)
            {
                MessageBox.Show("No person is selected, please select a person to continue", "No Person Selected", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrlPersonDetailsWithFilter1.FilterFocus();
                return;
            }
            if (clsUsersB.IsUserExistForPersonID(PersonID))
            {
                MessageBox.Show("A user is already exist for the selected person", "User Exists", MessageBoxButtons.OK, MessageBoxIcon.Error);

                ctrlPersonDetailsWithFilter1.FilterFocus();
                return;
            }

            btnSave.Enabled = true;
            tpLoginInfo.Enabled = true;
            tcUserInfo.SelectedTab = tpLoginInfo;
        }        

        private void frmAddUpdateUser_Activated(object sender, EventArgs e)
        {
            ctrlPersonDetailsWithFilter1.FilterFocus();
        }

        private void ctrlPersonDetailsWithFilter1_OnPersonSelected(int PersonID)
        {
            if (PersonID != -1)
                btnNext.Enabled = true;

            else
                btnNext.Enabled = false;
        }
    }
}