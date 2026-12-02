using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_MO")]
    public class TBL_MO : ModelBase
    {
        //public string CORDER_NO { get; set; }
        //public string CSOURCE_ORDER_NO { get; set; }
        //public long? CROUTE_ID { get; set; }
        //public DateTime? CORDER_DATETIME { get; set; }
        //public string CPARENT_ID { get; set; }
        //public string CMO_LOT { get; set; }
        //public int? CSEQ { get; set; }
        //public long? CWC_ID { get; set; }
        //public long? CITEM_ID { get; set; }
        //public string CIS_ACTIVITY { get; set; }
        //public int? CSTATUS { get; set; }
        //public long? CPROCESS_ID { get; set; }
        //public long? CTYPE_ID { get; set; }
        //public decimal CPLAN_QTY { get; set; }
        //public decimal? CSCHEDULE_QTY { get; set; }
        //public decimal? CCOMPLETED_QTY { get; set; }
        //public DateTime? CPLAN_START_TIME { get; set; }
        //public DateTime? CPLAN_END_TIME { get; set; }
        //public DateTime? CACTULA_START_TIME { get; set; }
        //public DateTime? CACTULA_END_TIME { get; set; }
        //public string CSO_DTL_ID { get; set; }
        //public string CIS_MANUAL { get; set; }
        //public int? CLEVEL { get; set; }
        //public string CSOURCE_ID { get; set; }
        //public string CREMARK { get; set; }
        /// <summary>
        /// 工单日期
        /// </summary>
        public DateTime? CORDER_DATETIME { get; set; }
        /// <summary>
        /// 父级工单编号
        /// </summary>
        public string CPARENT_ID { get; set; }
        /// <summary>
        /// 工单批次
        /// </summary>
        public string CMO_LOT { get; set; }
        /// <summary>
        /// 工单批次中的顺序
        /// </summary>
        public int? CSEQ { get; set; }
        /// <summary>
        /// 是否手工创建
        /// </summary>
        public string CIS_ACTIVITY { get; set; }
        /// <summary>
        /// 工单状态
        /// </summary>
        public int? CSTATUS { get; set; }
        /// <summary>
        /// 计划数量
        /// </summary>
        public decimal? CPLAN_QTY { get; set; }
        /// <summary>
        /// 已排产数量
        /// </summary>
        public decimal? CSCHEDULE_QTY { get; set; }
        /// <summary>
        /// 完工数量
        /// </summary>
        public decimal? CCOMPLETED_QTY { get; set; }
        /// <summary>
        /// 预计生产时间
        /// </summary>
        public DateTime? CPLAN_START_TIME { get; set; }
        /// <summary>
        /// 预计完成时间
        /// </summary>
        public DateTime? CPLAN_END_TIME { get; set; }
        /// <summary>
        /// 实际生产时间
        /// </summary>
        public DateTime? CACTULA_START_TIME { get; set; }
        /// <summary>
        /// 实际完成时间
        /// </summary>
        public DateTime? CACTULA_END_TIME { get; set; }
        /// <summary>
        /// 销售单号
        /// </summary>
        public string CSO_DTL_ID { get; set; }
        /// <summary>
        /// 是否手工创建
        /// </summary>
        public string CIS_MANUAL { get; set; }
        /// <summary>
        /// 级别
        /// </summary>
        public int? CLEVEL { get; set; }
        /// <summary>
        /// 来源ID
        /// </summary>
        public string CSOURCE_ID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        /// <summary>
        /// 工单编号
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 工单编号
        /// </summary>
        public string CSOURCE_ORDER_NO { get; set; }
        /// <summary>
        /// 工艺路线ID
        /// </summary>
        public long? CROUTE_ID { get; set; }
        /// <summary>
        /// 工作中心编号
        /// </summary>
        public long? CWC_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 工序代码
        /// </summary>
        public long? CPROCESS_ID { get; set; }
        /// <summary>
        /// 工单类型
        /// </summary>
        public long? CTYPE_ID { get; set; }

        public string CCUST_ORDER { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CITEM_VERSION { get; set; } = "";

		[SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUSTOMER_CODE { get; set; }

        // 客户料号
        [SugarColumn(IsIgnore = true)]
        public string CCUSTOMER_MODEL { get; set; } = "";

        //当前工序名称
        [SugarColumn(IsIgnore = true)]
        public string CurrentProcessName { get; set; } = "";

		[SugarColumn(IsIgnore = true)]
		public long CurrentProcessId { get; set; } = 0;


		public string CUST_CODE { get; set; }
    }

	public class WIP_CenterInfo
	{
		public string FlowCardNo { get; set; }
		public string CPROCESS_NAME { get; set; }
        public long CPROCESS_ID { get; set; } = 0;

    }
}