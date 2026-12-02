using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PnlCodeStatReport
{
    /// <summary>
    /// 
    /// </summary>
    [SugarTable("TBL_EAP_DEVICE_PRINTER")]
    
    public class TBL_EAP_DEVICE_PRINTER : ModelBase
    {
        public string CDEVICE_NO { get; set; } = "";

        public string CDEVICE_NAME { get; set; } = "";

        public string CDEVICE_DESC { get; set; } = "";

        /// <summary>
        /// 01：内层 02：开料 03：内转外
        /// </summary>
        public string CDEVICE_KIND { get; set; } = "";

    }
}