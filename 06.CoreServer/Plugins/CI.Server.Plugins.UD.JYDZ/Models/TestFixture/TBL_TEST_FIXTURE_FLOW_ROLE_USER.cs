using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架-审批角色人员关联
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_FLOW_ROLE_USER")]
    public class TBL_TEST_FIXTURE_FLOW_ROLE_USER : ModelBase
    {
        /// <summary>
        /// 角色ID，关联TBL_TEST_FIXTURE_FLOW_ROLE.CID
        /// </summary>
        public long? CROLE_ID { get; set; }

        /// <summary>
        /// 用户账号，关联TBL_SYS_USER.CUSER_NAME
        /// </summary>
        public string? CUSER_NAME { get; set; }

        /// <summary>
        /// 用户显示名（冗余存储）
        /// </summary>
        public string? CDISPLAY_NAME { get; set; }

        /// <summary>
        /// 所属部门名称（冗余存储）
        /// </summary>
        public string? CDEPT_NAME { get; set; }
    }
}
