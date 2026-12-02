using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [SugarTable("TBL_QC_MARK")]
    public class TBL_QC_MARK : ModelBase
    {
        public string CUSER_NAME { get; set; }
        public string CEQTMP { get; set; }
        public string CLOT { get; set; }
        public string CITEM_NO { get; set; }
        public string CTRIP_TYPE { get; set; }
        public string CTRIP_TEXT { get; set; }
        public string CREMARK { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
    }
}
