namespace CI.Server.Plugins.TPM.PointInspection
{
    public class OLD_TBL_SYS_USER
    {
        public string CID
        {
            get;
            set;
        }

        public string CUSER_CREATED
        {
            get;
            set;
        }

        public DateTime CDATETIME_CREATED
        {
            get;
            set;
        }

        public string CUSER_MODIFIED
        {
            get;
            set;
        }

        public DateTime CDATETIME_MODIFIED
        {
            get;
            set;
        }

        public string CSTATE
        {
            get;
            set;
        }

        public string CINSTANCE_ID
        {
            get;
            set;
        }

        public string CROWREMARK
        {
            get;
            set;
        }
        public string CENTERPRISE_CODE
        {
            get;
            set;
        }
        public string CORG_CODE
        {
            get;
            set;
        }
        public string CUSER_TYPE { get; set; }
        public string CUSER_NAME { get; set; }
        public string CDISPLAY_NAME { get; set; }
        public string CGENDER { get; set; }
        public string CEMAIL { get; set; }
        public string CMOBILEPHONE { get; set; }
        public string CPASSWORD { get; set; }
        public DateTime? CDATETIME_LAST_LOGIN { get; set; }
        public string CIS_ONLINE { get; set; }
        public string CIS_LOCKED_OUT { get; set; }
        public DateTime? CDATETIME_LAST_LOCKED_OUT { get; set; }
        public int? CFAILED_ATTEMPT_COUNT { get; set; }
        public DateTime? CFAILED_ATTEMPT_START { get; set; }
        public string CIS_LIMIT_HOST { get; set; }
        public string CDEFAULT_HOST { get; set; }
        public string CCUR_HOST { get; set; }
    }
}
