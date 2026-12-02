using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_BD_ITEM")]
    public class TBL_BD_ITEM : ModelBase
    {
        public string CITEM_NO { get; set; }
        public string CITEM_VERSION { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_SPEC { get; set; }
        public string CITEM_DESC { get; set; }
        public long? CROUTE_ID { get; set; }
        public string CITEM_BARCODE { get; set; }
        public double CLOT_QTY { get; set; }
        public long? CITEM_CONTROL_TYPE { get; set; }
        public long CITEM_TYPE_ID { get; set; }
        public string CSOURCE_ID { get; set; }
        public string CREMARK { get; set; }
        public string CITEM_SOURCE { get; set; }

        public string CCUSTOMER_MODEL { get; set; } = "";
        public string CUSTOMER_CODE { get; set; }
    }
}