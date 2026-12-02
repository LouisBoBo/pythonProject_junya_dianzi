using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_LOG_FAKE")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_LOG_FAKE : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        public int CUPDATE_TYPE { get; set; }
        public string CCONTENT { get; set; } = "";
    }
}