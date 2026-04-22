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

namespace DVLD11_PresentationLayer.Appliction.Application_Types
{
    public partial class frmEditApplicationType : Form
    {      
        private int _id = -1;
        
        private clsApplicationTypeB _AppType;

        public frmEditApplicationType(int ID)
        {
            InitializeComponent();
            _id = ID;
        }

        private void _LoadData()
        {
            lblApplicationTypeID.Text = _id.ToString();

            _AppType = clsApplicationTypeB.FindApplicationType(_id);

            if (_AppType != null)
            {                
                txtbTitle.Text = _AppType.ApplicationTypeTitle;
                txtbFees.Text = _AppType.ApplicationTypeFees.ToString();
            }
            else
            {
                MessageBox.Show("Oops! ApplicationType ID was not found", "Wrong", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void frmEditApplicationType_Load(object sender, EventArgs e)
        {
            _LoadData();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                MessageBox.Show("Error: Invalid Data Entry.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            _AppType.ApplicationTypeTitle = txtbTitle.Text.Trim();

            if (!float.TryParse(txtbFees.Text.Trim(), out float fees))
            {
                errorProvider1.SetError(txtbFees, "Invalid number");
                return;
            }
            _AppType.ApplicationTypeFees = fees;

            if (_AppType.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void txtbTitle_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbTitle.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbTitle, "Application Type Title is required.");
            }
            else
            {
                errorProvider1.SetError(txtbTitle, null);
            }
        }

        private void txtbFees_Validating(object sender, CancelEventArgs e)
        {
            if(string.IsNullOrEmpty(txtbFees.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFees, "Application Fees is required.");
                return;
            }           
            if (!clsValidation.IsNumber(txtbFees.Text))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbFees, "Application Fees must be a valid number.");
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
    }
}