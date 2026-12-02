using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("CIMOM_EAP_TBL_EAP_STATUS")]
    public class CIMOM_EAP_TBL_EAP_STATUS : ModelBase
    {
        public string CMACHINE_NAME { get; set; }
    }
}