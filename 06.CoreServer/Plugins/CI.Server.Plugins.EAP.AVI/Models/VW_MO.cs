
using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.EAP.AVI
{
    [SugarTable("VW_MO")]
    public class VW_MO : ModelBase
    {
        public string CORDER_NO { get; set; }
        public string CSOURCE_ORDER_NO { get; set; }
        public string CITEM_ID { get; set; }


       
    }
}