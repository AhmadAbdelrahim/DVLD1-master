using System;
using System.Data;
using DVLD11_DataAccessLayer;


namespace DVLD11_BusinessLayer
{
    public class clsLicenseB
    {
        public enum enMode { AddNew = 0, Update = 1}
        public enMode Mode = enMode.AddNew;

        public enum enIssueReason { FirsThme = 1, Renew = 2, DamagedReplacement = 3, LostReplacement = 4 }

        public clsDriverB DriverInfo;
        public int LicenseID { get; set; }
        public int ApplicationID { get; set; }
        public int DriverID { get; set; }
        public int LicenseClassID { get; set; }
        public clsLicenseClassB LicenseClassInfo;
        public DateTime IssueDate { get; set; }
        public DateTime ExpirationDate { get; set; }
        public string Notes { get; set; }
        public float PaidFees { get; set; }
        public bool IsActive { get; set; }
        public enIssueReason IssueReason { get; set; }

        public string IssueReasonText
        {
            get 
            { 
                return GetIssueReasonText(this.IssueReason); 
            }
        }
        public clsDetainedLicenseB DetainedInfo { set; get;  }
        public int CreatedByUserID { get; set; }
        public bool IsDetained
        {
            get { return clsDetainedLicenseB.IsLicenseDetained(this.LicenseID); }
        }

        public clsLicenseB()
        {
            this.LicenseID = -1;
            this.ApplicationID = -1;
            this.DriverID = -1;
            this.LicenseClassID = -1;
            this.IssueDate = DateTime.Now;
            this.ExpirationDate = DateTime.Now;
            this.Notes = "";
            this.PaidFees = 0;
            this.IsActive = true;
            this.IssueReason = enIssueReason.FirsThme;
            this.CreatedByUserID = -1;

            Mode = enMode.AddNew;
        }

        private clsLicenseB(int LicenseID, int ApplicationID, int DriverID, int LicenseClassID, DateTime IssueDate, DateTime ExpirationDate, string Notes, float PaidFees, bool IsActive, enIssueReason IssueReason, int CreatedByUserID)
        {
            this.LicenseID = LicenseID;
            this.ApplicationID = ApplicationID;
            this.DriverID = DriverID;
            this.LicenseClassID = LicenseClassID;
            this.IssueDate = IssueDate;
            this.ExpirationDate = ExpirationDate;
            this.Notes = Notes;
            this.PaidFees = PaidFees;
            this.IsActive = IsActive;
            this.IssueReason = IssueReason;
            this.CreatedByUserID = CreatedByUserID;

            this.DriverInfo = clsDriverB.FindByDriverID(this.DriverID);
            this.LicenseClassInfo = clsLicenseClassB.Find(this.LicenseClassID);
            this.DetainedInfo = clsDetainedLicenseB.FindByLicenseID(this.LicenseID);

            Mode = enMode.Update;
        }

        private bool _AddNewLicense()
        {
            this.LicenseID = clsLicenseDA.AddNewLicense(this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);

            return (this.LicenseID != -1);
        }

        private bool _UpdateLicense()
        {
            return clsLicenseDA.UpdateLicense(this.LicenseID, this.ApplicationID, this.DriverID, this.LicenseClassID, this.IssueDate, this.ExpirationDate, this.Notes, this.PaidFees, this.IsActive, (byte)this.IssueReason, this.CreatedByUserID);
        }

        public static clsLicenseB FindLicenseInfoByID(int LicenseID)
        {
            int ApplicationID = -1;
            int DriverID = -1;
            int LicenseClassID = -1;
            DateTime IssueDate = DateTime.Now;
            DateTime ExpirationDate = DateTime.Now;
            string Notes = "";
            float PaidFees = 0;
            bool IsActive = true;            
            int CreatedByUserID = -1;
            byte IssueReason = 1;

            if (clsLicenseDA.GetLicenseInfoByID(LicenseID, ref ApplicationID, ref DriverID, ref LicenseClassID, ref IssueDate, ref ExpirationDate, ref Notes, ref PaidFees, ref IsActive, ref IssueReason, ref CreatedByUserID))
            {
                return new clsLicenseB(LicenseID, ApplicationID, DriverID, LicenseClassID, IssueDate, ExpirationDate, Notes, PaidFees, IsActive, (enIssueReason)IssueReason, CreatedByUserID);
            }
            else
            {
                return null;
            }
        }

