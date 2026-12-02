using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    /// <summary>
    /// 生产记录IPQC频率验证表
    /// </summary>
    [SugarTable("TBL_SFC_WS_IPQC_CHECK_FREQ")]
    public class TBL_SFC_WS_IPQC_CHECK_FREQ : ModelBase
    {
        public long? CPROCESS_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NO { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_NAME { get; set; }
        public string CFREQ_CODE { get; set; }
        public string CFREQ_NAME { get; set; }
        public string CREMARK { get; set; }
    }
}
