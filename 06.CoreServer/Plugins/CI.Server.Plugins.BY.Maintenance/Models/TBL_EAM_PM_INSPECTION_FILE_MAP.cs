using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    [SugarTable("TBL_EAM_PM_INSPECTION_FILE_MAP")]
    public class TBL_EAM_PM_INSPECTION_FILE_MAP : ModelBase
    {
        public long? CHID { get; set; }
        public long? CDID { get; set; }
        public long? CFILE_ID { get; set; }
        public string CMD5 { get; set; }
        public string CFILE_NAME { get; set; }
        public string CFILE_SUFF { get; set; }
        public string CFILE_URL { get; set; }
        public byte[] CFILE_BODY { get; set; }
        public string CFILE_BASE64 { get; set; }
    }
}
