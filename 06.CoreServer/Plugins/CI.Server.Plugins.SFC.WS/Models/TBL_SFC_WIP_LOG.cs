using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// TBL_SFC_WIP_LOG
    /// </summary>
    [SugarTable("TBL_SFC_WIP_LOG")]
    public class TBL_SFC_WIP_LOG : ModelBase
    {
        /// <summary>
        /// 在制品编号
        /// </summary>
        public long CWIP_ID { get; set; }
        /// <summary>
        /// 在制品编号
        /// </summary>
        public string CWIP_NO { get; set; }
        /// <summary>
        /// 条形码类别
        /// </summary>
        public string CBARCODE_CATEGORY { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string CSCAN_BARCODE { get; set; }
        /// <summary>
        /// 工单编号
        /// </summary>
        public long? CORDER_ID { get; set; }
        /// <summary>
        /// 排产编号
        /// </summary>
        public long? CSCHEDULE_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 产品名称
        /// </summary>
        public string CITEM_NAME { get; set; }
        /// <summary>
        /// 产品规格
        /// </summary>
        public string CITEM_SPEC { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 前一个工序扫描时间
        /// </summary>
        public DateTime? CPRE_SCAN_DATETIME { get; set; }

        public long CEND_WC_ID { get; set; }
        /// <summary>
        /// 当前工序顺序
        /// </summary>
        public int? CPRE_PROCESS_SEQ { get; set; }
        /// <summary>
        /// 车间编号
        /// </summary>
        public long CPRE_WORKSTATION_ID { get; set; }
        /// <summary>
        /// 当前工序
        /// </summary>
        public long CPRE_PROCESS_ID { get; set; }
        /// <summary>
        /// 上一工序状态
        /// </summary>
        public long CPRE_PROCESS_STATUS_ID { get; set; }
        /// <summary>
        /// 上一工序操作
        /// </summary>
        public long CPRE_PROCESS_ACTION_ID { get; set; }
        /// <summary>
        /// 当前工序顺序
        /// </summary>
        public int? CPROCESS_SEQ { get; set; }
        /// <summary>
        /// 车间编号
        /// </summary>
        public long CWORKSTATION_ID { get; set; }
        /// <summary>
        /// 当前工序
        /// </summary>
        public long CPROCESS_ID { get; set; }
        /// <summary>
        /// 当前工序状态
        /// </summary>
        public long CPROCESS_STATUS_ID { get; set; }
        /// <summary>
        /// 当前工序操作
        /// </summary>
        public long CPROCESS_ACTION_ID { get; set; }
        /// <summary>
        /// 下一工序
        /// </summary>
        public long? CNEXT_PROCESS_ID { get; set; }
        /// <summary>
        /// 开工时间
        /// </summary>
        public DateTime? CDATETIME_START { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public decimal? CQTY { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public decimal? CSPARE_QTY { get; set; }
        /// <summary>
        /// 完工时间
        /// </summary>
        public DateTime? CDATETIME_END { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public decimal? CNG_QTY { get; set; }
        /// <summary>
        /// 开工人
        /// </summary>
        public string CUSER_START { get; set; }
        /// <summary>
        /// 完工人
        /// </summary>
        public string CUSER_END { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public decimal? CPART_NG_QTY { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public decimal? CPRODUCT_NG_QTY { get; set; }
        /// <summary>
        /// 扫描日期
        /// </summary>
        public DateTime? CSCAN_DATE { get; set; }
        /// <summary>
        /// PCS数量
        /// </summary>
        public decimal? CPCS_QTY { get; set; }
        /// <summary>
        /// 自动扫描
        /// </summary>
        public string CSCAN_TYPE { get; set; }
        /// <summary>
        /// 是否完工
        /// </summary>
        public string CIS_COMPLETED { get; set; }
        /// <summary>
        /// 是否废弃
        /// </summary>
        public string CIS_SCRAP { get; set; }
        /// <summary>
        /// 是否维修
        /// </summary>
        public string CIS_NG { get; set; }
        /// <summary>
        /// 电脑名称
        /// </summary>
        public string CHOST_NAME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 检验是否合格
        /// </summary>
        public string CQC_RESULT { get; set; }
    }
}