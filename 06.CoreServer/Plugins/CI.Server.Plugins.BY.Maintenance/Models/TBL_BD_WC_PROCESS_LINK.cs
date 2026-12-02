using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_BD_WC_PROCESS_LINK")]
    public class TBL_BD_WC_PROCESS_LINK : ModelBase
    {
        public long? CWC_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public int? CSEQ { get; set; }
    }
}