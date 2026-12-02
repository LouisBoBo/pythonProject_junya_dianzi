using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架申请当前审批任务及审批人快照
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_APPLY_TASK")]
    public class TBL_TEST_FIXTURE_APPLY_TASK : ModelBase
    {
        /// <summary>申请单ID，关联TBL_TEST_FIXTURE_APPLY.CID</summary>
        public long CAPPLY_ID { get; set; }

        /// <summary>审批节点ID，关联TBL_TEST_FIXTURE_FLOW_NODE.CID</summary>
        public long CNODE_ID { get; set; }

        /// <summary>审批角色ID，关联TBL_TEST_FIXTURE_FLOW_ROLE.CID</summary>
        public long CROLE_ID { get; set; }

        /// <summary>审批角色名称快照</summary>
        public string? CROLE_NAME { get; set; }

        /// <summary>分配审批人工号快照</summary>
        public string CAPPROVER_ACCOUNT { get; set; } = string.Empty;

        /// <summary>分配审批人姓名快照</summary>
        public string? CAPPROVER_NAME { get; set; }

        /// <summary>审批任务状态</summary>
        public string CTASK_STATUS { get; set; } = string.Empty;

        /// <summary>审批完成时间</summary>
        public DateTime? CAPPROVED_TIME { get; set; }

        /// <summary>审批备注</summary>
        public string? CAUDIT_COMMENT { get; set; }
    }
}
