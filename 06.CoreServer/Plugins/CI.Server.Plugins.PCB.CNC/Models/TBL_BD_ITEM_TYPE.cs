using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_BD_ITEM_TYPE")]
    public class TBL_BD_ITEM_TYPE : ModelBase
    {
        public string CITEM_TYPE_NO { get; set; }
        public string CITEM_TYPE_NAME { get; set; }
    }
}