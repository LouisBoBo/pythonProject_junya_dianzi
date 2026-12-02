namespace CI.Server.Plugins.PnlCodeStatReport.Dto
{
    public class PnlCodeDto
    {
        public string PnlCode { get; set; }
        public DateTime PrintTime { get; set; }
        public string PnlCodeType { get; set; }
        public int PrintType { get; set; }
        public string PrinterNo { get; set; }

        public string TransferMode { get; set; }

        public string Size { get; set; }
        public string Posiziton { get; set; }
        public string  OrderNo { get; set; }

        public long ItemId { get; set; }
        public string ItemNo  { get; set; }
        public decimal Len { get; set; }
        public decimal Width { get; set; }
        public decimal PanelThick { get; set; }
        public decimal CopperThick { get; set; }
        public string CopperThickStr { get; set; }

        public List<TBL_SFC_PCB_PNL_LOG> CodeReadList { get; set; }

    }
}
