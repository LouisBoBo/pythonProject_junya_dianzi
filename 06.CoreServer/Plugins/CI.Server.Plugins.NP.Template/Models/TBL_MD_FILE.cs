using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_MD_FILE")]
    public class TBL_MD_FILE : ModelBase
    {
        public long? CLINK_ID { get; set; }
        public byte[] CCONTENT { get; set; } 
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string Base64Str { get; set; }
    }
}
