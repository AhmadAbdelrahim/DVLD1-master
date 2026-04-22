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

namespace DVLD11_PresentationLayer.Appliction
{
    public partial class frmAddUpdateLocalDrivingLicenseApplication : Form
    {
        private enum enMode { AddNew = 0, Update = 1 }
        private enMode _Mode;
        private int _LocalDrivingLicenseApplicationID = -1;
        private int _SelectedPersonID = -1;
        private clsLocalDrivingLicenseApplicationB _currentLocalDrivingLicenseApplication;

        public frmAddUpdateLocalDrivingLicenseApplication()
        {
            InitializeComponent();
            _Mode = enMode.AddNew;
        }
        public frmAddUpdateLocalDrivingLicenseApplication(int LocalDrivingLicenseApplicationID)
        {
            InitializeComponent();

            _Mode = enMode.Update;
            _LocalDrivingLicenseApplicationID = LocalDrivingLicenseApplicationID;
        }

        private void _FillLicenseClassInComboBox()
        {
            DataTable dtLicenseClasses = clsLicenseClassB.GetAllLicenseClasses();

            cbLicenseClass.DataSource = dtLicenseClasses;
            cbLicenseClass.DisplayMember = "ClassName";
            cbLicenseClass.ValueMember = "LicenseClassID";

            /*Old Code
            foreach (DataRow row in dtLicenseClasses.Rows)
            {
                cbLicenseClass.Items.Add(row["ClassName"]);
            }
            */
        }

        private void _ResetDefualtValues()
        {
            //this will initialize the reset the defaule values
            _FillLicenseClassInComboBox();
          
            if (_Mode == enMode.AddNew)
            {
                //lblTitle.Text = Text = "New Local Driving License Application";
                //this.Text = "New Local Driving License Application";
                _currentLocalDrivingLicenseApplication = new clsLocalDrivingLicenseApplicationB();
                ctrlPersonDetailsWithFilter1.FilterFocus();
                tpApplicationInfo.Enabled = false;

                //cbLicenseClass.SelectedIndex = 2; // Default to Class 3
                cbLicenseClass.SelectedValue = 3; // مثال: LicenseClassID = 3

                lblFees.Text = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.NewDrivingLicense).ApplicationTypeFees.ToString();
                lblApplicationDate.Text = DateTime.Now.ToShortDateString();
                lblCreatedBy.Text = clsAppSession.CurrentUser.Username;
            }
            else
            {
                //lblTitle.Text = Text = "Update Local Driving License Application";
                //this.Text = "Update Local Driving License Application";

                tpApplicationInfo.Enabled = true;
                btnSave.Enabled = true;
            }

            lblTitle.Text = this.Text = ((_Mode == enMode.AddNew)? "Add New"  : "Update") + " Local Driving License Application";
        }

