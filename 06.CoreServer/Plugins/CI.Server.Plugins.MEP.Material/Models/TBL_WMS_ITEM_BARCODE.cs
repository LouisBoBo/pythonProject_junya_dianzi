using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.MEP.Material
{
    [SugarTable("TBL_WMS_ITEM_BARCODE")]
    public class TBL_WMS_ITEM_BARCODE : ModelBase
    {
        public string CBARCODE { get; set; }
        public long CITEM_ID { get; set; }
        public string CSUPPLIER_LOT_NO { get; set; }
        public long CSUPPLIER_ID { get; set; }
        public DateTime? CPRODUCTION_DATETIME { get; set; }

        public decimal CQTY { get; set; }

        public string CITEM_NO { get; set; }

        public string CSUPPLIER_NO { get; set; }
        
    }
}