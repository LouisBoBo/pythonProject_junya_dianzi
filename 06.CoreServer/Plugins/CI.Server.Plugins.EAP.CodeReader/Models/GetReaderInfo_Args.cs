using System.Data;

namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetReaderInfo_Args
    {
        public string condition { get; set; }
    }
    public class GetReaderInfo_ReturnArgs
    {
        public DataTable readers { get; set; }
        public int readercount { get; set; }
        public int onlinecount { get; set; }
        public int offlinecount { get; set; }
    }
}
