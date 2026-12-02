using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架申请流程审批审计记录
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_APPLY_AUDIT")]
    public class TBL_TEST_FIXTURE_APPLY_AUDIT : ModelBase
    {
        /// <summary>申请单ID，关联TBL_TEST_FIXTURE_APPLY.CID</summary>
        public long CAPPLY_ID { get; set; }

        /// <summary>审批节点ID</summary>
        public long? CNODE_ID { get; set; }

        /// <summary>审批节点名称快照</summary>
        public string? CNODE_NAME { get; set; }

        /// <summary>审批节点顺序快照</summary>
        public int? CNODE_SEQ { get; set; }

        /// <summary>操作类型，如提交、通过、驳回</summary>
        public string CACTION_TYPE { get; set; } = string.Empty;

        /// <summary>审批角色ID</summary>
        public long? CROLE_ID { get; set; }

        /// <summary>审批角色名称快照</summary>
        public string? CROLE_NAME { get; set; }

        /// <summary>操作发生时分配审批人工号快照，逗号分隔</summary>
        public string? CASSIGNED_ACCOUNTS { get; set; }

        /// <summary>操作发生时分配审批人姓名快照，逗号分隔</summary>
        public string? CASSIGNED_NAMES { get; set; }

        /// <summary>实际操作人工号</summary>
        public string? CACTOR_ACCOUNT { get; set; }

        /// <summary>实际操作人姓名</summary>
        public string? CACTOR_NAME { get; set; }

        /// <summary>审核备注</summary>
        public string? CAUDIT_COMMENT { get; set; }

        /// <summary>操作时间</summary>
        public DateTime CACTION_TIME { get; set; }

        /// <summary>流转前节点ID</summary>
        public long? CFROM_NODE_ID { get; set; }

        /// <summary>流转后节点ID</summary>
        public long? CTO_NODE_ID { get; set; }
    }
}
