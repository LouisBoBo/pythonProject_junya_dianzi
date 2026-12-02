using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_QM_PL_LOG")]
    public class TBL_QM_PL_LOG : ModelBase
    {
        public long? CTEMPLATE_ID { get; set; }
        public long? CITEM_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public DateTime? CINSPECT_TIME { get; set; }
        
    }
}