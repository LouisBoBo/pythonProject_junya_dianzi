namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetBarcodeByPNL_Args
    {
        /// <summary>
        /// 条码数组
        /// </summary>
        public string[] scanBarcode { get; set; }
        /// <summary>
        /// 条码类型
        /// </summary>
        public string barcodeType { get; set; } = "ALL";
        /// <summary>
        /// 日期
        /// </summary>
        public string curDate { get; set; } = "";
        /// <summary>
        /// 机器编号
        /// </summary>
        public string machineName { get; set; } = "";
        /// <summary>
        /// 用户账号
        /// </summary>
        public string userName { get; set; } = "";
    }
}
