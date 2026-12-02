using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 物料类型表
    /// </summary>
    [SugarTable("TBL_BD_ITEM_TYPE")]
    public class TBL_BD_ITEM_TYPE : ModelBase
    {
        public string CITEM_TYPE_NO { get; set; }
        public string CITEM_TYPE_NAME { get; set; }
        public string CITEM_TYPE_BARCODE { get; set; }
        public long? CITEM_CONTROL_TYPE { get; set; }
        public long? CPARENT_TYPE_ID { get; set; }
        public string CITEM_TYPE_PATH { get; set; }
        public int? CSEQ { get; set; }
        public string CSOURCE_ID { get; set; }
        public string CREMARK { get; set; }
    }
}
