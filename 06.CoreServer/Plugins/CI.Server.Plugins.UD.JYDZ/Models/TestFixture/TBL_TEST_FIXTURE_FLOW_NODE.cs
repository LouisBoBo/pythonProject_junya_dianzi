using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架-审批节点
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_FLOW_NODE")]
    public class TBL_TEST_FIXTURE_FLOW_NODE : ModelBase
    {
        /// <summary>
        /// 流程ID，关联TBL_TEST_FIXTURE_FLOW_INFO.CID
        /// </summary>
        public long? CFLOW_ID { get; set; }

        /// <summary>
        /// 节点名称
        /// </summary>
        public string? CNODE_NAME { get; set; }

        /// <summary>
        /// 节点类型：串行/并行。串行表示多人时其中一人审批即通过；并行表示需所有审批人审批才通过
        /// </summary>
        public string? CNODE_TYPE { get; set; }

        /// <summary>
        /// 节点顺序
        /// </summary>
        public int? CNODE_SEQ { get; set; }

        /// <summary>
        /// 节点描述
        /// </summary>
        public string? CNODE_DESC { get; set; }
    }
}
