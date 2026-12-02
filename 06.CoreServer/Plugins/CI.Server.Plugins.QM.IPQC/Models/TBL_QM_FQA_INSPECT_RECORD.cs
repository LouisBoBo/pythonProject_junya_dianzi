using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{  
    /// <summary>
    /// TBL_QM_FQA_INSPECT_RECORD
    /// </summary>
    [SugarTable("TBL_QM_FQA_INSPECT_RECORD")]
    public class TBL_QM_FQA_INSPECT_RECORD : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public string? CINSPECT_CODE { get; set; }
    	
        /// <summary>
        /// 1:通用模板 2：自定义模板
        /// </summary>
        public int CINSPECT_TYPE { get; set; }
    	
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }
    	
        /// <summary>
        /// 工序ID
        /// </summary>
        public long CPROCESS_ID { get; set; }
    	
        /// <summary>
        /// 工单号
        /// </summary>
        public string CSCAN_BARCODE { get; set; }
    	
        /// <summary>
        /// 料号ID
        /// </summary>
        public long CITEM_ID { get; set; }

        /// <summary>
        /// 批量数(只对FQA抽检有用)
        /// </summary>
        public decimal CBATCH_QTY { get; set; } = 1;

        /// <summary>
        /// 抽检数量(只对FQA抽检有用)
        /// </summary>
        public decimal CINSPECT_QTY { get; set; } = 1;
    	
        /// <summary>
        /// 客户编号
        /// </summary>
        public string CUSTOMER_CODE { get; set; }
    	
        /// <summary>
        /// 检验时间
        /// </summary>
        public DateTime CINSPECT_TIME { get; set; }
    	
        /// <summary>
        /// 检验人姓名
        /// </summary>
        public string CINSPECT_USER_NAME { get; set; }
    	
        /// <summary>
        /// A：白班 B：晚班
        /// </summary>
        public string CSHIFT { get; set; }
    	
        /// <summary>
        /// 检验日期
        /// </summary>
        public DateTime CINSPECT_DATE { get; set; }

        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; } = "";

        public string CITEM_VERSION { get; set; } = "";

        /// <summary>
        /// 客户名称
        /// </summary>
        public string CCUSTOMER_NAME { get; set; }

        /// <summary>
        /// 1:ACC 2:REJ
        /// </summary>
        public int CRESULT { get; set; } = 1;

        /// <summary>
        /// 返检结果 1:ACC 2:REJ（只对FAQ抽检有用）
        /// </summary>
        public int CRE_CHK_RESULT { get; set; } = 1;
    	
        /// <summary>
        /// 组长姓名
        /// </summary>
        public string? CCONF_GROUP_LEADER { get; set; }
    	
        /// <summary>
        /// 组长确认时间
        /// </summary>
        public DateTime? CCONF_GROUP_LEADER_TIME { get; set; }
    	
        /// <summary>
        /// 组长确认内容
        /// </summary>
        public string? CCONF_GROUP_LEADER_CONTENT { get; set; }
    	
        /// <summary>
        /// 生产确认
        /// </summary>
        public string? CCONF_PRODUCT { get; set; }
    	
        /// <summary>
        /// 生产确认时间
        /// </summary>
        public DateTime? CCONF_PRODUCT_TIME { get; set; }
    	
        /// <summary>
        /// 生产确认内容
        /// </summary>
        public string? CCONF_PRODUCT_CONTENT { get; set; }
    	
        /// <summary>
        /// 主管确认
        /// </summary>
        public string? CCONF_DIRECTOR { get; set; }
    	
        /// <summary>
        /// 主管确认时间
        /// </summary>
        public DateTime? CCONF_DIRECTOR_TIME { get; set; }
    	
        /// <summary>
        /// 主管确认内容
        /// </summary>
        public string? CCONF_DIRECTOR_CONTENT { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; } = "";

		/// <summary>
		/// 1:待审核 2：已审核
		/// </summary>
		public int CSTATUS { get; set; } = 1;

        public string CCUSTOMER_MODEL { get; set; } = "";
        /// <summary>
        /// 切片检验申请（只有切片报表才有这个值：0-FQA发起申请，1-实验室完成）
        /// </summary>
        public int? CAPPLICATION_STATUS { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CMO_LOT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUST_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_REMARK { get; set; }
        /// <summary>
        /// 判定
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string JUDGE { get; set; }
        /// <summary>
        /// 缺陷名称及数量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string DEFECT_AND_QUANTITY { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUSER_ID { get; set; }
        /// <summary>
        /// 申请人
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string Proposer { get; set; }
        /// <summary>
        /// 申请人部门
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string ProposerORG { get; set; }

    } 
}
