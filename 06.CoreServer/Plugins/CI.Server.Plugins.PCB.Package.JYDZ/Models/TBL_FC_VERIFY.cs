using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_FC_VERIFY")]
    public class TBL_FC_VERIFY : ModelBase
    {
        public string CGUID { get; set; }
        public string CSTATUS { get; set; }
        public string CMESSAGE { get; set; }
    }
}