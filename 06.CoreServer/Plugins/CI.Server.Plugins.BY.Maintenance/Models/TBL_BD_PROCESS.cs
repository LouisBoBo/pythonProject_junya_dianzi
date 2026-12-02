using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_BD_PROCESS")]
    public class TBL_BD_PROCESS : ModelBase
    {
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CPROCESS_DESC { get; set; }
        public long CPARENT_PROCESS_ID { get; set; }
        //public Int64 CPROCESS_CONTROL_TYPE { get; set; }
        //public String CPROCESS_SHORT_CODE { get; set; }
        //public String CPROCESS_PATH { get; set; }
        //public Int32 CPROCESS_SEQ { get; set; }
        //public Int64 CPROCESS_TYPE_ID { get; set; }
        //public String CSOURCE_ID { get; set; }
        //public String CREMARK { get; set; }
    }
}
