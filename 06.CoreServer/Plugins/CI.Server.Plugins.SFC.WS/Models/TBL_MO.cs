using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_MO")]
    public class TBL_MO : ModelBase
    {
        public string CORDER_NO { get; set; }
        public string CSOURCE_ORDER_NO { get; set; }
        public long? CROUTE_ID { get; set; }
        public DateTime? CORDER_DATETIME { get; set; }
        public string CMO_LOT { get; set; }
        public int CSEQ { get; set; }
        public long? CWC_ID { get; set; }
        public long? CITEM_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public int? CSTATUS { get; set; }
        public decimal? CPLAN_QTY { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public decimal? CFINISH_QTY { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_FINISH { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CTEMPLATE_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_AUTO_GET_NUMBER { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_LOCK_NUMBER { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_CONTROL_NUMBER { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_LEVEL { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUNIT { get; set; }

        public string CUST_CODE { get; set; }
    }
}