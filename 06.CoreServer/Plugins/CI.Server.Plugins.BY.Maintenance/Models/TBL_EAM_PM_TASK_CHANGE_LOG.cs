using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_TASK_CHANGE_LOG")]
    public class TBL_EAM_PM_TASK_CHANGE_LOG : ModelBase
    {
        public long CTASK_ID { get; set; }
        public string COLD_TIME { get; set; }
        public string CNEW_TIME { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
    }
}
