using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{
    [SugarTable("TBL_SYS_ORGANIZATION")]
    public class TBL_SYS_ORGANIZATION : ModelBase
    {
        public string CORG_NO { get; set; }
        public string CORG_NAME { get; set; }
        public long? CPARENT_ORG_ID { get; set; }

        [SugarColumn(IsIgnore = true)]
        public long? CUSER_ID { get; set; }
    }
}
