using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PnlCodeStatReport
{
    
    [SugarTable("TBL_SFC_PCB_PNL_TRANSFER")]
    public class TBL_SFC_PCB_PNL_TRANSFER : ModelBase
    {
        public long CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CGRADE { get; set; } = "";
        public string CSCAN_BARCODE { get; set; }
        public string CIS_USED { get; set; } = "N";
        public long CITEM_ID { get; set; }
        public string CITEM_NO { get; set; }

        public string CITEM_VERSION { get; set; }

        public long? CWORK_STATION_ID { get; set; }

        public string CMACHINE_NAME { get; set; }


        public string CCLEAR_CODE { get; set; } = "";

        public long? CFROM_ORDER_ID { get; set; }
        public string CFROM_ORDER_NO { get; set; }

        public long? CFROM_ITEM_ID { get; set; }
        public string CFROM_ITEM_NO { get; set; }

        public string CFROM_ITEM_VERSION { get; set; }

        public long CPNL_ID { get; set; }

        public string CIS_VERIFY { get; set; }
        public DateTime CWORK_DAY { get; set; }

        public string CSHIFT_NO { get; set; }

        public DateTime? CVERIFY_TIME {  get; set; }

        public string CUST_CODE { get; set; }
    }
}