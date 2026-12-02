namespace CI.Server.Plugins.PnlCodeStatReport.Dto
{
    public class TransferCodeStatDto
    {
        public int TotalQty { get; set; }

        public int AddupQty { get; set; }
        public int TransferQty { get; set; }

        public List<VM_PCB_PNLS> CodeList { get; set; }
    }
}
