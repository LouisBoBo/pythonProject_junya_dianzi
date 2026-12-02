using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PnlCodeStatReport
{
    /// <summary>
    /// 视图
    /// </summary>
    [SugarTable("VM_PCB_PNLS")]
    public class VM_PCB_PNLS : ModelBase
    {
        public long CORDER_ID { get; set; }
        public string CORDER_NO { get; set; }
        public string CSCAN_BARCODE { get; set; }
        public string CIS_USED { get; set; } = "N";
        public string CITEM_NO { get; set; }

        public string CITEM_VERSION { get; set; }

        public string CMACHINE_NAME { get; set; }

        public string CCLEAR_CODE { get; set; } = "";

        public DateTime CWORK_DAY { get; set; }

        public int CPRINT_TYPE { get; set; }

        public string CTYPE { get; set; }

        public string CTRANSFER_MODE { get; set; }

        
        public string CFROM_ORDER_NO { get; set; }
        public string CFROM_ITEM_NO { get; set; }

        public string CSHIFT_NO { get; set; }
        public string CIS_VERIFY { get; set; }
        public DateTime? CVERIFY_TIME { get; set; }


        public string CUST_CODE { get; set; }

        [SugarColumn(IsIgnore = true)]
        public string CPRINT_TIME { get; set; }
    }
}