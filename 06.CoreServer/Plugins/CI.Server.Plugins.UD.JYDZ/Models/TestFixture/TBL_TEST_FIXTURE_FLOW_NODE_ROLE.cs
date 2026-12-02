using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架-审批节点角色关联
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_FLOW_NODE_ROLE")]
    public class TBL_TEST_FIXTURE_FLOW_NODE_ROLE : ModelBase
    {
        /// <summary>
        /// 节点ID，关联TBL_TEST_FIXTURE_FLOW_NODE.CID
        /// </summary>
        public long? CNODE_ID { get; set; }

        /// <summary>
        /// 角色ID，关联TBL_TEST_FIXTURE_FLOW_ROLE.CID
        /// </summary>
        public long? CROLE_ID { get; set; }
    }
}
