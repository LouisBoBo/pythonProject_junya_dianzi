using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    [SugarTable("TBL_EAP_CODE_VIEWER")]
    public class TBL_EAP_CODE_VIEWER: ModelBase
    {
        public string CVIEWER_NO { get; set; }
        public string CVIEWER_NAME { get; set; }
        public string CVIEWER_DESC { get; set; }
        public string CIP { get; set; }
        public int? CPORT { get; set; }
        public long? CWC_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public string CLOCATION { get; set; }
        public string CREMARK { get; set; }
        public DateTime? CLAST_TIME { get; set; }
        public string CIS_ONLINE { get; }
        [SugarColumn(IsIgnore = true)]
        public List<TBL_EAP_CODE_READER> ReaderList { get; set; } = new List<TBL_EAP_CODE_READER>();
    }
}
