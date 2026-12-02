using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_PANEL_BINDING")]
    public class TBL_PANEL_BINDING : ModelBase
    {
        public string CPANEL_CODE { get; set; }
        public string CGROUP_ID { get; set; }
        public string COUT_LOT { get; set; }
        public string CSEQ { get; set; }
    }
}
