namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class ReaderHeartBeat_Args
    {
        public string IP { get; set; }
    }

    public class CodeReaderDto
    {
        public string  IP { get; set; }
        public string Barcode { get; set; }
    }
}
