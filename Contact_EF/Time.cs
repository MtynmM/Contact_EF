using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Globalization;

namespace Contact_EF
{
    public static class Time
    {
        public static string Date(this DateTime value)
        { 
            PersianCalendar pc= new PersianCalendar();
            return " Date Is: " + pc.GetYear(value) + "/" + pc.GetMonth(value).ToString("00") + "/" + pc.GetDayOfMonth(value).ToString("00");
        }
        public static string Timer(this DateTime value)
        { 
        PersianCalendar pc=new PersianCalendar();
            return " Time Is: " + pc.GetHour(value).ToString("00") + ":" + pc.GetMinute(value).ToString("00") +":"+ pc.GetSecond(value).ToString("00");
        }
    }
}
