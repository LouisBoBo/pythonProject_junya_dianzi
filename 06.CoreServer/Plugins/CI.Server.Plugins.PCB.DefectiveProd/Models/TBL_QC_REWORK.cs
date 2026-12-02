using CI.Server.Infrastructure;
using Org.BouncyCastle.Bcpg.OpenPgp;
using SqlSugar;

namespace CI.Server.Plugins.PCB.DefectiveProd
{  
    /// <summary>
    /// TBL_QC_REWORK
    /// </summary>
    [SugarTable("TBL_QC_REWORK")]
    public class TBL_QC_REWORK : ModelBase
    {
	
        /// <summary>
        /// 客户名称
        /// </summary>
        public string CCUSTOMER { get; set; }
    	
        /// <summary>
        /// 工单号
        /// </summary>
        public string CLOT_NO { get; set; }
    	
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
    	
        /// <summary>
        /// 责任工序
        /// </summary>
        public long CRESP_PROCESS_ID { get; set; }
    	
        /// <summary>
        /// 数量
        /// </summary>
        public int CQTY { get; set; }
    	
        /// <summary>
        /// 单位：pnl/set/pcs
        /// </summary>
        public string CUNIT { get; set; }
    	
        /// <summary>
        /// 面积：FT
        /// </summary>
        public decimal CAREA { get; set; }
    	
        /// <summary>
        /// 申请人
        /// </summary>
        public string CAPPLY_NAME { get; set; }
    	
        /// <summary>
        /// 申请时间
        /// </summary>
        public DateTime CAPPLY_DATE { get; set; }
    	
        /// <summary>
        /// 编号
        /// </summary>
        public string CNO { get; set; }
    	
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
        public string CCURR_NODE { get; set; }
    	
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
        public string CSHIFT_NO { get; set; }
    	
        /// <summary>
        /// 责任工序名称
        /// </summary>
        public string CRESP_PROCESS_NAME { get; set; }

        public string CREASON { get; set; }


        ///// <summary>
        ///// 不合格品编号
        ///// </summary>
        //public string DEFECTIVE_NO { get; set; }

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
		/// 返工记录
		/// </summary>
		[SugarColumn(IsIgnore = true)]
		public List<TBL_QC_REWORK_RECORD> RecordList { get; set; }

		/// <summary>
		/// 审批节点
		/// </summary>
		[SugarColumn(IsIgnore = true)]
		public List<TBL_QC_REWORK_NODE> ReworkNodeList { get; set; }


        [SugarColumn(IsIgnore = true)]
        public string BOARD_TYPE { get; set; }
    }
}
