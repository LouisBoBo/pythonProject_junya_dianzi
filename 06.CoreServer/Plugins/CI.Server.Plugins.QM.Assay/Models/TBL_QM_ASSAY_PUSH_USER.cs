using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_QM_ASSAY_PUSH_USER")]
    public class TBL_QM_ASSAY_PUSH_USER : ModelBase
    {
        public int CPUSH_TYPE { get; set; }
        public string CPUSH_USER { get; set; }
        public long? CWC_ID { get; set; }
    }

    public class UPDATE_WC
    {
        public string CPUSH_USER { get; set; }
        public long[] CWC_ID { get; set; }
    }
}