using CI.Server.Plugins.BY.Maintenance.Models;
using System.Data;

namespace CI.Server.Plugins.BY.Maintenance.Bll
{
    public class ExportData
    {
        public ExportData()
        {

        }

        public void ExportDataToExcel(DataTable dt, ReportBaseInfo reportInfo, string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\设备保养点检表.xlsx";
            string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xlsx";

            // 创建模版文件
            bool success = ExcelHelper.ExportDataToExcel(reportInfo, dt, templatePath, savePath, shiftNo);
        }

        public Stream ExportDataToStream(DataTable dt, ReportBaseInfo reportInfo, string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\设备保养表.xlsx";
            //string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xls";

            // 创建模版文件
            return ExcelHelper.ExportDataToStream(reportInfo, dt, templatePath, "", shiftNo);
        }

        /// <summary>
        /// 导出数据(钻机)
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="reportInfo"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        public Stream ExportDataToStreamForZuanji(DataTable dt, ReportBaseInfo reportInfo, string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\钻机设备保养表.xlsx";
            //string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xls";

            // 创建模版文件
            return ExcelHelper.ExportDataToStreamForZuanji(reportInfo, dt, templatePath, "", shiftNo);
        }


        /// <summary>
        /// 导出数据(锣机)
        /// </summary>
        /// <param name="dt"></param>
        /// <param name="reportInfo"></param>
        /// <param name="shiftNo"></param>
        /// <returns></returns>
        public Stream ExportDataToStreamForLuoji(DataTable dt, ReportBaseInfo reportInfo, string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\锣机设备保养表.xlsx";
            //string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xls";

            // 创建模版文件
            return ExcelHelper.ExportDataToStreamForLuoji(reportInfo, dt, templatePath, "", shiftNo);
        }

    }
}
