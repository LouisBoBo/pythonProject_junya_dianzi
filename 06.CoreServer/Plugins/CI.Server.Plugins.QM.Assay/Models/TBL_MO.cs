using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.Assay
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
        public string CITEM_NO
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public decimal? CFINISH_QTY
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME
        {
            get; set;
        }
    }
}