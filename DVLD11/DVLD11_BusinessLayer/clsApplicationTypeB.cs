using System;
using System.Collections.Generic;
using System.Data;
using DVLD11_DataAccessLayer;

namespace DVLD11_BusinessLayer
{
    public class clsApplicationTypeB
    {
        public enum enMode { AddNew = 0, Update = 1}
        public enMode Mode = enMode.AddNew;

        public int ApplicationTypeID { get; set; }
        public string ApplicationTypeTitle { get; set; }
        public float ApplicationTypeFees { get; set; }

        public clsApplicationTypeB()
        {
            ApplicationTypeID = -1;
            ApplicationTypeTitle = "";
            ApplicationTypeFees = 0;

            Mode = enMode.AddNew;
        }

        private clsApplicationTypeB(int ID, string Title, float Fees)
        {
            this.ApplicationTypeID = ID;
            this.ApplicationTypeTitle = Title;
            this.ApplicationTypeFees = Fees;

            Mode = enMode.Update;
        }

        private bool _AddNewApplicationType()
        {
            this.ApplicationTypeID = clsApplicationTypeDA.AddNewApplicationType(this.ApplicationTypeTitle, this.ApplicationTypeFees);

            return (this.ApplicationTypeID != -1);
        }

        private bool _UpdateApplicationType()
        {
            return clsApplicationTypeDA.UpdateApplicationType(this.ApplicationTypeID, this.ApplicationTypeTitle, this.ApplicationTypeFees);
        }

        public static clsApplicationTypeB FindApplicationType(int ID)
        {
            string Title = ""; float Fees = 0;

            if (clsApplicationTypeDA.GetApplicationTypeInfoByID(ID, ref Title, ref Fees))
                return new clsApplicationTypeB(ID, Title, Fees);
            else
                return null;
        }

        public static DataTable GetAllApplicationTypes()
        {
            return clsApplicationTypeDA.GetAllApplicationTypes();
        }

        public bool Save()
        {
            switch (Mode)
            {
                case enMode.AddNew:

                    if (_AddNewApplicationType())
                    {
                        Mode = enMode.Update;
                        return true;
                    }
                    else
                    {
                        return false;
                    }

                case enMode.Update:
                    return _UpdateApplicationType();
            }
            return false;
        }
    }
}