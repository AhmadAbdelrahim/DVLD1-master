using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.User
{
    public partial class frmChangePassword : Form
    {
        private int _UserID;

        private clsUsersB _currentUser;

        private bool _IsResetting = false;

        public frmChangePassword(int UserID)
        {
            InitializeComponent();
            _UserID = UserID;
        }
    
        private void frmChangePassword_Load(object sender, EventArgs e)
        {
            _currentUser = clsUsersB.FindByUserID(_UserID);

            if(_currentUser == null || _currentUser.IsEmpty())
            {
                MessageBox.Show("Could not find User with ID = " + _UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
                return;
            }

            ctrlUserCard1.LoadUserInfo(_UserID);

            _ResetDefaultValues();
        }

        private void _ResetDefaultValues()
        {
            _IsResetting = true;

            txtbCurrentPassword.Clear();
            txtbNewPassword.Clear();
            txtbConfirmPassword.Clear();
            txtbCurrentPassword.Focus();

            _IsResetting = false;
        }

        private void txtbCurrentPassword_Validating(object sender, CancelEventArgs e)
        {
            if (_IsResetting)
                return;

            if (string.IsNullOrEmpty(txtbCurrentPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbCurrentPassword, "Current Password cannot be blank.");
                return;
            }
            else
            {
                errorProvider1.SetError(txtbCurrentPassword, null);
            }

            if (!clsPasswordHasher.VerifyPassword(txtbCurrentPassword.Text, _currentUser.PasswordHash))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbCurrentPassword, "Current Password is incorrect.");
                return;
            }
            else
            {
                errorProvider1.SetError(txtbCurrentPassword, null);
            }
        }

        private void txtbNewPassword_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbNewPassword.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbNewPassword, "New Password cannot be blank.");
            }
            else
            {
                errorProvider1.SetError(txtbNewPassword, null);
            }

            if (!clsPasswordHasher.VerifyPassword(txtbNewPassword.Text, _currentUser.PasswordHash))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbNewPassword, "Wrong! New password is same current password, Please insert a new password");
            }
            else
            {
                errorProvider1.SetError(txtbNewPassword, null);
            }
        }

        private void txtbConfirmPassword_Validating(object sender, CancelEventArgs e)
        {
            if(txtbNewPassword.Text != txtbConfirmPassword.Text)
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbConfirmPassword, "New Password and Confirm Password do not match.");
            }
            else
            {
                errorProvider1.SetError(txtbConfirmPassword, null);
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            //Here we dont continue becuase the form is not valid
            if (!this.ValidateChildren())
            {
                MessageBox.Show("Some fields are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _currentUser.PasswordHash = txtbNewPassword.Text;

            if (_currentUser.Save())
            {                
                MessageBox.Show("Password changed Successfully", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                _ResetDefaultValues();
                this.Close();
            }
            else
                MessageBox.Show("Error!, Password did not change", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }      
    }
}