using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.ProjectManager
{
    [SugarTable("TBL_SYS_DICTIONARY")]
    public class TBL_SYS_DICTIONARY : ModelBase
    {
        public string CDIC_CODE { get; set; }
        public string CDIC_NAME { get; set; }
        public string CDIC_DESC { get; set; }
        public string CDIC_TYPE { get; set; }
        public string CDIC_VALUE { get; set; }
        public string CDIC_VALUE_EX { get; set; }
        public string CDIC_GROUP_VALUE_TYPE { get; set; }
        public string CDIC_GROUP_VALUE_EXPRESSION { get; set; }
        public int CSEQ { get; set; }
        public string CPARENT { get; set; }
        public long CPARENT_DIC_ID { get; set; }
        public string CIS_SYS { get; set; }
        public string CIS_CATEGORY{ get; set; }
    }
}
