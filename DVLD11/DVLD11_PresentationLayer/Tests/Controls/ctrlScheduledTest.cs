using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Global_Classes;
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

namespace DVLD11_PresentationLayer.Tests.Controls
{
    public partial class ctrlScheduledTest : UserControl
    {
        private clsTestTypeB.enTestType _TestTypeID;
        private int _TestID;

        private clsLocalDrivingLicenseApplicationB _localDrivingLicenseApplication;
        private int _localDrivingLicenseApplicationId;

        private clsTestAppointmentB _testAppointment;
        private int _testAppointmentId;

        public clsTestTypeB.enTestType TestTypeID
        {
            get { return _TestTypeID; }
            set 
            { 
                _TestTypeID = value;
                switch(_TestTypeID)
                {
                    case clsTestTypeB.enTestType.VisionTest:
                        gbTestType.Text = "Vision Test";
                        pbTestTypeImage.Image = Resources.VisionTestAppointments_256;
                        break;
                    case clsTestTypeB.enTestType.WrittenTest:
                        gbTestType.Text = "Written Test";
                        pbTestTypeImage.Image = Resources.WrittenTest_256;
                        break;
                    case clsTestTypeB.enTestType.StreetTest:
                        gbTestType.Text = "Street Test";
                        pbTestTypeImage.Image = Resources.StreetTest_256;
                        break;
                }
            }
        }

        public int TestId
        {
            get { return _TestID; }
        }

        public int TestAppointmentId
        {
            get { return _testAppointmentId; }
        }

        public ctrlScheduledTest()
        {
            InitializeComponent();
        }

        public void LoadData(int testAppointmentId)
        {
            _testAppointmentId = testAppointmentId;
            _testAppointment = clsTestAppointmentB.FindTestAppointmentInfoByID(_testAppointmentId);

            if (_testAppointment == null)
            {
                MessageBox.Show("Test appointment not found.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _testAppointmentId = -1;
                return;
            }

            _TestID = _testAppointment.TestID;
            _localDrivingLicenseApplicationId = _testAppointment.LocalDrivingLicenseApplicationID;
            _localDrivingLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(_localDrivingLicenseApplicationId);

            if(_localDrivingLicenseApplication == null)
            {
                MessageBox.Show("Error: No Local Driving License Application with ID = " + _localDrivingLicenseApplicationId.ToString(),
                    "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);                
                return;
            }

            lblLDLAppID.Text = _localDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            lblDrivingClass.Text = _localDrivingLicenseApplication.LicenseClassInfo.ClassName;
            lblFullName.Text = _localDrivingLicenseApplication.PersonFullname;

            lblTrial.Text = _localDrivingLicenseApplication.TotalTrialsPerTest(_TestTypeID).ToString();

            lblDate.Text = clsFormat.DateToShortWithoutClock(_testAppointment.AppointmentDate);
            lblFees.Text = _testAppointment.PaidFees.ToString();
            lblTestID.Text = (_testAppointment.TestID == -1) ? "Not Taken Yet" : _testAppointment.TestID.ToString();
        }
    }
}
