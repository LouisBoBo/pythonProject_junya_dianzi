namespace CI.Server.Plugins.PnlCodeStatReport.Dto
{
    public class ReadCodeStatDto
    {
        public int TotalQty { get; set; }

        public int OKQty { get; set; }
        public int NGQty { get; set; }

        public double OKRate { get; set; }

        public bool ShowBar { get; set; }

        public List<TBL_SFC_PCB_PNL_LOG> CodeList { get; set; }
    }
}
