using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层与层压FA流转记录。每次保存、提交、通过、驳回各写一行。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_LOG")]
    public class TBL_FA_PRESS_LOG : ModelBase
    {
        /// <summary>主表 ID，关联 TBL_FA_PRESS_RECORD.CID</summary>
        public long CRECORD_ID { get; set; }

        /// <summary>操作时所在环节</summary>
        public string? CNODE_NAME { get; set; }

        /// <summary>动作：保存 / 提交 / 通过 / 驳回</summary>
        public string? CACTION_TYPE { get; set; }

        /// <summary>驳回时的目标环节</summary>
        public string? CTO_NODE { get; set; }

        /// <summary>操作人工号</summary>
        public string? CACTOR_ACCOUNT { get; set; }

        /// <summary>操作人姓名</summary>
        public string? CACTOR_NAME { get; set; }

        /// <summary>操作时间</summary>
        public DateTime? CACTION_TIME { get; set; }

        /// <summary>意见</summary>
        public string? CREMARK { get; set; }
    }
}
