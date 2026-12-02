using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_EFFECT_PREVENTIVE
    /// </summary>
    [SugarTable("TBL_QC_EFFECT_PREVENTIVE")]
    public class TBL_QC_EFFECT_PREVENTIVE : ModelBase
    {

        /// <summary>
        /// 发布部门编号
        /// </summary>
        public string CINIT_DEPT_NO { get; set; } = "";
    	
        /// <summary>
        /// 发起人
        /// </summary>
        public string CAPPLY_NAME { get; set; } = "";

		/// <summary>
		/// 发文时间
		/// </summary>
		public DateTime CAPPLY_DATE { get; set; }
    	
        /// <summary>
        /// 编号
        /// </summary>
        public string CNO { get; set; } = "";

		/// <summary>
		/// 0:未提交 1:审批中 2：审批完成
		/// </summary>
		public int CCURR_STATUS { get; set; }

		/// <summary>
		/// 当前节点id
		/// </summary>
		public long CCURR_NODE_ID { get; set; }
    	
        /// <summary>
        /// 当前处理节点
        /// </summary>
        public string CCURR_NODE { get; set; } = "";
    	
        /// <summary>
        /// 0:未完成 1：已完成（结案）
        /// </summary>
        public int CIS_FINISH { get; set; }
    	
        /// <summary>
        /// 完成时间
        /// </summary>
        public DateTime CFINISH_TIME { get; set; }
    	
        /// <summary>
        /// A:白班 B：晚班
        /// </summary>
        public string CSHIFT_NO { get; set; } = "";
    	
        /// <summary>
        /// 发起部门
        /// </summary>
        public string CINIT_DEPT { get; set; } = "";    
    	
        /// <summary>
        /// OK/NG
        /// </summary>
        public string CRESULT { get; set; } = "";
    	
        /// <summary>
        /// 处理结果描述
        /// </summary>
        public string CRESULT_DESC { get; set; } = "";
    	
        /// <summary>
        /// 接受部门编号
        /// </summary>
        public string CRECE_DEPT_NO { get; set; } = "";

		/// <summary>
		/// 接受部门
		/// </summary>
		public string CRECE_DEPT { get; set; } = "";
    	
        /// <summary>
        /// 发出原因
        /// </summary>
        public string CREASON { get; set; } = "";
    	
        /// <summary>
        /// 风险数量
        /// </summary>
        public int CRISK_QTY { get; set; }
    	
        /// <summary>
        /// 检查数
        /// </summary>
        public int CSAMPLE_QTY { get; set; }
    	
        /// <summary>
        /// 不良数
        /// </summary>
        public int CDEFECT_QTY { get; set; }
    	
        /// <summary>
        /// 不良率
        /// </summary>
        public decimal CDEFECT_RATE { get; set; }
    	
        /// <summary>
        /// 01：来料 02：第三方审核 03：生产过程 04：目标 05：客户投诉 06：其他 07：退货
        /// </summary>
        public string COCCURRED_PLACE_NO { get; set; } = "";
    	
        /// <summary>
        /// 01：来料 02：第三方审核 03：生产过程 04：目标 05：客户投诉 06：其他 07：退货
        /// </summary>
        public string COCCURRED_PLACE { get; set; } = "";
    	
        /// <summary>
        /// DC
        /// </summary>
        public string CDC { get; set; } = "";
    	
        /// <summary>
        /// 01:致命 02：严重 03:一般
        /// </summary>
        public string CDEFECT_CLASS_NO { get; set; } = "";
    	
        /// <summary>
        /// 01:致命 02：严重 03:一般
        /// </summary>
        public string CDEFECT_CLASS { get; set; } = "";
    	
        /// <summary>
        /// 发生日期
        /// </summary>
        public DateTime COCCURRED_DATE { get; set; }
    	
        /// <summary>
        /// 01：初次 02：再次
        /// </summary>
        public string COCCURRED_CLASS_NO { get; set; } = "";

		/// <summary>
		/// 01：初次 02：再次
		/// </summary>
		public string COCCURRED_CLASS { get; set; } = "";
    	
        /// <summary>
        /// 回复时限
        /// </summary>
        public int CREPLY_TIME { get; set; }
    	
        /// <summary>
        /// 不良现象描述
        /// </summary>
        public string CDEFECT_DESC { get; set; } = "";
    	
        /// <summary>
        /// 责任工序ID,关联tbl_bd_func_four_conf
        /// </summary>
        public long CRESP_PROCESS_ID { get; set; }
    	
        /// <summary>
        /// 责任工序名称
        /// </summary>
        public string CRESP_PROCESS { get; set; } = "";
    	
        /// <summary>
        /// 主导
        /// </summary>
        public string? CLEADERS { get; set; } = "";

		/// <summary>
		/// 成员
		/// </summary>
		public string? CMEMBERS { get; set; } = "";

		/// <summary>
		/// 即时对策
		/// </summary>
		public string? CCONTAINMENTS { get; set; } = "";

		/// <summary>
		/// 责任人
		/// </summary>
		public string? COWNER { get; set; } = "";

		/// <summary>
		/// 责任人账号
		/// </summary>
		public string? COWNER_USER_NAME { get; set; } = "";

		/// <summary>
		/// 日期
		/// </summary>
		public DateTime? COWNER_DATE { get; set; }
    	
        /// <summary>
        /// 审批人
        /// </summary>
        public string? CCHECK_MAN { get; set; } = "";

		/// <summary>
		/// 审批人账号
		/// </summary>
		public string? CCHECK_USER_NAME { get; set; } = "";

		/// <summary>
		/// 审批时间
		/// </summary>
		public DateTime? CCHECK_DATE { get; set; }
    	
        /// <summary>
        /// 核准人
        /// </summary>
        public string? CAPPROVAL_MAN { get; set; } = "";

		/// <summary>
		/// 核准人账号
		/// </summary>
		public string? CAPPROVAL_USER_NAME { get; set; } = "";

		/// <summary>
		/// 核准时间
		/// </summary>
		public DateTime? CAPPROVAL_DATE { get; set; }
    	
        /// <summary>
        /// 审核人（主管）
        /// </summary>
        public string? CEXAMINE_MAN { get; set; } = "";

		/// <summary>
		/// 审核人账号（主管）
		/// </summary>
		public string? CEXAMINE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 审核时间
		/// </summary>
		public DateTime? CEXAMINE_DATE { get; set; }
    	
        /// <summary>
        /// 接受人
        /// </summary>
        public string CRECE_MAN { get; set; } = "";

		/// <summary>
		/// 接受人账号
		/// </summary>
		public string CRECE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 不良发生原因
		/// </summary>
		public string CROOT_REASON { get; set; } = "";

		/// <summary>
		/// 接受人
		/// </summary>
		public string? CROOT_REASON_MAN { get; set; } = "";

		/// <summary>
		/// 接受人账号
		/// </summary>
		public string? CROOT_REASON_USER_NAME { get; set; } = "";

		/// <summary>
		/// 时间
		/// </summary>
		public DateTime? CROOT_REASAON_DATE { get; set; }


    	
        /// <summary>
        /// 不良品流出原因
        /// </summary>
        public string? CCAUSE_FOR_ESCAPE { get; set; } = "";

		/// <summary>
		/// 接受人
		/// </summary>
		public string? CCAUSE_FOR_ESCAPE_MAN { get; set; } = "";

		/// <summary>
		/// 接受人账号
		/// </summary>
		public string? CCAUSE_FOR_ESCAPE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 处理数据
		/// </summary>
		public DateTime? CCAUSE_FOR_ESCAPE_DATE { get; set; }
    	
        /// <summary>
        /// 对相似过程或产品的影响
        /// </summary>
        public string? CSIMILAR_EFFECT { get; set; } = "";

		/// <summary>
		/// 长期对策
		/// </summary>
		public string? CLONG_COUNTERMEASURE { get; set; } = "";

		/// <summary>
		/// 接受人
		/// </summary>
		public string? CLONG_COUNTERMEASURE_MAN { get; set; } = "";

		/// <summary>
		/// 接受人账号
		/// </summary>
		public string? CLONG_COUNTERMEASURE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 处理时间
		/// </summary>
		public DateTime? CLONG_COUNTERMEASURE_DATE { get; set; }
    	
        /// <summary>
        /// 纠正/预防措施
        /// </summary>
        public string? CPREVENTIVE_ACTION { get; set; } = "";

		/// <summary>
		/// 接受人
		/// </summary>
		public string? CPREVENTIVE_ACTION_MAN { get; set; } = "";

		/// <summary>
		/// 接受人账号
		/// </summary>
		public string? CPREVENTIVE_ACTION_USER_NAME { get; set; } = "";

		/// <summary>
		/// 处理时间
		/// </summary>
		public DateTime? CPREVENTIVE_ACTION_DATE { get; set; }
    	
        /// <summary>
        /// 部门经理审核人
        /// </summary>
        public string? CMANAGER_APPROVAL_MAN { get; set; } = "";

		/// <summary>
		/// 部门经理审核账号
		/// </summary>
		public string? CMANAGER_APPROVAL_USER_NAME { get; set; } = "";

		/// <summary>
		/// 部门经理审核时间
		/// </summary>
		public DateTime? CMANAGER_APPROVAL_DATE { get; set; }
    	
        /// <summary>
        /// 纠正/预防措施效果确认
        /// </summary>
        public string? CEFFECT_CONFIRM { get; set; } = "";



		/// <summary>
		/// 是否更新FMEA Y:是 N：否
		/// </summary>
		public string? CIS_UPDATE_FMEA { get; set; } = "";

		/// <summary>
		/// 是否更新控制计划 Y：是 N：否
		/// </summary>
		public string? CIS_UPDATE_CONTROL { get; set; } = "";

        public string CCONFIRM_MAN { get; set; } = "";
        public string CCONFIRM_USER_NAME { get; set; } = "";
        public DateTime? CCONFIRM_DATE { get; set; }

        /// <summary>
        /// 主管
        /// </summary>
        public string? CDIRECTOR_MAN { get; set; } = "";

		/// <summary>
		/// 主管账号
		/// </summary>
		public string? CDIRECTOR_USER_NAME { get; set; } = "";

		/// <summary>
		/// 主管审批时间
		/// </summary>
		public DateTime? CDIRECTOR_DATE { get; set; }
    	
        /// <summary>
        /// 经理
        /// </summary>
        public string? CMANAGR_MAN { get; set; } = "";

		/// <summary>
		/// 经理账号
		/// </summary>
		public string? CMANGER_USER_NAME { get; set; } = "";

		/// <summary>
		/// 经理审批时间
		/// </summary>
		public DateTime? CMANAGER_DATE { get; set; }
    	
        /// <summary>
        /// 品质总监
        /// </summary>
        public string? CCTO_MAN { get; set; } = "";

		/// <summary>
		/// 品质总监账号
		/// </summary>
		public string? CTO_USER_NAME { get; set; } = "";

		/// <summary>
		/// 品质总监审批时间
		/// </summary>
		public DateTime? CTO_DATE { get; set; }

        /// <summary>
        /// 不合格品ID
        /// </summary>
        public long CDEFECTIVE_ID { get; set; } = 0;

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


		[SugarColumn(IsIgnore = true)]
		public string RealName { get; set; } = "";


		/// <summary>
		/// 附件
		/// </summary>
		[SugarColumn(IsIgnore = true)]
		public List<TBL_QC_ATTACHES> AttachList { get; set; }

        /// <summary>
        /// 流转节点
        /// </summary>
		[SugarColumn(IsIgnore = true)]
		public List<TBL_QC_DEAL_NODE> NodeList { get; set; }



	} 
}
