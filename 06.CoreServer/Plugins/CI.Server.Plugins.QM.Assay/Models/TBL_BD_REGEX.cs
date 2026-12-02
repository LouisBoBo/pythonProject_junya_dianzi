using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.QM.Assay
{
    [SugarTable("TBL_BD_REGEX")]
    public class TBL_BD_REGEX : ModelBase
    {
        public string CREGEX_NO
        {
            get; set;
        }

        public string CREGEX_NAME
        {
            get; set;
        }

        public string CREGEX_DESC
        {
            get; set;
        }
    }
}