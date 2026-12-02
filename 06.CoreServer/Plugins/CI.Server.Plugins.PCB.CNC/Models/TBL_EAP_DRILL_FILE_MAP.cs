using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_EAP_DRILL_FILE_MAP")]
    public class TBL_EAP_DRILL_FILE_MAP : ModelBase
    {
        public long CFILE_DOWNLOAD_ID { get; set; }
        public long CFILE_ID { get; set; }
    }
}