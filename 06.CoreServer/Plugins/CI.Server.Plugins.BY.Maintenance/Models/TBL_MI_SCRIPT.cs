using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_MI_SCRIPT")]
    public class TBL_MI_SCRIPT : ModelBase
    {
        public string CDB_TYPE { get; set; }
        public string CSCRIPT { get; set; }
        public string CDESC { get; set; }
    }
}
