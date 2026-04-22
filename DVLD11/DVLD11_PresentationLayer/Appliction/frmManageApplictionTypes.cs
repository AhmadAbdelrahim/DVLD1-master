using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Appliction.Application_Types;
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
    public partial class frmManageApplictionTypes : Form
    {      
        private static DataTable _dt;
        
        public frmManageApplictionTypes()
        {
            InitializeComponent();
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvApplicationTypes)}] Application Type(s) Found";
        }

        private void _RefresListApplication()
        {
            _dt = clsApplicationTypeB.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dt;

            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvApplicationTypes);

            dgvApplicationTypes.CellClick += dataGridView1_CellClick;
            _dt = clsApplicationTypeB.GetAllApplicationTypes();
            dgvApplicationTypes.DataSource = _dt;

            CountRows();

            // Apply header names AFTER binding
            if (dgvApplicationTypes.Rows.Count > 0)
            {
                dgvApplicationTypes.Columns[0].HeaderText = "ID";
                dgvApplicationTypes.Columns[0].Width = 110;

                dgvApplicationTypes.Columns[1].HeaderText = "Title";
                dgvApplicationTypes.Columns[1].Width = 400;

                dgvApplicationTypes.Columns[2].HeaderText = "Fees";
                dgvApplicationTypes.Columns[2].Width = 100;
            }
        }

        private void frmManageApplictionTypes_Load(object sender, EventArgs e)
        {
            _ConfigureGridAppearance();
            _RefresListApplication();
        }
       
        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvApplicationTypes, e);
        }      

        private void updateApplicationTypeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int id = (int)dgvApplicationTypes.CurrentRow.Cells[0].Value;
            frmEditApplicationType frm = new frmEditApplicationType(id);
            frm.ShowDialog();
            _RefresListApplication();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }      
    }
}