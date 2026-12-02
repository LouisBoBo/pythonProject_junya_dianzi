using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{

    [SugarTable("TBL_SYS_USER_ROLE_MAP")]
    public class TBL_SYS_USER_ROLE_MAP : ModelBase
    {
        public long CUSER_ID { get; set; }
        public long CROLE_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CUSER_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
    }
}

