using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_NP_TEMPLATE_ITEM")]
    public class TBL_NP_TEMPLATE_ITEM : ModelBase
    {
        public long? CTEMPLATE_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        
    }
}