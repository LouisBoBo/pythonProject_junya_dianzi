namespace CI.Server.Plugins.SFC
{
    public class PM_OBJ
    {
        public long CID
        {
            get; set;
        }
        public string CWC_NO
        {
            get; set;
        }
        public string CWC_NAME
        {
            get; set;
        }
        public string CTEMP_NAME { get; set; }
        public string CWC_PROCESS_NAME { get; set; }
        public DateTime? CINSPECTION_TIME { get; set; }
        public DateTime? CTASK_STAND_TIME_S { get; set; }
        public DateTime? CTASK_STAND_TIME_E { get; set; }
        public string CTASK_TAG { get; set; }
        public string CEMPOLYEE_NAME { get; set; }

    }
}
