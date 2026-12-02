using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_TEMP_WC_LINK")]
    public class TBL_EAM_PM_TEMP_WC_LINK : ModelBase
    {
        public Int64 CTEMP_ID { get; set; }
        public Int64 CWC_ID { get; set; }
    }
}
