using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_CLOSE")]
    public class TBL_WMS_DRILL_CLOSE : ModelBase
    {
        public string CBARCODE { get; set; }
        public int CQTY { get; set; }
        public string CREMARK { get; set; }
    }
}