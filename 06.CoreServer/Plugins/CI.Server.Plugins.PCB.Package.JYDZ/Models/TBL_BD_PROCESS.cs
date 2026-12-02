using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_PROCESS")]
    public class TBL_BD_PROCESS : ModelBase
    {
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CPROCESS_DESC { get; set; }
        public long CPARENT_PROCESS_ID { get; set; }
        public string CPROCESS_PATH { get; set; }
        public int CPROCESS_SEQ { get; set; }
        public string CPROCESS_TYPE_ID { get; set; }
        public string CSOURCE_ID { get; set; }
        public string CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CPROCESS_TYPE_NAME { get; set; }
    }

}
