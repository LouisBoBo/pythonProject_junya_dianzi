namespace CI.Server.Plugins.BY.Maintenance.Models
{
    public class InspectStatDto
    {
        public string CWC_NO { get; set; }
        public string CWC_NAME { get; set; }

        public int CQTY { get; set; }
        public int CINSPECT_QTY { get; set; }
        public int CNOT_INSPECT_QTY { get; set; }
        public double CRATE { get; set; }
    }
}
