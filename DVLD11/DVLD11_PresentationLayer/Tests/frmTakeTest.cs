using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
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
    public partial class frmTakeTest : Form
    {
        private int _appointmentID;
        private clsTestTypeB.enTestType _testType;

        private int _testID = -1;
        private clsTestB _test;

        public frmTakeTest(int AppointmentID, clsTestTypeB.enTestType TestType)
        {
            InitializeComponent();
            _appointmentID = AppointmentID;
            _testType = TestType;            
        }

        private void frmTakeTest_Load(object sender, EventArgs e)
        {
            ctrlScheduledTest1.TestTypeID = _testType;
            ctrlScheduledTest1.LoadData(_appointmentID);

            if(ctrlScheduledTest1.TestAppointmentId == -1)
                btnSave.Enabled = false;
            else
                btnSave.Enabled = true;

            _testID = ctrlScheduledTest1.TestId;
            if (_testID != -1) // An existing test result was found
            {
                _test = clsTestB.FindTest(_testID); // Find the test object from the database

                //Set the radio button based on the saved result
                if (_test.TestResult)
                    rbPass.Checked = true;
                else 
                    rbFail.Checked = true;

                txtbNotes.Text = _test.Notes; // Load the notes

                //Important: Disable controls to prevent changes to the result
                lblUserMessage.Visible = true; // Show a message to the user
                rbPass.Enabled = false;
                rbFail.Enabled = false;
            }
            else
                _test = new clsTestB();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
           if (MessageBox.Show("Are you sure you want to save?\n After that you can't change the result after you save", "Confirm", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
            {
                return;
            }
            
            _test.TestAppointmentID = _appointmentID;
            _test.TestResult = rbPass.Checked;
            _test.Notes = txtbNotes.Text.Trim();
            _test.CreatedByUserID = clsAppSession.CurrentUser.UserID;

            if (_test.Save())
            {
                MessageBox.Show("Data saved successfuly", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
                btnSave.Enabled = false;
            }
            else
            {
                MessageBox.Show("Error! Data is not saved successfuly", "Error",MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}