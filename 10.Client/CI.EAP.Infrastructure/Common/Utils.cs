using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CI.EAP.Infrastructure
{
    public class Utils
    {
        public static void SetSystemTime(DateTime newDateTime)
        {
            TimeSpan tp = DateTime.Now - newDateTime;
            double seconds = Math.Abs(tp.TotalSeconds);

            if (seconds > 30)
            {
                try
                {
                    WindowsApiHelper.SetSystemTime(newDateTime);
                }
                catch (Exception ex)
                {
                    throw ex;
                }
            }
        }
    }
}
