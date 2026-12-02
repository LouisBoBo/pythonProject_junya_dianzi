using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_PRODUCT_LAYOUT")]
    public class VW_PRODUCT_LAYOUT
    {
        public string ProductID { get; set; }
        public int SETperPCS { get; set; }
        public string LayoutFor { get; set; }
    }
}