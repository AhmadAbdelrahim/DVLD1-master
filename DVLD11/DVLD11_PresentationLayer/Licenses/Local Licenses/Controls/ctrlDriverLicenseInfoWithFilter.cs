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

namespace DVLD11_PresentationLayer.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfoWithFilter : UserControl
    {
        // Define a custom event handler delegate with parameters
        public event Action<int> OnLicenseSelected;

        // Create a protected method to raise the event with a parameter
        protected virtual void LicenseSelected(int LicenseID)
        {
            Action<int> handler = OnLicenseSelected;
            if (handler != null)
            {
                handler(LicenseID); // Raise the event with the parameter
            }
        }

        private bool _FilterEnabled = true;

        public bool FilterEnabled
        {
            get 
            { 
                return _FilterEnabled; 
            }
            set
            {
                _FilterEnabled = value;
                gbFilter.Enabled = _FilterEnabled;
            }
        }

        private int _LicenseID = -1;
       
        public int LicenseID
        {
            get {return ctrlDriverLicenseInfo1.LicenseID;}
        }

        public clsLicenseB SelectedLicenseInfo
        {
            get {return ctrlDriverLicenseInfo1.SelectedLicenseInfo;}
        }

        public ctrlDriverLicenseInfoWithFilter()
        {
            InitializeComponent();
        }

        public void LoadLicenseInfo(int LicenseID)
        {
            txtbLicenseIDValue.Text = LicenseID.ToString();
            ctrlDriverLicenseInfo1.LoadLicenseInfo(LicenseID);
            _LicenseID = ctrlDriverLicenseInfo1.LicenseID;

            /*
            if (OnLicenseSelected != null && FilterEnabled)
                // Raise the event with a parameter
                OnLicenseSelected(_LicenseID);
            */

            //والـ Method هي اللي تهتم بالباقي.
            if (FilterEnabled)
            {
                // Raise the event with a parameter اطلاق الحدث
                LicenseSelected(_LicenseID);
            }
        }

        private void txtbLicenseIDValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = !Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar);

            // Check if the pressed key is Enter (character code 13)
            if (e.KeyChar == (Char)13)
            {
                btnSearch.PerformClick();
            }
        }

        private void txtbLicenseIDValue_Validating(object sender, CancelEventArgs e)
        {
            if (string.IsNullOrEmpty(txtbLicenseIDValue.Text.Trim()))
            {
                e.Cancel = true;
                errorProvider1.SetError(txtbLicenseIDValue, "This field is required!");
            }
            else
            {
                //e.Cancel = false;
                errorProvider1.SetError(txtbLicenseIDValue, null);
            }            
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("This field are not valid!", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbLicenseIDValue.Focus();
                return;
            }
            
            if (int.TryParse(txtbLicenseIDValue.Text.ToString(), out int ID))
            {
                _LicenseID = ID;
                LoadLicenseInfo(_LicenseID);
            }
            else
            {
                MessageBox.Show("Invalid License ID!", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                txtbLicenseIDValue.Focus();
            }
        }

        public void txtbLicenseIDFocus()
        {
            txtbLicenseIDValue.Focus();
        }
    }
}