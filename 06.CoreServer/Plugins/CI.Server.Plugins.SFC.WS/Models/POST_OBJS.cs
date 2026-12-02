namespace CI.Server.Plugins.SFC.WS
{
    public class WS_OBJ
    {
        public TBL_SFC_WS_LOG LogInfo { get; set; }
        public List<TBL_SFC_WS_LOG> OrderItems { get; set; } = new List<TBL_SFC_WS_LOG>();
        public List<TBL_SFC_WS_LOG_ITEM> LogItems { get; set; } = new List<TBL_SFC_WS_LOG_ITEM>();
    }
    public class FILE_MODEL
    {
        public long CTEMPLATE_ID { get; set; }
        public string CFILE_BASE64 { get; set; }
        public string CFILE_NAME { get; set; }
    }
    public class MODEL_TEMPLATE
    {
        public long CTEMPLATE_ID { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public string CIS_FINISH { get; set; }
        public string CIS_AUTO_GET_NUMBER { get; set; }//是否自动获取数量
        public string CIS_LOCK_NUMBER { get; set; }//是否锁定数量
        public string CIS_CONTROL_NUMBER { get; set; }//是否管控数量
        public decimal CFINISH_QTY { get; set; }//是否管控数量
    }
    public class PageObj
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
    }
    public class CHEKCK_OBJ
    {
        public int CheckStatus { get; set; }
        public string CheckRemark { get; set; }
        public CHECK_H[] HidArr { get; set; } = new CHECK_H[0];
        public class CHECK_H
        {
            public long? CID { get; set; }
        }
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
    public class MODEL_QTY
    {
        public long CTEMPLATE_ID { get; set; }
        public long CPROCESS_ID { get; set; }
        public decimal CFINISH_QTY { get; set; } = 0;
        public decimal CPLAN_QTY { get; set; } = 0;
    }
    public class MODEL_PROCESS
    {
        public long CWC_ID { get; set; } = 0;
        public long CPROCESS_ID { get; set; } = 0;
        public string CPROCESS_NAME { get; set; }
        public string CITEM_NO { get; set; }
        public decimal CPLAN_QTY { get; set; } = 0;
        public string CMO_LOT { get; set; }
        public string CUNIT { get; set; }
        public string CPROMPT { get; set; }
        public string CUSTOMER_CODE { get; set; }

        public string BOARD_TYPE { get; set; }
    }
    public class IMAGE_OBJECT
    {
        public string CIMAGE_CONTENT { get; set; }
    }
    /// <summary>
    /// 过数接口MODEL
    /// </summary>
    public class COUNT_MODEL
    {
        public int woId { get; set; }
        public int moRouteId { get; set; }
        public int moId { get; set; }
        public string userCode { get; set; }
        public int qtyPcsIntransit { get; set; }
        public int qtyPnlIntransit { get; set; }
        public string parentId { get; set; }
    }
    /// <summary>
    /// 过数接口MODEL
    /// </summary>
    public class COUNT_RESULT
    {
        public int status { get; set; }
        public string message { get; set; }
    }
}
