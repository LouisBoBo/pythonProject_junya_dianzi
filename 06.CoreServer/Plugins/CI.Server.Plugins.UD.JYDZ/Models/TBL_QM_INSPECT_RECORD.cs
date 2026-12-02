using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_QM_INSPECT_RECORD")]
    public class TBL_QM_INSPECT_RECORD : ModelBase
    {
        public string CINSPECT_CODE { get; set; }
        public int CINSPECT_TYPE { get; set; }
        public long CTEMPLATE_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public long? CITEM_ID { get; set; }
        public decimal? CSUBMIT_QTY { get; set; }
        public decimal? CINSPECT_QTY { get; set; }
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
        public int CRESULT { get; set; }
        public int CSTATUS { get; set; } = 1;
        public string CNG_DISPOSAL { get; set; }
        public string CREMARK { get; set; }
        public string CLAB_INSPECT_REMARK { get; set; }

        public string CUSTOMER_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_DISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CIS_FIRST_COMMIT
        {
            get; set;
        }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME
        {
            get; set;
        }
        public string CMO_LOT { get; set; }
        public int CDECISION_MODE { get; set; } = 0;//1系统自动判定、2用户人为判定
        /// <summary>
        /// 复检次数
        /// </summary>
        public int CRESULT_COUNT { get; set; } = 0;
        /// <summary>
        /// 关联ID
        /// </summary>
        public long CRECORD_ID { get; set; }=0;
        /// <summary>
        /// 客户代码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUST_CODE
        {
            get; set;
        }

        public string WORK_STATUS { get; set; }

        public string CNO { get; set; } = "";
    }
}
