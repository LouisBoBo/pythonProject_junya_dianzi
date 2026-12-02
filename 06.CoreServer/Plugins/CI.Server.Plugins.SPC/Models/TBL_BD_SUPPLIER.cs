using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_BD_SUPPLIER")]
    public class TBL_BD_SUPPLIER : ModelBase
    {
        public string CSUPPLIER_NO { get; set; }

        public string CSUPPLIER_SHORT_NO { get; set; }

        public string CSUPPLIER_SHORT { get; set; }

        public string CSUPPLIER_NAME { get; set; }

        public string CADDRESS { get; set; }

        public string CPHONE { get; set; }

        public string CUSER { get; set; }

        public string CEMAIL { get; set; }

        public string CSOURCE_ID { get; set; }

        public string CREMARK { get; set; }

        public string CSUPPLIER_DESC { get; set; }

        public long? CSUPPLIER_TYPE_ID { get; set; }

        public string CFACTORY_CODE { get; set; }
    }
}