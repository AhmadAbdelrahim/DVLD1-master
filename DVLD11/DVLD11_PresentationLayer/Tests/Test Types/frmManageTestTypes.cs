using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Tests.Test_Types;
using System;
using System.Data;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public partial class frmManageTestTypes : Form
    {
        DataTable dtListTestType;

        public frmManageTestTypes()
        {
            InitializeComponent();
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvListTestType)}] Test(s) Found";
        }

        private void _RefreshDataOfTestTypes()
        {
            dtListTestType = clsTestTypeB.GetAllTestTypes();
            dgvListTestType.DataSource = dtListTestType;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvListTestType);

            dgvListTestType.CellClick += dgvListTestType_CellClick;
            dtListTestType = clsTestTypeB.GetAllTestTypes();
            dgvListTestType.DataSource = dtListTestType;

            CountRows();

            // Apply header names AFTER binding
            if (dgvListTestType.Rows.Count > 0)
            {
                dgvListTestType.Columns[0].HeaderText = "ID";
                dgvListTestType.Columns[0].Width = 80;

                dgvListTestType.Columns[1].HeaderText = "Title";
                dgvListTestType.Columns[1].Width = 170;

                dgvListTestType.Columns[2].HeaderText = "Description";
                dgvListTestType.Columns[2].Width = 450;

                dgvListTestType.Columns[3].HeaderText = "Fees";
                dgvListTestType.Columns[3].Width = 100;
            }
        }

        private void frmManageTestTypes_Load(object sender, EventArgs e)
        {
            _ConfigureGridAppearance();
            _RefreshDataOfTestTypes();
        }
        private void dgvListTestType_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvListTestType, e);
        }

        private void editTestTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            clsTestTypeB.enTestType id = (clsTestTypeB.enTestType)dgvListTestType.CurrentRow.Cells[0].Value;
            frmEditTestType editTestType = new frmEditTestType(id);
            editTestType.ShowDialog();
            _RefreshDataOfTestTypes();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }      
    }
}