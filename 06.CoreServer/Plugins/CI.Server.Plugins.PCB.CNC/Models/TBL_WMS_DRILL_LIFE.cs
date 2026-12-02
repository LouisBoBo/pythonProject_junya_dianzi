using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_LIFE")]
    public class TBL_WMS_DRILL_LIFE : ModelBase
    {
        public string CTYPE_NO { get; set; }
        public long CKNIFEDIDMETER_ID { get; set; }
        public int CGRIND { get; set; }
        public int CLIFE { get; set; }
        public int CSEQ { get; set; }
        public string CDRILLLENGTH { get; set; }
    }
}