using CI.Server.Infrastructure;

namespace CI.Server.Plugins.PnlCodeStatReport.Dto
{
    public class PrintCodeSByPrinterStateDto
    {
        
        public string CSHIFT_NO { get; set; }

        public string CPRINTER_NO { get; set; }
        public string CPRINTER_NAME { get; set; }
        public string CTYPE { get; set; }

        public int CPRINT_QTY { get; set; }
        public int CVERIFY_QTY { get; set; }
        public decimal CVERIFY_RATE { get; set; }
    }


}
