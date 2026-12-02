namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class WS_OBJ
    {
        public TBL_QM_INSPECT_RECORD InspectInfo { get; set; }
        public List<MODEL_ORDER> InspectOrder { get; set; } = new List<MODEL_ORDER>();
        public List<TBL_QM_INSPECTION_RECORD_ITEM> InspectItems { get; set; } = new List<TBL_QM_INSPECTION_RECORD_ITEM>();

        /// <summary>
        /// 是否是昨天IsYesterday
        /// </summary>
        public bool IsYesterday { get; set; } = false;
    }
    public class MODEL_ORDER
    {
        public string CSCAN_BARCODE { get; set; }
        public decimal? CINSPECT_QTY { get; set; }
        public string CUNIT { get; set; }
    }
    public class PageObj
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
        public List<int> Status { get; set; }
    }











}
