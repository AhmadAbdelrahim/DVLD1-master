using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Licenses.International_Licenses;
using DVLD11_PresentationLayer.Licenses.Local_Licenses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Licenses.Controls
{
    public partial class ctrlDriverLicenses : UserControl
    {
        private int _DriverID;
        private clsDriverB _Driver;
        private DataTable _dtDriverLocalLicenseHistory;
        private DataTable _dtDriverInternationalLicenseHistory;

        public ctrlDriverLicenses()
        {
            InitializeComponent();
            dgvLocalLicenseHistory.CellClick += dgvLocalLicenseHistory_CellClick;
            dgvInternationalLicenseHistory.CellClick += dgvInternationalLicenseHistory_CellClick;
        }

        private void CountRowsLocalLicenseHistory()
        {
            lblLocalLicenseCount.Text = $"[{clsUtilities.CountRows(dgvLocalLicenseHistory)}] Local License(s) Found";
        }

        private void _RefreshUsersListLocalLicenseHistory()
        {
            _dtDriverLocalLicenseHistory = clsDriverB.GetLicenses(_DriverID);
            dgvLocalLicenseHistory.DataSource = _dtDriverLocalLicenseHistory;
            CountRowsLocalLicenseHistory();
        }

        private void dgvLocalLicenseHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvLocalLicenseHistory, e);
        }

        private void _ConfigureGridAppearanceLocalLicenseHistory()
        {
            clsUtilities.ConfigureGridAppearance(dgvLocalLicenseHistory);

            _RefreshUsersListLocalLicenseHistory();

            // Apply header names AFTER binding
            if (dgvLocalLicenseHistory.Rows.Count > 0)
            {
                dgvLocalLicenseHistory.Columns[0].HeaderText = "Lic.ID";
                dgvLocalLicenseHistory.Columns[0].Width = 90;

                dgvLocalLicenseHistory.Columns[1].HeaderText = "App.ID";
                dgvLocalLicenseHistory.Columns[1].Width = 90;

                dgvLocalLicenseHistory.Columns[2].HeaderText = "Class Name";
                dgvLocalLicenseHistory.Columns[2].Width = 330;

                dgvLocalLicenseHistory.Columns[3].HeaderText = "Issue Date";
                dgvLocalLicenseHistory.Columns[3].Width = 170;

                dgvLocalLicenseHistory.Columns[4].HeaderText = "Expiration Date";
                dgvLocalLicenseHistory.Columns[4].Width = 170;

                dgvLocalLicenseHistory.Columns[5].HeaderText = "Is Active";
                dgvLocalLicenseHistory.Columns[5].Width = 90;
            }
        }

        private void _LoadLocalLicenseHistory()
        {
            _ConfigureGridAppearanceLocalLicenseHistory();
        }

        private void CountRowsInternationalLocalLicenseHistory()
        {
            lblInternationalLicenseCount.Text = $"[{clsUtilities.CountRows(dgvInternationalLicenseHistory)}] International License(s) Found";
        }

        private void _RefreshUsersListInternationalLicenseHistory()
        {
            _dtDriverInternationalLicenseHistory = clsDriverB.GetInternationalLicense(_DriverID);
            dgvInternationalLicenseHistory.DataSource = _dtDriverInternationalLicenseHistory;
            CountRowsInternationalLocalLicenseHistory();
        }

        private void dgvInternationalLicenseHistory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvInternationalLicenseHistory, e);
        }

        private void _ConfigureGridAppearanceInternationalLicenseHistory()
        {
            clsUtilities.ConfigureGridAppearance(dgvInternationalLicenseHistory);

            _RefreshUsersListInternationalLicenseHistory();

            // Apply header names AFTER binding
            if (dgvInternationalLicenseHistory.Rows.Count > 0)
            {
                dgvInternationalLicenseHistory.Columns[0].HeaderText = "Int.License ID";
                dgvInternationalLicenseHistory.Columns[0].Width = 120;

                dgvInternationalLicenseHistory.Columns[1].HeaderText = "Application ID";
                dgvInternationalLicenseHistory.Columns[1].Width = 115;

                dgvInternationalLicenseHistory.Columns[2].HeaderText = "L.License ID";
                dgvInternationalLicenseHistory.Columns[2].Width = 115;

                dgvInternationalLicenseHistory.Columns[3].HeaderText = "Issue Date";
                dgvInternationalLicenseHistory.Columns[3].Width = 205;

                dgvInternationalLicenseHistory.Columns[4].HeaderText = "Expiration Date";
                dgvInternationalLicenseHistory.Columns[4].Width = 205;

                dgvInternationalLicenseHistory.Columns[5].HeaderText = "Is Active";
                dgvInternationalLicenseHistory.Columns[5].Width = 120;
            }
        }

        private void _LoadInternationalLicenseHistory()
        {
            _ConfigureGridAppearanceInternationalLicenseHistory();
        }

        public void LoadData(int DriverID)
        {
            _DriverID = DriverID;
            _Driver = clsDriverB.FindByDriverID(DriverID);
            if (_Driver == null)
            {
                MessageBox.Show("There is no Driver with ID: " + _DriverID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _LoadLocalLicenseHistory();
            _LoadInternationalLicenseHistory();
        }

        public void LoadDataByPersonID(int PersonID)
        {
            _Driver = clsDriverB.FindByPersonID(PersonID);
            if (_Driver == null)
            {
                MessageBox.Show("Not there driver linked with PersonID: " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _DriverID = _Driver.DriverID;
            _LoadLocalLicenseHistory();
            _LoadInternationalLicenseHistory();
        }

        public void Clear()
        {
            _dtDriverLocalLicenseHistory.Clear();
            _dtDriverInternationalLicenseHistory.Clear();
        }

        private void showLicenseInfoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if(dgvLocalLicenseHistory.CurrentRow == null)
            {
                MessageBox.Show("No License Selected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int LicenseID = (int)dgvLocalLicenseHistory.CurrentRow.Cells[0].Value;
            if (LicenseID == -1)
            {
                MessageBox.Show("Invalid license record.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
            frm.ShowDialog();
        }

        private void InternationalLicenseHistorytoolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (dgvInternationalLicenseHistory.CurrentRow == null)
            {
                MessageBox.Show("No International License Selected.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            int InternationalLicenseID = (int)dgvInternationalLicenseHistory.CurrentRow.Cells[0].Value;
            if (InternationalLicenseID == -1)
            {
                MessageBox.Show("Invalid International license record.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            frmShowInternationalLicenseInfo frm = new frmShowInternationalLicenseInfo(Convert.ToInt32(InternationalLicenseID));
            frm.ShowDialog();
        }
    }
}
