using System.Reflection.Metadata.Ecma335;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetBarcodeTraceInfo_Args
    {
        public string Barcode { get; set; }
    }
    public class GetBarcodeTraceInfo_ReturnArgs
    {
        public List<PnlListInfo> PnlList { get; set; }
        public PnlInfo PnlInfo { get; set; }
        public List<SetPcsInfo> SetPcsInfo { get; set; }
    }
    public class SetPcsInfo 
    {
        public DateTime? PrintTime { get; set; }
        public string ParentBarcode { get; set; }
        public string Barcode { get; set; }
        public string PrintMachine { get; set; }
        public int Seq { get; set; }
        public Enum_codeType CodeType { get; set; }
    }
    public class PnlInfo 
    {
        public string OrderNo { get; set; }
        public string ItemNo { get; set; }
        public DateTime? PrintTime { get; set; }
        public string Barcode { get; set; }
        public List<PnlInfo> InnerBarcode { get; set; }
        public string PrintMachine { get; set; }
    }
    public class PnlListInfo 
    {
        public string OrderNo { get; set; }
        public string ItemNo { get; set; }
        public DateTime? PrintTime { get; set; }
        public string ParentBarcode { get; set; }
        public string Barcode { get; set; }
        public string PrintMachine { get; set; }
    }
}
