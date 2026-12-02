using Microsoft.EntityFrameworkCore.Storage.ValueConversion;
using System.DirectoryServices.Protocols;

namespace CI.Server.Plugins.PnlCodeStatReport
{
    public class SearchDto
    {
        public DateTime? SDate { set; get; }
        public DateTime? EDate { get; set; }
        public string SearchKey { get; set; }

               
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        public int TotalRowCount { get; set; }
    }

    public class PrintCodeSearchDto : SearchDto
    {
        public string ShiftNo { get; set; } = "";

        /// <summary>
        /// 01：内层 02：开料 03：内转外
        /// </summary>
        public string CodeType { get; set; } = "03";

        /// <summary>
        /// 打码机或读码器编号
        /// </summary>
        public string PrinterNo { get; set; } = "";

        /// <summary>
        /// 是否显示图表
        /// </summary>
        public bool ShowBar { set; get; } = false;
        
        /// <summary>
        /// 1：补码 4：转码
        /// </summary>
        public int?  TransferMode { get; set; }

        /// <summary>
        /// 验码类型 Y：验码 N：未验码 为空或All，表示全部
        /// </summary>
        public string VerifyKind { get; set; } = "";

        public string CustCode { get; set; } = "";
    }

    public class ProductionScanRecord
    {
        /// <summary>
        /// pnl码
        /// </summary>
        public string CSCAN_BARCODE { get; set; }
        /// <summary>
        /// lot号
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string CITEM_VERSION { get; set; }
        /// <summary>
        /// 客户代码
        /// </summary>
        public string CUST_CODE { get; set; }
        /// <summary>
        /// 设备编号
        /// </summary>
        public string CMACHINE_NAME { get; set; }
    }

}
