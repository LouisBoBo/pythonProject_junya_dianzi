using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM
{
    /// <summary>
    /// 研发化验任务项目表
    /// </summary>
    [SugarTable("TBL_QM_ASSAY_RD_LOG_ITEM")]
    public class TBL_QM_ASSAY_RD_LOG_ITEM : ModelBase
    {
        /// <summary>
        /// 任务ID
        /// </summary>
        public long? CASSAY_RD_LOG_ID { get; set; }
        /// <summary>
        /// 项目ID 
        /// </summary>
        public long? CTEMPLATE_ITEM_ID { get; set; }
        /// <summary>
        /// 项目编码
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
        /// 顺序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 录入值
        /// </summary>
        public string CINPUT_VALUE { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; }
    }
}
