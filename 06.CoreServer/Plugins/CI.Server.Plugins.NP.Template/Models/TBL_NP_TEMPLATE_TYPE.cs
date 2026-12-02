using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.NP.Template
{
    [SugarTable("TBL_NP_TEMPLATE_TYPE")]
    public class TBL_NP_TEMPLATE_TYPE : ModelBase
    {
        public string CTEMPLATE_TYPE_CODE { get; set; }
        public string CTEMPLATE_TYPE_NAME { get; set; }
        public string CTEMPLATE_TYPE_DESC { get; set; }
        public string CPARENT_ID { get; set; }     
    }
}