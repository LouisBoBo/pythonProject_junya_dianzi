using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_NP_TEMPLATE_ITEM")]
    public class TBL_NP_TEMPLATE_ITEM : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public int CSEQ { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public int CSTANDARD_VALUE_TYPE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public string CUNIT { get; set; }
        public string CIS_SHOW_STANDARD { get; set; }
        public int CDEVIATION_TYPE { get; set; }
        public decimal CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public decimal CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public decimal CALARM_MAX_VALUE { get; set; }
        public decimal CALARM_MIN_VALUE { get; set; }
        public int CDEFAULT_VALUE_TYPE { get; set; }
        public string CDEFAULT_VALUE { get; set; }
        public int CINPUT_TYPE { get; set; }
        public int CLIST_SOURCE_TYPE { get; set; }
        public string CLIST_SOURCE { get; set; }
        public string CIS_MUST { get; set; }
        public string CIS_KEY_ITEM { get; set; }
        public string CIS_CHECK_RESULT { get; set; }
        public int CCHECK_WAY { get; set; }
        public long CCHECK_CONTENT { get; set; }
        //public string CCHECK_CONTENT_NAME { get; set; }
        public long CITEM_FREQ_PERIOD_ID { get; set; }
        public long CTOOL_ID { get; set; }
        public string CIS_PHYSICS_LAB { get; set; }
        public string CIS_CHEMISTAY_LAB { get; set; }
        public string CSUM_FIELD { get; set; }//求和字段
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CREGEX_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int CROW_COLUMN { get; set; }
    }
}