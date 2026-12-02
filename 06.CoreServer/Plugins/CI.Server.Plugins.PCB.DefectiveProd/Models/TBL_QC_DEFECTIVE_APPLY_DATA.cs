using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    /// <summary>
    /// 不合格品处理申请单（包括品质确认）
    /// </summary>
    [SugarTable("TBL_QC_DEFECTIVE_APPLY_DATA")]
    public class TBL_QC_DEFECTIVE_APPLY_DATA : ModelBase
    {
        /// <summary>
        /// 发生工序
        /// </summary>
        public string CPROCESS_NAME { get; set; } = "";

        /// <summary>
        /// 工序编号
        /// </summary>
        public string CPROCESS_NO { get; set; }

        /// <summary>
        /// 问题描述
        /// </summary>
        public string ERROR_MSG { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string CAPPLICANT_MAN { get; set; }

        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CAPPLICANT_TIME { get; set; }

        /// <summary>
        /// 主管确认
        /// </summary>
        public string CSUPERVISE_MAN { get; set; }

        /// <summary>
        /// 主管确认时间
        /// </summary>
        public DateTime CSUPERVISE_TIME { get; set; }

        /// <summary>
        /// 申请部门
        /// </summary>
        public string CAPPLICANT_DEPARTMENT { get; set; }

        /// <summary>
        /// 申请部门编号
        /// </summary>
        public string CAPPLICANT_DEPT_NO { get; set; }

        /// <summary>
        /// 异常类型
        /// </summary>

        public string CABNORMAL_TYPE { get; set; }

        /// <summary>
        /// 异常类型其他
        /// </summary>
        public string CABNORMAL_OHTER { get; set; } = "";

        /// <summary>
        /// 不良类型
        /// </summary>
        public string CNG_TYPE { get; set; }

        /// <summary>
        /// 料号/批号
        /// </summary>
        public string CLOT { get; set; }

        /// <summary>
        /// Lot卡号
        /// </summary>
        public string CLOT_NO { get; set; }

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
        public decimal? CNG_RATE { get; set; }

        /// <summary>
        /// 品质部判定
        /// </summary>
        public string CQC_RULE { get; set; } = "";

        /// <summary>
        /// 严重程度(品质部认为的严重程度)
        /// </summary>
        public string CQC_LEVEL { get; set; } = "";

        /// <summary>
        /// 责任归属
        /// </summary>
        public string CQC_CRES_BELONG { get; set; } = "";

        /// <summary>
        /// 记录保存年数
        /// </summary>
        public int CSAVE_TIME { get; set; } = 3;

        /// <summary>
        /// 不合格品表单编号
        /// </summary>
        public string CNG_NO { get; set; } = "";

        /// <summary>
        /// 当前处理节点
        /// </summary>
        public string CCURR_NODE { get; set; } = "未提交";

        /// <summary>
        /// 单位(不合格品单位)
        /// </summary>
        public string CUNIT { get; set; } = "";

        /// <summary>
        /// 特采申请单ID
        /// </summary>
        public long CSBA_ID { get; set; } = 0;

        /// <summary>
        /// car编号
        /// </summary>
        public string CCAR_NO { get; set; } = "";

        /// <summary>
        /// 0:未提交 1:处理中 2：审批中 3：审批完成
        /// </summary>
        public int CCURR_STATUS { get; set; } = 1;

        public long CCURR_NODE_ID { get; set; } = 0;

        /// <summary>
        /// 责任归属：其他
        /// </summary>
        public string COTHER { get; set; }

        /// <summary>
        /// 处理意见
        /// </summary>
        public string CHAND_SUGGEST_ITEM { get; set; }

        /// <summary>
        /// 处理意见明细
        /// </summary>
        public string CHAND_SUGGEST { get; set; }

        /// <summary>
        /// 品质主管确认
        /// </summary>
        public string CSUPERVISE_MAN_PZ { get; set; } = "";

        /// <summary>
        /// 品质主管确认时间
        /// </summary>
        public DateTime? CSUPERVISE_TIME_PZ { get; set; }

        /// <summary>
        /// 品质确认： 0:未确认 1：已确认
        /// </summary>
        public int CIS_CONFIG { get; set; } = 0;

        /// <summary>
        /// 品质主管确认 0:未确认 1：已确认
        /// </summary>
        public int CIS_CONFIG_PZ { get; set; } = 0;

        /// <summary>
        /// 品质确认人
        /// </summary>
        public string CIS_CONFIG_MAN_PZ { get; set; } = "";

        /// <summary>
        /// 品质确认时间
        /// </summary>
        public DateTime? CIS_CONFIG_TIME_PZ { get; set; }

        /// <summary>
        /// 申请所属主管确认结果
        /// </summary>
        public string CCONFIG_RESULT { get; set; } = "";

        /// <summary>
        /// 品质主管确认结果
        /// </summary>
        public string CCONFIG_RESULT_PZ { get; set; } = "";

        /// <summary>
        /// 0:未完成 1：已完成（结案）
        /// </summary>
        public int CIS_FINISH { get; set; } = 0;

        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime CFINISH_TIME { get; set; }

        /// <summary>
        /// 工序ID
        /// </summary>

        public long CPROC_ID { get; set; } = 0;

        /// <summary>
        /// 工序
        /// </summary>
        public string CPROC_NAME { get; set; } = "";

        public string CSHIFT_NO { get; set; } = "A";

        /// <summary>
        /// 是否做纠正预防措施
        /// </summary>
        public bool CIS_DO_PRECAUTION { get; set; }

        ///// <summary>
        ///// 返工单编号
        ///// </summary>
        //public string REWORK_NO { get; set; } = "";

        /// <summary>
        /// 返工单ID
        /// </summary>
        public long CREWORK_ID { get; set; } = 0;

        /// <summary>
        /// 审批节点（待审批列表该字段不为空）
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public TBL_QC_DEAL_NODE ExamineNode { get; set; }

        /// <summary>
        /// 1:保存 2：提交
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int Mode { get; set; } = 1;

        /// <summary>
        /// 发起人
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string ApplyName { get; set; }

        /// <summary>
        /// 附件
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_ATTACHES> AttachList { get; set; }

        /// <summary>
        /// 主体流程——确认结果
        /// </summary>
        public string CCONFIG_RESULT_ZRZG { get; set; } = "";

        /// <summary>
        /// 主体流程——责任主管确认人
        /// </summary>
        public string CCONFIG_RESULT_MAN_ZRZG { get; set; } = "";

        /// <summary>
        /// 主体流程——责任主管确认时间
        /// </summary>
        public DateTime? CCONFIG_RESULT_TIME_ZRZG { get; set; }

        /// <summary>
        ///工艺确认结果
        /// </summary>
        public string CCONFIG_RESULT_GY { get; set; }

        /// <summary>
        /// 主体流程——工艺确认人
        /// </summary>
        public string CCONFIG_RESULT_MAN_GY { get; set; } = "";

        /// <summary>
        /// 主体流程——工艺确认时间
        /// </summary>
        public DateTime? CCONFIG_RESULT_TIME_GY { get; set; }

        /// <summary>
        /// 客户展示
        /// </summary>
        public bool? CSHOWCASE { get; set; }

        /// <summary>
        /// 工艺根据列表
        /// </summary>

        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_DEFECTIVE_GY_FOLLOW_UP> GyFollowUpList { get; set; }

        /// <summary>
        /// 原因分析列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_DEFECTIVE_REASON_ANALY> ReasonAnalyList { get; set; }

        /// <summary>
        /// 品质跟进列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_DEFECTIVE_PZ_FOLLOW_UP> PzFollowUpList { get; set; }

        /// <summary>
        /// 纠正和预防措施列表
        /// </summary>

        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_DEFECTIVE_PRECAUTION> PrecautionList { get; set; }

        /// <summary>
        /// 审批列表
        /// </summary>

        [SugarColumn(IsIgnore = true)]
        public List<TBL_QC_DEFECTIVE_EXAMINE> ExamineList { get; set; }

        /// <summary>
        /// 下一个节点处理人
        /// </summary>

        [SugarColumn(IsIgnore = true)]
        public VM_ROLE_EMP NextDealEmp { get; set; }
    }
}