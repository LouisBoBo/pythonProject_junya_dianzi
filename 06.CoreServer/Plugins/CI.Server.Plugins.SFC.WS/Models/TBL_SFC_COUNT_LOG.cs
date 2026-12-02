using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// 生产过数记录
    /// </summary>
    [SugarTable("TBL_SFC_COUNT_LOG")]
    public class TBL_SFC_COUNT_LOG : ModelBase
    {
        /// <summary>
        /// 工序ID
        /// </summary>
        public long CPROCESS_ID { get; set; }
        /// <summary>
        /// 工单ID
        /// </summary>
        public long? CORDER_ID { get; set; }
        /// <summary>
        /// 工单
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 产品ID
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
        /// PNL数量
        /// </summary>
        public decimal? CPNL_QTY { get; set; }
        /// <summary>
        /// PCS数量
        /// </summary>
        public decimal? CPCS_QTY { get; set; }
        /// <summary>
        /// 过数类型
        /// </summary>
        public string CCOUNT_TYPE { get; set; }
        /// <summary>
        /// MES过数状态：0失败、1成功
        /// </summary>
        public int? CMES_STATUS { get; set; } = 0;
        /// <summary>
        /// ERP过数状态、1成功
        /// </summary>
        public int? CERP_STATUS { get; set; } = 0;
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 下一工艺
        /// </summary>
        public string CNEXT_PROCESS_NAME { get; set; }        
        public int? CWO_ID { get; set; }
        public int? CROUTE_ID { get; set; }
    }
}