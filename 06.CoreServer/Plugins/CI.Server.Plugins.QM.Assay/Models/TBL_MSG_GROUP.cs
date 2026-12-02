using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    /// <summary>
    /// 消息群组
    /// </summary>
    [SugarTable("TBL_MSG_GROUP")]
    public class TBL_MSG_GROUP : ModelBase
    {
        /// <summary>
        /// 群组编码
        /// </summary>
        public string CGROUP_CODE { get; set; }
        /// <summary>
        /// 群组名称
        /// </summary>
        public string CGROUP_NAME { get; set; }
        /// <summary>
        /// 群组描述
        /// </summary>
        public string CGROUP_DESC { get; set; }
    }
}
