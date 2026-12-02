namespace CI.Server.Plugins.UD.JYDZ.PCB.ScanBarcode.Models
{
    public class LogContentDto
    {
        public string DeviceNo { set; get; }
        public string FileName { get; set; }
        public DateTime LogDate { set; get; }
        public string Content { get; set; }
        public int RowIndex { set; get; }
        public string BarCodes { get; set; }

        public string ParentBarCode { get; set; }
        public string ParentBarCodeType { set; get; }

        public string PrintStatus { get; set; }
    }
}
