namespace CI.Server.Plugins.MEP.Material
{
    public class BarcodeParse
    {
        /// <summary>
        /// 发料批次
        /// </summary>
        public string cVouchCode { get; set; }

        /// <summary>
        /// //物料编码
        /// </summary>
        public string MaterialNo { get; set; }

        /// <summary>
        /// 数量
        /// </summary>
        public string count { get; set; }

        /// <summary>
        /// 库存ID
        /// </summary>
        public string InStockID { get; set; }

        /// <summary>
        /// 供应商批次(批次号)
        /// </summary>
        public string VendorDelBatchno { get; set; }

        /// <summary>
        /// 供应商码
        /// </summary>
        public string VendorID { get; set; }

        /// <summary>
        /// 生产日期
        /// </summary>
        public string ProductDate { get; set; }

        /// <summary>
        /// PO 单号
        /// </summary>
        public string pono { get; set; }

        /// <summary>
        /// 流程号
        /// </summary>
        public string ProcessCode { get; set; }

        /// <summary>
        /// 解析是否成功
        /// </summary>
        public bool isParseSuccess { get; set; }
    }
}
