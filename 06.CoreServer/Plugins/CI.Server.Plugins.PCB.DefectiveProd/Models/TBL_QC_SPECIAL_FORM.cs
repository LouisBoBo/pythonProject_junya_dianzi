using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_SPECIAL_FORM
    /// </summary>
    [SugarTable("TBL_QC_SPECIAL_FORM")]
    public class TBL_QC_SPECIAL_FORM : ModelBase
    {

        /// <summary>
        /// 客户代码
        /// </summary>
        public string CCUSTOMER { get; set; } = "";
    	
        /// <summary>
        /// 工单号
        /// </summary>
        public string CLOT_NO { get; set; } = "";

		/// <summary>
		/// 产品型号
		/// </summary>
		public string CITEM_NO { get; set; } = "";

		/// <summary>
		/// 责任工序ID,关联tbl_bd_func_four_conf
		/// </summary>
		public long CRESP_PROCESS_ID { get; set; } 

		/// <summary>
		/// 申请人
		/// </summary>
		public string CAPPLY_NAME { get; set; } = "";

		/// <summary>
		/// 申请时间
		/// </summary>
		public DateTime CAPPLY_DATE { get; set; }
    	
        /// <summary>
        /// 编号
        /// </summary>
        public string CNO { get; set; } = "";

        /// <summary>
        /// 0:未提交 1:审批中 2：审批完成
        /// </summary>
        public int CCURR_STATUS { get; set; } = 0;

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
        /// 责任工序名称
        /// </summary>
        public string CRESP_PROCESS_NAME { get; set; } = "";
    	
        /// <summary>
        /// 申请工序
        /// </summary>
        public string CAPPLY_PROCESS_NO { get; set; }
    	
        /// <summary>
        /// 申请工序
        /// </summary>
        public string CAPPLY_PROCESS_NAME { get; set; } = "";
    	
        /// <summary>
        /// 周期
        /// </summary>
        public string CCYCLE { get; set; } = "";
    	
        /// <summary>
        /// 数量
        /// </summary>
        public int CQTY { get; set; }
    	
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT { get; set; } = "";
    	
        /// <summary>
        /// 缺陷名称
        /// </summary>
        public string CNG_NAME { get; set; } = "";      
    	
        /// <summary>
        /// 缺陷描述
        /// </summary>
        public string CNG_DESC { get; set; } = "";

		/// <summary>
		/// 厂内评估特采放行  Y：是 N：否
		/// </summary>
		public string CPZ_LET_OFF { get; set; } = "0";
    	
        /// <summary>
        /// 客户同意让步接受 Y：是 N：否
        /// </summary>
        public string CPZ_ACCPET { get; set; } = "0";
    	
        /// <summary>
        /// 补充意见
        /// </summary>
        public string CPZ_ADD_COMMENT { get; set; } = "";
    	
        /// <summary>
        /// 品质审核人
        /// </summary>
        public string CPZ_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 品质审核人
        /// </summary>
        public string CPZ_MAN { get; set; } = "";
    	
        /// <summary>
        /// 品质审核时间
        /// </summary>
        public DateTime? CPZ_DATE { get; set; }
    	
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CGY_REASON_ANALY { get; set; } = "";
    	
        /// <summary>
        /// 纠正改善措施
        /// </summary>
        public string CGY_CORR_ACTION { get; set; } = "";
    	
        /// <summary>
        /// 跟进效果确认
        /// </summary>
        public string CFQA_CONFIRM { get; set; } = "";
    	
        /// <summary>
        /// 板边划线 Y:是 N：否
        /// </summary>
        public string CPZ_UNDER_LINE { get; set; } = "";
    	
        /// <summary>
        /// 板边划线描述
        /// </summary>
        public string CPZ_UNDER_LINE_DESC { get; set; } = "";
    	
        /// <summary>
        /// 成品外箱标识 Y:是 N：否
        /// </summary>
        public string CPZ_OUTER_SIGN { get; set; } = "";
    	
        /// <summary>
        /// 成品外箱标识描述
        /// </summary>
        public string CPZ_OUTER_SIGN_DESC { get; set; } = "";
    	
        /// <summary>
        /// FAQ确认人
        /// </summary>
        public string CFQA_MAN { get; set; } = "";
    	
        /// <summary>
        /// FAQ确认时间
        /// </summary>
        public DateTime? CFQA_DATE { get; set; }
    	
        /// <summary>
        /// FAQ确认人
        /// </summary>
        public string CFQA_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_MAN { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认时间
        /// </summary>
        public DateTime? CGY_DATE { get; set; }
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 会审部门
        /// </summary>
        public string CPZ_SIGN_DEPTS { get; set; } = "";

		/// <summary>
		/// 会审部门编号，逗号分割
		/// </summary>
		public string CPZ_SIGN_DEPT_NOS { get; set; } = "";

        /// <summary>
        /// 品质录入人
        /// </summary>
        public string CPZ_USER_NAME_IN { get; set; } = "";

		/// <summary>
		/// 品质录入人
		/// </summary>
		public string CPZ_MAN_IN { get; set; } = "";

		/// <summary>
		/// 品质录入时间
		/// </summary>
		public DateTime? CPZ_DATE_IN { get; set; }

		/// <summary>
		/// 工艺录入人
		/// </summary>
		public string CGY_USER_NAME_IN { get; set; } = "";

		/// <summary>
		/// 工艺录入人
		/// </summary>
		public string CGY_MAN_IN { get; set; } = "";

		/// <summary>
		/// 工艺录入时间
		/// </summary>
		public DateTime? CGY_DATE_IN { get; set; }

		/// <summary>
		/// FQA录入人
		/// </summary>
		public string CFQA_USER_NAME_IN { get; set; } = "";

		/// <summary>
		/// FQA录入人
		/// </summary>
		public string CFQA_MAN_IN { get; set; } = "";

		/// <summary>
		/// FQA录入时间
		/// </summary>
		public DateTime? CFQA_DATE_IN { get; set; }

        public string CRESULT { get; set; } = "";
        public string CRESULT_DESC { get; set; } = "";

        /// <summary>
        /// 不合格品ID
        /// </summary>
        public long CDEFECTIVE_ID { get; set; } = 0;

        /// <summary>
        /// 客户展示
        /// </summary>
        public bool? CSHOWCASE { get; set; }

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
		/// 会签节点
		/// </summary>
		[SugarColumn(IsIgnore = true)]
		public List<TBL_QC_SPECIAL_FORM_NODE> SignNodeList { get; set; }


        /// <summary>
        /// 是否总经理审批
        /// </summary>
        public bool CIS_MANAGER_AUDIT { get; set; }


        /// <summary>
        /// 1:同意 2：退回
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int DealResult { get; set; } = 1;

        /// <summary>
        /// 退回到指定的节点
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string ToNodeName { get; set; }

        /// <summary>
        /// 处理意见
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string DealContent { get; set; } = "";

        [SugarColumn(IsIgnore = true)]
        public string BOARD_TYPE { get; set; }
    } 
}
