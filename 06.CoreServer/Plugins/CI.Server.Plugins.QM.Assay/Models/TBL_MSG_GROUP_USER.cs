using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
{
    /// <summary>
    /// 消息群组和用户
    /// </summary>
    [SugarTable("TBL_MSG_GROUP_USER")]
    public class TBL_MSG_GROUP_USER : ModelBase
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long CUSER_ID { get; set; }
        /// <summary>
        /// 群组ID
        /// </summary>
        public long CGROUP_ID { get; set; }
    }
}
