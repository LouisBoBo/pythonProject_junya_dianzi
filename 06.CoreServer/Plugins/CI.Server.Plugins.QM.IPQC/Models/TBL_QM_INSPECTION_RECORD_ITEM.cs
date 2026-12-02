using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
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
        public string CUNIT { get; set; } = "";
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public string CINPUT_VALUE { get; set; }
        /// <summary>
        /// 检验结果：0不合格，1合格
        /// </summary>
        public int CRESULT { get; set; }
        public string CREMARK { get; set; }
        public int? CINSEPCT_WAY { get; set; }
        public long? CINSPECTION_TOOL_CID { get; set; }
        public string CSAMPLE_QTY { get; set; }
        public decimal? UPPER_TOLERANCE { get; set; }
        public decimal? LOWER_TOLERANCE { get; set; }

        /// <summary>
        /// 是否送物理实验室
        /// </summary>        
        public string CIS_PHYSICS_LAB { get; set; }
        //是否计算项
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_COMPUTE_ITEM { get; set; }
        //计算项A
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCOMPUTE_ITEM_A { get; set; }
        //计算项B
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCOMPUTE_ITEM_B { get; set; }
        //计算符号
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCOMPUTE_SYMBOL { get; set; }
        //标准值判断符号，仅用于项目的标准值是来源于产品检验标准并且是按照比较符判断的检验项目
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCOMPUTE_SYMBOL1 { get; set; }
        //是否校验标准值
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_CHECK_RESULT { get; set; }
        //标准值来源
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CSTANDRAD_SOURCE { get; set; }
        //输入框来源
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int? CINPUT_TYPE { get; set; }
        //输入框来源
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_SHOW_STANDARD { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int? CDEFAULT_VALUE_TYPE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CDEFAULT_VALUE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int? CLIST_SOURCE_TYPE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CLIST_SOURCE { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CIS_MUST { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int? CCHECK_WAY { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CREGEX_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CCOLOR { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CSTANDARD_MAX_VALUE_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CALARM_MAX_VALUE_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CSTANDARD_MIN_VALUE_NAME { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CALARM_MIN_VALUE_NAME { get; set; }
        //单位转换常量
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public decimal? CUNIT_CONVERSION_CONSTANT { get; set; }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public int? CINPUT_COUNT { get; set; }
    }
}