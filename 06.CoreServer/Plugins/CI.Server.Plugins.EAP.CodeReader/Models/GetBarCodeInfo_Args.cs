namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetBarCodeInfo_Args
    {
        /// <summary>
        /// 条码
        /// </summary>
        public string Barcode { get; set; }
        /// <summary>
        /// 读码器ip列表
        /// </summary>
        public List<string> Readers { get; set; }
    }
    public class GetBarCodeInfo_ReturnArgs
    {
        /// <summary>
        /// 工单号
        /// </summary>
        public string CORDER_NO { get; set; }
        /// <summary>
        /// 产品型号
        /// </summary>
        public string CITEM_NO { get; set; }
        /// <summary>
        /// 工单数量
        /// </summary>
        public int CQTY { get; set; }
        /// <summary>
        /// 已读码数量
        /// </summary>
        public int CREADED_QTY { get; set; }
         
    }
    

}
