using CI.Server.Infrastructure;

namespace CI.Server.Plugins.PnlCodeStatReport
{
    public class TBL_EAP_CODE_READER : ModelBase
    {
        public string CGROUP_ID { get; set; }
        public string CREADER_NO { get; set; } = "";
        public string CREADER_NAME { get; set; } = "";
        public string CREADER_DESC { get; set; }
        public string CIP { get; set; }
        public string CPORT { get; set; }
        public string CSTATUS { get; set; }
        public string CWC_ID { get; set; }
        public long? CVIEWER { get; set; }
        public string CPROCESS_ID { get; set; }
        public string CLOCATION { get; set; }
        public DateTime? CLAST_READ_DATETIME { get; set; }
        public string CLAST_CONTENT { get; set; }
        public string CLAST_CONTENT_RESULT { get; set; }
        public string CIS_ONLINE { get; }
 
    }
}
