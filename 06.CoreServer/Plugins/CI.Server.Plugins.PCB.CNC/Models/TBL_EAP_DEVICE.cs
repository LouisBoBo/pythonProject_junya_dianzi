using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_EAP_DEVICE")]
    public class TBL_EAP_DEVICE:ModelBase
    {
        public string CDEVICE_NO { get; set; }
        public string CDEVICE_TYPE { get; set;}
    }
}
