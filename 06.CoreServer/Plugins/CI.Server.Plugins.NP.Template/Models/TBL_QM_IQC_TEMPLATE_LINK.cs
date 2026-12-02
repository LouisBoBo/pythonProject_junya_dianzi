using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template.Models
{
    /// <summary>
    /// IQC模板关联表
    /// </summary>
    [SugarTable("TBL_QM_IQC_TEMPLATE_LINK")]
    public class TBL_QM_IQC_TEMPLATE_LINK : ModelBase
    {
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 物料ID
        /// </summary>
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 物料类型ID
        /// </summary>
        public long? CITEM_TYPE_ID { get; set; }

        /// <summary>
        /// 是否变更
        /// </summary>
        public string CIS_CHANGE { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARKS { get; set; }

    }
}
