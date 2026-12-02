using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_NP_TEMPLATE_TYPE_PERMISSION")]
    public class TBL_NP_TEMPLATE_TYPE_PERMISSION : ModelBase
    {
        public long CTEMPLATE_TYPE_ID { get; set; }
        public string CUSER_ID { get; set; }  
    }
}