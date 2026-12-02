namespace CI.Server.Plugins.QM.IPQC
{
    public class WS_OBJ
    {
        public TBL_QM_INSPECT_RECORD InspectInfo { get; set; }
        public List<MODEL_ORDER> InspectOrder { get; set; } = new List<MODEL_ORDER>();
        public List<TBL_QM_INSPECTION_RECORD_ITEM> InspectItems { get; set; } = new List<TBL_QM_INSPECTION_RECORD_ITEM>();
    }
    public class MODEL_ORDER
    {
        public string CSCAN_BARCODE { get; set; }
        public decimal? CINSPECT_QTY { get; set; }
        public string CUNIT { get; set; }

        public string CITEM_NO { get; set; } = "";
        public String CITEM_VERSION { get; set; } = "";

        public long CITEM_ID { get; set; } = 0;

		public string CUSTOMER_CODE { get; set; }

		public string CCUSTOMER_MODEL { get; set; } = "";
		public string CurrentProcessName { get; set; } = "";
		public long CurrentProcessId { get; set; } = 0;

	}
}
