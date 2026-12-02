using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_EAM_MAINTAIN_TEMPLATE")]
    public class TBL_EAM_MAINTAIN_TEMPLATE : ModelBase
    {
        public long? CAPPROVAL_ID
        {
            get; set;
        }
        public int CAPPROVAL_STATUS
        {
            get; set;
        }
        public string CTEMP_NO
        {
            get; set;
        }
        public string CTEMP_NAME
        {
            get; set;
        }
        public string CTEMP_DESC
        {
            get; set;
        }
        public string CTEMP_VERSION
        {
            get; set;
        }

        [SqlSugar.SugarColumn(IsIgnore = true)]
        public bool CRST
        {
            get; set;
        }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CRST_ZH
        {
            get; set;
        }
    }
}
