using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_BD_WORKSHOP_USER")]
    public class TBL_BD_WORKSHOP_USER : ModelBase
    {
        public long CWC_ID { get; set; }
        public string CUSER_NAME { get; set; }
    }
}