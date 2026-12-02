using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_QM_INSPECT_RECORD_FILE")]
    public class TBL_QM_INSPECT_RECORD_FILE : ModelBase
    {
        public Int64? CINSPECT_RECORD_ID { get; set; }
        public Int64? CINSPECT_RECORD_ITEM_ID { get; set; }
        public String CMD5 { get; set; }
        public String CFILE_NAME { get; set; }
        public String CFILE_SUFF { get; set; }
        public string CFILE_BASE64 { get; set; }
        [SqlSugar.SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_ITEM_CODE { get; set; }
    }
}
