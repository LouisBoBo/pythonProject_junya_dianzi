using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_COUNT_CHECK")]
    public class TBL_SFC_WS_COUNT_CHECK : ModelBase
    {
        public long CPROCESS_ID { get; set; }
        public int? CSEQ { get; set; }
        public long CTEMPLATE_ID { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
    }
}