using DVLD11_DataAccessLayer;
using ReaLTaiizor.Enum.Crown;
using System;
using System.Data;
using System.Security.Cryptography;

namespace DVLD11_BusinessLayer
{   
    public class clsUsersB
    {
        public enum enMode { AddNew = 1, Update = 2 }
        public enMode mode = enMode.AddNew;

        public clsPeopleB PersonInfo;
        
        public int UserID { get; set; }
        public int PersonID { get; set; }
        public string Username { get; set; }
        public string PasswordHash { get; set; }
        public bool IsActive { get; set; }   

        public clsUsersB()
        {            
            this.UserID = -1;
            this.PersonID = -1;
            this.Username = "";
            this.PasswordHash = "";
            this.IsActive = true;

            mode = enMode.AddNew;
        }

        private clsUsersB(int UserID, int personID, string Username, string PasswordHash, bool IsActive)
        {
            this.UserID = UserID;
            this.PersonID = personID;
            this.PersonInfo = clsPeopleB.Find(PersonID);
            this.Username = Username;
            this.PasswordHash= PasswordHash;
            this.IsActive = IsActive;

            mode = enMode.Update;
        }

        public static clsUsersB FindByUserID(int UserID)
        {
            int PersonID = -1; string Username = ""; string PasswordHash = ""; bool IsActive = false;

            bool IsFound = clsUsersDA.GetUserInfoByUserID(UserID, ref PersonID, ref Username, ref PasswordHash, ref IsActive);

            if (IsFound)
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsUsersB(UserID, PersonID, Username, PasswordHash, IsActive);
            else
                return null;
        }

        public static clsUsersB FindByPersonID(int PersonID)
        {
            int UserID = -1; string Username = ""; string PasswordHash = "";  bool IsActive = false;

            bool IsFound = clsUsersDA.GetUserInfoByPersonID(ref UserID, PersonID, ref Username, ref PasswordHash, ref IsActive);

            if (IsFound)            
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsUsersB(UserID, PersonID, Username, PasswordHash, IsActive);            
            else            
                return null;
        }

        public static clsUsersB FindByUsernameAndPassword(string Username, string Password)
        {
            int UserID = -1; int PersonID = -1; string PasswordHash = "";  bool IsActive = false;

            if (clsUsersDA.GetUserInfoByUsernameAndPassword(ref UserID, ref PersonID, Username, ref PasswordHash, ref IsActive))
            {
                // لو لقينا المستخدم، نتحقق من كلمة السر باستخدام الهاش
                if (clsPasswordHasher.VerifyPassword(Password, PasswordHash))
                {
                    return new clsUsersB(UserID, PersonID, Username, PasswordHash, IsActive);
                }
            }
            return null;            
        }

        private bool _AddNewUser()
        {
            //call DataAccessLayer 
            this.UserID = clsUsersDA.AddNewUser(this.PersonID, this.Username, this.PasswordHash, this.IsActive);

            return (this.UserID != -1);
        }

        private bool _UpdateUserData()
        {
            //call DataAccessLayer
            return clsUsersDA.UpdateUserData(this.UserID, this.PersonID, this.Username, this.PasswordHash, this.IsActive);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewUser())
                        {
                            mode = enMode.Update;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.Update:
                    return _UpdateUserData();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteUser(int UserID)
        {
            return clsUsersDA.DeleteUser(UserID);
        }

        public static DataTable GetAllUsers()
        {
            return clsUsersDA.GetAllUsers();
        }

        public static bool IsUserExist(int UserID)
        {
            return clsUsersDA.IsUserExist(UserID);
        }

        public static bool IsUserExist(string Username)
        {
            return clsUsersDA.IsUserExist(Username);
        }

        public static bool IsUserExistForPersonID(int PersonID)
        {
            return clsUsersDA.IsUserExistForPersonID(PersonID);
        }

        public bool IsEmpty()
        {
            return string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(PasswordHash);
        }
    }
}