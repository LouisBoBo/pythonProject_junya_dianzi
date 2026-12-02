using SqlSugar;
using CI.Server.Infrastructure;
using System;
namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_MO_QUEUE")]
    public class TBL_MO_QUEUE : ModelBase
    {
        /// <summary>
        /// 排产编号
        /// </summary>
        public string CQUEUE_NO { get; set; }

        /// <summary>
        /// 排产名称
        /// </summary>
        public string CQUEUE_NAME { get; set; }

        /// <summary>
        /// 工单ID
        /// </summary>
        public string CORDER_ID { get; set; }

        /// <summary>
        /// 工艺路线ID
        /// </summary>
        public long? CROUTE_ID { get; set; }

        /// <summary>
        /// 工作中心ID
        /// </summary>
        public long? CWC_ID { get; set; }

        /// <summary>
        /// 顺序
        /// </summary>
        public int? CSEQ { get; set; }

        /// <summary>
        /// 级别
        /// </summary>
        public int? CLEVEL { get; set; }

        /// <summary>
        /// 是否激活
        /// </summary>
        public string CIS_ACTIVE { get; set; }

        /// <summary>
        /// 是否锁定
        /// </summary>
        public string CIS_HOLD { get; set; }

        /// <summary>
        /// 排产状态
        /// </summary>
        public int? CSTATUS { get; set; }

        /// <summary>
        /// 排产日期
        /// </summary>
        public DateTime? CSCHEDULE_DATE { get; set; }

        /// <summary>
        /// 排产数量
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
        /// 是否手工排产
        /// </summary>
        public string CIS_MANUAL { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_VERSION { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get { return CITEM_NO??"" + "-" + CITEM_VERSION ?? ""; } }
    }
}
