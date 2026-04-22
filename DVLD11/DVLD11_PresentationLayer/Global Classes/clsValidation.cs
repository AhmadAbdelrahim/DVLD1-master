using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    public class clsValidation
    {
        public static bool IsValidEmail(string email)
        {
            string pattern = @"^[a-zA-Z0-9._%+-]+@[a-zA-Z0-9.-]+\.[a-zA-Z]{3,}$";
            return Regex.IsMatch(email, pattern);
        }

        public static bool IsValidPhone(string phone)
        {
            string pattern = @"^(010|011|012|015)\d{8}$";
            return Regex.IsMatch(phone, pattern);

            /*
            if (!string.IsNullOrWhiteSpace(phone)
                && phone.Length == 11
                && phone.All(char.IsDigit)
                && (phone.StartsWith("010")
                   || phone.StartsWith("011")
                   || phone.StartsWith("012")
                   || phone.StartsWith("015")))
                return true;
            else
                return false;
            */
        }

        public static bool IsNationalNo(string nationalNo)
        {
            string pattern = @"^\d{14}$";
            return Regex.IsMatch(nationalNo, pattern);

            /*
            if (!string.IsNullOrWhiteSpace(nationalNo)
                && !string.IsNullOrEmpty(nationalNo)
                && nationalNo.Length == 14
                && nationalNo.All(char.IsDigit))
                return true;
            else
                return false;
            */
        }

        public static bool ValidateInteger(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return false;
            return int.TryParse(number, out _);
        }

        public static bool ValidateFloat(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return false;
            return float.TryParse(number, out _);
        }

        public static bool IsNumber(string number)
        {
            if (string.IsNullOrWhiteSpace(number))
                return false;
            return number.All(char.IsDigit);
        }

        public static bool DateIsInFuture(DateTime value)
        {
            if (value <= DateTime.Now)
            {
                MessageBox.Show("لا يمكن اختيار وقت في الماضي");
                return false;

            }
            return true;
        }

        public static bool TimeIsWithinWorkingHours(DateTime value, int fromHour, int toHour)
        {
            if (value.Hour >= fromHour && value.Hour <= toHour)
            {
                MessageBox.Show("المواعيد من 8 صباحًا إلى 5 مساءً فقط");
                return false;
            }

            return true;
        }
    }
}