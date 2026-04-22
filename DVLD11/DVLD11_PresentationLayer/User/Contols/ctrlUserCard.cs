using DVLD11_BusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.User
{
    public partial class ctrlUserCard : UserControl
    {
        private const string _placeHolderInfo = "[N/A]";

        private clsUsersB _currentUser;

        private int _UserID = -1;
        public int UserID
        {
            get { return _UserID; }
        }

        public ctrlUserCard()
        {
            InitializeComponent();
        }

        public void LoadUserInfo(int UserID)
        {
            _UserID = UserID;

            _currentUser = clsUsersB.FindByUserID(_UserID);

            if (_currentUser == null)
            {
                _ResetUserInfo();
                MessageBox.Show("No User With UserID = " + _UserID.ToString(), "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            _FillUserInfo();
        }

        private void _FillUserInfo()
        {
            ctrPersonCard1.LoadPersonInfo(_currentUser.PersonID);
            lblUserID.Text = _currentUser.UserID.ToString();
            lblUsername.Text = _currentUser.Username;
            lblIsActive.Text = _currentUser.IsActive? "Yes" : "No";
        }

        private void _ResetUserInfo()
        {
            ctrPersonCard1.RestPersonInfo();
            lblUserID.Text = _placeHolderInfo;
            lblUsername.Text = _placeHolderInfo;
            lblIsActive.Text = _placeHolderInfo;
        }
    }
}