namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetPnlReadCount_Args
    {
        public string itemno { get; set; }
        public string orderno { get; set; }
        public DateTime? stime { get; set; }
        public DateTime? etime { get; set; }

        public int pageIndex { get; set; }
        public int pageSize { get; set; }
    }
}
