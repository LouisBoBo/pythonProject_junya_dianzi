using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{
    /// <summary>
    /// 用户组织关系
    /// </summary>
    [SugarTable("TBL_SYS_USER_ORG_MAP")]
    public class TBL_SYS_USER_ORG_MAP : ModelBase
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        public long CUSER_ID { get; set; }
        /// <summary>
        /// 组织ID
        /// </summary>
        public long CORG_ID { get; set; }
        /// <summary>
        /// 是否默认组织
        /// </summary>
        public string CIS_DEFAULT { get; set; } = "N";
        /// <summary>
        /// 是否部门负责人
        /// </summary>
        public string CIS_DEPT_MANAGER { get; set; } = "N";
    }
}
