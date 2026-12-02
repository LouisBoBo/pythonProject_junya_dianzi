using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.Models
{
    /// <summary>
    /// TBL_EAP_DEVICE
    /// </summary>
    [SugarTable("VM_TBL_EAP_DEVICE_LINK")]
    public class VM_TBL_EAP_DEVICE_LINK : ModelBase
    {
        public int CDEVICE_ID { set; get; }
        public string? CDEVICE_NAME { get; set; }
        public string? CDEVICE_NO { get; set; }
    }
}
