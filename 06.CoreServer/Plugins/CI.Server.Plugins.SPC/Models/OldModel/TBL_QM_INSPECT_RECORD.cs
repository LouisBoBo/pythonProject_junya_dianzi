using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    [SugarTable("TBL_QM_INSPECT_RECORD")]
    public class TBL_QM_INSPECT_RECORD : ModelBase
    {
        public string CINSPECT_CODE { get; set; }
        public int? CINSPECT_TYPE { get; set; }
        public long? CTEMPLATE_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public long? CITEM_ID { get; set; }
        public double? CSUBMIT_QTY { get; set; }
        public double? CINSPECT_QTY { get; set; }
        public string CUNIT { get; set; }
        public DateTime? CINSPECT_TIME { get; set; }
        public string CINSPECT_USER_NAME { get; set; }
        public string CSHIFT { get; set; }
        public string CIS_LAB { get; set; }
        public DateTime? CLAB_RECEIVE_TIME { get; set; }
        public string CLAB_RECEIVE_USER_NAME { get; set; }
        public DateTime? CLAB_INSPECT_TIME { get; set; }
        public string CLAB_INSPECT_USER_NAME { get; set; }
        public DateTime? CCHECK_TIME { get; set; }
        public string CCHECK_USER_NAME { get; set; }
        public string CCHECK_REMARK { get; set; }
        public int? CRESULT { get; set; }
        public int? CSTATUS { get; set; }
        public string CREMARK { get; set; }
        public string CLAB_INSPECT_REMARK { get; set; }
        public string CNG_DISPOSAL { get; set; }
        public string CUSTOMER_CODE { get; set; }
    }
}