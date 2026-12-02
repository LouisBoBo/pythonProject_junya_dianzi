using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_SYS_SYSTEM_INIT")]
    public class TBL_SYS_SYSTEM_INIT : ModelBase
    {
        public string CDIC_CODE
        {
            get; set;
        }

        public string CDIC_VALUE
        {
            get; set;
        }
    }
}