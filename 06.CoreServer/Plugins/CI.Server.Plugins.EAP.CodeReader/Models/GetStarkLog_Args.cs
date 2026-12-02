namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetStarkLog_Args
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime STime { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime ETime { get; set; }
        /// <summary>
        /// 内层或外层型号
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 外层条码
        /// </summary>
        public string OutBarcode { get; set; }
        /// <summary>
        /// 内层条码
        /// </summary>
        public string InnerBarcode { get; set; }
    }
    public class GetStarkLog_ReturnArgs
    {
    }
    
}
