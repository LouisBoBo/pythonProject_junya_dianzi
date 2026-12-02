using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_CLOSE_FROM")]
    public class TBL_WMS_DRILL_CLOSE_FROM : ModelBase
    {
        public long CCLOSE_ID { get; set; }
        public string CBARCODE { get; set; }
        public int CQTY { get; set; }
        public string CREMARK { get; set; }
    }
}