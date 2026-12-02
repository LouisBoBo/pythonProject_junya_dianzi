using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_ERP_MO_DATE_CODE")]
    public class VW_ERP_MO_DATE_CODE
    {
        public string CORDER_NO { get; set; }
        public int CMO_ID { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CDATE_CODE { get; set; }
    }
}