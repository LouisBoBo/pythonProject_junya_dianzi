using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("VM_EAP_DEVICE")]
    public class VM_EAP_DEVICE : ModelBase
    {
        public string CDEVICE_NO { get; set; }
        public string CDEVICE_NAME { get; set; }

        public string CDEVICE_TYPE { get; set; }

        public string CDEVICE_DESC { get; set; }
    }
}
