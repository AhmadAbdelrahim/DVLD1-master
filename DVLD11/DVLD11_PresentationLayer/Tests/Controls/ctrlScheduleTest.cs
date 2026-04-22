using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
using DVLD11_PresentationLayer.Properties;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static DVLD11_PresentationLayer.Tests.Controls.ctrlScheduleTest;

namespace DVLD11_PresentationLayer.Tests.Controls
{
    public partial class ctrlScheduleTest : UserControl
    {
        public enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode = enMode.AddNew;

        public enum enCreationMode { FirstTimeSchedule = 0, RetakeTestSchedule = 1 }
        private enCreationMode _CreationMode = enCreationMode.FirstTimeSchedule;

        private clsTestTypeB.enTestType _testType = clsTestTypeB.enTestType.VisionTest;
        private clsLocalDrivingLicenseApplicationB _LocalDrivingLicenseApplication;
        private int _LocalDrivingLicenseApplicationID = -1;
        private clsTestAppointmentB _testAppointment;
        private int _TestAppointmentID = -1;

        public ctrlScheduleTest()
        {
            InitializeComponent();
        }

        public clsTestTypeB.enTestType TestType
        {
            get
            {
                return _testType;
            }
            set
            {
                _testType = value;
                switch (_testType)
                {
                    case clsTestTypeB.enTestType.VisionTest:
                        {
                            gbTestType.Text = "Vision Test";
                            pbTestTypeImage.Image = Resources.VisionTestAppointments_256;
                            break;
                        }
                    case clsTestTypeB.enTestType.WrittenTest:
                        {
                            gbTestType.Text = "Written Test";
                            pbTestTypeImage.Image = Resources.WrittenTest_256;
                            break;
                        }
                    case clsTestTypeB.enTestType.StreetTest:
                        {
                            gbTestType.Text = "Street Test";
                            pbTestTypeImage.Image = Resources.StreetTest_256;
                            break;
                        }
                }
            }
        }

        public void LoadInfo(int LocalDrivingLicenseApplicationId, int AppointmentID = -1)
        {
            //if no appointment id this means AddNew mode otherwise it's update mode.
            if (AppointmentID == -1)
                _Mode = enMode.AddNew;
            else
                _Mode = enMode.Update;

            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationId;
            _TestAppointmentID = AppointmentID;

            _LocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            if (_LocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _LocalDrivingLicenseApplicationID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return;
            }

            //decide if the creation mode is retake test or not based if the person attended this test before
            //يُحدد ما إذا كان وضع الإنشاء هو إعادة الاختبار أم لا، بناءً على ما إذا كان الشخص قد حضر هذا الاختبار من قبل
            if (_LocalDrivingLicenseApplication.DoesAttendTestType(_testType))
            {
                _CreationMode = enCreationMode.RetakeTestSchedule;
            }
            else
            {
                _CreationMode = enCreationMode.FirstTimeSchedule;
            }

            if (_CreationMode == enCreationMode.RetakeTestSchedule)
            {
                lblRetakeAppFees.Text = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.RetakeTest).ApplicationTypeFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = "0";
            }
            else
            {
                gbRetakeTestInfo.Enabled = false;
                lblTitle.Text = "Schedule Test";
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
            }

            lblDLAppID.Text = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _LocalDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblFullName.Text = _LocalDrivingLicenseApplication.PersonFullname;

            //this will show the trials for this test before
            lblTrial.Text = _LocalDrivingLicenseApplication.TotalTrialsPerTest(_testType).ToString();

            if (_Mode == enMode.AddNew)
            {
                lblFees.Text = clsTestTypeB.FindTestType(_testType).TestTypeFees.ToString();
                dtpTestDate.MinDate = DateTime.Now;
                lblRetakeTestAppID.Text = "N/A"; // "N/A" - not available

                _testAppointment = new clsTestAppointmentB();
            }
            else
            {
                if (!_LoadTestAppointmentData())
                    return;
            }

            lblTotalFees.Text = (Convert.ToSingle(lblFees.Text) + Convert.ToSingle(lblRetakeAppFees.Text)).ToString();

            if (!_HandleActiveTestAppointmentConstraint())
                return;
            if (!_HandleAppointmentLockedConstraint())
                return;
            if (!_HandlePreviousTestConstraint())
                return;
        }

