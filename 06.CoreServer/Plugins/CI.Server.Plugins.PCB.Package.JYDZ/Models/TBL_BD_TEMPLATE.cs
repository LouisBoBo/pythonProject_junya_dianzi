using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_TEMPLATE")]
    public class TBL_BD_TEMPLATE : ModelBase
    {
        public string CTEMPLATE_NO { get; set; }
        public string CTEMPLATE_PATH { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public long CTEMPLATE_GROUP_ID { get; set; }
    }
}