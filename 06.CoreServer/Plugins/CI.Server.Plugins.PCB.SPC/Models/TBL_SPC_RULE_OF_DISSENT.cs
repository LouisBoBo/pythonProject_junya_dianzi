using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_RULE_OF_DISSENT")]
    public class TBL_SPC_RULE_OF_DISSENT : ModelBase
    {
        public int CTYPE { get; set; }
        public string CCOUNT { get; set; }
        public string CDESC { get; set; }
    }
}
