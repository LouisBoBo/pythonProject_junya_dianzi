namespace CI.Server.Plugins.TPM.PointInspection.DTO
{
    public class InspectionDTO
    {
        public long CID { get; set; }
        public string? CINPUT_VALUE { get; set; }
        public long CHID { get; set; }
        public string? Inspection { get; set; }
        public string? Production { get; set; }
        public string? ConfirmQuality { get; set; }
    }
}
