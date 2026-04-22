using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Licenses;
using DVLD11_PresentationLayer.Licenses.International_Licenses;
using DVLD11_PresentationLayer.People;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Microsoft.QualityTools.Testing.Fakes.FakesDelegates;
using static ReaLTaiizor.Controls.ExtendedPanel;

namespace DVLD11_PresentationLayer.Appliction.International_License
{
    public partial class frmListInternationalLicenseApplication : Form
    {
        private DataTable _dtInternationalLicenses;

        public frmListInternationalLicenseApplication()
        {
            InitializeComponent();
            dgvInternationalLicenses.CellClick += dgvInternationalLicenses_CellClick;
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvInternationalLicenses)}] Detained License(s) Found";
        }

        private void _RefreshInternationalLicenses()
        {
            _dtInternationalLicenses = clsInternationalLicenseB.GetAllInternationalLicenses();
            dgvInternationalLicenses.DataSource = _dtInternationalLicenses;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvInternationalLicenses);
            _RefreshInternationalLicenses();
            // Apply header names AFTER binding
            if (dgvInternationalLicenses.Rows.Count > 0)
            {
                dgvInternationalLicenses.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenses.Columns[0].Width = 120;

                dgvInternationalLicenses.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenses.Columns[1].Width = 130;

                dgvInternationalLicenses.Columns[2].HeaderText = "Driver ID";
                dgvInternationalLicenses.Columns[2].Width = 115;

                dgvInternationalLicenses.Columns[3].HeaderText = "L.License ID";
                dgvInternationalLicenses.Columns[3].Width = 115;

                dgvInternationalLicenses.Columns[4].HeaderText = "Issue Date";
                dgvInternationalLicenses.Columns[4].Width = 200;

                dgvInternationalLicenses.Columns[5].HeaderText = "Expiration Date";
                dgvInternationalLicenses.Columns[5].Width = 200;

                dgvInternationalLicenses.Columns[6].HeaderText = "Is Active";
                dgvInternationalLicenses.Columns[6].Width = 100;
            }
        }

        private void frmListInternationalLicenseApplication_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _ConfigureGridAppearance();
            _RefreshInternationalLicenses();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cbFilterBy.Text == "Is Active")
            {
                txtbFilterValue.Visible = false;
                cbIsActive.Visible = true;
                cbIsActive.Focus();
                cbIsActive.SelectedIndex = 0;
            }
            else
            {
                txtbFilterValue.Visible = (cbFilterBy.Text != "None");
                cbIsActive.Visible = false;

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

        private void dgvInternationalLicenses_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvInternationalLicenses, e);
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";
            //Map Selected Filter to real Column name
            switch (cbFilterBy.Text)
            {
                case "International License ID":
                    FilterColumn = "InternationalLicenseID";
                    break;
                case "Application ID":
                    FilterColumn = "ApplicationID";
                    break;
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;
                case "Local License ID":
                    FilterColumn = "IssuedUsingLocalLicenseID";
                    break;
                case "Is Active":
                    FilterColumn = "IsActive";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtInternationalLicenses.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            // Numeric columns
            if (!int.TryParse(txtbFilterValue.Text.Trim(), out int num))
            {
               // هنا اتعامل… إما تلغي الفلتر أو تعرض رسالة أو تصفّي على لا شيء
                _dtInternationalLicenses.DefaultView.RowFilter = "";
                return;
            }
            //in this case we deal with numbers not string.
            _dtInternationalLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
           
            CountRows();
        }

        private void cbIsActive_SelectedIndexChanged(object sender, EventArgs e)
        {
            string FilterColumn = "IsActive";
            string FilterValue = cbIsActive.Text;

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
                _dtInternationalLicenses.DefaultView.RowFilter = "";
            else
                _dtInternationalLicenses.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            CountRows();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow numbers only becasue all fiters are numbers.
            e.Handled = !Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar);
        }

        private void btnNewApplication_Click(object sender, EventArgs e)
        {
            frmNewInternationalLicenseApplication frm = new frmNewInternationalLicenseApplication();
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void showPersonDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicenses.CurrentRow.Cells[2].Value;
            int PersonID = clsDriverB.FindByDriverID(DriverID).PersonID;
            frmShowPersonDetails frm = new frmShowPersonDetails(PersonID);
            frm.ShowDialog();
        }

        private void showLicenseDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int internationallicense = (int)dgvInternationalLicenses.CurrentRow.Cells[0].Value;
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(internationallicense);
            frm.ShowDialog();
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int DriverID = (int)dgvInternationalLicenses.CurrentRow.Cells[2].Value;
            int PersonID = clsDriverB.FindByDriverID(DriverID).PersonID;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}