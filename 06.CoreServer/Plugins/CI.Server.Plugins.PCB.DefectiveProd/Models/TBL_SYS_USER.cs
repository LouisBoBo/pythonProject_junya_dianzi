using SqlSugar;
using CI.Server.Infrastructure;
using System;
using CI.Server.Infrastructure.DB;

namespace CI.Server.Plugins.PCB.DefectiveProd
{
    [SugarTable("TBL_SYS_USER")]
    public class TBL_SYS_USER : ModelBase
    {
        public TBL_SYS_USER()
        {
            Pemissions = new List<long>();
            Orgs = new List<TBL_SYS_ORGANIZATION>();
        }
        public string CUSER_TYPE { get; set; } = "System";
        public string CUSER_NAME { get; set; }
        public string CDISPLAY_NAME { get; set; }
        public string CGENDER { get; set; } = "男";
        public string CEMAIL { get; set; }
        public string CMOBILEPHONE { get; set; }
        public string CPASSWORD { get; set; }
        public DateTime CDATETIME_LAST_LOGIN { get; set; } = DateTime.Now;
        public string CIS_ONLINE { get; set; } = "N";
        public string CIS_LOCKED_OUT { get; set; } = "N";
        public DateTime CDATETIME_LAST_LOCKED_OUT { get; set; } = DateTime.Now;
        public int CFAILED_ATTEMPT_COUNT { get; set; } = 0;
        public DateTime CFAILED_ATTEMPT_START { get; set; } = DateTime.Now;
        [SugarColumn(IsIgnore = true)]
        public List<long> Pemissions { get; set; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SYS_ORGANIZATION> Orgs { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_LIMIT_HOST { get; set; }
        public string CDEFAULT_HOST { get; set; }
        public string CCUR_HOST { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CUSER_MODIFIED_NAME { get; set; }
    }

    public class ModelUser
    {
        public long CID { get; set; }
        public string CUSER_TYPE { get; set; } = "System";
        public string CUSER_NAME { get; set; }
        public string CDISPLAY_NAME { get; set; }
        public string CGENDER { get; set; } = "男";
        public string CMOBILEPHONE { get; set; }
        public long CENTERPRISE_CODE { get; set; }
        public long CORG_CODE { get; set; }
    }
}
