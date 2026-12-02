using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_TEMPLATE_GROUP")]
    public class TBL_BD_TEMPLATE_GROUP : ModelBase
    {
        public string CTEMPLATE_GROUP_NO { get; set; }
        public string CTEMPLATE_GROUP_NAME { get; set; }
    }
}