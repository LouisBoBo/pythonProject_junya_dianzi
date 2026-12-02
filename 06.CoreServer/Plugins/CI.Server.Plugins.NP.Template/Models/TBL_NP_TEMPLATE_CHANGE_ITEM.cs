using CI.Server.Infrastructure;
using CI.Server.Plugins.NP.Template.Enums;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_NP_TEMPLATE_CHANGE_ITEM")]
    public class TBL_NP_TEMPLATE_CHANGE_ITEM : ModelBase
    {
        public long CTEMPLATE_CHANGE_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CTEMPLATE_ITEM_NAME_EDIT { get; set; }
        public string CTEMPLATE_ITEM_DESC { get; set; }
        public string CTEMPLATE_ITEM_DESC_EDIT { get; set; }
        public int CSEQ { get; set; }
        public int CSEQ_EDIT { get; set; }
        public string CTEMPLATE_ITEM_TAG { get; set; }
        public string CTEMPLATE_ITEM_TAG_EDIT { get; set; }
        public int CSTANDARD_VALUE_TYPE { get; set; }
        public int CSTANDARD_VALUE_TYPE_EDIT { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public string CSTANDARD_VALUE_EDIT { get; set; }
        public string CUNIT { get; set; }
        public string CUNIT_EDIT { get; set; }
        public string CIS_SHOW_STANDARD { get; set; }
        public string CIS_SHOW_STANDARD_EDIT { get; set; }
        public int CDEVIATION_TYPE { get; set; }
        public int CDEVIATION_TYPE_EDIT { get; set; }
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        public decimal? CSTANDARD_MAX_VALUE_EDIT { get; set; }
        public string CSTANDARD_MAX_ALLOW { get; set; }
        public string CSTANDARD_MAX_ALLOW_EDIT { get; set; }
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        public decimal? CSTANDARD_MIN_VALUE_EDIT { get; set; }
        public string CSTANDARD_MIN_ALLOW { get; set; }
        public string CSTANDARD_MIN_ALLOW_EDIT { get; set; }
        public decimal? CALARM_MAX_VALUE { get; set; }
        public decimal? CALARM_MAX_VALUE_EDIT { get; set; }
        public decimal? CALARM_MIN_VALUE { get; set; }
        public decimal? CALARM_MIN_VALUE_EDIT { get; set; }
        public int CDEFAULT_VALUE_TYPE { get; set; }
        public int CDEFAULT_VALUE_TYPE_EDIT { get; set; }
        public string CDEFAULT_VALUE { get; set; }
        public string CDEFAULT_VALUE_EDIT { get; set; }
        public int CINPUT_TYPE { get; set; }
        public int CINPUT_TYPE_EDIT { get; set; }
        public int CLIST_SOURCE_TYPE { get; set; }
        public int CLIST_SOURCE_TYPE_EDIT { get; set; }
        public string CLIST_SOURCE { get; set; }
        public string CLIST_SOURCE_EDIT { get; set; }
        public string CIS_MUST { get; set; }
        public string CIS_MUST_EDIT { get; set; }
        public string CIS_KEY_ITEM { get; set; }
        public string CIS_KEY_ITEM_EDIT { get; set; }
        public string CIS_CHECK_RESULT { get; set; }
        public string CIS_CHECK_RESULT_EDIT { get; set; }
        public int CCHECK_WAY { get; set; }
        public int CCHECK_WAY_EDIT { get; set; }
        public long CCHECK_CONTENT { get; set; }
        public long CCHECK_CONTENT_EDIT { get; set; }
        public long CITEM_FREQ_PERIOD_ID { get; set; }
        public long CITEM_FREQ_PERIOD_ID_EDIT { get; set; }
        public long CTOOL_ID { get; set; }
        public long CTOOL_ID_EDIT { get; set; }
        public string CIS_PHYSICS_LAB { get; set; }
        public string CIS_PHYSICS_LAB_EDIT { get; set; }
        public string CIS_CHEMISTAY_LAB { get; set; }
        public string CIS_CHEMISTAY_LAB_EDIT { get; set; }
        public string CSUM_FIELD { get; set; }
        public string CSUM_FIELD_EDIT { get; set; }
        public string CFORMULA { get; set; }
        public string CFORMULA_EDIT { get; set; }
        public decimal? UPPER_TOLERANCE { get; set; }
        public decimal? UPPER_TOLERANCE_EDIT { get; set; }
        public decimal? LOWER_TOLERANCE { get; set; }
        public decimal? LOWER_TOLERANCE_EDIT { get; set; }
        public string CIS_SHOW_TOLERANCE { get; set; }
        public string CIS_SHOW_TOLERANCE_EDIT { get; set; }
        public string CSTANDRAD_SOURCE { get; set; }
        public string CSTANDRAD_SOURCE_EDIT { get; set; }
        public int? CINPUT_COUNT { get; set; }
        public int? CINPUT_COUNT_EDIT { get; set; } = 1;
        public string CIS_COMPUTE_ITEM { get; set; }
        public string CIS_COMPUTE_ITEM_EDIT { get; set; }
        public string CCOMPUTE_ITEM_A { get; set; }
        public string CCOMPUTE_ITEM_A_EDIT { get; set; }
        public string CCOMPUTE_SYMBOL { get; set; }
        public string CCOMPUTE_SYMBOL_EDIT { get; set; }
        public string CCOMPUTE_ITEM_B { get; set; }
        public string CCOMPUTE_ITEM_B_EDIT { get; set; }

        private string _CINPUT_TYPE_NAME = null;
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_NAME
        {
            get
            {
                switch (CINPUT_TYPE)
                {
                    case 0:
                        _CINPUT_TYPE_NAME = "文本框";
                        break;
                    case 1:
                        _CINPUT_TYPE_NAME = "数字框";
                        break;
                    case 2:
                        _CINPUT_TYPE_NAME = "日期控件";
                        break;
                    case 3:
                        _CINPUT_TYPE_NAME = "时间控件";
                        break;
                    case 4:
                        _CINPUT_TYPE_NAME = "下拉框";
                        break;
                    case 5:
                        _CINPUT_TYPE_NAME = "可新增下拉框";
                        break;
                    case 6:
                        _CINPUT_TYPE_NAME = "多选下拉框";
                        break;
                    case 7:
                        _CINPUT_TYPE_NAME = "可新增多选下拉框";
                        break;
                    case 8:
                        _CINPUT_TYPE_NAME = "单选框";
                        break;
                    case 9:
                        _CINPUT_TYPE_NAME = "复选框";
                        break;
                }
                return _CINPUT_TYPE_NAME;
            }
            set
            {
                if (_CINPUT_TYPE_NAME != value)
                {
                    _CINPUT_TYPE_NAME = value;
                }
            }
        }
        private string _CINPUT_TYPE_EDIT_NAME = null;
        [SugarColumn(IsIgnore = true)]
        public string CINPUT_TYPE_EDIT_NAME
        {
            get
            {
                switch (CINPUT_TYPE_EDIT)
                {
                    case 0:
                        _CINPUT_TYPE_EDIT_NAME = "文本框";
                        break;
                    case 1:
                        _CINPUT_TYPE_EDIT_NAME = "数字框";
                        break;
                    case 2:
                        _CINPUT_TYPE_EDIT_NAME = "日期控件";
                        break;
                    case 3:
                        _CINPUT_TYPE_EDIT_NAME = "时间控件";
                        break;
                    case 4:
                        _CINPUT_TYPE_EDIT_NAME = "下拉框";
                        break;
                    case 5:
                        _CINPUT_TYPE_EDIT_NAME = "可新增下拉框";
                        break;
                    case 6:
                        _CINPUT_TYPE_EDIT_NAME = "多选下拉框";
                        break;
                    case 7:
                        _CINPUT_TYPE_EDIT_NAME = "可新增多选下拉框";
                        break;
                    case 8:
                        _CINPUT_TYPE_EDIT_NAME = "单选框";
                        break;
                    case 9:
                        _CINPUT_TYPE_EDIT_NAME = "复选框";
                        break;
                }
                return _CINPUT_TYPE_EDIT_NAME;
            }
            set
            {
                if (_CINPUT_TYPE_EDIT_NAME != value)
                {
                    _CINPUT_TYPE_EDIT_NAME = value;
                }
            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_CONTENT_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_CONTENT_NAME_EDIT
        {
            get; set;
        }
        //单位转换常量
        public decimal? CUNIT_CONVERSION_CONSTANT { get; set; }
        //单位转换常量
        public decimal? CUNIT_CONVERSION_CONSTANT_EDIT { get; set; }

        /// <summary>
        /// IQC  抽样基准
        /// </summary>
        public long? CSAMPLING_ID { get; set; }
        /// <summary>
        /// IQC  抽样基准
        /// </summary>
        public long? CSAMPLING_ID_EDIT { get; set; }
        ////是否产品关联
        //public string CIS_ITEM_LINK { get; set; }
        ////是否产品关联
        //public string CIS_ITEM_LINK_EDIT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_FREQ_PERIOD { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_FREQ_PERIOD_EDIT { get; set; }
        
    }
}