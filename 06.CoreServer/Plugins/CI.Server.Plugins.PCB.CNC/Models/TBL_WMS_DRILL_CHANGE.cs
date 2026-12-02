using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    /// <summary>
    /// 钻咀修改记录
    /// </summary>
    [SugarTable("TBL_WMS_DRILL_CHANGE")]
    public class TBL_WMS_DRILL_CHANGE : ModelBase
    {
        /// <summary>
        /// 钻咀条码
        /// </summary>
        public string CBARCODE { get; set; }
        /// <summary>
        /// 变更前磨次
        /// </summary>
        public int? CGRIND_BEFORE { get; set; }
        /// <summary>
        /// 变更后磨次
        /// </summary>
        public int? CGRIND_AFTER { get; set; }
        /// <summary>
        /// 变更前数量
        /// </summary>
        public int? CQTY_BEFORE { get; set; }
        /// <summary>
        /// 变更后数量
        /// </summary>
        public int? CQTY_AFTER { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}
