using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{
    /// <summary>
    /// TBL_QM_FQA_OSP_TIN_RECORD
    /// </summary>
    [SugarTable("TBL_QM_FQA_OSP_TIN_RECORD")]
    public class TBL_QM_FQA_OSP_TIN_RECORD : ModelBase
    {

        /// <summary>
        /// 
        /// </summary>
        public string? CINSPECT_CODE { get; set; }

        /// <summary>
        /// 日期
        /// </summary>
        public DateTime CINSPECT_DATE { get; set; }

        /// <summary>
        /// 班别A：白班 B：晚班
        /// </summary>
        public string CSHIFT { get; set; }

        /// <summary>
        /// 线别：A、B、C等
        /// </summary>
        public string? CLIN_TYPE { get; set; }

        /// <summary>
        /// 时间
        /// </summary>
        public string CTIME { get; set; }

        /// <summary>
        /// 数量（SET）
        /// </summary>
        public int? CNUMBER { get; set; }

        /// <summary>
        /// 工单号（LOT卡号）
        /// </summary>
        public string CSCAN_BARCODE { get; set; }

        /// <summary>
        /// 客户料号
        /// </summary>
        public string CCUSTOMER_MODEL { get; set; }

        /// <summary>
        /// 周期
        /// </summary>
        public string? CYCLE { get; set; }

        /// <summary>
        /// 实验结果1:ACC 2:REJ
        /// </summary>
        public int CRESULT { get; set; }

        /// <summary>
        /// 送检人
        /// </summary>
        public string CINSPECT_USER_NAME { get; set; }

        /// <summary>
        /// 确认人
        /// </summary>
        public string? CCONFIRMOR { get; set; }

        /// <summary>
        /// 1:通用模板 2：自定义模板
        /// </summary>
        public int CINSPECT_TYPE { get; set; }

        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUSTOMER_CODE { get; set; }

        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }

        /// <summary>
        /// 料号ID
        /// </summary>
        public long CITEM_ID { get; set; }

        /// <summary>
        /// 检验时间
        /// </summary>
        public DateTime CINSPECT_TIME { get; set; }

        /// <summary>
        /// 产品型号，含版本号
        /// </summary>
        public string CITEM_NO { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// 版本号
        /// </summary>
        public string CITEM_VERSION { get; set; }

        /// <summary>
        /// 0：不需要审核 1:待审核 2：已审核
        /// </summary>
        public int CSTATUS { get; set; }

        /// <summary>
        /// 是否送物理实验室
        /// </summary>
        public string? CIS_PHYSICS_LAB { get; set; }

    }
}
