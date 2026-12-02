using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_BD_TEMPLATE")]
    public class TBL_BD_TEMPLATE : ModelBase
    {
        public string CTEMPLATE_NO { get; set; }
        public string CTEMPLATE_NAME { get; set; }
        public long CTEMPLATE_GROUP_ID { get; set; }
        public string CTEMPLATE_DESC { get; set; }
        public byte[] CTEMPLATE_CONTENT { get; set; }
        public string CTEMPLATE_PATH { get; set; }
        public string CTEMPLATE_TYPE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_GROUP_NAME { get; set; }
        public string CREMARK { get; set; }
        public string CMD5 { get; set; }
    }
}
