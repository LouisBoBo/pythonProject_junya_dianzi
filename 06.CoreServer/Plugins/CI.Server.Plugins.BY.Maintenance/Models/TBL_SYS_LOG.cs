using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_SYS_LOG")]
    public class TBL_SYS_LOG : ModelBase
    {
        public string CHOST_NAME { get; set; }
        public string CLOG_OBJECT { get; set; }
        public string CLOG_TYPE { get; set; }
        public string CLOG_RECORD { get; set; }
        public string CLOG_REMARK { get; set; }
    }
}