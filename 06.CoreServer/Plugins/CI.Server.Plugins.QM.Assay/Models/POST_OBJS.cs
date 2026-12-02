
namespace CI.Server.Plugins.QM.Assay
{
    public class IMPORT_OBJ
    {
        public TBL_NP_TEMPLATE_CHANGE TempInfo { get; set; }
        public List<TBL_NP_TEMPLATE_CHANGE_ITEM> TempItems { get; set; } = new List<TBL_NP_TEMPLATE_CHANGE_ITEM>();
    }
    public class WS_OBJ
    {
        public TBL_QM_ASSAY_LOG log { get; set; }
        public List<TBL_QM_ASSAY_LOG_ITEM> logItems { get; set; } = new List<TBL_QM_ASSAY_LOG_ITEM>();
    }
    public class PROCESS_INFO
    {
        public long CID { get; set; }
        public string CPROCESS_INFO { get; set; }
        public string CCORRECTIVE_ACTION { get; set; }//纠正措施
    }
    public class PageObj
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
    }
    public class TimeSpanBaseObj : PageObj
    {
        private DateTime? _StartTime = null;
        public DateTime? StartTime
        {
            get
            {
                return _StartTime;
            }
            set
            {
                if (_StartTime != value)
                {
                    _StartTime = value;
                }
            }
        }
        private DateTime? _EndTime = null;
        public DateTime? EndTime
        {
            get
            {
                return _EndTime;
            }
            set
            {
                if (_EndTime != value)
                {
                    _EndTime = value;
                }
            }
        }

    }
}
