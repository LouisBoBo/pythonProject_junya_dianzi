using CI.Server.Infrastructure;
using Org.BouncyCastle.Crypto;
using SqlSugar;
namespace CI.Server.Plugins.EAM.PointInspection
{
    [SugarTable("TBL_MI_PARAM_SCRIPT_LINK")]
    public class TBL_MI_PARAM_SCRIPT_LINK : ModelBase
    {
        public long CPARAM_ID { get; set; }
        public long CSCRIPT_ID { get; set; }
        public string CMODE {  get; set; }
        public string CVALUE {  get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARAM_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARAM_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPARAM_DESC { get; set; }
    }
}
