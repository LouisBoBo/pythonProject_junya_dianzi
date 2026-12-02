using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{
    /// <summary>
    /// 用户信息
    /// </summary>
    [SugarTable("TBL_SYS_USER")]
    public class TBL_SYS_USER : ModelBase
    {
        /// <summary>
        /// 用户账号
        /// </summary>
        public string CUSER_NAME { get; set; }
        /// <summary>
        /// 用户姓名
        /// </summary>
        public string CDISPLAY_NAME { get; set; }
        /// <summary>
        /// 是否部门负责人
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CIS_DEPT_MANAGER { get; set; }
    }
}
