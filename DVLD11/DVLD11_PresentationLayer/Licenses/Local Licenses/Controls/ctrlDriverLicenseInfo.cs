using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Properties;
using System.IO;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using DVLD11_PresentationLayer.Global_Classes;

namespace DVLD11_PresentationLayer.Licenses.Local_Licenses.Controls
{
    public partial class ctrlDriverLicenseInfo : UserControl
    {
        private int _LicenseID;
        public int LicenseID
        {
            get { return _LicenseID; }
        }

        private clsLicenseB _License;
        public clsLicenseB SelectedLicenseInfo
        {
            get { return _License; }
        }

        public ctrlDriverLicenseInfo()
        {
            InitializeComponent();
        }

        private void _LoadPersonImage()
        {
            if (_License.DriverInfo.PersonInfo.Gender == 0)
                pbPersonImage.Image = Resources.UnknownMan72;
            else
                pbPersonImage.Image = Resources.UnknownFemale72;

            string imgPath = _License.DriverInfo.PersonInfo.ImagePath;

            if (imgPath != "")
            {
                if (File.Exists(imgPath))
                {
                    pbPersonImage.Load(imgPath);
                }
                else
                {
                    MessageBox.Show("Image file not found: " + imgPath, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
   
        public void LoadLicenseInfo(int LicenseID)
        {
            _LicenseID = LicenseID;
            _License = clsLicenseB.FindLicenseInfoByID(_LicenseID);
            if (_License == null)
            {
                MessageBox.Show("No License information for License ID: " + _LicenseID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                _LicenseID = -1;
                return;
            }

            lblClass.Text = _License.LicenseClassInfo.ClassName;
            lblFullname.Text = _License.DriverInfo.PersonInfo.FullName;
            lblLicenseID.Text = _License.LicenseID.ToString();
            lblNationalNo.Text = _License.DriverInfo.PersonInfo.NationalNo;
            lblGender.Text = _License.DriverInfo.PersonInfo.Gender == 0? "Male": "Female";
            lblIssueDate.Text = clsFormat.DateToShortWithoutClock(_License.IssueDate);
            lblIssueReason.Text = _License.IssueReasonText;
            lblNotes.Text = _License.Notes == ""? "No Notes" : "_License.Notes";
            lblIsActive.Text = _License.IsActive ? "Yes" : "No";
            lblDateOfBirth.Text = clsFormat.DateToShortWithoutClock(_License.DriverInfo.PersonInfo.DateOfBirth);
            lblDriveID.Text = _License.DriverID.ToString();
            lblExpirationDate.Text = clsFormat.DateToShortWithoutClock(_License.ExpirationDate);
            lblIsDetained.Text = _License.IsDetained? "Yes" : "No";
            _LoadPersonImage();
        }
    }
}
