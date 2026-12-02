using System.Globalization;

namespace CI.Server.Plugins.PCB.Package.JYDZ.Bll
{
	public class CustomFunction
	{
		/// <summary>
		/// 格式9位时分秒毫秒
		/// </summary>
		/// <param name="printTime"></param>
		/// <returns></returns>
		public static string FMT_NINE_CDATETIME(DateTime printTime)
		{
			return printTime.ToString("HHmmssfff");
		}

		/// <summary>
		/// 格式化10位
		/// </summary>
		/// <param name="qty"></param>
		/// <returns></returns>
		public static string FMT_TEN_CQTY(int qty)
		{ 
			return qty.ToString().PadLeft(10,'0');	
		}

		public static string CUST_FUNC_HAIKANG_LN(VM_PACKAGE pkgInfo)
		{
			if (string.IsNullOrEmpty(pkgInfo.CCYCLE)) return "";
			if (pkgInfo.CCYCLE.Length != 4) return "";
			int year = int.Parse(pkgInfo.CCYCLE.Substring(0, 2))+2000;
			int week = int.Parse(pkgInfo.CCYCLE.Substring(2, 2));

			DateTime firstDate = GetFirstOfWeek(year, week);


			return $"0Z{firstDate.AddDays(4).ToString("yyMMdd")}Y1";
		}


		public static DateTime GetFirstOfWeek(int year, int weekNumber)
		{
			System.Globalization.Calendar calendar = CultureInfo.CurrentCulture.Calendar;
			DateTime firstOfYear = new DateTime(year, 1, 1, calendar);
			DateTime targetDay = calendar.AddWeeks(firstOfYear, weekNumber - 1);
			DayOfWeek firstDayOfWeek = CultureInfo.CurrentCulture.DateTimeFormat.FirstDayOfWeek;

			while (targetDay.DayOfWeek != firstDayOfWeek)
			{
				targetDay = targetDay.AddDays(-1);
			}

			return targetDay;

		}
	}
}
