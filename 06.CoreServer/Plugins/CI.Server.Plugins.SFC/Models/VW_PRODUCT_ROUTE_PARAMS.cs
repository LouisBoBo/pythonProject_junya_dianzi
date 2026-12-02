using SqlSugar;

namespace CI.Server.Plugins.SFC
{

    [SugarTable("VW_PRODUCT_ROUTE_PARAMS")]
    public class VW_PRODUCT_ROUTE_PARAMS
    {
        public string CITEM_NO { get; set; }
        public string CITEM_VERSION { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPARAM_NO { get; set; }
        public string CPARAM_NAME { get; set; }
        public int CSEQ { get; set; }
        public string CPARAM_VALUE { get; set; }
        public string CUNIT { get; set; }
    }
}
