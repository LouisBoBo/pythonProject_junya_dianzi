using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    /// <summary>
    /// TBL_NP_TEMPLATE_ITEM
    /// </summary>
    [SugarTable("TBL_NP_TEMPLATE_ITEM")]
    public class TBL_NP_TEMPLATE_ITEM : ModelBase
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long? CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 项目编号
        /// </summary>
        public string CTEMPLATE_ITEM_CODE { get; set; }
        /// <summary>
        /// 项目名称
        /// </summary>
        public string CTEMPLATE_ITEM_NAME { get; set; }
        /// <summary>
        /// 项目描述
        /// </summary>
        public string CTEMPLATE_ITEM_DESC { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 项目分组标签
        /// </summary>
        public string CTEMPLATE_ITEM_TAG { get; set; }
        /// <summary>
        /// 标准值类型
        /// </summary>
        public int? CSTANDARD_VALUE_TYPE { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public string CSTANDARD_VALUE { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; }
        /// <summary>
        /// 是否显示标准值
        /// </summary>
        public string CIS_SHOW_STANDARD { get; set; }
        /// <summary>
        /// 偏差类型
        /// </summary>
        public int? CDEVIATION_TYPE { get; set; }
        /// <summary>
        /// 标准值上限
        /// </summary>
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        /// <summary>
        /// 上限允许等于
        /// </summary>
        public string CSTANDARD_MAX_ALLOW { get; set; }
        /// <summary>
        /// 标准值下限
        /// </summary>
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        /// <summary>
        /// 下限允许等于
        /// </summary>
        public string CSTANDARD_MIN_ALLOW { get; set; }
        /// <summary>
        /// 预警值上限
        /// </summary>
        public decimal? CALARM_MAX_VALUE { get; set; }
        /// <summary>
        /// 预警值下限
        /// </summary>
        public decimal? CALARM_MIN_VALUE { get; set; }
        /// <summary>
        /// 默认值类型
        /// </summary>
        public int? CDEFAULT_VALUE_TYPE { get; set; }
        /// <summary>
        /// 默认值
        /// </summary>
        public string CDEFAULT_VALUE { get; set; }
        /// <summary>
        /// 录入类型
        /// </summary>
        public int? CINPUT_TYPE { get; set; }
        /// <summary>
        /// 数据项来源类型
        /// </summary>
        public int? CLIST_SOURCE_TYPE { get; set; }
        /// <summary>
        /// 数据项来源
        /// </summary>
        public string CLIST_SOURCE { get; set; }
        /// <summary>
        /// 是否必填项
        /// </summary>
        public string CIS_MUST { get; set; }
        /// <summary>
        /// 是否关键项目
        /// </summary>
        public string CIS_KEY_ITEM { get; set; }
        /// <summary>
        /// 是否校验结果
        /// </summary>
        public string CIS_CHECK_RESULT { get; set; }
        /// <summary>
        /// 校验方式
        /// </summary>
        public int? CCHECK_WAY { get; set; }
        /// <summary>
        /// 校验内容
        /// </summary>
        public long? CCHECK_CONTENT { get; set; }
        /// <summary>
        /// 项目频次ID
        /// </summary>
        public long? CITEM_FREQ_PERIOD_ID { get; set; }
        /// <summary>
        /// 工具ID
        /// </summary>
        public long? CTOOL_ID { get; set; }
        /// <summary>
        /// 是够物理实验室项目
        /// </summary>
        public string CIS_PHYSICS_LAB { get; set; }
        /// <summary>
        /// 是否化验项目
        /// </summary>
        public string CIS_CHEMISTAY_LAB { get; set; }
        /// <summary>
        /// 补加量公式
        /// </summary>
        public string CFORMULA { get; set; }
        /// <summary>
        /// 求和值
        /// </summary>
        public string CSUM_FIELD { get; set; }

        /// <summary>
        /// 结果值公式
        /// </summary>
        public string CINPUT_FORMULA { get; set; }
        /// <summary>
        /// 上公差
        /// </summary>
        public decimal? UPPER_TOLERANCE { get; set; }
        /// <summary>
        /// 下公差
        /// </summary>

        public decimal? LOWER_TOLERANCE { get; set; }
        /// <summary>
        /// 是否显示公差
        /// </summary>
        public string CIS_SHOW_TOLERANCE { get; set; }
        /// <summary>
        /// 标准值来源
        /// </summary>
        public string CSTANDRAD_SOURCE { get; set; }
        /// <summary>
        /// 录入数量
        /// </summary>
        public int? CINPUT_COUNT { get; set; }
        /// <summary>
        /// 是否计算项目
        /// </summary>
        public string CIS_COMPUTE_ITEM { get; set; }
        /// <summary>
        /// 计算项目A
        /// </summary>
        public string CCOMPUTE_ITEM_A { get; set; }
        /// <summary>
        /// 计算符号
        /// </summary>
        public string CCOMPUTE_SYMBOL { get; set; }
        /// <summary>
        /// 计算项目B
        /// </summary>
        public string CCOMPUTE_ITEM_B { get; set; }
        /// <summary>
        /// 单位转换常量
        /// </summary>
        public decimal? CUNIT_CONVERSION_CONSTANT { get; set; }
    }
}