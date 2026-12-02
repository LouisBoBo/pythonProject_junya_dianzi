using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("Half_Time_UnCheck")]
    public class Half_Time_UnCheck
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
        public string CTEMP_NAME
        {
            get; set;
        }
        public string CTEMP_NO
        {
            get; set;
        }
        public string CTASK_TAG
        {
            get; set;
        }
        public DateTime CTASK_STAND_TIME_S
        {
            get; set;
        }
        public DateTime CTASK_STAND_TIME_E
        {
            get; set;
        }
        public long CWC_ID
        {
            get; set;
        }
        public string CPARENT_WC_NO
        {
            get; set;
        }
        public string CPARENT_WC_NAME
        {
            get; set;
        }

        public long CSTATUS
        {
            get; set;
        }
    }
}