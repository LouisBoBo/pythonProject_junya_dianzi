using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_QM_ASSAY_LOG_ITEM")]
    public class TBL_QM_ASSAY_LOG_ITEM : ModelBase
    {
        public long? CASSAY_LOG_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public int? CSEQ { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public int? CSTANDARD_VALUE_TYPE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public string CUNIT { get; set; }
        public double? CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public double? CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public double? CALARM_MAX_VALUE { get; set; }
        public double? CALARM_MIN_VALUE { get; set; }
        public long? CITEM_FREQ_ID { get; set; }
        public int? CLIST_SOURCE_TYPE { get; set; }
        public string CLIST_SOURCE { get; set; }
        public int? CCHECK_WAY { get; set; }
        public long? CCHECK_CONTENT { get; set; }
        public int? CINPUT_TYPE { get; set; }
        public string CINPUT_VALUE { get; set; }
        public string CIS_MUST { get; set; }
        public string CIS_CHECK_RESULT { get; set; }
        public int? CRESULT { get; set; }
        public string CREMARK { get; set; }

        [SugarColumn(IsIgnore = true)]
        public DateTime? CASSAY_TIME { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int CINDEX { get; set; } = 0;
    }
}