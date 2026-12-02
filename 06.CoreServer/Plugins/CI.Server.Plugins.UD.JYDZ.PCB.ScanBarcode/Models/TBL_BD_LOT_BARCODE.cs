using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Models
{
    [SugarTable("TBL_BD_LOT_BARCODE")]
    public class TBL_BD_LOT_BARCODE : ModelBase
    {
        /// <summary>
        /// SET/PCS
        /// </summary>
        public string CTYPE { get; set; }

        /// <summary>
        /// 工单号
        /// </summary>
        public string CLOT_ID { get; set; }

        /// <summary>
        /// 二维码
        /// </summary>
        public string CBARCODE { get; set; }

        /// <summary>
        /// 条码
        /// </summary>
        public long CBARCODE_LOT { get; set; }

        /// <summary>
        /// 打印状态 Y:已打印 N：未打印
        /// </summary>
        public string CIS_PRINT { get; set; }

        /// <summary>
        /// 备用
        /// </summary>
        public string CIS_CHECK { get; set; } = "N";

        /// <summary>
        /// 备用
        /// </summary>
        public string CDATA_TYPE { get; set; } = "";

        /// <summary>
        /// Y：已分拣 N：未分拣
        /// </summary>
        public string CIS_PICK { get; set; } = "N";

        /// <summary>
        /// 上级条码，如果是工单转，该字段为工单号
        /// </summary>
        public string CPARENT_BARCODE { get; set; } = "N";

        /// <summary>
        /// 最近一次读码时间，备用
        /// </summary>
        public DateTime? CLastReadTime { get; set; }

        /// <summary>
        /// 读码数量，备用
        /// </summary>
        public int? CReadNums { get; set; }

        /// <summary>
        /// 是否电测 Y:是 N：否
        /// </summary>
        public string CIS_ET { get; set; } = "N";

        /// <summary>
        /// 是否AVI Y:是 N：否
        /// </summary>
        public string CIS_AVI { get; set; } = "N";

        /// <summary>
        /// 客户编号
        /// </summary>
        public string CCUST_CODE { get; set; } = "";

        /// <summary>
        /// 产品信号
        /// </summary>
        public string CITEM_NO { get; set; } = "";

        /// <summary>
        /// 周期
        /// </summary>
        public string CCYCLE_CODE { get; set; } = "";

        /// <summary>
        /// 是否打明码 1：是 0：否
        /// </summary>
        public string CNEED_CLEAR_CODE { get; set; } = "0";

        /// <summary>
        /// T：top面 B：bottom面
        /// </summary>
        public string CFACE_TYPE { get; set; } = "T";

        /// <summary>
        /// 打码机编号
        /// </summary>
        public string CMACHINE_NO { get; set; } = "";

        /// <summary>
        /// 1：双面打 0：单面单
        /// </summary>
        public string CIS_PRINT_BOTH { get; set; } = "0";

        /// <summary>
        /// 打码机请求接口的时间
        /// </summary>
        public DateTime CREQ_TIME { get; set; }

        /// <summary>
        /// 产品版本号
        /// </summary>
        public string CITEM_VERSION { get; set; } = "";

        /// <summary>
        /// 日期
        /// </summary>
        public DateTime CWORK_DAY { get; set; }

        /// <summary>
        /// 班次
        /// </summary>
        public string CSHIFT_NO { get; set; }

        /// <summary>
        /// ByLot：工单转 ByPnl：pnl码转
        /// </summary>
        public string CTRANSFER_MODE { get; set; } = "";

        /// <summary>
        /// 明码
        /// </summary>
        public string CCLEAR_CODE { get; set; } = "";

        /// <summary>
        /// PnlCode
        /// </summary>
        public string CPNL_CODE { get; set; } = "";

        /// <summary>
        /// 当前周期的lot序号
        /// </summary>
        public int CLOT_SEQ { get; set; } = 1;
        /// <summary>
        /// 1:补打 0：正常打印
        /// </summary>
        public string CIS_MAKE_UP { get; set; }
    }
}
