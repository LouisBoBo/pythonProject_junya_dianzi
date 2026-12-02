using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 智能单位类配方参数
    /// </summary>
    [SugarTable("TBL_SFC_RECIPE_SMART_UNIT_LINK")]
    public class TBL_SFC_RECIPE_SMART_UNIT_LINK : ModelBase
    {
        /// <summary>
        /// 智能单元类配方ID
        /// </summary>
        public long CSU_R_ID { get; set; }
        /// <summary>
        /// 配方项目ID
        /// </summary>
        public long CRI_ID { get; set; }
        /// <summary>
        /// 配方项目编号
        /// </summary>
        public string CRI_NO { get; set; }
        /// <summary>
        /// 配方项目名称
        /// </summary>
        public string CRI_NAME { get; set; }
        /// <summary>
        /// 配方项目描述
        /// </summary>
        public string CRI_DESC { get; set; }
        /// <summary>
        /// 数据类型
        /// </summary>
        public string CRI_DATA_TYPE { get; set; }
        /// <summary>
        /// 数据单位
        /// </summary>
        public string CRI_DATA_UNIT { get; set; }
        /// <summary>
        /// 参数类型
        /// </summary>
        public int? CRI_TYPE { get; set; }
        /// <summary>
        /// 标准值类型
        /// </summary>
        public int? CVALUE_TYPE { get; set; }
        /// <summary>
        /// 表达式
        /// </summary>
        public string CSTANDARD_VALUE { get; set; }
        /// <summary>
        /// 上公差
        /// </summary>
        public decimal? CMAX_TOLERANCE { get; set; }
        /// <summary>
        /// 下公差
        /// </summary>
        public decimal? CMIN_TOLERANCE { get; set; }
        /// <summary>
        /// 上限值
        /// </summary>
        public decimal? CMAX_VALUE { get; set; }
        /// <summary>
        /// 下限值
        /// </summary>
        public decimal? CMIN_VALUE { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 排序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 配方项目数据类型
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRI_DATA_TYPE_NAME { get; set; }
        /// <summary>
        /// 是否可编辑
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool? CIS_EDIT { get; set; }
        /// <summary>
        /// 下拉框来源
        /// </summary>
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CLIST_SOURCE { get; set; }
    }
}
