using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;



namespace AVIPictrueUploadConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("点检报表导出任务、钻锣稼动率信息定时任务、设备点检定时提醒任务、设备点检模板定时审核任务程序运行中，请勿关闭");
            DriverService service = new DriverService();
            service.Init();
            Console.ReadLine();
        }


        static void test()
        {
			int year = 2025; // 指定年份
			int weekOfYear = 15; // 指定周数，例如第一周
			//Calendar isoCalendar = new GregorianCalendar(GregorianCalendarTypes.i);

			CultureInfo cultureInfo = CultureInfo.CurrentCulture;

			// 获取该周的第一天
			//DateTime firstDayOfWeek = isoCalendar.AddDays(isoCalendar.AddWeeks(new DateTime(year, 1, 1), weekOfYear - 1), 0);

			DateTime firstDayOfWeek = GetFirstEndDayOfWeek(year, weekOfYear,cultureInfo);
			Console.WriteLine("Year: " + year + ", Week: " + weekOfYear + " -> First Day of the Week: " + firstDayOfWeek.ToString("yyyy-MM-dd"));
		}

		public static DateTime GetFirstEndDayOfWeek(int year, int weekNumber, System.Globalization.CultureInfo culture)
		{
			System.Globalization.Calendar calendar = CultureInfo.CurrentCulture.Calendar;
			DateTime firstOfYear = new DateTime(year, 1, 1, calendar);
			DateTime targetDay = calendar.AddWeeks(firstOfYear, weekNumber - 1);
			DayOfWeek firstDayOfWeek = culture.DateTimeFormat.FirstDayOfWeek;

			while (targetDay.DayOfWeek != firstDayOfWeek)
			{
				targetDay = targetDay.AddDays(-1);
			}

			return targetDay.AddDays(4);

			//return Tuple.Create<DateTime, DateTime>(targetDay, targetDay.AddDays(6));
		}
	}
}
