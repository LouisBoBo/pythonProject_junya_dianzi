using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

using System.Configuration;

using CI.EAP.Infrastructure;
using System.Data;
using AutoExportInspectData;
using System.Threading.Tasks;
using AutoExportInspectData.Task;

namespace AVIPictrueUploadConsoleApp
{
    public class DriverService
    {
        public void Init()
        {
            try
            {
                // 初始化参数
                InitConfig();

                ////导出任务
                ExportTask collector = new ExportTask();
                collector.Run();

                //稼动率提醒任务
                DeviceTask deviceTask = new DeviceTask();
                deviceTask.Run();

                //设备点检任务
                DeviceCheckTask deviceCheckTask = new DeviceCheckTask();
                deviceCheckTask.Run();

                //设备点检模板自动审核
                TemplateAuditTask templateAuditTask = new TemplateAuditTask();
                templateAuditTask.Run();

                //保养任务自动提醒
                MaintenanceTask maintenanceTask = new MaintenanceTask();
                maintenanceTask.Run();
            }
            catch (Exception ex)
            {
                LogHelper.Error(ex.Message);
                LogHelper.Error(ex.StackTrace);             
            }

        }

        private void InitConfig()
        {
            GlobalVars.ApiHost = ConfigurationManager.AppSettings["ApiHost"];
            GlobalVars.GetExportTaskUrl = ConfigurationManager.AppSettings["GetExportTaskUrl"];
            GlobalVars.ExportDataUrl = ConfigurationManager.AppSettings["ExportDataUrl"];
            GlobalVars.SendNoticeMsgUrl = ConfigurationManager.AppSettings["SendNoticeMsgUrl"];
			GlobalVars.ExportFinishedUrl = ConfigurationManager.AppSettings["ExportFinishedUrl"];
			GlobalVars.CheckExportTaskIsFinishedUrl = ConfigurationManager.AppSettings["CheckExportTaskIsFinishedUrl"];
			//GlobalVars.SaveLimit = int.Parse(ConfigurationManager.AppSettings["SaveLimit"]);
			GlobalVars.RunHour = int.Parse(ConfigurationManager.AppSettings["RunHour"]);
            GlobalVars.FileSaveDir = ConfigurationManager.AppSettings["FileSaveDir"];
            GlobalVars.ExportMonth = NormalizeExportMonth(ConfigurationManager.AppSettings["ExportMonth"]);
            GlobalVars.UserName = ConfigurationManager.AppSettings["UserName"];
            GlobalVars.Pwd = ConfigurationManager.AppSettings["Pwd"];
            GlobalVars.AviMachineNos = ConfigurationManager.AppSettings["AviMachineNos"];
            GlobalVars.NoticeUser = ConfigurationManager.AppSettings["NoticeUser"];
            GlobalVars.GetDeviceStatusBySp3= ConfigurationManager.AppSettings["GetDeviceStatusBySp3"];
            GlobalVars.GetActivationParams = ConfigurationManager.AppSettings["GetActivationParams"];
            GlobalVars.DeviceRunHour = int.Parse(ConfigurationManager.AppSettings["DeviceRunHour"]);
            GlobalVars.PorductionValue = double.Parse(ConfigurationManager.AppSettings["PorductionValue"]);
            GlobalVars.GetunfinishedList = ConfigurationManager.AppSettings["GetunfinishedList"];
            GlobalVars.GetWorkUserListURL = ConfigurationManager.AppSettings["GetWorkUserList"];
            GlobalVars.GetWaitAuditTempUrl = ConfigurationManager.AppSettings["GetWaitAuditTempUrl"];
            GlobalVars.TempVersionChangeAuditOKUrl = ConfigurationManager.AppSettings["TempVersionChangeAuditOKUrl"];
            GlobalVars.GetNotMaintainedListUrl = ConfigurationManager.AppSettings["GetNotMaintainedListUrl"];
            GlobalVars.ProductionExportUrl= ConfigurationManager.AppSettings["ProductionExportUrl"];
        }

        private static string NormalizeExportMonth(string exportMonth)
        {
            if (string.IsNullOrWhiteSpace(exportMonth))
            {
                return "";
            }

            DateTime month;
            if (!DateTime.TryParseExact(exportMonth.Trim(), "yyyy-MM", CultureInfo.InvariantCulture, DateTimeStyles.None, out month))
            {
                LogHelper.Error($"ExportMonth 配置无效：{exportMonth}，已按当天导出");
                return "";
            }

            return month.ToString("yyyy-MM");
        }

    }
}
