using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_WMS_DRILL_LOCATION")]
    public class TBL_WMS_DRILL_LOCATION : ModelBase
    {
        public string CLOCATION_SERIALNUMBER { get; set; }
        public string CLOCATION_CODE { get; set; }
        public string CLOCATION_NAME { get; set; }
    }
}