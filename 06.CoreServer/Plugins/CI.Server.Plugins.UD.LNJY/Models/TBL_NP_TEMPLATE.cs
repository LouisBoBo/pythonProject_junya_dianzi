using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.LNJY
{
    [SugarTable("TBL_NP_TEMPLATE")]
    public class TBL_NP_TEMPLATE : ModelBase
    {
        public long CTEMPLATE_TYPE_ID { get; set; }
        public string CTEMPLATE_CODE { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public string CTEMPLATE_DESC { get; set; }
        public double CTEMPLATE_VERSION { get; set; }
        public long CTEMPLATE_CHANGE_ID { get; set; }
        public long CGROUP_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_PM { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_NO_ORDER { get; set; }

    }
}