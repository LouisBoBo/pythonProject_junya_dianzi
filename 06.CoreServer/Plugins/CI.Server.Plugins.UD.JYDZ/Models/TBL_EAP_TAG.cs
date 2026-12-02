using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Hosting.Server;
using NPOI.OpenXmlFormats.Dml.Diagram;
using NPOI.OpenXmlFormats.Vml;
using NPOI.OpenXmlFormats.Wordprocessing;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_TAG : ModelBase
    {
        /// <summary>
        /// 
        /// </summary>
        public string CSERVER_ID { get; set; }
        public string CSERVER_NAME { get; set; }
        public int CSERVER_SERIAL { get; set; }
        public int CDEVICE_ID { get; set; }
        public int CDEVICE_SERIAL { get; set; }
        public string CDEVICE_NAME { get; set; }
        public int CGROUP_SERIAL { get; set; }
        public string CGROUP_NAME { get; set; }
        public string CTAG_PATH { get; set; }
        public string CTAG_NAME { get; set; }
        public int CSEQ { get; set; }
        public int CTAG_SERIAL { get; set; }
        public int CTAG_ID { get; set; }
        public string CUNIT { get; set; }
        public string CSHOW_TYPE { get; set; }
        public double CMIN_VALUE { get; set; }
        public double CMAX_VALUE { get; set; }
    }
}
