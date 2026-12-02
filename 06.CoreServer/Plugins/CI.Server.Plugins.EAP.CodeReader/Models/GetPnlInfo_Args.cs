namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetPnlInfo_Args
    {
        public string OrderNo { get; set; }
    }
    public class GetPnlInfo_ReturnArgs: TBL_SFC_PCB_PNL
    {
        public GetBarcodeTraceInfo_ReturnArgs BarcodeTraceInfo { get; set; }
    }
}
