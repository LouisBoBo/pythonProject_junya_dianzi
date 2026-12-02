using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 内层与层压FA半固化片供应商及规格，一张记录固定三行。
    /// </summary>
    [SugarTable("TBL_FA_PRESS_PP")]
    public class TBL_FA_PRESS_PP : ModelBase
    {
        /// <summary>主表 ID，关联 TBL_FA_PRESS_RECORD.CID</summary>
        public long CRECORD_ID { get; set; }

        /// <summary>行号，1 到 3</summary>
        public int CSEQ { get; set; }

        /// <summary>型号</summary>
        public string? CTYPE { get; set; }

        /// <summary>供应商</summary>
        public string? CVENDOR { get; set; }

        /// <summary>R/C</summary>
        public string? CRC { get; set; }

        /// <summary>R/F</summary>
        public string? CRF { get; set; }

        /// <summary>G/T</summary>
        public string? CGT { get; set; }
    }
}
