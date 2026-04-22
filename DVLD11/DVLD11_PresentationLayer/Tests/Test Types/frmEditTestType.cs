using DVLD11_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Tests.Test_Types
{
    public partial class frmEditTestType : Form
    {
        private clsTestTypeB.enTestType _TestTypeID = clsTestTypeB.enTestType.VisionTest;
        private clsTestTypeB _testtype;

        public frmEditTestType(clsTestTypeB.enTestType TestTypeID)
        {
            InitializeComponent();
            _TestTypeID = TestTypeID;
        }

        private void frmEditTestType_Load(object sender, EventArgs e)
        {
            _LoadTestType();
        }

        private void _LoadTestType()
        {
            _testtype = clsTestTypeB.FindTestType(_TestTypeID);

            if (_testtype != null)
            {
                lblTestTypeID.Text = ((int)_TestTypeID).ToString();
                txtbTitle.Text = _testtype.TestTypeTitle;
                txtbDescription.Text = _testtype.TestTypeDescription;
                txtbFees.Text = _testtype.TestTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Error loading Test Type data.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                this.Close();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Please correct the validation errors.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            _testtype.TestTypeTitle = txtbTitle.Text.Trim();
            _testtype.TestTypeDescription = txtbDescription.Text.Trim();
            _testtype.TestTypeFees = Convert.ToSingle(txtbFees.Text);

            if (_testtype.Save())
            {
                MessageBox.Show("Test Type updated successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Error updating Test Type.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtbTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbTitle, "Title cannot be empty.");
            }
            else
            {
                errorProvider1.SetError(txtbTitle, null);
            }
        }

        private void txtbDescription_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtbDescription.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbDescription, "Description cannot be empty.");
            }
            else
            {
                errorProvider1.SetError(txtbDescription, null);
            }
        }

        private void txtbFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtbFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFees, "Fees cannot be empty.");
                return;
            }
            else
            {
                errorProvider1.SetError(txtbFees, null);
            }

            if (!clsValidation.IsNumber(txtbFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFees, "Invalid number.");
            }
            else
            {
                errorProvider1.SetError(txtbFees, null);
            }
        }
      
        private void txtbFees_KeyPress(object sender, KeyPressEventArgs e)
        {
            char c = e.KeyChar;

            if (char.IsDigit(c) || char.IsControl(c))
                return;

            if (c == '.' && !txtbFees.Text.Contains("."))
                return;

            e.Handled = true;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}