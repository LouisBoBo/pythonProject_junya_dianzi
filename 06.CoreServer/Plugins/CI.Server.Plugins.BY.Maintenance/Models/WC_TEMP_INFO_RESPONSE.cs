namespace CI.Server.Plugins.BY.Maintenance.Models
{
    public class WC_TEMP_IFO_RESPONSE
    {
        public TBL_EAM_EM_BY_INSPECTION_H TempInfo { get; set; }
        public List<TBL_EAM_EM_BY_INSPECTION_D> ItemsInfo { get; set; } = new List<TBL_EAM_EM_BY_INSPECTION_D>();
        public List<TBL_EAM_EM_BY_INSPECTION_FILE_MAP> FileInfo { get; set; } = new List<TBL_EAM_EM_BY_INSPECTION_FILE_MAP>();
    }
    public class WC_TEMP
    {
        public long CWC_ID { get; set; }
        public string CWC_STATE { get; set; }
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public long CLINK_ID { get; set; }
        public long CTEMP_ID { get; set; }
        public string CTEMP_NO { get; set; }
        public string CTEMP_NAME { get; set; }
        /// <summary>
        /// 频次列表
        /// </summary>
        public string[] CFREQS { get; set; }
    }
    [Obsolete]
    public class TEMP_ITEM
    {
        public long CTEMP_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_DESC { get; set; }
        public string CITEM_FREQ { get; set; }
        public int CSEQ { get; set; }
        public string CITEM_TAG { get; set; }
        public string CDEFAULT_VALUE { get; set; }
        public string CSTANDARD_VALUE { get; set; }
        public decimal CALARM_MIN { get; set; }
        public decimal CALARM_MAX { get; set; }
        public decimal CWARM_MIN { get; set; }
        public decimal CWARM_MAX { get; set; }
        public string CLIST_SOURCE { get; set; }
        public string CINPUT_TYPE { get; set; }
        public string CUNIT { get; set; }
        public bool CIS_SHOW_STANDARD { get; set; }
        public bool CIS_KEY_ITEM { get; set; }
        public bool CIS_MUST { get; set; }
        public bool CIS_CHECK_RESULT { get; set; }
        public bool CIS_REGULAR { get; set; }
        public string CREGULAR { get; set; }
        public string CREGULAR_TIPS { get; set; }
        public bool CIS_SERVICE_CHECK { get; set; }
        public string CSERVICE { get; set; }

    }
}