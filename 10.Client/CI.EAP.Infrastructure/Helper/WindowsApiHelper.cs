using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace CI.EAP.Infrastructure
{
   public class WindowsApiHelper
    {
        [DllImport("Kernel32.dll")]
        private static extern Boolean SetSystemTime([In, Out] SystemTime st);

        /// <summary>
        /// 设置系统时间
        /// </summary>
        /// <param name="newDateTime">新时间</param>
        /// <returns></returns>
        public static bool SetSystemTime(DateTime newDateTime)
        {
            SystemTime st = new SystemTime();
            st.year = Convert.ToUInt16(newDateTime.Year);
            st.month = Convert.ToUInt16(newDateTime.Month);
            st.day = Convert.ToUInt16(newDateTime.Day);
            st.dayofweek = Convert.ToUInt16(newDateTime.DayOfWeek);
            st.hour = Convert.ToUInt16(newDateTime.Hour - TimeZone.CurrentTimeZone.GetUtcOffset(new DateTime(2001, 09, 01)).Hours);
            st.minute = Convert.ToUInt16(newDateTime.Minute);
            st.second = Convert.ToUInt16(newDateTime.Second);
            st.milliseconds = Convert.ToUInt16(newDateTime.Millisecond);
            return SetSystemTime(st);
        }
    }

    /// <summary>
    ///系统时间类
    /// </summary>   
    [StructLayout(LayoutKind.Sequential)]
    public class SystemTime
    {
        public ushort year;
        public ushort month;
        public ushort dayofweek;
        public ushort day;
        public ushort hour;
        public ushort minute;
        public ushort second;
        public ushort milliseconds;
    }

}
