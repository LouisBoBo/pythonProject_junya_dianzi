using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_NP_TEMPLATE")]
    public class TBL_NP_TEMPLATE : ModelBase
    {
        public long? CTEMPLATE_TYPE_ID { get; set; }
        public string CTEMPLATE_CODE { get; set; }
        public string CTEMPLATE_NAME { get; set; }
    }
}