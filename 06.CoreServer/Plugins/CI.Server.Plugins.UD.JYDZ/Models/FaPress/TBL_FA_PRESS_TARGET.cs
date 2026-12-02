using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层与层压FA靶位距检测，长边和短边各一行表头。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_TARGET")]
    public class TBL_FA_PRESS_TARGET : ModelBase
    {
        /// <summary>主表 ID，关联 TBL_FA_PRESS_RECORD.CID</summary>
        public long CRECORD_ID { get; set; }

        /// <summary>项目：长边 / 短边</summary>
        public string? CITEM_NAME { get; set; }

        /// <summary>理论值</summary>
        public string? CTHEORY { get; set; }

        /// <summary>公差</summary>
        public string? CTOLERANCE { get; set; }

        /// <summary>平均值，由实测数值自动计算</summary>
        public string? CAVERAGE { get; set; }
    }
}
