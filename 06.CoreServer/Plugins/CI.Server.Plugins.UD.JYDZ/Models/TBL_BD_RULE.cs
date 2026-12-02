using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 编码规则表
    /// </summary>
    [SugarTable("TBL_BD_RULE")]
        public class TBL_BD_RULE : ModelBase
        {
        public string CRULE_NO { get; set; }
        public string CRULE_NAME { get; set; }
        public string CRULE_DESC { get; set; }
        public long CRULE_GROUP_ID { get; set; }
        public string CWARNING_WAY { get; set; }
        public string CWARNING_VALUE { get; set; }

    }
    [SugarTable("TBL_MO")]
    public class TBL_MO : ModelBase
    {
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
        public string CROUTE_ID { get; set; }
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
        /// 工作中心编号
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 产品编码
        /// </summary>
        public long CITEM_ID { get; set; }
        /// <summary>
        /// 是否手工创建
        /// </summary>
        public string CIS_ACTIVITY { get; set; }
        /// <summary>
        /// 工单状态
        /// </summary>
        public int? CSTATUS { get; set; }
        /// <summary>
        /// 工序代码
        /// </summary>
        public string CPROCESS_ID { get; set; }
        /// <summary>
        /// 工单类型
        /// </summary>
        public string CTYPE_ID { get; set; }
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
        /// 客户编号
        /// </summary>
        public string CUST_CODE { get; set; }
    }
    /// <summary>
    /// 产品规则关联表
    /// </summary>
    [SugarTable("TBL_BD_ITEM_RULE")]
    public class TBL_BD_ITEM_RULE : ModelBase
    {
        public long CITEM_ID { get; set; }
        public string CITEM_RULE_TYPE { get; set; }
        public long CRULE_ID { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int CSEQ { get; set; }
        /// <summary>
        /// 数量
        /// </summary>
        public int CQTY { get; set; }
        public string CREMARK { get; set; }

        /// <summary>
        /// 产品/客户类型(0:客户,1:终端客户,2:产品)
        /// </summary>
        public int CITEM_TYPE { get; set; }
    }
    /// <summary>
    /// 编码规则组
    /// </summary>
    [SugarTable("TBL_BD_RULE_GROUP")]
    public class TBL_BD_RULE_GROUP : ModelBase
    {
        public string CRULE_GROUP_NO { get; set; }
        public string CRULE_GROUP_NAME { get; set; }
        public string CRULE_GROUP_DESC { get; set; }
    }

}
