using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_TEMP_CHANGE_D")]
    public class TBL_EAM_PM_TEMP_CHANGE_D : ModelBase
    {
        public Int64 CHID { get; set; }
        public Int64 CTEMP_ID { get; set; }
        public Int64 CITEM_ID { get; set; }
        public String CITEM_NO { get; set; }
        public String CITEM_NAME { get; set; }
        public String CITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public String CITEM_FREQ { get; set; }
        public String CITEM_TAG { get; set; }
        public String CDEFAULT_VALUE { get; set; }
        public String CSTANDARD_VALUE { get; set; }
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
        public String CLIST_SOURCE { get; set; }
        public String CINPUT_TYPE { get; set; }
        public String CUNIT { get; set; }
        public bool CIS_SHOW_STANDARD { get; set; }
        public Boolean CIS_KEY_ITEM { get; set; }
        public Boolean CIS_MUST { get; set; }
        public Boolean CIS_CHECK_RESULT { get; set; }
        public Boolean CIS_REGULAR { get; set; }
        public String CREGULAR { get; set; }
        public String CREGULAR_TIPS { get; set; }
        public Boolean CIS_SERVICE_CHECK { get; set; }
        public String CSERVICE { get; set; }
        public String CITEM_NAME_EDIT { get; set; }
        public String CITEM_DESC_EDIT { get; set; }
        public String CITEM_FREQ_EDIT { get; set; }
        public int CSEQ_EDIT { get; set; }
        public String CITEM_TAG_EDIT { get; set; }
        public String CDEFAULT_VALUE_EDIT { get; set; }
        public String CSTANDARD_VALUE_EDIT { get; set; }
        public decimal? CALARM_MIN_EDIT { get; set; }
        public decimal? CALARM_MAX_EDIT { get; set; }
        public decimal? CWARM_MIN_EDIT { get; set; }
        public decimal? CWARM_MAX_EDIT { get; set; }
        public String CLIST_SOURCE_EDIT { get; set; }
        public String CINPUT_TYPE_EDIT { get; set; }
        public String CUNIT_EDIT { get; set; }
        public bool CIS_SHOW_STANDARD_EDIT { get; set; }
        public Boolean CIS_KEY_ITEM_EDIT { get; set; }
        public Boolean CIS_MUST_EDIT { get; set; }
        public Boolean CIS_CHECK_RESULT_EDIT { get; set; }
        public Boolean CIS_REGULAR_EDIT { get; set; }
        public String CREGULAR_EDIT { get; set; }
        public String CREGULAR_TIPS_EDIT { get; set; }
        public Boolean CIS_SERVICE_CHECK_EDIT { get; set; }
        public String CSERVICE_EDIT { get; set; }
        public bool CIS_MUST_UPLOAD_IMG { get; set; }
        public bool CIS_MUST_UPLOAD_IMG_EDIT { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG { get; set; }
        public bool CIS_SHOW_UPLOAD_IMG_EDIT { get; set; }
        public Boolean? CIS_INTERVAL { get; set; }
        public Boolean? CIS_INTERVAL_EDIT { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool CRST { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRST_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_ZH { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_EDIT_ZH { get; set; }
    }
}
