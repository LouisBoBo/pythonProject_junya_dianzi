using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 不合格品处理单
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_APPLY_DATA")]
    public class TBL_QC_DEFECTIVE_APPLY_DATA : ModelBase
    {

        /// <summary>
        /// 工序名称
        /// </summary>
        public string? CPROCESS_NAME { get; set; }

        /// <summary>
        /// 问题描述
        /// </summary>
        public string? ERROR_MSG { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string? CAPPLICANT_MAN { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime? CAPPLICANT_TIME { get; set; }

        /// <summary>
        /// 主管确认
        /// </summary>
        public string? CSUPERVISE_MAN { get; set; }

        /// <summary>
        /// 主管确认时间
        /// </summary>
        public DateTime? CSUPERVISE_TIME { get; set; }

        /// <summary>
        /// 不合格品处置意见
        /// </summary>
        public string? CDISPOSAL_OPINION { get; set; }

        /// <summary>
        /// 品质确认人
        /// </summary>
        public string? CQC_Confirm_MAN { get; set; }

        /// <summary>
        /// 品质确认时间
        /// </summary>
        public DateTime? CQC_Confirm_TIME { get; set; }

        /// <summary>
        /// 原因分析
        /// </summary>
        public string? CCAUSE_ANALYSIS { get; set; }

        /// <summary>
        /// 改善措施
        /// </summary>
        public string? CACTION { get; set; }

        /// <summary>
        /// 品质审核人
        /// </summary>
        public string? CQC_AUDIT_MAN { get; set; }

        /// <summary>
        /// 品质审核时间
        /// </summary>
        public DateTime? CQC_AUDIT_TIME { get; set; }

        /// <summary>
        /// 生产部审批意见
        /// </summary>
        public string? CAUDITMSG_SC { get; set; }

        /// <summary>
        /// 工艺部审批意见
        /// </summary>
        public string? CAUDITMSG_GY { get; set; }

        /// <summary>
        /// 品质部审批意见
        /// </summary>
        public string? CAUDITMSG_PZ { get; set; }

        /// <summary>
        /// 总经办审批意见
        /// </summary>
        public string? CAUDITMSG_ZJB { get; set; }

        /// <summary>
        /// 申请部门
        /// </summary>
        public string? CAPPLICANT_DEPARTMENT { get; set; }

        /// <summary>
        /// 缺陷类型描述(缺陷类型其他)
        /// </summary>
        public string? CDEFAULT_ORDER { get; set; }

        /// <summary>
        /// 不良类型
        /// </summary>
        public string? CNG_TYPE { get; set; }

        /// <summary>
        /// 料号/批号
        /// </summary>
        public string? CLOT { get; set; }

        /// <summary>
        /// Lot卡号
        /// </summary>
        public string? CLOT_NO { get; set; }

        /// <summary>
        /// 抽查数量
        /// </summary>
        public int? CHECK_NUMBER { get; set; }

        /// <summary>
        /// 不良数量
        /// </summary>
        public int? CNG_NUMBER { get; set; }

        /// <summary>
        /// 不良率
        /// </summary>
        public string? CNG_RATE { get; set; }

        /// <summary>
        /// 品质部判定
        /// </summary>
        public string? CQC_RULE { get; set; }

        /// <summary>
        /// 严重程度(品质部认为的严重程度)
        /// </summary>
        public string? CQC_LEVEL { get; set; }

        /// <summary>
        /// 责任归属
        /// </summary>
        public string? CQC_CRES_BELONG { get; set; }

        /// <summary>
        /// 责任归属其他描述
        /// </summary>
        public string? CQC_CRES_BELONG_OTHER { get; set; }

        /// <summary>
        /// 处理意见
        /// </summary>
        public string? CQC_VIEW { get; set; }

        /// <summary>
        /// 品质审核人意见
        /// </summary>
        public string? CQC_CONFIRM_REMARK { get; set; }

        /// <summary>
        /// 品质主管确认
        /// </summary>
        public string? CQC_CSUPERVISE_MAN { get; set; }

        /// <summary>
        /// 品质主管确认时间
        /// </summary>
        public DateTime? CQC_CSUPERVISE_TIME { get; set; }

        /// <summary>
        /// 工艺部跟进：(含返修方法)
        /// </summary>
        public string? GY_REMARK { get; set; }

        /// <summary>
        /// 工艺部确认人(工艺工程师)
        /// </summary>
        public string? GY_CONFIRM_MAN { get; set; }

        /// <summary>
        /// 工艺部确认时间
        /// </summary>
        public DateTime? GY_CONFIRM_TIME { get; set; }

        /// <summary>
        /// 工艺部主管确认
        /// </summary>
        public string? GY_CSUPERVISE_MAN { get; set; }

        /// <summary>
        /// 工艺部主管确认时间
        /// </summary>
        public DateTime? GY_CSUPERVISE_TIME { get; set; }

        /// <summary>
        /// 分析人(责任部门(原因分析))
        /// </summary>
        public string? CRES_CONFIRM_MAN { get; set; }

        /// <summary>
        /// 分析人确认时间(责任部门(原因分析))
        /// </summary>
        public DateTime? CRES_CONFIRM_TIME { get; set; }

        /// <summary>
        /// 改善措施确定(纠正和预防措施)
        /// </summary>
        public string? CACTION_RULE { get; set; }

        /// <summary>
        /// 责任工序主管(改善措施确定)
        /// </summary>
        public string? CACTION_CRES_SUPERVISE { get; set; }

        /// <summary>
        /// 责任工序主管确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_CRES_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 工艺部(改善措施确定)
        /// </summary>
        public string? CACTION_GY_SUPERVISE { get; set; }

        /// <summary>
        /// 工艺部确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_GY_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_TIME { get; set; }

        /// <summary>
        /// 责任工序经理(改善措施确定)
        /// </summary>
        public string? CACTION_CRES_MANAGE { get; set; }

        /// <summary>
        /// 责任工序经理确认时间(改善措施确定)
        /// </summary>
        public DateTime? CACTION_CRES_MANAGE_TIME { get; set; }

        /// <summary>
        /// 跟进验证（品质部）
        /// </summary>
        public string? CQC_FOLLOW_UP { get; set; }

        /// <summary>
        /// 编号(跟进验证（品质部）)
        /// </summary>
        public string? CQC_FOLLOW_UP_NO { get; set; }

        /// <summary>
        /// 描述(跟进验证（品质部）)
        /// </summary>
        public string? CQC_FOLLOW_UP_REMARK { get; set; }

        /// <summary>
        /// 跟进人（品质部）
        /// </summary>
        public string? CQC_FOLLOW_UP_MAN { get; set; }

        /// <summary>
        /// 跟进人确认（品质部）
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_MAN_TIME { get; set; }

        /// <summary>
        /// 单位主管（跟进验证，品质部）
        /// </summary>
        public string? CQC_FOLLOW_UP_SUPERVISE { get; set; }

        /// <summary>
        /// 单位主管确认时间（跟进验证，品质部）
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 跟进验证日期
        /// </summary>
        public DateTime? CQC_FOLLOW_UP_TIME { get; set; }

        /// <summary>
        /// 计划部审批意见
        /// </summary>
        public string? CAUDITMSG_JH { get; set; }

        /// <summary>
        /// 采购部审批意见
        /// </summary>
        public string? CAUDITMSG_CG { get; set; }

        /// <summary>
        /// 记录保存年数
        /// </summary>
        public int? SAVE_TIME { get; set; }

        /// <summary>
        /// 不合格品表单编号
        /// </summary>
        public string? CNG_NO { get; set; }

        /// <summary>
        /// 当前流程
        /// </summary>
        public string? Flow_NO {  get; set; }

        /// <summary>
        /// 缺陷类型
        /// </summary>
        public string? CDEFAULT_TYPE { get; set; }

        /// <summary>
        /// 责任主管(原因分析（责任部门）)
        /// </summary>
        public string? CRES_SUPERVISE { get; set; }

        /// <summary>
        /// 责任主管确认时间(原因分析（责任部门）)
        /// </summary>
        public DateTime? CRES_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 责任归属人(责任归属确认)
        /// </summary>
        public string? CRES_HAVE_MAN { get; set; }

        /// <summary>
        /// 责任归属人确认时间(责任归属确认)
        /// </summary>
        public DateTime? CRES_HAVE_MAN_TIME { get; set; }

        /// <summary>
        /// 责任归属主管(责任归属确认)
        /// </summary>
        public string? CRES_HAVE_SUPERVISE { get; set; }

        /// <summary>
        /// 单位(不合格品单位)
        /// </summary>
        public string? CUNIT { get; set; }

        /// <summary>
        /// 特采申请单编号
        /// </summary>
        public long? SBA_ID { get; set; }

        /// <summary>
        /// 特采申请单
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_QC_SPECIAL_BUY_APPLICATION_DATA TBL_QC_SPECIAL_BUY_APPLICATION_DATA { get; set; } = new TBL_QC_SPECIAL_BUY_APPLICATION_DATA();


    }
}
