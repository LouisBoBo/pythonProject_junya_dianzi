using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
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
        public string CCUSTOMER_MATER_NO { get; set; }
        public string CCUSTOMER_MATER_NAME { get; set; }
        public decimal CITEM_WEIGHT { get; set; }

        public decimal? CLEN { get; set; }
        public decimal? CWIDTH { get; set; }
        public decimal? CHEIGHT { get; set; }

        public string CCUSTOMER_MATERIAL { get; set; }
        public string CCUSTOMER_MODEL { get; set; }
    }
}