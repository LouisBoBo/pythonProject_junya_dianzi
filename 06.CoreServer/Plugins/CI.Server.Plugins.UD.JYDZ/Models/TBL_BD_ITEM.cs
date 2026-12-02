using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    [SugarTable("TBL_BD_ITEM")]
    public class TBL_BD_ITEM : ModelBase
    {
        public string CITEM_NO { get; set; }

        public string CITEM_VERSION { get; set; }

        public string CITEM_NAME { get; set; }

        public string CITEM_SPEC { get; set; }

        public string CITEM_DESC { get; set; }

        public long CROUTE_ID { get; set; }

        public string CITEM_BARCODE { get; set; }

        public decimal? CLOT_QTY { get; set; }

        public long CITEM_CONTROL_TYPE { get; set; }

        public long CITEM_TYPE_ID { get; set; }

        public string CSOURCE_ID { get; set; }

        public string CREMARK { get; set; }

        public string CITEM_SOURCE { get; set; }

        public string CUSTOMER_CODE { get; set; }

        public int? CLAYER { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long CORDER_ID
        {
            get;set;
        }

        /// <summary>
        /// 产品单重
        /// </summary>
        public decimal? CITEM_WEIGHT { get; set; }

        public string CCUSTOMER_MATERIAL { get; set; }
        public string CCUSTOMER_MODEL { get; set; }
        /// <summary>
        /// 长
        /// </summary>
        public decimal? CLEN { get; set; }
        /// <summary>
        /// 宽
        /// </summary>
        public decimal? CWIDTH { get; set; }
        /// <summary>
        /// 高
        /// </summary>
        public decimal? CHEIGHT { get; set; }
        /// <summary>
        /// 单包数量
        /// </summary>
        public decimal? CPACKAGE_QTY { get; set; }
        /// <summary>
        /// 每箱标准数
        /// </summary>
        public decimal? CBOX_QTY { get; set; }
        /// <summary>
        /// 隔板重量
        /// </summary>
        public decimal? CPLATE_WEIGHT { get; set; }
    }
}