using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀条码
    /// </summary>
    [SugarTable("TBL_WMS_DRILL_BARCODE")]
    public class TBL_WMS_DRILL_BARCODE : ModelBase
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public long CITEM_ID { get; set; }
        /// <summary>
        /// 条码数量
        /// </summary>
        public int CQTY { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public int? CBALANCE_QTY { get; set; }
        /// <summary>
        /// 生产日期
        /// </summary>
        public DateTime? CPRODUCTION_DATETIME { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string CLOT_NO { get; set; }
        /// <summary>
        /// 供应商批次号
        /// </summary>
        public string CSUPPLIER_LOT { get; set; }
        /// <summary>
        /// 供应商ID
        /// </summary>
        public long CSUPPLIER_ID { get; set; }
        /// <summary>
        /// 货位ID
        /// </summary>
        public long? CLOC_ID { get; set; }
        /// <summary>
        /// 条码状态
        /// </summary>
        public string CSTATUS { get; set; }
        /// <summary>
        /// 研磨次数
        /// </summary>
        public int? CGRIND_NUMBER { get; set; }
        /// <summary>
        /// 钻咀直径
        /// </summary>
        public decimal? CDIAMETER { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        public string CORDERNO { get; set; }
        /// <summary>
        /// 钻咀长度
        /// </summary>
        public string CDRILLLENGTH { get; set; }
        /// <summary>
        /// 入库人
        /// </summary>
        public string CSTOCK_USER { get; set; }
        /// <summary>
        /// 入库时间
        /// </summary>
        public DateTime? CSTOCK_DATE { get; set; }
        /// <summary>
        /// 报废人
        /// </summary>
        public string CSCRAP_USER { get; set; }
        /// <summary>
        /// 报废时间
        /// </summary>
        public DateTime? CSCRAP_DATE { get; set; }

        public bool? CDM_CHECKED { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CPRINT_QTY { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTYPES { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSUPPLIER_NAME { get; set; }
    }
}
