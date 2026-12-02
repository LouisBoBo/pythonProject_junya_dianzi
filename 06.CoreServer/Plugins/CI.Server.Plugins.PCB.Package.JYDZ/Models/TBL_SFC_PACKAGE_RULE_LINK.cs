using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE_RULE_LINK")]
    public class TBL_SFC_PACKAGE_RULE_LINK : ModelBase
    {
        public long? CPACKAGE_RULE_ID { get; set; }
        public long? CITEM_ID { get; set; } = 0;
        public long? CCUSTOMER_ID { get; set; } = 0;
        public string CREMARK { get; set; }
    }
}