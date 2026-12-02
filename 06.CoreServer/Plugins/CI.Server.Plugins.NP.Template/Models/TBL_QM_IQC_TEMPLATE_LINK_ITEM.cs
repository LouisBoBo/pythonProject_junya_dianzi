using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template.Models
{
    /// <summary>
    /// IQC模板关联项目表
    /// </summary>
    [SugarTable("TBL_QM_IQC_TEMPLATE_LINK_ITEM")]
    public class TBL_QM_IQC_TEMPLATE_LINK_ITEM : ModelBase
    {
        /// <summary>
        /// 关联ID TBL_QM_IQC_TEMPLATE_LINK
        /// </summary>
        public long CTEMPLATE_LINK_ID { get; set; }
        /// <summary>
        /// 模版id  TBL_NP_TEMPLATE
        /// </summary>
        public long CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 模版项目CODE  TBL_NP_TEMPLATE_ITEM
        /// </summary>
        public string CTEMPLATE_ITEM_CODE { get; set; }
        /// <summary>
        /// 是否必填
        /// </summary>
        public string CIS_MUST { get; set; }
        /// <summary>
        /// 是否效验结果
        /// </summary>
        public string CIS_CHECK_RESULT { get; set; }
        /// <summary>
        /// 检验工具id
        /// </summary>
        public long? CINSPECTION_TOOL_ID { get; set; }
        /// <summary>
        /// 抽样基准id
        /// </summary>
        public long? CSAMPLING_ID { get; set; }
        /// <summary>
        /// 标准值
        /// </summary>
        public string CSTANDARD_VALUE { get; set; }
        /// <summary>
        /// 是否包含标准值下限
        /// </summary>
        public string CSTANDARD_MIN_ALLOW { get; set; }
        /// <summary>
        /// 是否包含标准值上限
        /// </summary>
        public string CSTANDARD_MAX_ALLOW { get; set; }
        /// <summary>
        /// 标准值下限
        /// </summary>
        public decimal? CSTANDARD_MIN_VALUE { get; set; }
        /// <summary>
        /// 标准值上限
        /// </summary>
        public decimal? CSTANDARD_MAX_VALUE { get; set; }
        /// <summary>
        /// 预警值下限
        /// </summary>
        public decimal? CALARM_MIN_VALUE { get; set; }
        /// <summary>
        /// 预警值上限
        /// </summary>
        public decimal? CALARM_MAX_VALUE { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARKS { get; set; }

    }
}
