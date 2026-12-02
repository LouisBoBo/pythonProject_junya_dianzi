using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_QM_PL_LOG_ITEM")]
    public class TBL_QM_PL_LOG_ITEM : ModelBase
    {
        public long? CPL_LOG_ID { get; set; }
        public long? CTEMPLATE_ITEM_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }
        public string CINPUT_VALUE { get; set; }
    }
}