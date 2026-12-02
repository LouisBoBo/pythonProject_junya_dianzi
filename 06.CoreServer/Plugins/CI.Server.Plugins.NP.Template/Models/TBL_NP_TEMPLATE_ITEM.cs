using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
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
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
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
        public long CITEM_FREQ_PERIOD_ID { get; set; }
        public long? CTOOL_ID { get; set; }
        public string CIS_PHYSICS_LAB { get; set; }
        public string CIS_CHEMISTAY_LAB { get; set; }
        public string CFORMULA { get; set; }//计算公式
        public string CSUM_FIELD { get; set; }//求和字段
        public decimal? UPPER_TOLERANCE { get; set; }
        public decimal? LOWER_TOLERANCE { get; set; }
        public string CIS_SHOW_TOLERANCE { get; set; }
        public string CSTANDRAD_SOURCE { get; set; }
        public int? CINPUT_COUNT { get; set; }
        public string CIS_COMPUTE_ITEM { get; set; }
        public string CCOMPUTE_ITEM_A { get; set; }
        public string CCOMPUTE_SYMBOL { get; set; }
        public string CCOMPUTE_ITEM_B { get; set; }
        //单位转换常量
        public decimal? CUNIT_CONVERSION_CONSTANT { get; set; }

        /// <summary>
        /// IQC  抽样基准
        /// </summary>
        public long? CSAMPLING_ID { get; set; }
        //是否产品关联
        //public string CIS_ITEM_LINK { get; set; }
    }
}