using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Licenses;
using DVLD11_PresentationLayer.Licenses.Local_Licenses;
using DVLD11_PresentationLayer.Tests;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace DVLD11_PresentationLayer.Appliction.Local_Driving_License
{
    public partial class frmListLocalDrivingLicenseApplication : Form
    {
        private DataTable _dtAllLocalDrivingLicenseApplications;

        public frmListLocalDrivingLicenseApplication()
        {
            InitializeComponent();
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvLDLA)}] Application(s) Found";
        }

        private void frmListLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {            
            //_RefreshUsersList();
            _ConfigureGridAppearance();
            cbFilterBy.SelectedIndex = 0;
        }

        private void _RefreshUsersList()
        {
            _dtAllLocalDrivingLicenseApplications = clsLocalDrivingLicenseApplicationB.GetAllLocalDrivingLicenseApplications();
            dgvLDLA.DataSource = _dtAllLocalDrivingLicenseApplications;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvLDLA);
                      
            dgvLDLA.CellClick += dgvLDLA_CellClick;
            _RefreshUsersList();

            // Apply header names AFTER binding
            if (dgvLDLA.Rows.Count > 0)
            {
                dgvLDLA.Columns[0].HeaderText = "L.D.L.AppID";
                dgvLDLA.Columns[0].Width = 75;

                dgvLDLA.Columns[1].HeaderText = "Driving Class";
                dgvLDLA.Columns[1].Width = 220;

                dgvLDLA.Columns[2].HeaderText = "National No.";
                dgvLDLA.Columns[2].Width = 130;

                dgvLDLA.Columns[3].HeaderText = "Full Name";
                dgvLDLA.Columns[3].Width = 200;

                dgvLDLA.Columns[4].HeaderText = "Application Date";
                dgvLDLA.Columns[4].Width = 120;

                dgvLDLA.Columns[5].HeaderText = "Passed Tests";
                dgvLDLA.Columns[5].Width = 100;

                dgvLDLA.Columns[6].HeaderText = "Status";
                dgvLDLA.Columns[6].Width = 100;
            }
        }

        private void cbFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            txtbFilterValue.Visible = (cbFilterBy.Text != "None");

            if (txtbFilterValue.Visible)
            {
                txtbFilterValue.Text = "";
                txtbFilterValue.Focus();
            }
            _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
            CountRows();
        }

        private void txtbFilterValue_TextChanged(object sender, EventArgs e)
        {
            string FilterColumn = "";

            //Map Selected Filter to real Column name
            switch (cbFilterBy.Text)
            {
                case "L.D.L.AppID":
                    FilterColumn = "LocalDrivingLicenseApplicationID";
                    break;
                case "National No.":
                    FilterColumn = "NationalNo";
                    break;
                case "Full Name":
                    FilterColumn = "FullName";
                    break;
                case "Status":
                    FilterColumn = "Status";
                    break;
                default:
                    FilterColumn = "None";
                    break;
            }

            //Reset the filters in case nothing selected or filter value conains nothing.
            if (txtbFilterValue.Text.Trim() == "" || FilterColumn == "None")
            {
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = "";
                CountRows();
                return;
            }

            if (FilterColumn == "LocalDrivingLicenseApplicationID")
            {
                try
                {
                    _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] = {1}", FilterColumn, txtbFilterValue.Text.Trim());
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Sorry! You must enter just number, Try again..");
                }
            }
            else
                _dtAllLocalDrivingLicenseApplications.DefaultView.RowFilter = string.Format("[{0}] LIKE '{1}%'", FilterColumn, txtbFilterValue.Text.Trim());

            CountRows();
        }

        private void dgvLDLA_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvLDLA, e);
        }

        private void showApplicationDetailsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmLocalDrivingLicenseApplicationInfo frm = new frmLocalDrivingLicenseApplicationInfo((int)dgvLDLA.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void editApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void deleteApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to delete this Application?", "Confirm deletion", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplicationB LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Delete())
                {
                    MessageBox.Show("Application deleted successfully.", "Delete", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ConfigureGridAppearance();
                }
                else
                {
                    MessageBox.Show("Failed to delete the Application, Maybe there are data depends on it", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void cancelApplicationToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure you want to cancel this Application?", "Cancellation Confirmation", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                return;

            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplicationB LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            if (LocalDrivingLicenseApplication != null)
            {
                if (LocalDrivingLicenseApplication.Cancel())
                {
                    MessageBox.Show("Application canceled successfully.", "Cancel", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    _ConfigureGridAppearance();
                }
                else
                {
                    MessageBox.Show("Failed to cancel the Application.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void _ScheduleTest(clsTestTypeB.enTestType testType)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            frmListTestAppointments frm = new frmListTestAppointments(LocalDrivingLicenseApplicationID, testType);
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void scheduleVisionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypeB.enTestType.VisionTest);
        }

        private void scheduleWrittenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypeB.enTestType.WrittenTest);
        }

        private void scheduleStreetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _ScheduleTest(clsTestTypeB.enTestType.StreetTest);
        }

        private void btnAddNewApplication_Click(object sender, EventArgs e)
        {
            frmAddUpdateLocalDrivingLicenseApplication frm = new frmAddUpdateLocalDrivingLicenseApplication();
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }     

        private void issueDrivingLicenseFirstTimeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            frmIssueDriverLicenseFirstTime frm = new frmIssueDriverLicenseFirstTime(LocalDrivingLicenseApplicationID);
            frm.ShowDialog();
            _ConfigureGridAppearance();
        }

        private void showLicenseToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            int LicenseID = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID).GetActiveLicenseID();
            if (LicenseID != -1)
            {
                frmShowLicenseInfo frm = new frmShowLicenseInfo(LicenseID);
                frm.ShowDialog();
            }
            else
            {
                MessageBox.Show("No active license found for this application.", "No active license", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
        }

        private void showPersonLicenseHistoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplicationB localDriverLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            frmShowPersonLicenseHistory frm = new frmShowPersonLicenseHistory(localDriverLicenseApplication.ApplicantPersonID);
            frm.ShowDialog();
        }

        private void txtbFilterValue_KeyPress(object sender, KeyPressEventArgs e)
        {
            //we allow number incase L.D.L.AppID id is selected.
            if (cbFilterBy.Text == "L.D.L.AppID")
                e.Handled = !char.IsDigit(e.KeyChar) && !Char.IsControl(e.KeyChar);
        }

        private void cmsApplication_Opening(object sender, CancelEventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;
            clsLocalDrivingLicenseApplicationB localDriverLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(LocalDrivingLicenseApplicationID);

            int TotalPassTests = (int)dgvLDLA.CurrentRow.Cells[5].Value;
            bool LicenseExists = localDriverLicenseApplication.IsLicenseIssued();

            //Enabled only if person passed all tests and Does not have license. 
            issueDrivingLicenseFirstTimeToolStripMenuItem.Enabled = (TotalPassTests == 3) && !LicenseExists;

            showLicenseToolStripMenuItem.Enabled = LicenseExists;
            editApplicationToolStripMenuItem.Enabled = !LicenseExists && (localDriverLicenseApplication.ApplicationStatus == clsApplicationB.enApplicationStatus.New);
            sechduleTestsToolStripMenuItem.Enabled = !LicenseExists;

            //Enable/Disable Cancel Menue Item
            //We only canel the applications with status = new.
            cancelApplicationToolStripMenuItem.Enabled = (localDriverLicenseApplication.ApplicationStatus == clsApplicationB.enApplicationStatus.New);

            // Enable / Disable Delete Menue Item
            //We only allow delete incase the application status is new not complete or Cancelled.
            deleteApplicationToolStripMenuItem.Enabled = (localDriverLicenseApplication.ApplicationStatus == clsApplicationB.enApplicationStatus.New);

            //Enable Disable Schedule menue and it's sub menue
            bool PassedVisionTest = localDriverLicenseApplication.DoesPassTestType(clsTestTypeB.enTestType.VisionTest);
            bool PassedWrittenTest = localDriverLicenseApplication.DoesPassTestType(clsTestTypeB.enTestType.WrittenTest);
            bool PassedStreetTest = localDriverLicenseApplication.DoesPassTestType(clsTestTypeB.enTestType.StreetTest);

            sechduleTestsToolStripMenuItem.Enabled = (!PassedVisionTest || !PassedWrittenTest || !PassedStreetTest) && (localDriverLicenseApplication.ApplicationStatus == clsApplicationB.enApplicationStatus.New);

            if (sechduleTestsToolStripMenuItem.Enabled)
            {
                //To Allow Schdule vision test, Person must not passed the same test before.
                scheduleVisionTestToolStripMenuItem.Enabled = !PassedVisionTest;
                //To Allow Schdule written test, Person must pass the vision test and must not passed the same test before.
                scheduleWrittenTestToolStripMenuItem.Enabled = PassedVisionTest && !PassedWrittenTest;
                //To Allow Schdule steet test, Person must pass the vision * written tests, and must not passed the same test before.
                scheduleStreetTestToolStripMenuItem.Enabled = PassedVisionTest && PassedWrittenTest && !PassedStreetTest;
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }




        private void vistionTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;

            clsTestAppointmentB Appointment =
                clsTestAppointmentB.GetLastTestAppointment(LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType.VisionTest);

            if (Appointment == null)
            {
                MessageBox.Show("No Vision Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypeB.enTestType.VisionTest);
            frm.ShowDialog();
        }

        private void writtenTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;

            if (!clsLocalDrivingLicenseApplicationB.DoesPassTestType(LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType.VisionTest))
            {
                MessageBox.Show("Person Should Pass the Vision Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTestAppointmentB Appointment =
               clsTestAppointmentB.GetLastTestAppointment(LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType.WrittenTest);

            if (Appointment == null)
            {
                MessageBox.Show("No Written Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypeB.enTestType.WrittenTest);
            frm.ShowDialog();
        }

        private void streetTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int LocalDrivingLicenseApplicationID = (int)dgvLDLA.CurrentRow.Cells[0].Value;

            if (!clsLocalDrivingLicenseApplicationB.DoesPassTestType(LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType.WrittenTest))
            {
                MessageBox.Show("Person Should Pass the Written Test First!", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            clsTestAppointmentB Appointment =
             clsTestAppointmentB.GetLastTestAppointment(LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType.StreetTest);

            if (Appointment == null)
            {
                MessageBox.Show("No Street Test Appointment Found!", "Set Appointment", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            frmTakeTest frm = new frmTakeTest(Appointment.TestAppointmentID, clsTestTypeB.enTestType.StreetTest);
            frm.ShowDialog();
        }      
    }
}