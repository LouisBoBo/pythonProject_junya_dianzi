using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("TBL_EAP_RECORD")]
    public class TBL_EAP_RECORD : ModelBase
    {
        public string CWC_ID { get; set; }
        public string CDEVICE_ID { get; set; }
        public string CMACHINE_NAME { get; set; }
        public string CMACHINE_USER { get; set; }
        public string CREAL_STATUS { get; set; }
        public string CSTATUS { get; set; }
        public string CMO_ID { get; set; }
        public string CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CVERSION { get; set; }
        public string CREMARK { get; set; }
        public DateTime? CSTART_TIME { get; set; }
        public DateTime? CEND_TIME { get; set; }
    }
}