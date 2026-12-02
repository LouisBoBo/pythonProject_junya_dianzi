using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架-审批角色
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_FLOW_ROLE")]
    public class TBL_TEST_FIXTURE_FLOW_ROLE : ModelBase
    {
        /// <summary>
        /// 角色编码
        /// </summary>
        public string? CROLE_CODE { get; set; }

        /// <summary>
        /// 角色名称
        /// </summary>
        public string? CROLE_NAME { get; set; }

        /// <summary>
        /// 角色类型：通用/非通用
        /// </summary>
        public string? CROLE_TYPE { get; set; }

        /// <summary>
        /// 角色描述
        /// </summary>
        public string? CROLE_DESC { get; set; }

        /// <summary>
        /// 角色人员展示名（拼接，非数据库字段）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string? CROLE_USERS { get; set; }
    }
}
