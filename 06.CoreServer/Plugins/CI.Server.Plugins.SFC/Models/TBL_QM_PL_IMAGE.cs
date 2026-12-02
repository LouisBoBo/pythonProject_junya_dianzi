using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_QM_PL_IMAGE")]
    public class TBL_QM_PL_IMAGE : ModelBase
    {
        public long? CPL_LOG_ITEM_ID { get; set; }
        public string CIMAGE_NAME { get; set; }
        public string CMD5 { get; set; }
        public string CIMAGE_CONTENT { get; set; }
        public string CIMAGE_PATH { get; set; }
    }
}
