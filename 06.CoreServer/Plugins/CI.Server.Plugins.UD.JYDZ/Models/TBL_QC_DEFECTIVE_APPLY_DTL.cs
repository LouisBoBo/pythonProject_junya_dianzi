using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_QC_DEFECTIVE_APPLY_DTL
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_APPLY_DTL")]
    public class TBL_QC_DEFECTIVE_APPLY_DTL : ModelBase
    {
	
        /// <summary>
        /// 主表明细关联ID
        /// </summary>
        public long? APPLYID { get; set; }
    	
        /// <summary>
        /// 不合格品编号
        /// </summary>
        public string? UN_NO { get; set; }
    	
        /// <summary>
        /// 产品型号
        /// </summary>
        public string? CITEM_NO { get; set; }
    	
        /// <summary>
        /// 客户编码
        /// </summary>
        public string? CCUST_CODE { get; set; }
    	
        /// <summary>
        /// 缺陷类型
        /// </summary>
        public string? CDEFAULT_TYPE { get; set; }
    	
        /// <summary>
        /// 缺陷数量
        /// </summary>
        public string? UN_QTY { get; set; }
    	
        /// <summary>
        /// 工序编号
        /// </summary>
        public string? CPROCESS_NO { get; set; }
    	
        /// <summary>
        /// 工序名称
        /// </summary>
        public string? CPROCESS_NAME { get; set; }
    	
        /// <summary>
        /// 班次
        /// </summary>
        public string? CSHIFT_NO { get; set; }
    	
        /// <summary>
        /// 状态 0 未锁 1 锁定
        /// </summary>
        public string? CSTATUS { get; set; }
    	
        /// <summary>
        /// 问题描述
        /// </summary>
        public string? ERROR_MSG { get; set; }
    	
        /// <summary>
        /// 当前流程
        /// </summary>
        public string? Flow_NO { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CAPPLICANT_MAN { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public DateTime? CAPPLICANT_TIME { get; set; }
    	
        /// <summary>
        /// 异常严重程度 0一般 1中度 2重度
        /// </summary>
        public int? CSEVERITY_LEVEL { get; set; }
    	
        /// <summary>
        /// 是否开卡
        /// </summary>
        public int? CIS_CAR { get; set; }
    	
        /// <summary>
        /// 涉及范围:当前工序产品
        /// </summary>
        public int? CUN_RANGE_Current { get; set; }
    	
        /// <summary>
        /// 涉及范围:前工序产品
        /// </summary>
        public int? CUN_RANGE_Before { get; set; }
    	
        /// <summary>
        /// 涉及范围:后工序产品
        /// </summary>
        public int? CUN_RANGE_After { get; set; }
    	
        /// <summary>
        /// 涉及范围:库存品
        /// </summary>
        public int? CUN_RANGE_Stock { get; set; }
    	
        /// <summary>
        /// 涉及范围:客户端产品
        /// </summary>
        public int? CUN_RANGE_Clent { get; set; }
    	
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
        /// 责任工序ME
        /// </summary>
        public string? CRESME { get; set; }
    	
        /// <summary>
        /// ME确认时间
        /// </summary>
        public DateTime? CRESME_TIME { get; set; }
    	
        /// <summary>
        /// 责任工序QE
        /// </summary>
        public int? CRESQE { get; set; }
    	
        /// <summary>
        /// QE确认时间
        /// </summary>
        public DateTime? CRESQE_TIME { get; set; }
    	
        /// <summary>
        /// 责任工序主管
        /// </summary>
        public string? CRES_SUPERVISE { get; set; }
    	
        /// <summary>
        /// 责任工序主管确认时间
        /// </summary>
        public DateTime? CRES_SUPERVISE_TIME { get; set; }
    	
        /// <summary>
        /// 不良品判断  0:UAT 1:修理 2:返工 3: 报废
        /// </summary>
        public int? CUN_DETERMINE_CHECK { get; set; }
    	
        /// <summary>
        /// 最终确认:返工是否ok
        /// </summary>
        public int? CFINAL_Rerun { get; set; }
    	
        /// <summary>
        /// 最终确认:返工板类型
        /// </summary>
        public string? CFINAL_RerunType { get; set; }
    	
        /// <summary>
        /// 最终确认:维修是否OK
        /// </summary>
        public int? CFINAL_Repair { get; set; }
    	
        /// <summary>
        /// 最终确认:维修板类型
        /// </summary>
        public string? CFINAL_RepairType { get; set; }
    	
        /// <summary>
        /// 最终确认:UAI/OK
        /// </summary>
        public int? CFINAL_UAI { get; set; }
    	
        /// <summary>
        /// 最终确认:UAI板类型
        /// </summary>
        public string? CFINAL_UAI_Type { get; set; }
    	
        /// <summary>
        /// 最终确认:报废
        /// </summary>
        public int? CFINAL_Scrap { get; set; }
    	
        /// <summary>
        /// 最终确认:报废板类型
        /// </summary>
        public string? CFINAL_Scrap_Type { get; set; }
    	
        /// <summary>
        /// 最终确认:独立标识线
        /// </summary>
        public int? CFINAL_IND { get; set; }
    	
        /// <summary>
        /// 最终确认:分开包装
        /// </summary>
        public int? CFINAL_SEP_PACKAGE { get; set; }
    	
        /// <summary>
        /// 最终确认:内外标签标记
        /// </summary>
        public int? CFINAL_NW_PACKAGE { get; set; }
    	
        /// <summary>
        /// 最终确认人
        /// </summary>
        public string? CFINAL_CONFIRM_MAN { get; set; }
    	
        /// <summary>
        /// 最终确认时间
        /// </summary>
        public DateTime? CFINAL_CONFIRM_TIME { get; set; }
    	
        /// <summary>
        /// 品质审核人
        /// </summary>
        public string? CQC_AUDIT_MAN { get; set; }
    	
        /// <summary>
        /// 品质审核时间
        /// </summary>
        public DateTime? CQC_AUDIT_TIME { get; set; }
    	
        /// <summary>
        /// 验证措施:0 无效 1有效
        /// </summary>
        public int? CVERI_MSG_YN { get; set; }
    	
        /// <summary>
        /// 验证措施理由
        /// </summary>
        public string? CVERI_MSG_Info { get; set; }
    	
        /// <summary>
        /// 验证措施是否标准化
        /// </summary>
        public int? CVERI_MSG_Stan { get; set; }
    	
        /// <summary>
        /// 品质审核2
        /// </summary>
        public string? CRESQE_Agin { get; set; }
    	
        /// <summary>
        /// 品质审核2时间
        /// </summary>
        public DateTime? CRESQE_Agin_Time { get; set; }
    	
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
        /// 
        /// </summary>
        public string? CCYLE { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? UN_Rate { get; set; }
    	
    } 
}
