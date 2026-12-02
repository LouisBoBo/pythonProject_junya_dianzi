using SqlSugar;

namespace CI.Server.Plugins.SFC
{

    [SugarTable("VW_PRODUCT_ROUTE")]
    public class VW_PRODUCT_ROUTE
    {
        public string CITEM_NO { get; set; }
        public string CITEM_VERSION { get; set; }
        public string CPROCESS_NO { get; set; }
        public int CSEQ { get; set; }
        public string CPROCESS_NAME { get; set; }
    }
}
