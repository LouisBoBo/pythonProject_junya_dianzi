using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE_TAG")]
    public class TBL_SFC_PACKAGE_TAG : ModelBase
    {
        public long CPKG_ID { get; set; } = 0;
        public long CTEMPLATE_ID { get; set; } = 0; 
        public string CTEMPLATE_NO { get; set; } = "";  
        public string CTAG_DEF { get; set; } = "";
        public string CTAG_NAME { get; set; } = "";
        public string CTAG_VALUE { get; set; } = "";
    }
}