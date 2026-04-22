using DVLD1;
using DVLD11_BusinessLayer;
using DVLD11_PresentationLayer.Appliction;
using DVLD11_PresentationLayer.People;
using DVLD11_PresentationLayer.Z_Tests;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            Application.Run(new frmLoginScreen());
            //Application.Run(new frmManageApplictionTypes());
        }
    }
}