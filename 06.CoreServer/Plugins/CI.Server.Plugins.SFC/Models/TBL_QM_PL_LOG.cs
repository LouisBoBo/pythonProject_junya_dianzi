using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_QM_PL_LOG")]
    public class TBL_QM_PL_LOG : ModelBase
    {
        public string CINSPECT_CODE { get; set; }
        public int CINSPECT_TYPE { get; set; } = 0;
        public long CTEMPLATE_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public long CWC_ID { get; set; }
        public long CTEST_ITEM_ID { get; set; }
        public string CTEST_ITEM_NAME { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public long CORDER_ID { get; set; }
        public long? CITEM_ID { get; set; }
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
        public int CRESULT { get; set; }
        public int CSTATUS { get; set; }
        public string CNG_DISPOSAL { get; set; }
        public string CREMARK { get; set; }
        public string CUSTOMER_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CCHECK_DISPLAY_NAME { get; set; }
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
        public string CTEMPLATE_NAME
        {
            get; set;
        }
        public string CMO_LOT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CORDER_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTATUS_C
        {
            get
            {
                if (CSTATUS == 0)
                {
                    return "待接收";
                }
                else if (CSTATUS == 1)
                {
                    return "已接收待检验";
                }
                else if (CSTATUS == 2)
                {
                    return "已检待审核";
                }
                else if (CSTATUS == 3)
                {
                    return "审核通过";
                }
                else if (CSTATUS == 4)
                {
                    return "审核驳回";
                }
                else
                {
                    return "";
                }
            }
        }
        [SugarColumn(IsIgnore = true)]
        public string CSUBMIT_USER_C { get; set; }

    }
}
