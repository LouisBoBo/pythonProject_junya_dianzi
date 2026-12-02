using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_EAP_DRILL_FILE_DOWNLOAD")]
    public class TBL_EAP_DRILL_FILE_DOWNLOAD : ModelBase
    {
        public long CWIP_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public long CWC_ID { get; set; }
        public double CPARAM_X { get; set; }
        public double CPARAM_Y { get; set; }
        public string CUSER_CODE { get; set; }
        public string CITEM_NAME { get; set; }
        public string CMO_LOT { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CDEVICE_NO { get; set; }
    }
}