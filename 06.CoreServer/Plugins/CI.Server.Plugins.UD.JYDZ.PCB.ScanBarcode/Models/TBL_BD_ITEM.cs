using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Models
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
        /// <summary>
        /// 产品重量
        /// </summary>
        public decimal? CITEM_WEIGHT { get; set; }
        /// <summary>
        /// 单位数量
        /// </summary>
        public decimal? CUNIT_QTY { get; set; }

        public string CCUSTOMER_MATER_NO { get; set; }

        public string CCUSTOMER_MATER_NAME { get; set; }

        public string CCUSTOMER_MATERIAL { get; set; }

        public string CCUSTOMER_MODEL { get; set; }

        public decimal? CLEN { get; set; }

        public decimal? CWIDTH { get; set; }

        public decimal? CHEIGHT { get; set; }

        public decimal? CPACKAGE_QTY { get; set; }

        public decimal? CBOX_QTY { get; set; }

        public decimal? CPLATE_WEIGHT { get; set; }
    }
}