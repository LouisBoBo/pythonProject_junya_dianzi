using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_MI_PARAM")]
    public class TBL_MI_PARAM : ModelBase
    {
        public string CPARAM_CODE { get; set; }
        public string CPARAM_NAME { get; set; }
        public string CPARAM_DESC { get; set; }
        public int? CTYPE { get; set; }
    }
}
