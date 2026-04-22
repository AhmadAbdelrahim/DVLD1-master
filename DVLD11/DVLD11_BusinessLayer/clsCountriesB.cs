using System.Data;
using DVLD11_DataAccessLayer;

namespace DVLD11_BusinessLayer
{
    public class clsCountriesB
    {
        public enum enMode { AddNew = 1, UpdateNew = 2 }
        public enMode mode = enMode.AddNew;

        public int CountryID { get; set; }
        public string CountryName { get; set; }

        public clsCountriesB()
        {
            this.CountryID = -1;
            this.CountryName = "";
            mode = enMode.AddNew;
        }

        private clsCountriesB(int countryID, string countryName)
        {
            this.CountryID = countryID;
            this.CountryName = countryName;
            mode = enMode.UpdateNew;
        }

        public static clsCountriesB Find(int countryID)
        {
            string CountryName = "";

            if (clsCountriesDA.GetCountryInfoByID(countryID, ref CountryName))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsCountriesB(countryID, CountryName);
            }
            else
            {
                return null;
            }
        }

        public static clsCountriesB Find(string CountryName)
        {
            int CountryID = -1;

            if (clsCountriesDA.GetCountryInfoByName(CountryName, ref CountryID))
            {
                // with parameters إذا بيلاقيه بيرجع الكونستراكتر الكامل 
                return new clsCountriesB(CountryID, CountryName);
            }
            else
            {
                return null;
            }
        }

        private bool _AddNewCountry()
        {
            //call DataAccess Layer 
            this.CountryID = clsCountriesDA.AddNewCountry(this.CountryName);

            return (this.CountryID != -1);
        }

        private bool _UpdateCountry()
        {
            //call DataAccess Layer
            return clsCountriesDA.UpdateCountry(this.CountryID, this.CountryName);
        }

        public bool Save()
        {
            switch (mode)
            {
                case enMode.AddNew:
                    {
                        if (_AddNewCountry())
                        {
                            mode = enMode.UpdateNew;
                            return true;
                        }
                        else
                        {
                            return false;
                        }
                    }
                case enMode.UpdateNew:
                    return _UpdateCountry();
            }
            return false;
        }

        // أيضاً نستخدم للحذف دالة استاتيك على مستوى الكلاس وليس من خلال الاوبجكت
        // حيث من خلال الاوبجكت يتم حذف الأوبجكت ولكن تظل المعلومات في الميموري
        public static bool DeleteCountry(int ID)
        {
            return clsCountriesDA.DeleteCountry(ID);
        }

        public static DataTable GetAllCountries()
        {
            return clsCountriesDA.GetAllCountries();
        }

        public static bool IsCountryExist(int ID)
        {
            return clsCountriesDA.IsCountryExist(ID);
        }

        public static bool IsCountryExist(string CountryName)
        {
            return clsCountriesDA.IsCountryExist(CountryName);
        }
    } 
}
