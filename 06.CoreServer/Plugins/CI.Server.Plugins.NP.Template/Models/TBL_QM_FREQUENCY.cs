using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_QM_FREQUENCY")]
    public class TBL_QM_FREQUENCY : ModelBase
    {
        public int CCOUNT { get; set; }
        public string CCOUNT_UNIT { get; set; }
        public string CFREQ_UNIT { get; set; }
        public int CCOUNT_HOUR { get; set; }
        public string CFREQ_DESC { get; set; }
        public string CREMARK { get; set; }
    }
}