        private void _LoadData()
        {
            ctrlPersonDetailsWithFilter1.FilterEnabled = false;
            _currentLocalDrivingLicenseApplication = clsLocalDrivingLicenseApplicationB.FindByLocalDrivingLicenseApplicationID(_LocalDrivingLicenseApplicationID);

            if (_currentLocalDrivingLicenseApplication == null)
            {
                MessageBox.Show("No Application found with the ID: " + _LocalDrivingLicenseApplicationID, "Application not found", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                this.Close();
                return;
            }

            ctrlPersonDetailsWithFilter1.LoadPersonInfo(_currentLocalDrivingLicenseApplication.ApplicantPersonID);
            lblDLApplicationID.Text = _currentLocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
            //dateTimePicker1.Text = _currentLocalDrivingLicenseApplication.ApplicationDate.ToString("dd/MM/yyyy");
            lblApplicationDate.Text = clsFormat.DateToShortWithoutClock(_currentLocalDrivingLicenseApplication.ApplicationDate);

            //cbLicenseClass.SelectedIndex = cbLicenseClass.FindString(clsLicenseClassB.Find(_currentLocalDrivingLicenseApplication.LicenseClassID).ClassName);
            cbLicenseClass.SelectedValue = _currentLocalDrivingLicenseApplication.LicenseClassID;

            lblFees.Text = _currentLocalDrivingLicenseApplication.PaidFees.ToString();
            lblCreatedBy.Text = clsUsersB.FindByUserID(_currentLocalDrivingLicenseApplication.CreatedByUserID).Username;
        }

        private void DataBackEvent(object sender, int PersonID)
        {
            // Handle the data received
            _SelectedPersonID = PersonID;
            ctrlPersonDetailsWithFilter1.LoadPersonInfo(PersonID);
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Load(object sender, EventArgs e)
        {
            _ResetDefualtValues();

            if (_Mode == enMode.Update)
            { 
                _LoadData(); 
            }
        }

        private void frmAddUpdateLocalDrivingLicenseApplication_Activated(object sender, EventArgs e)
        {
            ctrlPersonDetailsWithFilter1.FilterFocus();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (_Mode == enMode.Update)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
                return;
            }
            //incase of add new mode.
            if (ctrlPersonDetailsWithFilter1.PersonID != -1)
            {
                btnSave.Enabled = true;
                tpApplicationInfo.Enabled = true;
                tcApplicationInfo.SelectedTab = tcApplicationInfo.TabPages["tpApplicationInfo"];
            }
            else
            {
                MessageBox.Show("Please select a person to proceed.", "Person not selected", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ctrlPersonDetailsWithFilter1.FilterFocus();
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(!this.ValidateChildren())
            {
                //Here we dont continue becuase the form is not valid
                MessageBox.Show("Please correct the validation errors.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //int LicenseClassID = clsLicenseClassB.Find(cbLicenseClass.Text).LicenseClassID;
            /*
                انت كده:
                أخدت الـ ID مباشرة
                من غير Query
                من غير كلاس
                من غير لعب في النصوص
             */
            int LicenseClassID = (int)cbLicenseClass.SelectedValue;
            //int LicenseClassID = cbLicenseClass.SelectedValue != null ? Convert.ToInt32(cbLicenseClass.SelectedValue) : -1;

            int ActiveApplicationID = clsApplicationB.GetActiveApplicationIDForLicenseClass(_SelectedPersonID, clsApplicationB.enApplicationTypes.NewDrivingLicense, LicenseClassID);
            if (ActiveApplicationID != -1)
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active application for the selected class with id = " + ActiveApplicationID, "Active Application Exists", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cbLicenseClass.Focus();
                return;
            }

            //check if user already have issued license of the same driving  class.
            if (clsLicenseB.IsLicensExistByLicenseID(ctrlPersonDetailsWithFilter1.PersonID, LicenseClassID))
            {
                MessageBox.Show("Choose another License Class, the selected Person Already have an active license for the selected class.", "Active License Exists", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                cbLicenseClass.Focus();
                return;
            }



            /*
                أعتقد أنه من الأنسب التحقق من حالة الترخيص، سواء كان فعالاً أم لا، لمنع الشخص من التقدم بطلب للحصول عليه.
               في حال كان الترخيص غير فعال، يجب تجديده وإصداره، أو أيًا كان الأمر، ولكن لا يُسمح له بإصدار ترخيص جديد!
            */
            /*
            if (clsLicenseB.HasLicenseForClass(_currentLocalDrivingLicenseApplication.PersonInfo.PersonID, LicenseClassID))
            {
                if (!clsLicenseB.IsLicenseActive(_currentLocalDrivingLicenseApplication.PersonInfo.PersonID, LicenseClassID))
                {
                    MessageBox.Show(
                        "The person has an expired license. Please renew it instead of applying for a new one.",
                        "Renew License",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(
                        "The person already has an active license for this class.",
                        "Not Allowed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
                return;
            }
            */

            _currentLocalDrivingLicenseApplication.ApplicantPersonID = ctrlPersonDetailsWithFilter1.PersonID;
            


            int _age = DateTime.Now.Year - ctrlPersonDetailsWithFilter1.SelectedPersonInfo.DateOfBirth.Year;
            if (DateTime.Now < ctrlPersonDetailsWithFilter1.SelectedPersonInfo.DateOfBirth.AddYears(_age))
            {
                _age--;
            }

            clsLicenseClassB LC = clsLicenseClassB.Find(LicenseClassID);
            if (LC == null)
            {
                MessageBox.Show("Invalid license class selected.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            int minAllowedAge = LC.MinimumAllowedAge;

            //int minAllowedAge = _currentLocalDrivingLicenseApplication.LicenseClassInfo.MinimumAllowedAge;

            //if (_age < minAllowedAge)
            


            /*
            if (_currentLocalDrivingLicenseApplication.IsApplicantEligibleByAge(ctrlPersonDetailsWithFilter1.SelectedPersonInfo.DateOfBirth, LicenseClassID))
            {
                MessageBox.Show($"The selected person must be at least 21 years old to apply for a driving license.", "Age Requirement Not Met", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                ctrlPersonDetailsWithFilter1.Focus();
                return;
            }
            */


            _currentLocalDrivingLicenseApplication.ApplicationDate = DateTime.Now;

            _currentLocalDrivingLicenseApplication.LicenseClassID = LicenseClassID;
            _currentLocalDrivingLicenseApplication.PaidFees = Convert.ToSingle(lblFees.Text);
            _currentLocalDrivingLicenseApplication.ApplicationStatus = clsApplicationB.enApplicationStatus.New;
            _currentLocalDrivingLicenseApplication.CreatedByUserID = clsAppSession.CurrentUser.UserID;
            _currentLocalDrivingLicenseApplication.ApplicationTypeID = 1;

            // لو المود فقط AddNew نعدل عليها
            if (_Mode == enMode.AddNew)
                _currentLocalDrivingLicenseApplication.LastStatusDate = DateTime.Now;

            if (_currentLocalDrivingLicenseApplication.Save())
            {
                lblDLApplicationID.Text = _currentLocalDrivingLicenseApplication.LocalDrivingLicenseApplicationID.ToString();
                //change form mode to update.
                _Mode = enMode.Update;
                lblTitle.Text = "Update Local Driving License Application";

                MessageBox.Show("Data Seved Successfully", "Save",MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Error! Data is not saved successfully", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ctrlPersonDetailsWithFilter1_OnPersonSelected(int obj)
        {
            _SelectedPersonID = obj;
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}