using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_QM_INSPECT_RECORD")]
    public class TBL_QM_INSPECT_RECORD : ModelBase
    {
        public long? CTEMPLATE_ID { get; set; }
        public int? CINSPECT_TYPE { get; set; }
        public DateTime? CINSPECT_TIME { get; set; }
        public long? CITEM_ID { get; set; }
    }
}