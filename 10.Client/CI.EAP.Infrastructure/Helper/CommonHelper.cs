using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace CI.EAP.Infrastructure
{
    public class CommonHelper
    {
        /// <summary>
        /// 复制到粘贴板
        /// </summary>
        /// <param name="content"></param>
        public static void CopyToClipboard(string content)
        {
            if (content != "")
                Clipboard.SetDataObject(content);
        }

        /// <summary>
        /// 粘贴
        /// </summary>
        /// <returns></returns>
        public static string PasterFromClipboard()
        {
            // Declares an IDataObject to hold the data returned from the clipboard.
            // Retrieves the data from the clipboard.
            IDataObject iData = Clipboard.GetDataObject();
            string content = "";
            if (iData.GetDataPresent(DataFormats.Text))
            {
                // Yes it is, so display it in a text box.
                content = (String)iData.GetData(DataFormats.Text);
            }

            return content;
        }

        public static string GetGUID()
        {
            return Guid.NewGuid().ToString().Replace("-", "");
        }

        public static string GetDuty(DateTime measureDate)
        {
            DateTime compareDate = DateTime.Parse($"{measureDate.ToString("yyyy-MM-dd")} {measureDate.ToString("HH:mm")}");
            if (measureDate.Hour >= 8 && measureDate.Hour < 20)
            {
                return "A";
            }

            return "B";
        }

    }
}
