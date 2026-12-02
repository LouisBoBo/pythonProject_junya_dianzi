using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_QM_INSPECTION_RECORD_ITEM")]
    public class TBL_QM_INSPECTION_RECORD_ITEM : ModelBase
    {
        public long CINSPECTION_RECORD_ID { get; set; }
        public long CTEMPLATE_ITEM_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public int? CSEQ { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public int? CSTANDARD_VALUE_TYPE { get; set; }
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
        public int CINSEPCT_WAY { get; set; }
        public int CINPUT_VALUE_COUNT { get; set; } = 1;
        public long? CINSPECTION_TOOL_CID { get; set; }
        public string CSAMPLE_QTY { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_PHYSICS_LAB { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int CINPUT_TYPE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_SHOW_STANDARD { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int CDEFAULT_VALUE_TYPE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CDEFAULT_VALUE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int CLIST_SOURCE_TYPE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CLIST_SOURCE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_MUST { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_CHECK_RESULT { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int CCHECK_WAY { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CREGEX_NAME
        {
            get; set;
        }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public List<TBL_QM_INSPECT_RECORD_FILE> CFILE_LIST { get; set; }
    }
}
