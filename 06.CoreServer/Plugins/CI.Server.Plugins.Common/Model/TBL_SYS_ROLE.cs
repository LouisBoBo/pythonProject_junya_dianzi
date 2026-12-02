using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{
    [SugarTable("TBL_SYS_ROLE")]
    public class TBL_SYS_ROLE : ModelBase
    {
        public string CROLE_CODE { get; set; }
        public string CROLE_NAME { get; set; }
    }
}
