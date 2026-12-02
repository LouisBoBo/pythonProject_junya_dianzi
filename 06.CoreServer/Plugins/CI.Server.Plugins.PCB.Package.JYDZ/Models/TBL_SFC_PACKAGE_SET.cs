using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE_SET")]
    public class TBL_SFC_PACKAGE_SET : ModelBase
    {
        public long CPKG_ID { get; set; }
        public string CCUST_CODE { get; set; }
        public string CITEM_NO { get; set; }
        public string CBARCODE { get; set; }      
        public string CCYCLE_CODE { get; set; }
        public string CITEM_VERSION { get; set; }      
        public string CCLEAR_CODE { get; set; }
        public string CTYPE { get; set; }
        public string CLOT_ID { get; set; }
    }
}