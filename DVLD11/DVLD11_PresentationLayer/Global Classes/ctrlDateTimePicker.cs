using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace DVLD11_PresentationLayer.Global_Classes
{
    public partial class ctrlDateTimePicker : UserControl
    {
        public ctrlDateTimePicker()
        {
            InitializeComponent();
        }

        public DateTime SelectedDateTime
        {
            get
            {
                int hour = (int)nudHour.Value;
                int minute = (int)nudMinute.Value;

                if (cmbAmPm.Text == "PM" && hour < 12)
                    hour += 12;

                if (cmbAmPm.Text == "AM" && hour == 12)
                    hour = 0;

                return dtpDate.Value.Date
                    .AddHours(hour)
                    .AddMinutes(minute);
            }
            set
            {
                dtpDate.Value = value.Date;

                int hour = value.Hour;

                if (hour >= 12)
                {
                    cmbAmPm.Text = "PM";
                    if (hour > 12) hour -= 12;
                }
                else
                {
                    cmbAmPm.Text = "AM";
                    if (hour == 0) hour = 12;
                }

                nudHour.Value = hour;
                nudMinute.Value = value.Minute;               
            }
        }
    }
}