using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_EAM_REPAIR_MATERIAL")]
    public class TBL_EAM_REPAIR_MATERIAL : ModelBase
    {
        public Int64 CREPAIR_ID { get; set; }
        public string CMATERIAL_NAME { get; set; }
        public string CMATERIAL_SPEC { get; set; }
        public int CQTY { get; set; }
    }
}
