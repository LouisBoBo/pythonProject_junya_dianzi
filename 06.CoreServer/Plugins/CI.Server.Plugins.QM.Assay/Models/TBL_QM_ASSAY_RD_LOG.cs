using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM
{
    /// <summary>
    /// 研发化验任务表
    /// </summary>
    [SugarTable("TBL_QM_ASSAY_RD_LOG")]
    public class TBL_QM_ASSAY_RD_LOG : ModelBase
    {
        /// <summary>
        /// 任务编号
        /// </summary>
        public string CTASK_NO { get; set; }
        /// <summary>
        /// 设备ID
        /// </summary>
        public long? CWC_ID { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public long? CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 模板编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_CODE { get; set; }
        /// <summary>
        /// 模板名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME { get; set; }
        /// <summary>
        /// 药水缸ID
        /// </summary>
        public long? CMEDICINE_TANK_ID { get; set; }
        /// <summary>
        /// 药水缸编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NO { get; set; }
        /// <summary>
        /// 药水缸名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMEDICINE_TANK_NAME { get; set; }
        /// <summary>
        /// 任务状态
        /// </summary>
        public int? CTASK_STATUS { get; set; }
        /// <summary>
        /// 化验人
        /// </summary>
        public string CASSAY_USER { get; set; }
        /// <summary>
        /// 化验时间
        /// </summary>
        public DateTime? CASSAY_TIME { get; set; }
        /// <summary>
        /// 确认状态
        /// </summary>
        public int? CCHECK_STATUS { get; set; }
        /// <summary>
        /// 确认备注
        /// </summary>
        public string CCHECK_REMARK { get; set; }
        /// <summary>
        /// 确认人
        /// </summary>
        public string CCHECK_USER { get; set; }
        /// <summary>
        /// 确认时间
        /// </summary>
        public DateTime? CCHECK_TIME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}
