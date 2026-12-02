using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_BD_CUSTOMER")]
    public class TBL_BD_CUSTOMER : ModelBase
    {
        public string CUSTOMER_NO { get; set; }
        public string CUSTOMER_NAME { get; set; }
        public string IS_CHECK_MARK { get; set; }

        public string IS_CHECK_OSPC { get; set; }
    }
}
