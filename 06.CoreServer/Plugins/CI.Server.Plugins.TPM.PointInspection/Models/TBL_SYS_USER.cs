using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_SYS_USER")]
    public class TBL_SYS_USER : ModelBase
    {
        public String CUSER_TYPE { get; set; }
        public String CUSER_NAME { get; set; }
        public String CDISPLAY_NAME { get; set; }
        public String CGENDER { get; set; }
        public String CEMAIL { get; set; }
        public String CMOBILEPHONE { get; set; }
        public String CPASSWORD { get; set; }
        public DateTime CDATETIME_LAST_LOGIN { get; set; }
        public String CIS_ONLINE { get; set; }
        public String CIS_LOCKED_OUT { get; set; }
        public DateTime CDATETIME_LAST_LOCKED_OUT { get; set; }
        public Int32 CFAILED_ATTEMPT_COUNT { get; set; }
        public DateTime CFAILED_ATTEMPT_START { get; set; }
        public String CIS_LIMIT_HOST { get; set; }
        public String CDEFAULT_HOST { get; set; }
        public String CCUR_HOST { get; set; }
    }
}
