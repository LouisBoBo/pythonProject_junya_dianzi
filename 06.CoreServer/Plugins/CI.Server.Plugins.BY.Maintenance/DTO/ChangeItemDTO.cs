namespace CI.Server.Plugins.BY.Maintenance.DTO
{
    public class ChangeItemDTO
    {
        public long CID { get; set; }
        public DateTime StartTime { get; set; }
        public DateTime EndTime { get; set; }
        public string CDISPATCH_REMARK { get; set; }
        public string CREMARK { get; set; }

    }
}
