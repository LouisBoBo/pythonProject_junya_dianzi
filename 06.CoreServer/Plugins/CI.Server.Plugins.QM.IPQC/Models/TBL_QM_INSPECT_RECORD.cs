using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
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
        public DateTime CINSPECT_TIME { get; set; }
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
        /// <summary>
        /// 检验结果：1合格、2不合格
        /// </summary>
        public int CRESULT { get; set; }
        /// <summary>
        /// 0待检验、1已检验待审核、2审核通过、3审核驳回
        /// </summary>
        public int CSTATUS { get; set; }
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
        [SugarColumn(IsIgnore = true)]
        public string CUST_CODE { get; set; }
    }
}