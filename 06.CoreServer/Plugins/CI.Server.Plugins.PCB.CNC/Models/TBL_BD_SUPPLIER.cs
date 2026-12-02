using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_BD_SUPPLIER")]
    public class TBL_BD_SUPPLIER : ModelBase
    {
        public string CSUPPLIER_NO { get; set; }
        public string CSUPPLIER_SHORT { get; set; }
        public string CSUPPLIER_NAME { get; set; }
    }
}