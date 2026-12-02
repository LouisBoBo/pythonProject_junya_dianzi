using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_SPC_CONTROL_FACTOR")]
    public class TBL_SPC_CONTROL_FACTOR : ModelBase
    {
        public int? CGROUP_COUNT { get; set; }
        public string A2 { get; set; }
        public string d2 { get; set; }
        public string D3 { get; set; }
        public string D4 { get; set; }
        public string A3 { get; set; }
        public string C4 { get; set; }
        public string B3 { get; set; }
        public string B4 { get; set; }

    }
}
