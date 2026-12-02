using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_TEMP_WC_LINK")]
    public class TBL_EAM_PM_TEMP_WC_LINK : ModelBase
    {
        public long CTEMP_ID { get; set; }
        public long CWC_ID { get; set; }
    }
}
