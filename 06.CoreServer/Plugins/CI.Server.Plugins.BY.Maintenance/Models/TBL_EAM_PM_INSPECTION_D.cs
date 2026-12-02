using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_INSPECTION_D")]
    public class TBL_EAM_PM_INSPECTION_D : ModelBase
    {
        public long CHID { get; set; }
        public long CTEMP_ID { get; set; }
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_DESC { get; set; }
        public string CITEM_FREQ { get; set; }
        public int CSEQ { get; set; }
        public string CITEM_TAG { get; set; }
        public string CDEFAULT_VALUE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public decimal? CALARM_MIN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MIN_REPLACE { get; set; }
        public decimal? CALARM_MAX { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALARM_MAX_REPLACE { get; set; }
        public decimal? CWARM_MIN { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MIN_REPLACE { get; set; }
        public decimal? CWARM_MAX { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWARM_MAX_REPLACE { get; set; }
        public string CLIST_SOURCE { get; set; }
        public string CINPUT_TYPE { get; set; }
        public string CINPUT_VALUE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CALREADY_INPUT_VALUE { get; set; }
        public string CUNIT { get; set; }
        public bool CIS_SHOW_STANDARD { get; set; }
        public bool CIS_KEY_ITEM { get; set; }
        public bool CIS_MUST { get; set; }
        public bool CIS_CHECK_RESULT { get; set; }
        public bool CIS_REGULAR { get; set; }
        public string CREGULAR { get; set; }
        public string CREGULAR_TIPS { get; set; }
        public bool CIS_SERVICE_CHECK { get; set; }
        public string CSERVICE { get; set; }
        public string CREMARK { get; set; }
        public string CRESULT { get; set; }
        public bool? CIS_INTERVAL { get; set; }
        public bool CIS_MUST_UPLOAD_IMG { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAM_PM_INSPECTION_FILE_MAP> FileLists { get; set; } = new List<TBL_EAM_PM_INSPECTION_FILE_MAP>();

    }
}
