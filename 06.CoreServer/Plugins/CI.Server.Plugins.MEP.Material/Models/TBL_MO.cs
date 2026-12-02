using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("TBL_MO")]
    public class TBL_MO : ModelBase
    {
        public string CORDER_NO { get; set; }
        public string CSOURCE_ORDER_NO { get; set; }
         public long? CROUTE_ID { get; set; }
        public DateTime? CORDER_DATETIME { get; set; }
        public string CPARENT_ID { get; set; }
        public string CMO_LOT { get; set; }
        public int? CSEQ { get; set; }
        public long? CWC_ID { get; set; }
        public long? CITEM_ID { get; set; }
        public string CIS_ACTIVITY { get; set; }
        public int? CSTATUS { get; set; }
        public long? CPROCESS_ID { get; set; }
        public long? CTYPE_ID { get; set; }
        public double? CPLAN_QTY { get; set; }
        public double? CSCHEDULE_QTY { get; set; }
        public double? CCOMPLETED_QTY { get; set; }
        public DateTime? CPLAN_START_TIME { get; set; }
        public DateTime? CPLAN_END_TIME { get; set; }
        public DateTime? CACTULA_START_TIME { get; set; }
        public DateTime? CACTULA_END_TIME { get; set; }
        public string CSO_DTL_ID { get; set; }
        public string CIS_MANUAL { get; set; }
        public int? CLEVEL { get; set; }
        public string CSOURCE_ID { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
    }
}