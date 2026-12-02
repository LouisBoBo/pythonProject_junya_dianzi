using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_SYS_USER")]
    public class TBL_SYS_USER : ModelBase
    {
        public String CUSER_TYPE { get; set; }
        public String CUSER_NAME { get; set; }
        public String CDISPLAY_NAME { get; set; }
    }
}
