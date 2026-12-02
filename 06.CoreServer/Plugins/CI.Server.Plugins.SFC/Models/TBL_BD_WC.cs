using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC : ModelBase
    {
        public String CWC_NO { get; set; }
        public String CWC_NAME { get; set; }
        public String CWC_DESC { get; set; }
        public long? CPROCESS_ID { get; set; }
        public long? CPARENT { get; set; }
        public long? CPARENT_WC_ID { get; set; }
        public long? CWC_TYPE { get; set; }
        public string CSOURCE_ID { get; set; }
        public long? CMAP_ID { get; set; }
        public int CSEQ { get; set; }
        public string CWC_PATH { get; set; }
        public string CIS_SCHEDULE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_TYPE_NAME { get; set; }
    }
}
