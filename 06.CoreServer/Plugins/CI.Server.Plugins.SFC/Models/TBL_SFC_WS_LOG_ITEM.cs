using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_SFC_WS_LOG_ITEM")]
    public class TBL_SFC_WS_LOG_ITEM : ModelBase
    {
        public long CWS_LOG_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public int CSTANDARD_VALUE_TYPE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public string CUNIT { get; set; }
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public string CINPUT_VALUE { get; set; }
        public int CRESULT { get; set; }
        public string CREMARK { get; set; }
        public string CSUM_FIELD { get; set; }
    }
}
