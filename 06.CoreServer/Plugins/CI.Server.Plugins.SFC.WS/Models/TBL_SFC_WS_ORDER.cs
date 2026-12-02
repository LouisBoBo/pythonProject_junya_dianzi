using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_ORDER")]
    public class TBL_SFC_WS_ORDER : ModelBase
    {
        public long CWC_ID { get; set; }
        public int? CSEQ { get; set; }
        public long CTEMPLATE_ID { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
    }
}