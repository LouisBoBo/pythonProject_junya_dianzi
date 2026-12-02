using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("CWC_PZ_LINK")]
    public class CWC_PZ_LINK : ModelBase
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public string USERID { get; set; }
        public string USERNAME { get; set; }
    }
}
