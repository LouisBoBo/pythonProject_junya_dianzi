using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_TEMP_CHANGE_D")]
    public class TBL_EAM_PM_TEMP_CHANGE_D : ModelBase
    {
        public long CHID { get; set; }
        public long CTEMP_ID { get; set; }
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public string CITEM_FREQ { get; set; }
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
        public string CITEM_NAME_EDIT { get; set; }
        public string CITEM_DESC_EDIT { get; set; }
        public string CITEM_FREQ_EDIT { get; set; }
        public int CSEQ_EDIT { get; set; }
        public string CITEM_TAG_EDIT { get; set; }
        public string CDEFAULT_VALUE_EDIT { get; set; }
        public string CSTANDARD_VALUE_EDIT { get; set; }
        public decimal? CALARM_MIN_EDIT { get; set; }
        public decimal? CALARM_MAX_EDIT { get; set; }
        public decimal? CWARM_MIN_EDIT { get; set; }
        public decimal? CWARM_MAX_EDIT { get; set; }
        public string CLIST_SOURCE_EDIT { get; set; }
        public string CINPUT_TYPE_EDIT { get; set; }
        public string CUNIT_EDIT { get; set; }
        public bool CIS_SHOW_STANDARD_EDIT { get; set; }
        public bool CIS_KEY_ITEM_EDIT { get; set; }
        public bool CIS_MUST_EDIT { get; set; }
        public bool CIS_CHECK_RESULT_EDIT { get; set; }
        public bool CIS_REGULAR_EDIT { get; set; }
        public string CREGULAR_EDIT { get; set; }
        public string CREGULAR_TIPS_EDIT { get; set; }
        public bool CIS_SERVICE_CHECK_EDIT { get; set; }
        public string CSERVICE_EDIT { get; set; }
        public bool CIS_MUST_UPLOAD_IMG { get; set; }
        public bool CIS_MUST_UPLOAD_IMG_EDIT { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG_EDIT { get; set; }
        public bool? CIS_INTERVAL { get; set; }
        public bool? CIS_INTERVAL_EDIT { get; set; }

        [SugarColumn(IsIgnore = true)]
        public bool CRST { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CRST_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_ZH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_EDIT_ZH { get; set; }
    }
}
