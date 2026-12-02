using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_TEMPLATE_FUNCTION")]
    public class TBL_BD_TEMPLATE_FUNCTION : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public long CFUNCTION_ID { get; set; }
    }
}