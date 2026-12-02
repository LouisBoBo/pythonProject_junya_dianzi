using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("TBL_EAP_AVI_ALARM")]
    public class TBL_EAP_AVI_ALARM : ModelBase
    {
        public string CDEVICE_ID { get; set; }
        public string CMACHINE_CODE { get; set; }
        public string CERROR_NO { get; set; }
        public string CERROR_MESSAGE { get; set; }
        public DateTime? CSTART_TIME { get; set; }
        public DateTime? CEND_TIME { get; set; }
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        public string CLOT_NO { get; set; }
    }
}