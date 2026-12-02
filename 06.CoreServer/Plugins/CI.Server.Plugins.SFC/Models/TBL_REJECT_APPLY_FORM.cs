using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Recipe
{
    /// <summary>
    /// 不合格品申请
    /// </summary>
    [SugarTable("TBL_REJECT_APPLY_FORM")]
    public class TBL_REJECT_APPLY_FORM : ModelBase
    {
        /// <summary>
        /// 单号
        /// </summary>
        public string CAPPLY_NO { get; set; }
        /// <summary>
        /// 类别
        /// </summary>
        public string CCATEGORY { get; set; }
        /// <summary>
        /// 发现工序
        /// </summary>
        public string CDISCOVERY_PROCESS { get; set; }
        /// <summary>
        /// 不合格品类型
        /// </summary>
        public string CAPPLY_TYPE { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        public string CAPPLICANT { get; set; }
        /// <summary>
        /// MRB日期
        /// </summary>
        public DateTime? CMRB_DATE { get; set; }
        /// <summary>
        /// 缺陷名称
        /// </summary>
        public string CDEFECTS { get; set; }
        /// <summary>
        /// 要求
        /// </summary>
        public string CREQUESTS { get; set; }
        /// <summary>
        /// 实际
        /// </summary>
        public string CACTUAL { get; set; }
        /// <summary>
        /// 部门确认
        /// </summary>
        public string CCONFIRM_USER { get; set; }
        /// <summary>
        /// 确认时间
        /// </summary>
        public DateTime? CCONFIRM_DATE { get; set; }
        /// <summary>
        /// 确认描述
        /// </summary>
        public string CCONFIRM_DESC { get; set; }
        /// <summary>
        /// 状态
        /// </summary>
        public string CSTATUS { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 是否CPAR发放
        /// </summary>
        public string CIS_CPAR { get; set; }
        /// <summary>
        /// CPAR编号
        /// </summary>
        public string CCPAR_NO { get; set; }
        /// <summary>
        /// 是否N/A
        /// </summary>
        public string CIS_NA { get; set; }
        /// <summary>
        /// 处理意见
        /// </summary>
        public string COPINION { get; set; }
        /// <summary>
        /// 评审时间
        /// </summary>
        public DateTime? CAPPROVAL_TIME { get; set; }
        /// <summary>
        /// 评审人
        /// </summary>
        public string CAPPROVAL_USER { get; set; }
        /// <summary>
        /// 责任工序
        /// </summary>
        public long? CDUTY_PROCESS_ID { get; set; }
        /// <summary>
        /// 风险类型
        /// </summary>
        public string CRISK_TYPE { get; set; }
        /// <summary>
        /// 审批人
        /// </summary>
        public string CAPPROVE_USER { get; set; }
        public DateTime? CAPPROVE_DATE { get; set; }
        public string CAPPROVE_DESC { get; set; }
        /// <summary>
        /// 0待审批、1通过、2驳回
        /// </summary>
        public int? CAPPROVE_STAUST { get; set; } = -1;
        /// <summary>
        /// 1暂存、2提交
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int? CSAVE_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 产品ID
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 总数量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CTOTAL { get; set; }
        /// <summary>
        /// 检验数量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CINSPECT_QYT { get; set; }
        /// <summary>
        /// 不良数量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CREJECT_QTY { get; set; }
        /// <summary>
        /// 不良率
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CREJECT { get; set; }
        /// <summary>
        /// 周期
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CDATE_CORD { get; set; }
        /// <summary>
        /// 是否独立区分
        /// </summary>
        public string CIS_DIFFERE { get; set; }
        /// <summary>
        /// 区分工序
        /// </summary>
        public string CDIFFERE_PROCESS { get; set; }
    }
}