namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetBarcodeWipLog_Args
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string Barcode { get; set; }
        /// <summary>
        /// 读码器IP
        /// </summary>
        public string ReaderIP { get; set; }
    }
    public class GetBarcodeWipLog_ReturnArgs
    {
        /// <summary>
        /// 上机日志记录
        /// </summary>
        public List<TBL_UD_MULTEK_WIP_LOG> WipLogList { get; set; }
    }
}
