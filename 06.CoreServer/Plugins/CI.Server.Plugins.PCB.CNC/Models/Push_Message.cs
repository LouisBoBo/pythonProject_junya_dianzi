namespace CI.Server.Plugins.PCB.CNC.Models
{
    public class Push_Message
    {
        public List<TBL_MSG_USER> users { get; set; }
        public string content { get; set; }
        public string title { get; set; }
    }
}
