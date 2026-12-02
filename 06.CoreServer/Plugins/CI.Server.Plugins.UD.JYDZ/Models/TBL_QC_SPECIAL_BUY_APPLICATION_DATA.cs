using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 特采申请单表
    /// </summary>
    [SugarTable("TBL_QC_SPECIAL_BUY_APPLICATION_DATA")]
    public class TBL_QC_SPECIAL_BUY_APPLICATION_DATA : ModelBase
    {

        /// <summary>
        /// 特采申请单编号
        /// </summary>
        public string? SBA_NO { get; set; }

        /// <summary>
        /// 特采申请单名称
        /// </summary>
        public string? SBA_NAME { get; set; }

        /// <summary>
        /// 客户代码
        /// </summary>
        public string? CUST_CODE { get; set; }

        /// <summary>
        /// 工序编号
        /// </summary>
        public string? CPROCESS_NO { get; set; }

        /// <summary>
        /// 工序名称
        /// </summary>
        public string? CPROCESS_NAME { get; set; }

        /// <summary>
        /// 责任工序编号
        /// </summary>
        public string? CACTION_CRES_NO { get; set; }

        /// <summary>
        /// 责任工序名称
        /// </summary>
        public string? CACTION_CRES_NAME { get; set; }

        /// <summary>
        /// 责任工序备注(责任工序名称)
        /// </summary>
        public string? CACTION_CRES_NAME_REMARK { get; set; }

        /// <summary>
        /// 生产料号
        /// </summary>
        public string? CJOB_NAME { get; set; }

        /// <summary>
        /// 周期
        /// </summary>
        public decimal? CYCLE { get; set; }

        /// <summary>
        /// 不良数量
        /// </summary>
        public int? CNG_NUMBER { get; set; }

        /// <summary>
        /// 不良数量备注(不良数量)
        /// </summary>
        public string? CNG_REMARK { get; set; }

        /// <summary>
        /// 缺陷名称
        /// </summary>
        public string? CDEFAULT_NAME { get; set; }

        /// <summary>
        /// 缺陷描述
        /// </summary>
        public string? CDEFAULT_REMARK { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string? CAPPLICANT_MAN { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime? CAPPLICANT_TIME { get; set; }

        /// <summary>
        /// 申请备注
        /// </summary>
        public string? CAPPLICANT_REMARK { get; set; }

        /// <summary>
        /// 品质部判定
        /// </summary>
        public string? CQC_RULE { get; set; }

        /// <summary>
        /// 补充意见(品质审核补充意见)
        /// </summary>
        public string? CQC_REMARK { get; set; }

        /// <summary>
        /// 品质审核人
        /// </summary>
        public string? CQC_AUDIT_MAN { get; set; }

        /// <summary>
        /// 品质审核时间
        /// </summary>
        public DateTime? CQC_AUDIT_TIME { get; set; }

        /// <summary>
        /// 原因分析(责任工序)
        /// </summary>
        public string? CCAUSE_ANALYSIS { get; set; }

        /// <summary>
        /// 责任工序主管(原因分析)
        /// </summary>
        public string? CACTION_CRES_SUPERVISE { get; set; }

        /// <summary>
        /// 责任工序主管确认时间(原因分析)
        /// </summary>
        public DateTime? CACTION_CRES_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 纠正改善措施
        /// </summary>
        public string? CACTION { get; set; }

        /// <summary>
        /// 责任工序主管(纠正改善措施)
        /// </summary>
        public string? CACTION_SUPERVISE { get; set; }

        /// <summary>
        /// 责任工序主管确认时间(纠正改善措施)
        /// </summary>
        public DateTime? CACTION_SUPERVISE_TIME { get; set; }

        /// <summary>
        /// 板边划线(特采品标识)
        /// </summary>
        public string? TAG_SCRIBE { get; set; }

        /// <summary>
        /// 板边划线备注(特采品标识)
        /// </summary>
        public string? TAG_SCRIBE_REMARK { get; set; }

        /// <summary>
        /// 成品外箱标识(特采品标识)
        /// </summary>
        public string? TAG_OUTER_BOX { get; set; }

        /// <summary>
        /// 成品外箱标识备注(特采品标识)
        /// </summary>
        public string? TAG_OUTER_BOX_REMARK { get; set; }

        /// <summary>
        /// 跟进及其效果确认(FQC)
        /// </summary>
        public string? FQC_REMARK { get; set; }

        /// <summary>
        /// FQC确认
        /// </summary>
        public string? FQC_CONFIRM_MAN { get; set; }

        /// <summary>
        /// FQC确认时间
        /// </summary>
        public DateTime? FQC_CONFIRM_MAN_TIME { get; set; }

        /// <summary>
        /// 品质部审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_PZ { get; set; }

        /// <summary>
        /// 品质部审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_PZ_MAN { get; set; }

        /// <summary>
        /// 品质部审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_PZ_MAN_TIME { get; set; }

        /// <summary>
        /// 生产部审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_SC { get; set; }

        /// <summary>
        /// 生产部审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_SC_MAN { get; set; }

        /// <summary>
        /// 生产部审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_SC_MAN_TIME { get; set; }

        /// <summary>
        /// 工艺部审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_GY { get; set; }

        /// <summary>
        /// 工艺部审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_GY_MAN { get; set; }

        /// <summary>
        /// 工艺部审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_GY_MAN_TIME { get; set; }

        /// <summary>
        /// 计划部审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_JH { get; set; }

        /// <summary>
        /// 计划部审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_JH_MAN { get; set; }

        /// <summary>
        /// 计划部审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_JH_MAN_TIME { get; set; }

        /// <summary>
        /// 工程部审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_GC { get; set; }

        /// <summary>
        /// 工程部审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_GC_MAN { get; set; }

        /// <summary>
        /// 工程部审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_GC_MAN_TIME { get; set; }

        /// <summary>
        /// 品质部售后审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_PZSH { get; set; }

        /// <summary>
        /// 品质部售后审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_PZSH_MAN { get; set; }

        /// <summary>
        /// 品质部售后审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_PZSH_MAN_TIME { get; set; }

        /// <summary>
        /// 分管领导1审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_FG { get; set; }

        /// <summary>
        /// 分管领导1审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_FG_MAN { get; set; }

        /// <summary>
        /// 分管领导1审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_FG_MAN_TIME { get; set; }

        /// <summary>
        /// 分管领导2审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_FGLD { get; set; }

        /// <summary>
        /// 分管领导2审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_FGLD_MAN { get; set; }

        /// <summary>
        /// 分管领导2审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_FGLD_MAN_TIME { get; set; }

        /// <summary>
        /// 总经理审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_ZJL { get; set; }

        /// <summary>
        /// 总经理审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_ZJL_MAN { get; set; }

        /// <summary>
        /// 总经理审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_ZJL_MAN_TIME { get; set; }

        /// <summary>
        /// 市场管理中心审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_SCGLZX { get; set; }

        /// <summary>
        /// 市场管理中心审批人(会签部门)
        /// </summary>
        public string? CAUDITMSG_SCGLZX_MAN { get; set; }

        /// <summary>
        /// 市场管理中心审批人审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_SCGLZX_MAN_TIME { get; set; }

        /// <summary>
        /// 常务副总裁审批意见(会签部门)
        /// </summary>
        public string? CAUDITMSG_CWFZC { get; set; }

        /// <summary>
        /// 常务副总裁审批(会签部门)
        /// </summary>
        public string? CAUDITMSG_CWFZC_MAN { get; set; }

        /// <summary>
        /// 常务副总裁审批时间(会签部门)
        /// </summary>
        public DateTime? CAUDITMSG_CWFZC_MAN_TIME { get; set; }

    }
}
