using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_PUSH_USER")]
    public class TBL_SFC_WS_PUSH_USER : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public int CPUSH_TYPE { get; set; }
        public string CPUSH_USER { get; set; }
    }
}