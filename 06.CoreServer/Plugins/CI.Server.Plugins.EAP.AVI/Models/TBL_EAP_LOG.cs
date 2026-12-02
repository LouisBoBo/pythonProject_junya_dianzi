using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("TBL_EAP_LOG")]
    public class TBL_EAP_LOG : ModelBase
    {
        public string CWC_ID { get; set; }
        public string CDEVICE_ID { get; set; }
        /// <summary>
        /// 采集的上一设备时间
        /// </summary>
        public DateTime? CPRE_MACHINE_TIME { get; set; }
        public DateTime? CMACHINE_TIME { get; set; }
        public string CMACHINE_NAME { get; set; }
        public string CMACHINE_USER { get; set; }
        public string CSTATUS { get; set; }
        public string CREAL_STATUS { get; set; }        
        public double? CQTY { get; set; }
        public double? CPRE_QTY { get; set; }
        public double? CPROGRESS { get; set; }
        public double? CDURATION { get; set; }
        public string CTEXT { get; set; }
        public string CSCHEDULE_ID { get; set; }
        public string CMO_ID { get; set; }
        public string CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CVERSION { get; set; }
        public string CIS_CALC { get; set; }
        public string CIS_CHANGE { get; set; }
        public int? CTYPE { get; set; }
        public int? CDATA_TYPE { get; set; }
        public string CLAST_FILE_NAME { get; set; }
        public double? CLAST_TYPE_DATETIME { get; set; }
        public string CREMARK { get; set; }
    }
}