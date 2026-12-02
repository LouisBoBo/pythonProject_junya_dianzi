using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_EAM_ERROR_CODE")]
    public class TBL_EAM_ERROR_CODE : ModelBase
    {
        public string CERROR_CODE { get; set; }
        public string CERROR_NAME { get; set; }
        public string CERROR_DESC { get; set; }
        public string CERROR_TYPE { get; set; }
        public string CERROR_LEVEL { get; set; }
    }
}
