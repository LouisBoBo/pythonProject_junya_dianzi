using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SYS_API_LOG")]
    public class TBL_SYS_API_LOG : ModelBase
    {
        public string CAPI_NAME { get; set; }
        public string CAPI_TYPE { get; set; }
        public string CAPI_URL { get; set; }
        public string CAPI_PARAM { get; set; }
        public string CAPI_RESULT { get; set; }
    }
}