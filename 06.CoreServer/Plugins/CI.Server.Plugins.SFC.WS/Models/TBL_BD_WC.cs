using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC : ModelBase
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public string CWC_DESC { get; set; }
        public Int64? CWC_TYPE { get; set; }
        public Int64? CSOURCE_ID { get; set; }
        public Int64? CMAP_ID { get; set; }
        public Int64? CPARENT { get; set; }
        public int? CSEQ { get; set; }
        public string CPATH { get; set; }
        public string CIS_SCHEDULE { get; set; }
        public string CNAME_PATH { get; set; }
        public string CIS_STATS { get; set; }
        public string CWC_ROUTE_TAG { get; set; }
        public string CIS_LEAF { get; set; }
        public Int64? CPARENT_WC_ID { get; set; }
        public Int64? CPROCESS_ID { get; set; }
        public string CWC_PATH { get; set; }
        public string CBRAND { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_TYPE_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_NP_TEMPLATE> CTEMPLATE_LIST { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_BD_PROCESS> CPROCESS_LIST { get; set; }
    }
}