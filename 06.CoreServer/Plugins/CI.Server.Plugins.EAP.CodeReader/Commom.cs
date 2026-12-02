namespace CI.Server.Plugins.EAP.CodeReader
{
    public class Commom
    {
        public static DateTime GetWorkDate(DateTime date)
        {
            DateTime workDate = date;
            if (date.Hour < 8)
            {
                workDate = date.AddDays(-1);
            }
            return new DateTime(workDate.Year, workDate.Month, workDate.Day);
        }

        public static string GetShiftNo(DateTime date)
        {
            string shiftNo = "A";
            if (date.Hour < 8 || date.Hour >= 20)
            {
                shiftNo = "B";
            }
            return shiftNo;
        }
    }
}
