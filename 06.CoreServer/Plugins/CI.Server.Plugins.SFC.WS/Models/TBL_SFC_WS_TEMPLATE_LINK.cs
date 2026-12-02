using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_TEMPLATE_LINK")]
    public class TBL_SFC_WS_TEMPLATE_LINK : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public long CWC_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_CODE { get; set; }

    }
}