using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_SFC_WS_IMAGE")]
    public class TBL_SFC_WS_IMAGE : ModelBase
    {
        public long CWS_LOG_ID { get; set; }
        public int CIMAGE_TYPE { get; set; } = 1;
        public string CIMAGE_NAME { get; set; }
        public string CMD5 { get; set; }
        public string CIMAGE_CONTENT { get; set; }
        public string CIMAGE_PATH { get; set; }
    }
}
