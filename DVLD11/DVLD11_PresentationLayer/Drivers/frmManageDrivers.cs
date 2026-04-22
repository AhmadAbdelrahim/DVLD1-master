using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Licenses;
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
    public partial class frmManageDrivers : Form
    {
        private DataTable _dt;

        public frmManageDrivers()
        {
            InitializeComponent();
        }

        private void CountRows()
        {
            int Count = dgvManageDrivers.Rows.Count;
            lblCount.Text = $"[{Count.ToString()}] Driver(s) Found";
        }

        private void _RefreshListDrivers()
        {
            _dt = clsDriverB.GetAllDrivers();
            dgvManageDrivers.DataSource = _dt;
            CountRows();
        }

        private void dgvManageDrivers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvManageDrivers, e);
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvManageDrivers);
            dgvManageDrivers.CellClick += dgvManageDrivers_CellClick;
            _RefreshListDrivers();

            // Apply header names AFTER binding
            if (dgvManageDrivers.Rows.Count > 0)
            {
                dgvManageDrivers.Columns[0].HeaderText = "Driver ID";
                dgvManageDrivers.Columns[0].Width = 95;

                dgvManageDrivers.Columns[1].HeaderText = "Person ID";
                dgvManageDrivers.Columns[1].Width = 95;

                dgvManageDrivers.Columns[2].HeaderText = "National No.";
                dgvManageDrivers.Columns[2].Width = 145;

                dgvManageDrivers.Columns[3].HeaderText = "Full Name";
                dgvManageDrivers.Columns[3].Width = 270;

                dgvManageDrivers.Columns[4].HeaderText = "Date";
                dgvManageDrivers.Columns[4].Width = 155;

                dgvManageDrivers.Columns[5].HeaderText = "Active Licenses";
                dgvManageDrivers.Columns[5].Width = 140;
            }
        }

        private void frmManageDrivers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            _ConfigureGridAppearance();
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            bool hasFilter = cbFilterBy.SelectedIndex != 0;

            txtbFilterValue.Visible = hasFilter;
            txtbFilterValue.Enabled = hasFilter;

            if (hasFilter)
            {
                txtbFilterValue.Text = "";
                txtbFilterValue.Focus();
            }
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch(cbFilterBy.Text)
            {
                case "Driver ID":
                    FilterColumn = "DriverID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dt.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            if (FilterColumn != "FullName" && FilterColumn != "NationalNo")
            {
                // Numeric columns
                if (!int.TryParse(txtbFilterValue.Text.Trim(), out int num))
                {
                    // هنا اتعامل… إما تلغي الفلتر أو تعرض رسالة أو تصفّي على لا شيء
                    _dt.DefaultView.RowFilter = "";
                    return;
                }
                //in this case we deal with numbers not string.
                _dt.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
            }

            else
                _dt.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtbFilterValue.Text.Trim());

            CountRows();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase person id or user id is selected.
            if (cbFilterBy.Text == "Driver ID" || cbFilterBy.Text == "Person ID")
                e.Handled = !char.IsDigit(e.KeyChar) && !char.IsControl(e.KeyChar);
        }

        private void showPersonInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvManageDrivers.CurrentRow.Cells["PersonID"].Value;
            frmShowPersonDetails frm = new frmShowPersonDetails(PersonID);
            frm.ShowDialog();
            _RefreshListDrivers();
        }

        private void issueInternationalLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Not implemented yet.", "Info", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvManageDrivers.CurrentRow.Cells["PersonID"].Value;
            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(PersonID);
            frm.ShowDialog();
            _RefreshListDrivers();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}