using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_BD_WC_EAP_DEVICE")]
    public class TBL_BD_WC_EAP_DEVICE : ModelBase
    {
        public long CWC_ID { get; set; }
        public int CDEVICE_ID { get; set; }
    }
}
