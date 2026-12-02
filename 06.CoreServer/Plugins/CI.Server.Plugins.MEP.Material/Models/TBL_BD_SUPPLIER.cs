using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("TBL_BD_SUPPLIER")]
    public class TBL_BD_SUPPLIER : ModelBase
    {
        public string CSUPPLIER_NO { get; set; }
        public string CSUPPLIER_NAME { get; set; }
    }
}