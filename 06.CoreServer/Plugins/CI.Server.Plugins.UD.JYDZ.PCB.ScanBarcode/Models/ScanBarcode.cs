namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Models
{
    /// <summary>
    /// 条码打印结果请求实体
    /// </summary>
    public class PrintResult
    {
        /// <summary>
        /// 业务ID，见GetScanBarcode的返回值
        /// </summary>
        public long BID { get; set; }
        /// <summary>
        /// 打印面 T：Top面 B：Bottom面
        /// </summary>
        public string FaceType { get; set; }
        /// <summary>
        /// Set码
        /// </summary>
        public List<ScanBarcode> Barcodes { get; set; }
    }

    /// <summary>
    /// 条码信息
    /// </summary>
    public class ScanBarcode
    {
        /// <summary>
        /// ID号
        /// </summary>
        public long ID { get; set; }
        /// <summary>
        /// 二维码
        /// </summary>
        public string BarCode { get; set; }
        /// <summary>
        /// 明码
        /// </summary>
        public string ClearCode { get; set; }
        /// <summary>
        /// 二维码的质量等级
        /// </summary>
        public string Level { get; set; }
        /// <summary>
        /// 子码，只有BarcodeType为All时，该属性有值
        /// </summary>
        public List<ScanBarcode> Children { get; set; }
    }

    /// <summary>
    /// SET码请求实体
    /// </summary>
    public class SetBarcode
    {
        /// <summary>
        /// 工单号，不为空
        /// </summary>
        public string LotNo { get; set; }
        /// <summary>
        /// pnl码，如果没读到该码，该字段为空
        /// </summary>
        public string PnlCode { get; set; }
        /// <summary>
        /// 产品编号，传软件界面的上的工程名，用于验证工单号与输入的产品型号是否匹配
        /// </summary>
        public string ItemNo { get; set; }
        /// <summary>
        /// 周期，手工输入panel板上印刷的周期
        /// </summary>
        public string CycleCode { get; set; }
        /// <summary>
        /// 是否打印明码 1：需要 0：不需要
        /// </summary>
        public string NeedClearCode { get; set; }
        /// <summary>
        /// 是否双面打印 1：是 0：否
        /// </summary>
        public string IsPrintBoth { get; set; }
        /// <summary>
        /// 打印面 T：Top面 B：Bottom
        /// </summary>
        public string FaceType { get; set; }
        /// <summary>
        /// 当前打印的panel，属于该工单第几个panel，用于双面打印，Top面获取Bottom面的二维码
        /// </summary>
        public int PnlIdxInLot { get; set; }
        /// <summary>
        /// 默认Set。值：Set /Pcs/All，备用
        /// </summary>
        public string BarcodeType { get; set; }
        /// <summary>
        /// Bottom面打印，该字段不能为空，用于获取Top的二维码
        /// </summary>
        public string BarcodeInTop { get; set; }

        /// <summary>
        /// set二维码码数量
        /// </summary>
        public int SetBarCodeCount { get; set; }
        /// <summary>
        /// set明码数量
        /// </summary>
        public int SetClearCodeCount { get; set; }
        /// <summary>
        /// pcs二维码码数量
        /// </summary>
        public int PcsBarCodeCount { get; set; }
        /// <summary>
        /// pcs明码数量
        /// </summary>
        public int PcsClearCodeCount { get; set; }

        /// <summary>
        /// 打印机编码，必填
        /// </summary>
        public string MachineNo { get; set; }
        /// <summary>
        /// 当前请求接口的时间（打码机）本机时间  
        /// </summary>
        public string CurDate { get; set; }
        /// <summary>
        /// 操作员姓名
        /// </summary>
        public string OpUser { get; set; }
        /// <summary>
        /// 1:补打 0：正常打印
        /// </summary>
        public string IsMakeUp { get; set; }
    }

    /// <summary>
    /// PCS码请求实体
    /// </summary>
    public class PcsBarcode
    {
        /// <summary>
        /// set码，不为空
        /// </summary>
        public string SetBarcode { get; set; }
        /// <summary>
        /// 是否打印明码 1：需要 0：不需要
        /// </summary>
        public string NeedClearCode { get; set; }
        /// <summary>
        /// 是否双面打印 1：是 0：否
        /// </summary>
        public string IsPrintBoth { get; set; }
        /// <summary>
        /// 打印面 T：Top面 B：Bottom
        /// </summary>
        public string FaceType { get; set; }
        /// <summary>
        /// 默认Pcs
        /// </summary>
        public string BarcodeType { get; set; }
        /// <summary>
        /// 打印机编码，必填
        /// </summary>
        public string MachineNo { get; set; }
        /// <summary>
        /// 当前请求接口的时间（打码机）本机时间  
        /// </summary>
        public string CurDate { get; set; }
        /// <summary>
        /// 操作员姓名
        /// </summary>
        public string OpUser { get; set; }
    }
}
