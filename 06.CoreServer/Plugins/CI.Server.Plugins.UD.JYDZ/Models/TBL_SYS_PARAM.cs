using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// TBL_SYS_PARAM
    /// </summary>
    [SugarTable("TBL_SYS_PARAM")]
    public class TBL_SYS_PARAM : ModelBase
    {
        /// <summary>
        /// 参数分类(来源TBL_SYS_PARAM_TYPE)
        /// </summary>
        public long? CPARAM_TYPE { get; set; }
        /// <summary>
        /// 参数编码
        /// </summary>
        public string CPARAM_CODE { get; set; }
        /// <summary>
        /// 参数名称
        /// </summary>
        public string CPARAM_NAME { get; set; }
        /// <summary>
        /// 参数描述
        /// </summary>
        public string CPARAM_DESC { get; set; }
        /// <summary>
        /// 参数值显示类型(下拉框、文本框、复选框等)
        /// </summary>
        public string CPARAM_VALUE_SHOW_TYPE { get; set; }
        /// <summary>
        /// 参数值类型(来自于数据字典(用于值转换):整型、字符串、BOOL、FLOAT)
        /// </summary>
        public string CPARAM_VALUE_TYPE { get; set; }
        /// <summary>
        /// 参数值
        /// </summary>
        public string CPARAM_VALUE { get; set; }
        /// <summary>
        /// 参数扩展值
        /// </summary>
        public string CPARAM_VALUE_EXT { get; set; }
        /// <summary>
        /// 参数值来源
        /// </summary>
        public string CPARAM_VALUE_SOURCE { get; set; }
        /// <summary>
        /// 参数校验表达式(正规则表达式，用于检验)
        /// </summary>
        public string CPARAM_VALUE_EXPR { get; set; }
        /// <summary>
        /// 参数在分组中的顺序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 是否系统级
        /// </summary>
        public string CIS_SYS { get; set; }
        /// <summary>
        /// 备注信息
        /// </summary>
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARAM_TYPE_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARAM_TYPE_NAME { get; set; }
    }
}
