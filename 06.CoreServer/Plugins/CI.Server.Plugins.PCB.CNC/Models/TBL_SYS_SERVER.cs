using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_SYS_SERVER")]
    public class TBL_SYS_SERVER : ModelBase
    {
        public string CSERVICE_NO { get; set; }
        public string CSERVICE_NAME { get; set; }
        public string CSERVICE_PATH { get; set; }
        public string CSERVICE_USER { get; set; }
        public string CSERVICE_PASSWORD { get; set; }
    }
}
