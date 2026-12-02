using System.Data;

namespace CI.Server.Plugins.TPM.PointInspection
{
    public class ExportData
    {
        public ExportData() { 
        
        }

        public void ExportDataToExcel(DataTable dt,ReportBaseInfo reportInfo,string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins","") + "Files\\Excel\\设备保养点检表.xlsx";
            string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xlsx";

            // 创建模版文件
            bool success = ExcelHelper.ExportDataToExcel(reportInfo,dt, templatePath, savePath, shiftNo);
        }

        public Stream ExportDataToStream(DataTable dt, ReportBaseInfo reportInfo, string shiftNo)
        {
            string templatePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + "Files\\Excel\\设备保养点检表.xlsx";
            //string savePath = AppDomain.CurrentDomain.BaseDirectory.Replace("\\Plugins", "") + $"Files\\Excel\\{reportInfo.TemplateName}.xls";

            // 创建模版文件
            return ExcelHelper.ExportDataToStream(reportInfo, dt, templatePath, "", shiftNo);
        }
    }
}
