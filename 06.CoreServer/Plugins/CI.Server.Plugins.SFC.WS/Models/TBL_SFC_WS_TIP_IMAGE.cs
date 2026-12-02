using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("TBL_SFC_WS_TIP_IMAGE")]
    public class TBL_SFC_WS_TIP_IMAGE : ModelBase
    {
        public long CWS_TIP_ID { get; set; }
        public string CIMAGE_NAME { get; set; }
        public string CMD5 { get; set; }
        public string CIMAGE_CONTENT { get; set; }
        public string CIMAGE_PATH { get; set; }
    }
}