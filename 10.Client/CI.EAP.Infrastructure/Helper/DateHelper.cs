using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace CI.EAP.Infrastructure
{
    public class DateHelper
    {
        public static DateTime ConvertyyyyMMddHHmmss(string yyyyMMddHHmmss)
        {
            return DateTime.ParseExact(yyyyMMddHHmmss, "yyyyMMddHHmmss", System.Globalization.CultureInfo.CurrentCulture);
        }

        public static DateTime ConvertDateByFormat(string dateStr,string format)
        {
            return DateTime.ParseExact(dateStr, format, System.Globalization.CultureInfo.CurrentCulture);
        }

        public static int GetSecondsBetweenDate(DateTime minDate, DateTime maxDate)
        {
            // 去毫秒
            minDate = minDate.AddMilliseconds(minDate.Millisecond * (-1));
            maxDate = maxDate.AddMilliseconds(maxDate.Millisecond * (-1));

            int seconds = 0;
            TimeSpan tp = maxDate - minDate;
            seconds = tp.Days * 24 * 60 * 60 + tp.Hours * 60 * 60 + tp.Minutes * 60 + tp.Seconds;
            return seconds;
        }
    }
}
