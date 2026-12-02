using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 靶位距实测值。每个边两行、每行 6 格，对应表格原样空格。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_TARGET_VALUE")]
    public class TBL_FA_PRESS_TARGET_VALUE : ModelBase
    {
        /// <summary>靶位距表头 ID，关联 TBL_FA_PRESS_TARGET.CID</summary>
        public long CTARGET_ID { get; set; }

        /// <summary>主表 ID，便于按单据清理</summary>
        public long CRECORD_ID { get; set; }

        /// <summary>行号，1 或 2</summary>
        public int CROW { get; set; }

        /// <summary>列号，1 到 6</summary>
        public int CCOL { get; set; }

        /// <summary>实测值</summary>
        public string? CVALUE { get; set; }
    }
}
