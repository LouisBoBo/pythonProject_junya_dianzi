using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_QM_TEMPLATE_LINK")]
    public class TBL_QM_TEMPLATE_LINK : ModelBase
    {
        public long? CTEMPLATE_ID { get; set; }
        public long? CPROCESS_ID { get; set; }
        public string CREMARK { get; set; }
    }
}