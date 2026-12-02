namespace CI.Server.Plugins.BY.Maintenance.Models
{
    public class IMPORT_OBJ
    {
        public TBL_EAM_EM_TEMPLATE TempInfo { get; set; }
        public List<TBL_EAM_EM_TEMPLATE_ITEMS> TempItems { get; set; } = new List<TBL_EAM_EM_TEMPLATE_ITEMS>();
    }
    public class TEMP_VERSION_CHANGE_RESPONSE
    {
        public TBL_EAM_EM_TEMP_CHANGE_H TempInfo { get; set; }
        public List<TBL_EAM_EM_TEMP_CHANGE_D> TempItems { get; set; } = new List<TBL_EAM_EM_TEMP_CHANGE_D>();
    }
    public class AUDIT_OBJ
    {
        public string AuditRemark { get; set; }
        public long[] HidArr { get; set; } = new long[0];
    }
    public class PageObj
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
        public string Workshop { get; set; } = "";
        public string TemplateType { get; set; } = "";
        public List<int> Status { get; set; }
    }

    public class PageObj1
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 1000;
        public string Condition { get; set; } = "";
        public long TempId { get; set; } = 0;
    }
    public class UPDATE_TEMP_WC
    {
        public long TEMP_ID { get; set; }
        public long[] WC_ID { get; set; }
    }
    public class GETWCTASKINFO
    {
        /// <summary>
        /// 工作中心编号
        /// </summary>
        public string CWC_NO { get; set; }
        /// <summary>
        /// 员工编号
        /// </summary>
        public string CEMPOLYEE_NO { get; set; }
        /// <summary>
        /// 频次列表
        /// </summary>
        public List<string> CFREQS { get; set; } = new List<string>();
    }
    public class TimeSpanBaseObj : PageObj
    {
        private DateTime _StartTime = DateTime.Today;

        public DateTime StartTime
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
        private DateTime _EndTime = DateTime.Today;
        public DateTime EndTime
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
    public class SUBMIT_WAITING_REMARK
    {
        public long CID { get; set; }
        public string CREMARK { get; set; }
        public string CUSER_NAME { get; set; }
    }
}
