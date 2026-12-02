using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.LNJY
{
    [SugarTable("TBL_SFC_WS_LOG")]
    public class TBL_SFC_WS_LOG : ModelBase
    {
        public long CTEMPLATE_ID { get; set; }
        public long CWC_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public string CREMARK { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public string CMO_LOT { get; set; }
        public long? CORDER_ID { get; set; }
        public long? CITEM_ID { get; set; }
        /// <summary>
        /// 1正常生产记录(检验生产记录)2批量生产记录3无工单生产记录4历史记录新增5FQC生产记录
        /// </summary>
        public int CWORK_TYPE { get; set; }
        public string CSTART_USER_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSTART_DISPLAY_NAME { get; set; }
        public DateTime? CSTART_TIME { get; set; }
        public string CEND_USER_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CEND_DISPLAY_NAME { get; set; }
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
        /// <summary>
        /// 0待审核、1已通过、2已驳回
        /// </summary>
        public int? CSTATUS { get; set; }
        public string CLEVEL { get; set; }
        public string CUSTOMER_CODE { get; set; }
        public int? CNUMBER_TYPE { get; set; }
        public string CSHIFT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_SPEC { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_FIRST_COMMIT { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARENT_WC_NAME { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_NAME { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_CODE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CCHECK_DISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CWIP_PNL { get; set; }
        [SugarColumn(IsIgnore = true)]
        public int CWIP_PCS { get; set; }

        public string BOARD_TYPE { get; set; }
    }
}
