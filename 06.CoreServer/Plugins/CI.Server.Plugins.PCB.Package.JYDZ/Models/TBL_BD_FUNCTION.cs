using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    [SugarTable("TBL_BD_FUNCTION")]
    public class TBL_BD_FUNCTION : ModelBase
    {
        public int CSEQUENCE { get; set; } = 0;
        public long CFUNCTION_GROUP { get; set; } = 0;
        public string CFUNCTION_NAME { get; set; } = "";
        public int CFUNCTION_TYPE { get; set; } = 0;
        public string CFUNCTION_DEFINITION { get; set; } = "";
        public string CFUNCTION_PARAMETER { get; set; } = "";
        public string CDEFAULT_VALUE { get; set; } = "";

        public int CVALUE_TYPE { get;set; }=1;
    }
}