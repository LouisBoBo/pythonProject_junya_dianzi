using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_CODESTRIPPING")]
    public class TBL_WMS_DRILL_CODESTRIPPING : ModelBase
    {
        public string COLDBARCODE { get; set; }
        public string CNEWBARCODE { get; set; }
        public int? CQTY { get; set; }
        public string CREMARK { get; set; }
    }
}