        public static DataTable GetAllLicenseses()
        {
            return clsLicenseDA.GetAllLicenses();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:
                    if (_AddNewLicense())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }
                case enMode.Update:
                    return _UpdateLicense();
            }
            return false;
        }

        /*
            أعتقد أنه من الأنسب التحقق من حالة الترخيص، سواء كان فعالاً أم لا، لمنع الشخص من التقدم بطلب للحصول عليه.
            في حال كان الترخيص غير فعال، يجب تجديده وإصداره، أو أيًا كان الأمر، ولكن لا يُسمح له بإصدار ترخيص جديد!
        */

        public static bool IsLicensExistByLicenseID(int personID, int LicenseClassID)
        {
            return (GetActiveLicenseIDByPersonID(personID, LicenseClassID) != -1);
        }

        public static int GetActiveLicenseIDByPersonID(int PersonID, int LicenseClaseID)
        {
            return clsLicenseDA.GetActiveLicenseIDByPersonID(PersonID, LicenseClaseID);
        }

        public static DataTable GetDriverLinceses(int DriverID)
        {
            return clsLicenseDA.GetDriverLinceses(DriverID);
        }

        public Boolean IsLicenseExpired()
        {
            return (this.ExpirationDate < DateTime.Now);
        }

        public bool DeactivateCurrentLicense()
        {
            return (clsLicenseDA.DeactivateLicense(this.LicenseID));
        }

        public static string GetIssueReasonText(enIssueReason issueReason)
        {
            switch (issueReason)
            {
                case enIssueReason.FirsThme:
                    return "First Time";
                case enIssueReason.Renew:
                    return "Renew";
                case enIssueReason.DamagedReplacement:
                    return "Replacement for Damaged";
                case enIssueReason.LostReplacement:
                    return "Replacement for Lost";
                default:
                    return "First Time";
            }
        }

        public int Detain(float FineFees, int CreatedByUserID)
        {
            clsDetainedLicenseB detainedLicense = new clsDetainedLicenseB();
            detainedLicense.LicenseID = this.LicenseID;
            detainedLicense.DetainDate = DateTime.Now;
            detainedLicense.FineFees = Convert.ToSingle(FineFees);
            detainedLicense.CreatedByUserID = CreatedByUserID;

            if(!detainedLicense.Save())
            {
                return -1;
            }
            return detainedLicense.DetainID;
        }

        public bool ReleaseDetainedLicense(int ReleasedByUserID, ref int ApplicationID)
        {
            //First Create Applicaiton 
            clsApplicationB application = new clsApplicationB();

            application.ApplicantPersonID = this.DriverInfo.PersonID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationTypeID = (int)clsApplicationB.enApplicationTypes.ReleaseDetainedDrivingLicsense;
            application.ApplicationStatus = clsApplicationB.enApplicationStatus.Completed;
            application.LastStatusDate = DateTime.Now;
            application.PaidFees = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.ReleaseDetainedDrivingLicsense).ApplicationTypeFees;
            application.CreatedByUserID = ReleasedByUserID;

            if (!application.Save())
            {
                ApplicationID = -1;
                return false;
            }

            ApplicationID = application.ApplicationID;

            return this.DetainedInfo.RelasedDetainedLicense(ReleasedByUserID, application.ApplicationID);
        }

        public clsLicenseB RenewLicense(string Notes, int CreatedByUserID)
        {
            clsApplicationB application = new clsApplicationB();
            application.ApplicantPersonID = this.DriverInfo.PersonID;
            application.ApplicationDate = DateTime.Now;
            application.ApplicationTypeID = (int)clsApplicationB.enApplicationTypes.ReleaseDetainedDrivingLicsense;
            application.ApplicationStatus = clsApplicationB.enApplicationStatus.Completed;
            application.LastStatusDate = DateTime.Now;
            application.PaidFees = clsApplicationTypeB.FindApplicationType((int)clsApplicationB.enApplicationTypes.ReleaseDetainedDrivingLicsense).ApplicationTypeFees;
            application.CreatedByUserID = CreatedByUserID;

            if (!application.Save())
            {
                return null;
            }

            clsLicenseB newLicense = new clsLicenseB();

            newLicense.ApplicationID = application.ApplicationID;
            newLicense.DriverID = this.DriverID;
            newLicense.LicenseClassID = this.LicenseClassID;
            newLicense.IssueDate = DateTime.Now;

            int DefaultValidityPeriod = this.LicenseClassInfo.DefaultValidityLength;

            newLicense.ExpirationDate = this.ExpirationDate.AddYears(DefaultValidityPeriod);
            newLicense.Notes = Notes;
            newLicense.PaidFees = this.LicenseClassInfo.ClassFees;
            newLicense.IsActive = true;
            newLicense.IssueReason = clsLicenseB.enIssueReason.Renew;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
            {
                return null;
            }

            //we need to deactivate the old License.
            DeactivateCurrentLicense();

            return newLicense;          
        }

        public clsLicenseB ReplaceLicense(enIssueReason issueReason, int CreatedByUserID)
        {
            clsApplicationB application = new clsApplicationB();
            application.ApplicantPersonID = this.DriverInfo.PersonID;
            application.ApplicationDate = DateTime.Now;

            application.ApplicationTypeID = (issueReason == enIssueReason.DamagedReplacement) ? (int)clsApplicationB.enApplicationTypes.ReplaceLostDrivingLicense: (int)clsApplicationB.enApplicationTypes.ReplaceLostDrivingLicense;
            
            application.ApplicationStatus = clsApplicationB.enApplicationStatus.Completed;
            application.LastStatusDate = DateTime.Now;
            application.PaidFees = clsApplicationTypeB.FindApplicationType((int)application.ApplicationTypeID).ApplicationTypeFees;
            application.CreatedByUserID = CreatedByUserID;
            if (!application.Save())
            {
                return null;
            }
            clsLicenseB newLicense = new clsLicenseB();
            newLicense.ApplicationID = application.ApplicationID;
            newLicense.DriverID = this.DriverID;
            newLicense.LicenseClassID = this.LicenseClassID;
            newLicense.IssueDate = DateTime.Now;
            newLicense.ExpirationDate = this.ExpirationDate;
            newLicense.Notes = this.Notes;
            newLicense.PaidFees = 0; // no fees for the license because it's a replacement
            newLicense.IsActive = true;
            newLicense.IssueReason = issueReason;
            newLicense.CreatedByUserID = CreatedByUserID;

            if (!newLicense.Save())
            {
                return null;
            }
            //we need to deactivate the old License.
            DeactivateCurrentLicense();
            return newLicense;
        }
    }
}