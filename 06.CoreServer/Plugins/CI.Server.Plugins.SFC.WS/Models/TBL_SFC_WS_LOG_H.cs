using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_LOG_H")]
    public class TBL_SFC_WS_LOG_H : ModelBase
    {
        public long CWS_LOG_ID { get; set; }
        public long CTEMPLATE_ID { get; set; }
        public long CWC_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CREMARK { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public long? CITEM_ID { get; set; }
        public int CWORK_TYPE { get; set; }
        public string CSTART_USER_NAME { get; set; }
        public DateTime? CSTART_TIME { get; set; }
        public string CEND_USER_NAME { get; set; }
        public DateTime? CEND_TIME { get; set; }
        public decimal CWORK_NUMBER { get; set; }
        public decimal? CNG_NUMBER { get; set; }
        public decimal? CSCRAP_NUMBER { get; set; }
        public string CUNIT { get; set; }
        public string CIS_FINISH { get; set; }
        public string CIS_WIP { get; set; }
        public string CIS_CHECK { get; set; }
        public DateTime? CCHECK_TIME { get; set; }
        public string CCHECK_USER_NAME { get; set; }
        public string CCHECK_REMARK { get; set; }
        public int? CSTATUS { get; set; }
        public string CLEVEL { get; set; }
        public string CUSTOMER_CODE { get; set; }
    }
}
