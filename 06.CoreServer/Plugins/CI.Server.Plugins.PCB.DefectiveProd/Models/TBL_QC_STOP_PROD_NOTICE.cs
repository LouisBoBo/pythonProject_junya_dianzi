using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_STOP_PROD_NOTICE
    /// </summary>
    [SugarTable("TBL_QC_STOP_PROD_NOTICE")]
    public class TBL_QC_STOP_PROD_NOTICE : ModelBase
    {
	
        /// <summary>
        /// 责任工序ID,关联tbl_bd_func_four_conf
        /// </summary>
        public long CRESP_PROCESS_ID { get; set; }

        /// <summary>
        /// 申请人
        /// </summary>
        public string CAPPLY_NAME { get; set; } = "";
    	
        /// <summary>
        /// 发生时间
        /// </summary>
        public DateTime CAPPLY_DATE { get; set; }

        /// <summary>
        /// 编号
        /// </summary>
        public string CNO { get; set; } = "";
    	
        /// <summary>
        /// 0:未提交 1:审批中 2：审批完成
        /// </summary>
        public int CCURR_STATUS { get; set; } =0;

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
        /// 发生部门编号
        /// </summary>
        public string COCCUR_PROCESS_NO { get; set; } = "";
    	
        /// <summary>
        /// 申请工序
        /// </summary>
        public string COCCUR_PROCESS_NAME { get; set; } = "";

		/// <summary>
		/// 暂停种类 01:参数异常 02：品质异常 03：设备异常  04：客户原因
		/// </summary>
		public string CCATEGORY { get; set; } = "";

		/// <summary>
		/// 暂停种类 01:参数异常 02：品质异常 03：设备异常  04：客户原因
		/// </summary>
		public string CCATEGORY_NAME { get; set; } = "";

		/// <summary>
		/// 批量数
		/// </summary>
		public int CQTY { get; set; }
    	
        /// <summary>
        /// 不良数
        /// </summary>
        public int CNG_QTY { get; set; }
    	
        /// <summary>
        /// 不良率
        /// </summary>
        public decimal CNG_RATE { get; set; }
    	
        /// <summary>
        /// 停产说明
        /// </summary>
        public string CSTOP_DESC { get; set; } = "";
    	
        /// <summary>
        /// 不合格说明
        /// </summary>
        public string CGN_DESC { get; set; } = "";  
    	
        /// <summary>
        /// 受影响料号
        /// </summary>
        public string CITEM_NOS { get; set; } = "";
    	
        /// <summary>
        /// 生产确认人
        /// </summary>
        public string CSC_CONFIRM_MAN { get; set; } = "";
    	
        /// <summary>
        /// 生产确认人
        /// </summary>
        public string CSC_CONFIRM_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 生产确认时间
        /// </summary>
        public DateTime? CSC_CONFIRM_DATE { get; set; }
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_CONFIRM_MAN { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_CONFIRM_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认时间
        /// </summary>
        public DateTime? CGY_CONFIRM_DATE { get; set; }
    	
        /// <summary>
        /// 品质审核人
        /// </summary>
        public string CPZ_EXAMINE_MAN { get; set; } = "";
    	
        /// <summary>
        /// 品质审核人
        /// </summary>
        public string CPZ_EXAMINE_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 品质审核时间
        /// </summary>
        public DateTime? CPZ_EXAMINE_DATE { get; set; }

		/// <summary>
		/// 品质审核人
		/// </summary>
		public string CPZ_APPROVE_MAN { get; set; } = "";

		/// <summary>
		/// 品质审核人
		/// </summary>
		public string CPZ_APPROVE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 品质审核时间
		/// </summary>
		public DateTime? CPZ_APPROVE_DATE { get; set; }

		/// <summary>
		/// 改善或临时对策
		/// </summary>
		public string CTEMP_SCHEME { get; set; } = "";
    	
        /// <summary>
        /// 预计完成时间
        /// </summary>
        public DateTime? CPRE_FINISH_DATE { get; set; }

		/// <summary>
		/// 临时方案确认人
		/// </summary>
		public string CSCHEME_IN_MAN { get; set; } = "";

		/// <summary>
		/// 临时方案确认人
		/// </summary>
		public string CSCHEME_IN_USER_NAME { get; set; } = "";

		/// <summary>
		/// 临时方案确认时间
		/// </summary>
		public DateTime? CSCHEME_IN_DATE { get; set; }

		/// <summary>
		/// 临时方案审核人
		/// </summary>
		public string CSCHEME_EXAMINE_MAN { get; set; } = "";

		/// <summary>
		/// 临时方案审核人
		/// </summary>
		public string CSCHEME_EXAMINE_USER_NAME { get; set; } = "";

		/// <summary>
		/// 临时方案审核时间
		/// </summary>
		public DateTime? CSCHEME_EXAMINE_DATE { get; set; }

		/// <summary>
		/// 长期有效纠正措施
		/// </summary>
		public string CCORRECT_SCHEME { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_IN_MAN { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认人
        /// </summary>
        public string CGY_IN_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 工艺确认时间
        /// </summary>
        public DateTime? CGY_IN_DATE { get; set; }
    	
        /// <summary>
        /// 工艺审核人
        /// </summary>
        public string CGY_EXAMINE_MAN { get; set; } = "";
    	
        /// <summary>
        /// 工艺审核人
        /// </summary>
        public string CGY_EXAMINE_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 工艺审核时间
        /// </summary>
        public DateTime? CGY_EXAMINE_DATE { get; set; }
    	
        /// <summary>
        /// IPQA效果确认
        /// </summary>
        public string CIPQA_CONFIRM { get; set; } = "";
    	
        /// <summary>
        /// IPQA录入人
        /// </summary>
        public string CIPQA_IN_MAN { get; set; } = "";
    	
        /// <summary>
        /// IPQA录入人
        /// </summary>
        public string CIPQA_IN_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// IPQA录入时间
        /// </summary>
        public DateTime? CIPQA_IN_DATE { get; set; }
    	
        /// <summary>
        /// IPQA审核
        /// </summary>
        public string CIPQA_EXAMINE_MAN { get; set; } = "";
    	
        /// <summary>
        /// IPQA审核
        /// </summary>
        public string CIPQA_EXAMINE_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// IPQA审核时间
        /// </summary>
        public DateTime? CIPQA_EXAMINE_DATE { get; set; }
    	
        /// <summary>
        /// 改善后生产状况
        /// </summary>
        public string CQA_PROD_STATUS { get; set; } = "";
    	
        /// <summary>
        /// QA记录人
        /// </summary>
        public string CQA_IN_MAN { get; set; } = "";
    	
        /// <summary>
        /// QA记录人
        /// </summary>
        public string CQA_IN_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// QA记录时间
        /// </summary>
        public DateTime? CQA_IN_DATE { get; set; }
    	
        /// <summary>
        /// QA审核
        /// </summary>
        public string CQA_EXAMINE_MAN { get; set; } = "";
    	
        /// <summary>
        /// QA审核
        /// </summary>
        public string CQA_EXAMINE_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// QA审核时间
        /// </summary>
        public DateTime? CQA_EXAMINE_DATE { get; set; }
    	
        /// <summary>
        /// 恢复生产通知
        /// </summary>
        public string CRESTORE_NOTICE { get; set; } = "";
    	
        /// <summary>
        /// 通知人
        /// </summary>
        public string CRESTORE_IN_MAN { get; set; } = "";
    	
        /// <summary>
        /// 通知人
        /// </summary>
        public string CRESTORE_IN_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 通知时间
        /// </summary>
        public DateTime? CRESTORE_IN_DATE { get; set; }
    	
        /// <summary>
        /// 通知审核人
        /// </summary>
        public string CRESTORE_EXAMINE_MAN { get; set; } = "";
    	
        /// <summary>
        /// 通知审核人
        /// </summary>
        public string CRESTORE_EXAMINE_USER_NAME { get; set; } = "";
    	
        /// <summary>
        /// 通知审核时间
        /// </summary>
        public DateTime? CRESTORE_EXAMINE_DATE { get; set; }


		public string CRESULT { get; set; } = "";
		public string CRESULT_DESC { get; set; } = "";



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
		public List<TBL_QC_STOP_PROD_NOTICE_NODE> SignNodeList { get; set; }

	} 
}
