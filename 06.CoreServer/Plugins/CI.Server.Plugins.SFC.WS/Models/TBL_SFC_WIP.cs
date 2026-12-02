using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// TBL_SFC_WIP
    /// </summary>
    [SugarTable("TBL_SFC_WIP")]
    public class TBL_SFC_WIP : ModelBase
    {
        /// <summary>
        /// 在制品编号
        /// </summary>
        public string CWIP_NO { get; set; }
        /// <summary>
        /// 条形码
        /// </summary>
        public string CSCAN_BARCODE { get; set; }
        /// <summary>
        /// 父在制品编号
        /// </summary>
        public long CPARENT_ID { get; set; }
        /// <summary>
        /// 在制品路径
        /// </summary>
        public string CWIP_PATH { get; set; }
        /// <summary>
        /// 在制品状态
        /// </summary>
        public int? CSTATUS { get; set; }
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
        /// 工作中心ID
        /// </summary>
        public long? CWC_ID { get; set; }
        /// <summary>
        /// 上一个工站
        /// </summary>
        public long? CPRE_WORKSTATION_ID { get; set; }
        /// <summary>
        /// 上一工序顺序
        /// </summary>
        public int? CPRE_PROCESS_SEQ { get; set; }
        /// <summary>
        /// 上一工序
        /// </summary>
        public long? CPRE_PROCESS_ID { get; set; }
        /// <summary>
        /// 上一工序状态
        /// </summary>
        public long? CPRE_PROCESS_STATUS_ID { get; set; }
        /// <summary>
        /// 上一工序操作
        /// </summary>
        public long? CPRE_PROCESS_ACTION_ID { get; set; }
        /// <summary>
        /// 当前工序顺序
        /// </summary>
        public int? CPROCESS_SEQ { get; set; }
        /// <summary>
        /// 当前工站
        /// </summary>
        public long? CWORKSTATION_ID { get; set; }
        /// <summary>
        /// 当前工序
        /// </summary>
        public long? CPROCESS_ID { get; set; }
        /// <summary>
        /// 当前工序状态
        /// </summary>
        public long? CPROCESS_STATUS_ID { get; set; }
        /// <summary>
        /// 当前工序操作
        /// </summary>
        public long? CPROCESS_ACTION_ID { get; set; }
        /// <summary>
        /// 下一个工序
        /// </summary>
        public long? CNEXT_PROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CNEXT_PROCESS_NAME { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public decimal? CQTY { get; set; }
        /// <summary>
        /// 剩余数量
        /// </summary>
        public decimal? CSPARE_QTY { get; set; }

        public decimal? CPCS_QTY { get; set; }
        /// <summary>
        /// 维修次数
        /// </summary>
        public decimal? CNG_QTY { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? CSTART_TIME { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }
        /// <summary>
        /// 检验次数
        /// </summary>
        public int? CNG_NUM { get; set; }
        /// <summary>
        /// 检验次数
        /// </summary>
        public int? CQC_NUM { get; set; }
        /// <summary>
        /// 检验结果是否合格
        /// </summary>
        public string CQC_RESULT { get; set; }
        /// <summary>
        /// 是否暂停
        /// </summary>
        public string CIS_HOLD { get; set; }
        /// <summary>
        /// 是否完工
        /// </summary>
        public string CIS_COMPLETED { get; set; }
        /// <summary>
        /// 是否废弃
        /// </summary>
        public string CIS_SCRAP { get; set; }

        public string CIS_PRINT { get; set; }

        public string CTYPE { get; set; }

        public string CGRADE { get; set; }
        /// <summary>
        /// PNL码的顺序号
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}