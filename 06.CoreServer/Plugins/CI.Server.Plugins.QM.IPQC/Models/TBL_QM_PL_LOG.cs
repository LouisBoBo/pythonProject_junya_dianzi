using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC.Models
{
    /// <summary>
    /// TBL_QM_PL_LOG
    /// </summary>
    [SugarTable("TBL_QM_PL_LOG")]
    public class TBL_QM_PL_LOG : ModelBase
    {

        public string CINSPECT_CODE { get; set; }

        public int? CINSPECT_TYPE { get; set; }

        public long CTEMPLATE_ID { get; set; }

        public long CPROCESS_ID { get; set; }

        public long CWC_ID { get; set; }

        public string CSCAN_BARCODE { get; set; }
         

        public long CORDER_ID { get; set; }

        public long CTEST_ITEM_ID { get; set; }

        public long CITEM_ID { get; set; }

        public decimal? CSUBMIT_QTY { get; set; }

        public decimal? CINSPECT_QTY { get; set; }

        public string CUNIT { get; set; }

        public DateTime? CSUBMIT_TIME { get; set; }

        public string CSUBMIT_USER { get; set; }

        public string CSUBMIT_REQUEST { get; set; }

        public string CSUBMIT_REMARK { get; set; }

        public string CPOSITION { get; set; }

        public string CSHIFT { get; set; }

        public DateTime? CRECEIVE_TIME { get; set; }

        public string CRECEIVE_USER { get; set; }

        public DateTime? CINSPECT_TIME { get; set; }

        public string CINSPECT_USER { get; set; }

        public string CINSPECT_REMARK { get; set; }

        public DateTime? CCHECK_TIME { get; set; }

        public string CCHECK_USER { get; set; }

        public string CCHECK_REMARK { get; set; }

        public int? CRESULT { get; set; }

        public int? CSTATUS { get; set; }

        public string CREMARK { get; set; }

        public string CNG_DISPOSAL { get; set; }

        public string CUSTOMER_CODE { get; set; }

        public string CMO_LOT { get; set; }

        public string CTEST_ITEM_NAME { get; set; }

        /// <summary>
        /// 是否送检 Y：IPQC送检过来的， N 物理实验室自己提交的
        /// </summary>
        public string CIS_LAB { get; set; }
    }
}
