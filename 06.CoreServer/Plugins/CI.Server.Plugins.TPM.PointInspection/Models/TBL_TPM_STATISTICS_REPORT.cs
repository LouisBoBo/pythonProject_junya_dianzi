using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection.Models
{
    /// <summary>
    /// 设备点检统计报表
    /// </summary>
    [SugarTable("TBL_TPM_STATISTICS_REPORT")]
    public class TBL_TPM_STATISTICS_REPORT : ModelBase
    {
        /// <summary>
        /// 工序编号
        /// </summary>
        public string CPROCESS_NO { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 合格率
        /// </summary>
        public int CPASS { get; set; }
        /// <summary>
        /// 不合格率
        /// </summary>
        public int CNO_PASS { get; set; }
        /// <summary>
        /// 实际次数
        /// </summary>
        public int CACTUAL_NUM { get; set; }
        /// <summary>
        /// 要求次数
        /// </summary>
        public int CREQUIRED_NUM { get; set; }
        /// <summary>
        /// 设备数量
        /// </summary>
        public int CEQUIPMENT_NUM { get; set; }
        /// <summary>
        /// 合格率
        /// </summary>
        public decimal CPASS_RATE { get; set; }
        /// <summary>
        /// 执行率
        /// </summary>
        public decimal CEXECUTION_RATE { get; set; }
        /// <summary>
        /// 点检时间
        /// </summary>
        public DateTime CDATE { get; set; }
    }
}
