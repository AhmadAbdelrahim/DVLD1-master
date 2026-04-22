using DVLD11_BusinessLayer;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD11_PresentationLayer.Global_Classes
{
    internal static class clsAppSession
    {
        public static clsUsersB CurrentUser;
        public static bool IsLoggedIn => CurrentUser != null;

        public static void Logout()
        {
            CurrentUser = null;
        }
    }
}
