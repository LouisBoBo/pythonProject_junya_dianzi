using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.SPC
{
    [SugarTable("TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK_FAKE")]
    public class TBL_SPC_CONTROL_CHARACTERISTIC_ITEM_LINK_FAKE : ModelBase
    {
        public long? CVARIABLE_ID { get; set; }
        public string CTYPE { get; set; }
        public string CTEMP_NO { get; set; }
        public string CITEM_NO { get; set; }
        public string CDATA_SOURCE { get; set; }
    }
}