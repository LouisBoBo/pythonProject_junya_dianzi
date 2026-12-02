using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_BD_ITEM")]
    public class TBL_BD_ITEM : ModelBase
    {
        public string CITEM_NO { get; set; }
        public string CITEM_VERSION { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_SPEC { get; set; }
        public string CITEM_DESC { get; set; }
        public string CROUTE_ID { get; set; }
        public string CITEM_SOURCE { get; set; }
        public string CUSTOMER_CODE { get; set; }
    }
}