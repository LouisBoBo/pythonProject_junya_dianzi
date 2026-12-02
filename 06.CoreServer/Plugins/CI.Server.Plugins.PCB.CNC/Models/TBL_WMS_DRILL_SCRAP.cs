using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀报废记录
    /// </summary>
    [SugarTable("TBL_WMS_DRILL_SCRAP")]
    public class TBL_WMS_DRILL_SCRAP : ModelBase
    {
        /// <summary>
        /// 钻咀条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int? CQTY { get; set; }
        /// <summary>
        /// 研磨次数
        /// </summary>
        public int? CGRIND_NUMBER { get; set; }
        /// <summary>
        /// 报废原因
        /// </summary>
        public string CSCRAP_REASON { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}