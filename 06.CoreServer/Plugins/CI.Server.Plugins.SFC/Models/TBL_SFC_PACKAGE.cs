using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    [SugarTable("TBL_SFC_PACKAGE")]
    public class TBL_SFC_PACKAGE : ModelBase
    {
        public long? CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CMO_LOT { get; set; }
        public string CBARCODE { get; set; }
        public long? CITEM_ID { get; set; }
        public int? CLEVEL { get; set; }
        public decimal? CQTY { get; set; }
        public decimal? CWEIGHT { get; set; }
        public decimal? CNET_WEIGHT { get; set; }
        public string CCYCLE { get; set; }
        public string CBATCH_NUMBER { get; set; }
        public long? CPARENT_ID { get; set; } = 0;
        public DateTime? CPACKING_TIME { get; set; }
        /// <summary>
        /// 状态，来源数据字典
        /// </summary>
        public string CSTATUS { get; set; }
        public string CSALES_ORDER { get; set; }
        public string CCUSTOMER_CODE { get; set; }
        public string CCUSTOMER_ITEM_NO { get; set; }
        public string CCUSTOMER_ITEM_NAME { get; set; }
        public string CREMARK { get; set; }
        /// <summary>
        /// 货位ID
        /// </summary>
        public long? CLOCATION_ID { get; set; } = 0;
        //上级条码ID
        public long? CSPLIT_ID { get; set; } = 0;
        /// <summary>
        /// 拆分时间
        /// </summary>
        public DateTime? CSPLIT_DATETIME { get; set; }
        public string EXPAND1 { get; set; }
    }
}