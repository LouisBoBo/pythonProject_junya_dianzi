using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_DATA_LINK : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        public long? CITEM_ID { get; set; }
        public int? CSEQ { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
    }
}
