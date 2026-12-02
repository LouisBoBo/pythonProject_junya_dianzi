using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    [SugarTable("TBL_UD_MULTEK_WIP_LOG")]
    public class TBL_UD_MULTEK_WIP_LOG : ModelBase
    {
        public string CIP { get; set; }
        public string CBARCODE { get; set; }
        public string CORDER { get; set; }
        public string CITEM_NO { get; set; }
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CPARAM { get; set; }
        public string CRESPONSE { get; set; }
        public bool CRESULT { get; set; }
        public string CMSG { get; set; }
        public string CREMARK { get; set; }
         
    }
}
