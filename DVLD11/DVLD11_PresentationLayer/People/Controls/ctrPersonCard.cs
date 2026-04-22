using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Properties;
namespace DVLD11_PresentationLayer
{
    public partial class ctrPersonCard : UserControl
    {       
        private const string _placeHolderInfo = "[N/A]";

        enum enGender { Male = 0, Female = 1 };

        private int _PersonID = -1;

        private clsPeopleB _Person;

        public int PersonID 
        { 
            get { return _PersonID; }
        }
        public clsPeopleB SelectedPersonInfo 
        { 
            get { return _Person; }
        }

        public ctrPersonCard()
        {
            InitializeComponent();
        }

        public void LoadPersonInfo(int PersonID)
        {
            _Person = clsPeopleB.Find(PersonID);

            if (_Person == null)
            {
                RestPersonInfo();
                MessageBox.Show("No Person with PersonID = " + PersonID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

        public void LoadPersonInfo(string NationalNo)
        {
            _Person = clsPeopleB.Find(NationalNo);
            if (_Person == null)
            {
                RestPersonInfo();
                MessageBox.Show("No Person with National No. = " + NationalNo.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillPersonInfo();
        }

        private void _LoadPersonImage()
        {
            if (_Person.Gender == (short)enGender.Male)
                pictureBox1.Image = Resources.UnknownMan72;
            else
                pictureBox1.Image = Resources.UnknownFemale72;

            string ImagePath = _Person.ImagePath;

            if (ImagePath != "")
            {
                if (File.Exists(ImagePath))
                    pictureBox1.ImageLocation = ImagePath;
                else
                    MessageBox.Show("This image not found", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void _FillPersonInfo()
        {
            llEditPersonInfo.Enabled = true;
            _PersonID = _Person.PersonID;
            lblPersonID.Text = _Person.PersonID.ToString();
            lblName.Text = _Person.FullName;
            lblNationalNo.Text = _Person.NationalNo;
            //lblGender.Text = _Person.Gender == 0 ? "Male" : "Female";
            lblGender.Text = _Person.Gender == (short)enGender.Male ? "Male" : "Female";
            if (_Person.Gender == 0)
                pbGender.Image = Resources.Man_48;
            else
                pbGender.Image = Resources.Woman_48;
            lblEmail.Text = _Person.Email;
            lblAddress.Text = _Person.Address;
            lblDateOfBirth.Text = _Person.DateOfBirth.ToShortDateString();
            lblPhone.Text = _Person.Phone;
            lblCountry.Text = clsCountriesB.Find(_Person.Nationality).CountryName;
            _LoadPersonImage();
        }

        public void RestPersonInfo()
        {
            _PersonID = -1;
            lblPersonID.Text = _placeHolderInfo;
            lblName.Text = _placeHolderInfo;
            lblNationalNo.Text = _placeHolderInfo;
            lblGender.Text = _placeHolderInfo;            
            pbGender.Image = Resources.Male;
            lblEmail.Text = _placeHolderInfo;
            lblAddress.Text = _placeHolderInfo;
            lblDateOfBirth.Text = _placeHolderInfo;
            lblPhone.Text = _placeHolderInfo;
            lblCountry.Text = _placeHolderInfo;
            pictureBox1.Image = Resources.UnknownMan72;
        }

        private void llEditPersonInfo_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            frmAddEditInfoPerson frm = new frmAddEditInfoPerson(_PersonID);
            frm.DataBack += DataBackEvent;
            frm.ShowDialog();

            //Refresh
            //LoadPersonInfo(_PersonID);
        }

        private void DataBackEvent(object sender, int PersonID)
        {
            // Handle the data received
            LoadPersonInfo(PersonID);
        }
    }
}