namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetSetBarcodeInfo_ReturnArgs
    {
        /// <summary>
        /// set码
        /// </summary>
        public string setbarcode { get; set; }
        /// <summary>
        /// pnl码
        /// </summary>
        public string pnlbarcode { get; set; }
        /// <summary>
        /// pnl工单号
        /// </summary>
        public string orderno { get; set; }
        /// <summary>
        /// pnl型号
        /// </summary>
        public string itemno { get; set; }
    }
}
