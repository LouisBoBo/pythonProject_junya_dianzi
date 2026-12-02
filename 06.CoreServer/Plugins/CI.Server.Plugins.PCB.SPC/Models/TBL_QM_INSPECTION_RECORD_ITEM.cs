using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_QM_INSPECTION_RECORD_ITEM")]
    public class TBL_QM_INSPECTION_RECORD_ITEM : ModelBase
    {
        public long? CINSPECTION_RECORD_ID { get; set; }
        public string CTEMPLATE_ITEM_CODE { get; set; }
        public string CTEMPLATE_ITEM_NAME { get; set; }        
        public string CINPUT_VALUE { get; set; }
    }
}