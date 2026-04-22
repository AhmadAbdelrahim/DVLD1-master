using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Licenses;
using DVLD11_PresentationLayer.Licenses.Detain_License;
using DVLD11_PresentationLayer.Licenses.Local_Licenses;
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

namespace DVLD11_PresentationLayer.Appliction.Rlease_Detained_License
{
    public partial class frmListDetainedLicenses : Form
    {
        private DataTable _dtDetainedLicense;

        public frmListDetainedLicenses()
        {
            InitializeComponent();
        }

        private void _RefreshDetainedLicense()
        {
            _dtDetainedLicense = clsDetainedLicenseB.GetAllDetainedLicenses();
            dgvDetainedLicense.DataSource = _dtDetainedLicense;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvDetainedLicense);
            dgvDetainedLicense.CellClick += dgvDetainedLicense_CellClick;
            _RefreshDetainedLicense();

            // Apply header names AFTER binding
            if (dgvDetainedLicense.Rows.Count > 0)
            {
                dgvDetainedLicense.Columns[0].HeaderText = "Detain ID";
                dgvDetainedLicense.Columns[0].Width = 90;

                dgvDetainedLicense.Columns[1].HeaderText = "License ID";
                dgvDetainedLicense.Columns[1].Width = 100;

                dgvDetainedLicense.Columns[2].HeaderText = "Detain Date";
                dgvDetainedLicense.Columns[2].Width = 160;

                dgvDetainedLicense.Columns[3].HeaderText = "Is Released";
                dgvDetainedLicense.Columns[3].Width = 110;

                dgvDetainedLicense.Columns[4].HeaderText = "Fine Fees";
                dgvDetainedLicense.Columns[4].Width = 110;

                dgvDetainedLicense.Columns[5].HeaderText = "Release Date";
                dgvDetainedLicense.Columns[5].Width = 160;

                dgvDetainedLicense.Columns[6].HeaderText = "National No.";
                dgvDetainedLicense.Columns[6].Width = 150;

                dgvDetainedLicense.Columns[7].HeaderText = "Full Name";
                dgvDetainedLicense.Columns[7].Width = 270;

                dgvDetainedLicense.Columns[8].HeaderText = "Rlease App. ID";
                dgvDetainedLicense.Columns[8].Width = 150;
            }
        }

        private void dgvDetainedLicense_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvDetainedLicense, e);
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvDetainedLicense)}] Detained License(s) Found";
        }

        private void frmListDetainedLicenses_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _ConfigureGridAppearance();
            _RefreshDetainedLicense();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Released")
            {
                txtbFilterValue.Visible = false;
                cbIsReleased.Visible = true;
                cbIsReleased.Focus();
                cbIsReleased.SelectedIndex = 0;
            }
            else
            {
                txtbFilterValue.Visible = (cbFilterBy.Text != "None");
                cbIsReleased.Visible = false;

                if (cbFilterBy.Text == "None")
                {
                    txtbFilterValue.Enabled = false;                             
                }
                else
                {
                    txtbFilterValue.Enabled = true;
                    _ConfigureGridAppearance();
                }                    

                txtbFilterValue.Clear();
                txtbFilterValue.Focus();
            }
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name
            switch (cbFilterBy.Text)
            {
                case "Detain ID":
                    FilterColumn = "DetainID";
                    break;
                case "Is Released":
                    FilterColumn = "IsReleased";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Release Application ID":
                    FilterColumn = "ReleaseApplicationID";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtDetainedLicense.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            if (FilterColumn != "FullName")
            {
                // Numeric columns
                if (!int.TryParse(txtbFilterValue.Text.Trim(), out int num))
                {
                    // هنا اتعامل… إما تلغي الفلتر أو تعرض رسالة أو تصفّي على لا شيء
                    _dtDetainedLicense.DefaultView.RowFilter = "";
                    return;
                }
                //in this case we deal with numbers not string.
                _dtDetainedLicense.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
            }
            else
                _dtDetainedLicense.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtbFilterValue.Text.Trim());
            CountRows();
        }

        private void cbIsReleased_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsReleased";
            string FilterValue = cbIsReleased.Text;

            switch (FilterValue)
            {
                case "All":
                    break;
                case "Yes":
                    FilterValue = "1";
                    break;
                case "No":
                    FilterValue = "0";
                    break;
            }

            if (FilterValue == "All")
                _dtDetainedLicense.DefaultView.RowFilter = "";
            else
                _dtDetainedLicense.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            CountRows();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase Detain ID or Release Application ID is selected.
            if (cbFilterBy.Text == "Detain ID" || cbFilterBy.Text == "Release Application ID")
                e.Handled = !Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar);
        }

        private void btnReleaseDetainedLicense_Click(object sender, EventArgs e)
        {
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication();
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void btnDetainLicense_Click(object sender, EventArgs e)
        {
            frmDetainLicenseApplication frm = new frmDetainLicenseApplication();
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicense.CurrentRow.Cells["LicenseID"].Value;
            int PersonID = clsLicenseB.FindLicenseInfoByID(LicenseID).DriverInfo.PersonID;
            frmShowPersonDetails frm = new frmShowPersonDetails(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmShowLicenseInfo frm = new frmShowLicenseInfo((int)dgvDetainedLicense.CurrentRow.Cells["LicenseID"].Value);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicense.CurrentRow.Cells["LicenseID"].Value;
            int PersonID = clsLicenseB.FindLicenseInfoByID(LicenseID).DriverInfo.PersonID;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void releaseDetainedLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LicenseID = (int)dgvDetainedLicense.CurrentRow.Cells["LicenseID"].Value;
            frmReleaseDetainedLicenseApplication frm = new frmReleaseDetainedLicenseApplication(LicenseID);
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void cmsApplications_Opening(object sender, CancelEventArgs e)
        {
            releaseDetainedLicenseToolStripMenuItem.Enabled = !(bool)dgvDetainedLicense.CurrentRow.Cells["IsReleased"].Value;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}