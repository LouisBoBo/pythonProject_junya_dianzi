using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.CNC
{
    [SugarTable("TBL_BD_ITEM")]
    public class TBL_BD_ITEM : ModelBase
    {
        public long? CITEM_TYPE_ID { get; set; }
        public string CITEM_NO { get; set; }
        public string CITEM_VERSION { get; set; }
        public string CITEM_NAME { get; set; }
        public string CITEM_SPEC { get; set; }
        public string CITEM_DESC { get; set; }
        public string CROUTE_ID { get; set; }
        public string CITEM_SOURCE { get; set; }
        public string CREMARK { get; set; }

        public string CSIZE_LONG { get; set; }
        public string CSIZE_WIDTH { get; set; }
        public string CCENTER_DISTANSE { get; set; }
    }
}