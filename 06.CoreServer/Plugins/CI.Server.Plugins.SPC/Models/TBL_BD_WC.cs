using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 工作中心表
    /// </summary>
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC : ModelBase
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public string CWC_DESC { get; set; }
        public long? CWC_TYPE { get; set; }
        public long CPARENT { get; set; }
        public long? CPARENT_WC_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public long? CMAP_ID { get; set; }
        public string CSOURCE_ID { get; set; }
        public int? CSEQ { get; set; }
        public string CWC_PATH { get; set; }
        public string CIS_SCHEDULE { get; set; }
        public string CBRAND { get; set; }
    }
}