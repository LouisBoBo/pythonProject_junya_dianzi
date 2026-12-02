using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_SFC_WS_CUSTOMER_STANDARD")]
    public class VW_SFC_WS_CUSTOMER_STANDARD
    {
        public string CustomerID { get; set; }

        public string Require { get; set; }
    }
}