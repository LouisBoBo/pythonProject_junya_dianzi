using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_TIP")]
    public class TBL_SFC_WS_TIP : ModelBase
    {
        public long CITEM_ID { get; set; }
        public string CCUSTOMER_NO { get; set; }
        public string CORDER_NO { get; set; }
        public long? CWC_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public int? CTIP_TYPE { get; set; }
        public string CTIP_CONTENT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SFC_WS_TIP_IMAGE> CIMAGE { get; set; }
    }
}