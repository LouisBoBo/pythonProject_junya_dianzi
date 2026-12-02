using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_FREQUENCY")]
    public class TBL_EAM_FREQUENCY : ModelBase
    {
        public int? CCOUNT { get; set; }
        public string CCOUNT_UNIT { get; set; }
        public string CFREQ_UNIT { get; set; }
        public string CFREQ_DESC { get; set; }
    }
}