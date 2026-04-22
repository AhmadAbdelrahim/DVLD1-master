using DVLD11_BusinessLayer;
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


namespace DVLD11_PresentationLayer.People
{
    public partial class frmManagePeople : Form
    {
        private static DataTable _dtAllPeople = clsPeopleB.GetAllPeople();

        private DataTable _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "DateOfBirth", "GenderCaption", "CountryName", "Phone", "Email");

        public frmManagePeople()
        {
            InitializeComponent();
        }

        private void CountRows()
        {          
            lblCount.Text = $"[{clsUtilities.CountRows(dgvManagePeople)}] Person(s) Found";
        }

        private void _RefreshContactsList()
        {
            _dtAllPeople = clsPeopleB.GetAllPeople();

            _dtPeople = _dtAllPeople.DefaultView.ToTable(false, "PersonID", "NationalNo", "FirstName", "SecondName", "ThirdName", "LastName", "DateOfBirth", "GenderCaption", "CountryName", "Phone", "Email");

            dgvManagePeople.DataSource = _dtPeople;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvManagePeople);

            dgvManagePeople.CellClick += dataGridView1_CellClick;

            dgvManagePeople.DataSource = _dtPeople;
            CountRows();

            if (dgvManagePeople.Rows.Count > 0)
            {
                dgvManagePeople.Columns[0].HeaderText = "Person ID";
                dgvManagePeople.Columns[0].Width = 100;
                dgvManagePeople.Columns[1].HeaderText = "National No.";
                dgvManagePeople.Columns[1].Width = 140;
                dgvManagePeople.Columns[2].HeaderText = "First Name";
                dgvManagePeople.Columns[2].Width = 110;
                dgvManagePeople.Columns[3].HeaderText = "Second Name";
                dgvManagePeople.Columns[3].Width = 130;
                dgvManagePeople.Columns[4].HeaderText = "Third Name";
                dgvManagePeople.Columns[4].Width = 110;
                dgvManagePeople.Columns[5].HeaderText = "Last Name";
                dgvManagePeople.Columns[5].Width = 110;
                dgvManagePeople.Columns[6].HeaderText = "Date Of Birth";
                dgvManagePeople.Columns[6].Width = 115;
                dgvManagePeople.Columns[7].HeaderText = "Gender";
                dgvManagePeople.Columns[7].Width = 70;
                dgvManagePeople.Columns[8].HeaderText = "Country";
                dgvManagePeople.Columns[8].Width = 90;
                dgvManagePeople.Columns[9].HeaderText = "Phone";
                dgvManagePeople.Columns[9].Width = 110;
                dgvManagePeople.Columns[10].HeaderText = "Email";
            }
        }

        private void frmManagePeople_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;

            _ConfigureGridAppearance();
            _RefreshContactsList();
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "First Name":
                    FilterColumn = "FirstName";
                    break;
                case "Second Name":
                    FilterColumn = "SecondName";
                    break;
                case "Third Name":
                    FilterColumn = "ThirdName";
                    break;
                case "Last Name":
                    FilterColumn = "LastName";
                    break;
                case "Date Of Birth":
                    FilterColumn = "DateOfBirth";
                    break;
                case "Gender":
                    FilterColumn = "GenderCaption";
                    break;
                case "Countey":
                    FilterColumn = "CountryName";
                    break;
                case "Phone":
                    FilterColumn = "Phone";
                    break;
                case "Email":
                    FilterColumn = "Email";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtPeople.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            if (FilterColumn == "PersonID")
            {
                try
                {
                    _dtPeople.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sorry! You must enter just number, Try again..");
                }
            }
            else
                _dtPeople.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtbFilterValue.Text.Trim());

            CountRows();            
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtbFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtbFilterValue.Visible)
                txtbFilterValue.Text = "";
        
            txtbFilterValue.Focus();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvManagePeople, e);
        }

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddEditInfoPerson addEditInfoPerson = new frmAddEditInfoPerson();
            addEditInfoPerson.ShowDialog();
            _RefreshContactsList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvManagePeople.CurrentRow.Cells[0].Value;
            frmShowPersonDetails frm = new frmShowPersonDetails(PersonID);
            frm.ShowDialog();
            //_RefreshContactsList();
        }
        private void addNewPersonToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddEditInfoPerson addEditInfoPerson = new frmAddEditInfoPerson();
            addEditInfoPerson.ShowDialog();
            _RefreshContactsList();
        }
        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int PersonID = (int)dgvManagePeople.CurrentRow.Cells[0].Value;
            frmAddEditInfoPerson addEditInfoPerson = new frmAddEditInfoPerson(PersonID);
            addEditInfoPerson.ShowDialog();
            _RefreshContactsList();          
        }
        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready", MessageBoxButtons.OK);
        }
        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!","Not Ready",MessageBoxButtons.OK);
        }
        private void phoneCallToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready", MessageBoxButtons.OK);
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }      
    }
}