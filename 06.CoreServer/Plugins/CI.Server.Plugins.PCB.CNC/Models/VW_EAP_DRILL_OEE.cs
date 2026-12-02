using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("VW_EAP_DRILL_OEE")]
    public class VW_EAP_DRILL_OEE
    {
        public string CMACHINE_NAME { get; set; }
        public string CSHIFT_NO { get; set; }
        public DateTime CSHIFT_DATE { get; set; }
        public decimal COEE { get; set; }
        public int CAXLE { get; set; }
    }
}