using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    /// <summary>
    /// TBL_BD_ROUTE_PROCESS
    /// </summary>
    [SugarTable("TBL_BD_ROUTE_PROCESS")]
    public class TBL_BD_ROUTE_PROCESS : ModelBase
    {
        /// <summary>
        /// 流程ID
        /// </summary>
        public long? CROUTE_ID { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 工序ID
        /// </summary>
        public long? CPROCESS_ID { get; set; }
        /// <summary>
        /// 分组标识
        /// </summary>
        public string CGROUP_TAG { get; set; }
        /// <summary>
        /// 组内顺序
        /// </summary>
        public string CGROUP_SEQ { get; set; }
        /// <summary>
        /// 工序状态ID
        /// </summary>
        public long? CPROCESS_STATUS_ID { get; set; }
        /// <summary>
        /// 下一个工序
        /// </summary>
        public long? CNEXT_PROCESS_ID { get; set; }
    }
}
