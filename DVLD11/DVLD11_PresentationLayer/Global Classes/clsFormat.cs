using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DVLD11_PresentationLayer.Global_Classes
{
    public class clsFormat
    {      
        public static string DateToShortWithoutClock(DateTime dt1)
        {
            return dt1.ToString("dd/MM/yyyy");
        }
        public static string DateToShortWithClock(DateTime dt1)
        {
            return dt1.ToString("dd/MM/yyyy hh:mm");
        }
    }
}
