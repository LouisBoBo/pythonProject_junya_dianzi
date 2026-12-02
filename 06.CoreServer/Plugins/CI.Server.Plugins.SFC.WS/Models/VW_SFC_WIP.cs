using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_SFC_WIP")]
    public class VW_SFC_WIP
    {
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CUNIT { get; set; }
        public int CWIP_PNL { get; set; }
        public int CWIP_PCS { get; set; }
        public int CPNL_PCS { get; set; }
        public int CSET_PCS { get; set; }
        public int CMO_ID { get; set; }
        /// <summary>
        /// ERP工单ID
        /// </summary>
        public int CERP_ORDER_ID { get; set; }
        /// <summary>
        /// ERP母工单ID
        /// </summary>
        public string CPARENT_ID { get; set; }
        /// <summary>
        /// 工艺流程步骤
        /// </summary>
        public int CROUTE_SEQ { get; set; }
        /// <summary>
        /// 转出数量
        /// </summary>
        public int CZCPCS { get; set; }
        /// <summary>
        /// 转出数量
        /// </summary>
        public int CZCPNL { get; set; }
        public DateTime? CWO_DATE { get; set; }
        public int CROUTE_ID { get; set; }
        /// <summary>
        /// 下一个工序
        /// </summary>
        public string CNEXT_PROCESS_NO { get; set; }
        /// <summary>
        /// 下一个工序
        /// </summary>
        public string CNEXT_PROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CORDER_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long? CITEM_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CPROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CITEM_SPEC { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CSCAN_BARCODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CREMARK { get; set; }
        /// <summary>
        /// 过数类型：转出、接收
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCOUNT_TYPE { get; set; }
        public int? CSTATUS { get; set; }
    }
}