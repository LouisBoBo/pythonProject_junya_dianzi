using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_CUSTOMER")]
    public class TBL_BD_CUSTOMER : ModelBase
    {
        public string CUSTOMER_NO { get; set; }
        public string CUSTOMER_NAME { get; set; }
    }
}