namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetLotInfo_Args
    {
        public string OrderNo { get; set; } 
        public string ItemNo { get; set; } 
    }
    public class GetLotInfo_ReturnArgs: TBL_SFC_PCB_BARCODE_PARAM
    {
        public List<TBL_SFC_PCB_PNL> PnlList { get; set;}
    }
}
