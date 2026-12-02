using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_MO_ROUTE")]
    public class VW_MO_ROUTE
    {
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public int CSEQ { get; set; }
        public int CMO_ID { get; set; }
    }
}