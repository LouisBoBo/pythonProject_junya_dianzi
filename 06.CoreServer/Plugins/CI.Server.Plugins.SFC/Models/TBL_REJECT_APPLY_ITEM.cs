using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 不合格品产品
    /// </summary>
    [SugarTable("TBL_REJECT_APPLY_ITEM")]
    public class TBL_REJECT_APPLY_ITEM : ModelBase
    {
        /// <summary>
        /// 申请单ID
        /// </summary>
        public long CAPPLY_ID { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        public decimal? CTOTAL { get; set; }
        /// <summary>
        /// 检验数量
        /// </summary>
        public decimal? CINSPECT_QYT { get; set; }
        /// <summary>
        /// 不良数量
        /// </summary>
        public decimal? CREJECT_QTY { get; set; }
        /// <summary>
        /// 不良率
        /// </summary>
        public decimal? CREJECT { get; set; }
        /// <summary>
        /// 周期
        /// </summary>
        public string CDATE_CORD { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 返工数量
        /// </summary>
        public decimal? CREWORK_QTY { get; set; }
        /// <summary>
        /// 8D报告
        /// </summary>
        public long? CCC_EXCEPTION_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
    }
}