using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.User;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public partial class frmManageUsers : Form
    {
        private static DataTable _dtAllUsers;      

        public frmManageUsers()
        {
            InitializeComponent();
        }      

        private void _RefreshUsersList()
        {
            _dtAllUsers = clsUsersB.GetAllUsers();
            dgvUsers.DataSource = _dtAllUsers;      
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvUsers);
            dgvUsers.CellClick += dgvUsers_CellClick;
            _RefreshUsersList();

            // Apply header names AFTER binding
            if (dgvUsers.Rows.Count > 0)
            {
                dgvUsers.Columns[0].HeaderText = "User ID";
                dgvUsers.Columns[0].Width = 110;

                dgvUsers.Columns[1].HeaderText = "Person ID";
                dgvUsers.Columns[1].Width = 120;

                dgvUsers.Columns[2].HeaderText = "Full Name";
                dgvUsers.Columns[2].Width = 350;

                dgvUsers.Columns[3].HeaderText = "Username";
                dgvUsers.Columns[3].Width = 120;

                dgvUsers.Columns[4].HeaderText = "Is Active";
                dgvUsers.Columns[4].Width = 120;
            }
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvUsers)}] User(s) Found";
        }

        private void frmManageUsers_Load(object sender, EventArgs e)
        {
            cbFilterBy.SelectedIndex = 0;
            
            _ConfigureGridAppearance();
         
            _RefreshUsersList();
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvUsers, e);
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
                txtbFilterValue.Clear();
                txtbFilterValue.Focus();                
            }
        }

        private void txtbFilterValue_Validating(object sender, System.ComponentModel.CancelEventArgs e)
        {
            if ((cbFilterBy.Text == "User ID" || cbFilterBy.Text == "Person ID") && !int.TryParse(txtbFilterValue.Text, out _))
            {
                //e.Cancel = true;
                errorProvider1.SetError(txtbFilterValue, "Enter a valid numeric.");
            }
            else
            {
                errorProvider1.SetError(txtbFilterValue, null);
            }
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            switch (cbFilterBy.Text)
            {
                case "User ID":
                    FilterColumn = "UserID";
                    break;
                case "Person ID":
                    FilterColumn = "PersonID";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Username":
                    FilterColumn = "Username";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllUsers.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            if (FilterColumn != "FullName" && FilterColumn != "Username")
            {
                // Numeric columns
                if (!int.TryParse(txtbFilterValue.Text.Trim(), out int num))
                {
                    // هنا اتعامل… إما تلغي الفلتر أو تعرض رسالة أو تصفّي على لا شيء
                    _dtAllUsers.DefaultView.RowFilter = "";
                    return;
                }
                //in this case we deal with numbers not string.
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
            }

            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtbFilterValue.Text.Trim());
            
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
                _dtAllUsers.DefaultView.RowFilter = "";
            else
                _dtAllUsers.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, FilterValue);

            CountRows();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase user id or person id is selected.
            if (cbFilterBy.Text == "User ID" || cbFilterBy.Text == "Person ID")
                e.Handled = !Char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar);
        }  

        private void btnAddNewPerson_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            if(frm.IsSaved)
                _RefreshUsersList();
        }

        private void showDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            frmUserInfo frm = new frmUserInfo(UserID);
            frm.ShowDialog();
        }

        private void addNewUserToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmAddUpdateUser frm = new frmAddUpdateUser();
            frm.ShowDialog();
            if(frm.IsSaved)
                _RefreshUsersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            frmAddUpdateUser frm = new frmAddUpdateUser(UserID);
            frm.ShowDialog();
            if (frm.IsSaved)
                _RefreshUsersList();
        }

        private void deleteToolStripMenuItem_Click(object sender, EventArgs e)
        {           
            if (dgvUsers.CurrentRow == null)
            {
                MessageBox.Show("Please select a user to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if ((dgvUsers.CurrentRow.Cells[0].Value).ToString() == (clsAppSession.CurrentUser.UserID).ToString())
            {
                MessageBox.Show("Can't Delete This User Because It's The Current User.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            int id = (int)dgvUsers.CurrentRow.Cells[0].Value;
            DialogResult dResult = MessageBox.Show($"Are you sure you want to delete UserID = {id}?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (dResult == DialogResult.Yes)
            {
                int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
                if (clsUsersB.DeleteUser(UserID))
                {
                    MessageBox.Show("UserID has been deleted successfully", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    
                    _RefreshUsersList();
                }
                else
                    MessageBox.Show("Error! ", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }            
        }

        private void changePasswordToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int UserID = (int)dgvUsers.CurrentRow.Cells[0].Value;
            frmChangePassword frm = new frmChangePassword(UserID);
            frm.ShowDialog();
        }

        private void sendEmailToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("This Feature Is Not Implemented Yet!", "Not Ready", MessageBoxButtons.OK);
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