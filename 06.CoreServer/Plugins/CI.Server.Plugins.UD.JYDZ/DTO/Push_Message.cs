using CI.Server.Plugins.UD.JYDZ.Models;

namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class Push_Message
    {
        public List<TBL_MSG_USER> users { get; set; }
        public string content { get; set; }
        public string title { get; set; }
    }
}
