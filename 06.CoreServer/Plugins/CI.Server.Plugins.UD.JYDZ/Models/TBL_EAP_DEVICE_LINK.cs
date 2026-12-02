using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Hosting.Server;
using NPOI.OpenXmlFormats.Dml.Diagram;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Wordprocessing;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// TBL_EAP_DEVICE
    /// </summary>
    [SugarTable("TBL_EAP_DEVICE_LINK")]
    public class TBL_EAP_DEVICE_LINK:ModelBase
    {
        
      
        public int CDEVICE_ID { set; get; }
        public string CDEVICE_NAME { get; set; }
        public string CDEVICE_NO { get; set; }

    }
}
