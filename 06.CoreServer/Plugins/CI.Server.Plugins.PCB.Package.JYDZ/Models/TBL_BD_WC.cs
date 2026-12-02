using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_WC")]
    public class TBL_BD_WC : ModelBase
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public long? CWC_TYPE { get; set; }
        public long? CPARENT { get; set; }
    }

}
