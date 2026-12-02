using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection
{
    [SugarTable("TBL_EAM_PM_INSPECTION_FILE_MAP")]
    public class TBL_EAM_PM_INSPECTION_FILE_MAP : ModelBase
    {
        public Int64? CHID { get; set; }
        public Int64? CDID { get; set; }
        public Int64? CFILE_ID { get; set; }
        public String CMD5 { get; set; }
        public String CFILE_NAME { get; set; }
        public String CFILE_SUFF { get; set; }
        public String CFILE_URL { get; set; }
        public byte[] CFILE_BODY { get; set; }
        public string CFILE_BASE64 { get; set; }
    }
}
