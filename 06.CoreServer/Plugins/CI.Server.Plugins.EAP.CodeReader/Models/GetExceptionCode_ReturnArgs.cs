namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetExceptionCode_ReturnArgs
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string Barcode { get; set; }
        /// <summary>
        /// 工单号
        /// </summary>
        public string OrderNo { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 使用时间
        /// </summary>
        public DateTime UsedTime { get; set; }
    }
}
