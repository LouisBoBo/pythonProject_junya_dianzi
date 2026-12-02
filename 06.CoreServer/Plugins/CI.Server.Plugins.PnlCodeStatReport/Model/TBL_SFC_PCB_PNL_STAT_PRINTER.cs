using CI.Server.Infrastructure;
using SqlSugar;
namespace CI.Server.Plugins.PnlCodeStatReport
{
    
    
    [SugarTable("TBL_SFC_PCB_PNL_STAT_PRINTER")]
    public class TBL_SFC_PCB_PNL_STAT_PRINTER : ModelBase
    {
        public DateTime CWORK_DAY { get; set; }

        public string CSHIFT_NO { get; set; }

        public string CPRINTER_NO { get; set; }
        public string CPRINTER_NAME { get; set; }
        public string CTYPE { get; set; }
       
        public int CPRINT_QTY { get; set; }
        public int CVERIFY_QTY { get; set; }
        public decimal CVERIFY_RATE { get; set; }
    }

}