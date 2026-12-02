using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_SFC_PACKAGE_LOG")]
    public class TBL_SFC_PACKAGE_LOG : ModelBase
    {
        public string CBARCODE { get; set; }
        public int? COPERATE_TYPE { get; set; }
        public string CREMARK { get; set; }
    }
}