using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Properties;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Tests
{
    public partial class frmListTestAppointments : Form
    {
        private DataTable _dtLicenseTestAppointments;
        private int _LocalDrivingLicenseApplicationID;
        private clsTestTypeB.enTestType _testType = clsTestTypeB.enTestType.VisionTest;

        public frmListTestAppointments(int LocalDrivingLicenseApplicationID, clsTestTypeB.enTestType TestType)
        {
            InitializeComponent();
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
            _testType = TestType;
        }

        private void CountRows()
        {
            lblCount.Text = $"[{clsUtilities.CountRows(dgvLicenseTestAppointments)}] License Test Appointment(s) Found";
        }

        private void _RefreshUsersList()
        {
            _dtLicenseTestAppointments = clsTestAppointmentB.GetApplicationTestAppointmentsPerTestType(_LocalDrivingLicenseApplicationID, _testType);
            dgvLicenseTestAppointments.DataSource = _dtLicenseTestAppointments;
            CountRows();
        }

        private void _ConfigureGridAppearance()
        {
            clsUtilities.ConfigureGridAppearance(dgvLicenseTestAppointments);

            dgvLicenseTestAppointments.CellClick += dgvLicenseTestAppointments_CellClick;
            _RefreshUsersList();

            // Apply header names AFTER binding
            if (dgvLicenseTestAppointments.Rows.Count > 0)
            {
                dgvLicenseTestAppointments.Columns[0].HeaderText = "Appointment ID";
                dgvLicenseTestAppointments.Columns[0].Width = 200;

                dgvLicenseTestAppointments.Columns[1].HeaderText = "Appointment Date";
                dgvLicenseTestAppointments.Columns[1].Width = 200;

                dgvLicenseTestAppointments.Columns[2].HeaderText = "Paid Fees";
                dgvLicenseTestAppointments.Columns[2].Width = 130;

                dgvLicenseTestAppointments.Columns[3].HeaderText = "Is Locked";
                dgvLicenseTestAppointments.Columns[3].Width = 100;
            }
        }

        private void dgvLicenseTestAppointments_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            clsUtilities.DataGridViewCellClick(dgvLicenseTestAppointments, e);
        }

        private void frmListTestAppointments_Load(object sender, EventArgs e)
        {
            _LoadTestTypeImageAndTitle();
            ctrlDrivingLicenseApplicationInfo1.LoadApplicationInfoByLocalDrivingAppID(_LocalDrivingLicenseApplicationID);
            _ConfigureGridAppearance();
            _RefreshUsersList();
        }

        private void _LoadTestTypeImageAndTitle()
        {
            switch(_testType)
            {
                case clsTestTypeB.enTestType.VisionTest:
                    lblTitle.Text = "Vision Test Appointments";
                    this.Text = lblTitle.Text;
                    pbTestTypeImage.Image = Resources.VisionTestAppointments_256;
                    break;
                case clsTestTypeB.enTestType.WrittenTest:
                    lblTitle.Text = "Written Test Appointments";
                    this.Text = lblTitle.Text;
                    pbTestTypeImage.Image = Resources.WrittenTest_256;
                    break;
                case clsTestTypeB.enTestType.StreetTest:
                    lblTitle.Text = "Street Test Appointments";
                    this.Text = lblTitle.Text;
                    pbTestTypeImage.Image = Resources.StreetTest_256;                    
                    break;
            }
        }

        private void btnAddNewAppointment_Click(object sender, EventArgs e)
        {
            clsLocalDrivingLicenseApplicationB localDrivingLicenseApplicationB = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            if (localDrivingLicenseApplicationB.IsThereAnActiveScheduledTest(_testType))
            {
                MessageBox.Show("Person already has an active appointment for this test. Cannot add another appointment.", "Cannot Add Appointment", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            clsTestB LastTest = localDrivingLicenseApplicationB.GetLastTestPerTestType(_testType);

            if (LastTest == null)
            {
                frmScheduleTest frm1 = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _testType);
                frm1.ShowDialog();
                _RefreshUsersList();
                return;
            }
            //if person already passed the test s/he cannot retak it.
            if (LastTest.TestResult == false)
            {
                MessageBox.Show("This person already passed this test before, you can only retake faild test", "Not Allowed", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        
            frmScheduleTest frm2 = new frmScheduleTest(LastTest.TestAppointmentInfo.LocalDrivingLicenseApplicationID, _testType);
            frm2.ShowDialog();
            _RefreshUsersList();
        }

        private void editToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            //اضفت هاد الشرط هون حتى ما يقدر يفتح الفورم اذا كان locked
            if ((bool)dgvLicenseTestAppointments.CurrentRow.Cells[3].Value)
            {
                MessageBox.Show("You cannot update this test appointment, It Is locked!");
                return;
            }

            frmScheduleTest frm = new frmScheduleTest(_LocalDrivingLicenseApplicationID, _testType, TestAppointmentID);
            frm.ShowDialog();
            _RefreshUsersList();
        }

        private void takeTestToolStripMenuItem_Click(object sender, EventArgs e)
        {
            int TestAppointmentID = (int)dgvLicenseTestAppointments.CurrentRow.Cells[0].Value;
            frmTakeTest frm = new frmTakeTest(TestAppointmentID, _testType);
            frm.ShowDialog();
            _RefreshUsersList();
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
