using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.CodeReader
{
    [SugarTable("TBL_SFC_PCB_PNL_LOG_WARNING")]
    public class TBL_SFC_PCB_PNL_LOG_WARNING : ModelBase
    {
        public string CIP { get; set; }
        public string CMACHINE_NO { get; set; }
        public string CCONTENT { get; set; }
        public string CWORK_DAY { get; set; }
        public string CSHIFT_NO { get; set; }
        public string CPROCESS_NAME { get; set; }

        public string WORKSHOP_NAME { get; set; }

        public bool IS_REPEAT { get; set; }
    }
}