        private bool _LoadTestAppointmentData()
        {
            _testAppointment = clsTestAppointmentB.FindTestAppointmentInfoByID(_TestAppointmentID);
            if (_testAppointment == null)
            {
                MessageBox.Show("Error: No Test Appointment with ID = " + _TestAppointmentID.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                btnSave.Enabled = false;
                return false;
            }

            lblFees.Text = _testAppointment.PaidFees.ToString();

            //we compare the current date with the appointment date to set the min date.
            if (DateTime.Compare(DateTime.Now, _testAppointment.AppointmentDate) < 0)
            {
                dtpTestDate.MinDate = DateTime.Now;
            }
            else
            {
                dtpTestDate.MinDate = _testAppointment.AppointmentDate;               
            }

            dtpTestDate.Value = _testAppointment.AppointmentDate;

            if (_testAppointment.RetakeTestApplicationID == -1)
            {
                lblRetakeAppFees.Text = "0";
                lblRetakeTestAppID.Text = "N/A";
                //gbRetakeTestInfo.Enabled = false;
            }
            else
            {
                lblRetakeAppFees.Text = _testAppointment.RetakeTestAppInfo.PaidFees.ToString();
                gbRetakeTestInfo.Enabled = true;
                lblTitle.Text = "Schedule Retake Test";
                lblRetakeTestAppID.Text = _testAppointment.RetakeTestApplicationID.ToString();
            }
            return true;
        }

        //التعامل مع قيود مواعيد الاختبار النشط
        private bool _HandleActiveTestAppointmentConstraint()
        {
            if (_Mode == enMode.AddNew && clsLocalDrivingLicenseApplicationB.IsThereAnActiveScheduledTest(_LocalDrivingLicenseApplicationID, _testType))
            {
                lblUserMessage.Text = "Person already has an active appointment for this test.";
                btnSave.Enabled = false;
                dtpTestDate.Enabled = false;
                return false;
            }
            return true;
        }

        //معالجة القيد المقفل
        private bool _HandleAppointmentLockedConstraint()
        {
            //if appointment is locked that means the person already sat for this test
            //we cannot update locked appointment
            if (_testAppointment.IsLocked)
            {
                lblUserMessage.Visible = true;
                //الشخص قد خضع للاختبار بالفعل، وتم تأكيد الموعد.
                lblUserMessage.Text = "Person already sat for the test, appointment locked.";
                dtpTestDate.Enabled = false;
                btnSave.Enabled = false;
                return false;
            }
            else
                lblUserMessage.Visible = false;

            return true;
        }

        //التعامل مع قيود الاختبار السابقة
        private bool _HandlePreviousTestConstraint()
        {
            /*
                we need to make sure that this person passed the prvious required test before apply to the new test.
                person cannot apply for written test unless s/he passes the vision test.
                person cannot apply for street test unless s/he passes the written test.
            
                يجب التأكد من اجتياز هذا الشخص للاختبار المطلوب سابقًا قبل التقدم للاختبار الجديد.
                لا يمكن للشخص التقدم للاختبار الكتابي إلا بعد اجتيازه اختبار النظر.
                لا يمكن للشخص التقدم لاختبار القيادة العملي إلا بعد اجتيازه الاختبار الكتابي.
             */

            switch (TestType)
            {
                //in this case no required prvious test to pass.
                case clsTestTypeB.enTestType.VisionTest:
                    lblUserMessage.Visible = false;
                    return true;

                //Written Test, you cannot sechdule it before person passes the vision test.
                //we check if pass visiontest 1.
                case clsTestTypeB.enTestType.WrittenTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypeB.enTestType.VisionTest))
                    {
                        lblUserMessage.Text = "Cannot Schedule, Vision Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;                        
                    }
                    return true;

                //Street Test, you cannot sechdule it before person passes the written test.
                //we check if pass Written 2.    
                case clsTestTypeB.enTestType.StreetTest:
                    if (!_LocalDrivingLicenseApplication.DoesPassTestType(clsTestTypeB.enTestType.WrittenTest))
                    {
                        lblUserMessage.Text = "Cannot Schedule, Written Test should be passed first";
                        lblUserMessage.Visible = true;
                        btnSave.Enabled = false;
                        dtpTestDate.Enabled = false;                        
                        return false;
                    }
                    else
                    {
                        lblUserMessage.Visible = false;
                        btnSave.Enabled = true;
                        dtpTestDate.Enabled = true;
                    }
                    return true;
            }
            return true;
        }

        //معالجة طلب إعادة الاختبار
        private bool _HandleRetakeApplication()
        {
            //this will decide to create a seperate application for retake test or not.
            // and will create it if needed , then it will linkit to the appoinment.
            if (_Mode == enMode.AddNew && _CreationMode == enCreationMode.RetakeTestSchedule)
            {
                //incase the mode is add new and creation mode is retake test we should create a seperate application for it.
                //then we linke it with the appointment.

                //First Create Applicaiton 
                clsApplicationB Application = new clsApplicationB();

                Application.ApplicantPersonID = _LocalDrivingLicenseApplication.ApplicantPersonID;
                Application.ApplicationDate = DateTime.Now;
                Application.ApplicationTypeID = (int)clsApplicationB.enApplicationTypes.RetakeTest;
                Application.ApplicationStatus = clsApplicationB.enApplicationStatus.Completed;
                Application.LastStatusDate = DateTime.Now;
                Application.PaidFees = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.RetakeTest).ApplicationTypeFees;
                Application.CreatedByUserID = clsAppSession.CurrentUser.UserID;

                if (!Application.Save())
                {
                    _testAppointment.RetakeTestApplicationID = -1;
                    MessageBox.Show("Faild to Create application", "Faild", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }

                _testAppointment.RetakeTestApplicationID = Application.ApplicationID;
            }
            return true;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!_HandleRetakeApplication())
                return;

            _testAppointment.TestTypeID = _testType;
            _testAppointment.LocalDrivingLicenseApplicationID = _LocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID;
            _testAppointment.AppointmentDate = dtpTestDate.Value;
            _testAppointment.PaidFees = Convert.ToSingle(lblFees.Text);
            _testAppointment.CreatedByUserID = clsAppSession.CurrentUser.UserID;

            if (_testAppointment.Save())
            {
                MessageBox.Show("Data Saved Successfully.", "Saved", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error: Data Is not Saved Successfully.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}