using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace AVIPictrueUploadConsoleApp
{
    public class GlobalVars
    {
        
        public static string ApiHost = "";
        public static string GetExportTaskUrl = "";
        public static string ExportDataUrl = "";
        public static string SendNoticeMsgUrl = "";
        public static string FileSaveDir = "";
        /// <summary>
        /// 点检导出月份，格式 yyyy-MM。空则按运行当天的前一天所在月份。
        /// </summary>
        public static string ExportMonth = "";
        public static int  TaskCount  = 1;
        public static string NoticeUser = "";
        public static string CheckExportTaskIsFinishedUrl = "";
		public static string ExportFinishedUrl = "";


		public static string AviMachineNos = "";



        public static int RunHour = 8;
        public static int SaveLimit { get; set; }

        public static string UserName = "";
        public static string Pwd = "";


        //钻锣稼动率
        public static string GetDeviceStatusBySp3 = "";
        public static string GetActivationParams = "";
        public static int DeviceRunHour = 4;
        public static double PorductionValue = 0.7;

        //设备点检
        public static string GetunfinishedList = "";

        //获取所有车间和推送人账号
        public static string GetWorkUserListURL = "";
        /// <summary>
        /// 获取所有待审核的模板
        /// </summary>
        public static string GetWaitAuditTempUrl = "";
        /// <summary>
        /// 提交审核接口
        /// </summary>
        public static string TempVersionChangeAuditOKUrl = "";
        /// <summary>
        /// 待保养的任务接口
        /// </summary>
        public static string GetNotMaintainedListUrl = "";
        /// <summary>
        /// 设备月保养导出接口
        /// </summary>
        public static string ProductionExportUrl = "";

    }
}
