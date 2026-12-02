using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 电镀FA单号日流水。同一天前缀 FA 共用一个序号。
    /// </summary>
    [SugarTable("TBL_FA_PLATE_NO_SEQUENCE")]
    public class TBL_FA_PLATE_NO_SEQUENCE : ModelBase
    {
        /// <summary>单号前缀，固定 FA</summary>
        public string CNO_PREFIX { get; set; }
        /// <summary>日期段 yyyyMMdd</summary>
        public string CNO_DATE { get; set; }
        /// <summary>当天已分配的最大序号</summary>
        public long CLAST_SEQUENCE { get; set; }
    }
}
