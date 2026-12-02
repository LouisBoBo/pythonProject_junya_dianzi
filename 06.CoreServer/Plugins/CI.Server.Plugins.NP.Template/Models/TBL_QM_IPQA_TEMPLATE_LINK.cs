using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_QM_IPQA_TEMPLATE_LINK")]
    public class TBL_QM_IPQA_TEMPLATE_LINK : ModelBase
    {
        /// <summary>
        /// 模版id
        /// </summary>
        public long CTEMPLATE_ID { get; set; }

        /// <summary>
        /// 产品id
        /// </summary>
        public long CITEM_ID { get; set; }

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
