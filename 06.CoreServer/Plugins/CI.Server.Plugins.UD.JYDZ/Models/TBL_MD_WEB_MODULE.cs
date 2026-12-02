using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.UD.JYDZ
{
    public class TBL_MD_WEB_MODULE_INFO :ModelBase 
    {
        public string CNAME { get; set; }
        public string CENTRY { get; set; }
        public string CCONTAINER { get; set; }
        public string CPATH { get; set; }
    }
}