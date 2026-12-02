using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;


namespace ExportByInspectionWorkerService
{
    public class GlobalVars
    {
        
        public string ApiHost { get; set; }
        public  string GetExportTaskUrl  { get; set; }
        public  string ExportDataUrl{ get; set; }
        public  string SendNoticeMsgUrl { get; set; }
        public  string FileSaveDir { get; set; }
        public  int  TaskCount  = 1;
        public  string NoticeUser { get; set; }
        public  string CheckExportTaskIsFinishedUrl { get; set; }
		public  string ExportFinishedUrl { get; set; }

        public string SendMsgFinishedUrl { get; set; }
        


        public  string AviMachineNos { get; set; }



        public  int RunHour = 8;
        public  int SaveLimit { get; set; }

        public  string UserName { get; set; }
        public  string Pwd { get; set; }


        //钻锣稼动率
        public  string GetDeviceStatusBySp3 { get; set; }
        public  string GetActivationParams { get; set; }
        public  int DeviceRunHour = 4;
        public  double PorductionValue = 0.7;

        //设备点检
        public  string GetunfinishedList { get; set; }

        //获取所有车间和推送人账号
        public  string GetWorkUserListURL { get; set; }
        /// <summary>
        /// 获取所有待审核的模板
        /// </summary>
        public  string GetWaitAuditTempUrl { get; set; }
        /// <summary>
        /// 提交审核接口
        /// </summary>
        public  string TempVersionChangeAuditOKUrl { get; set; }
        /// <summary>
        /// 待保养的任务接口
        /// </summary>
        public  string GetNotMaintainedListUrl { get; set; }
        /// <summary>
        /// 设备月保养导出接口
        /// </summary>
        public  string ProductionExportUrl { get; set; }

        /// <summary>
        /// 设备月保养导出excel接口
        /// </summary>
        public string ProductionExportExcelUrl { get; set; }

        /// <summary>
        /// 获取维护日志通知列表
        /// </summary>
        public string GetLogNoticeListUrl { get; set; }

    }
}
