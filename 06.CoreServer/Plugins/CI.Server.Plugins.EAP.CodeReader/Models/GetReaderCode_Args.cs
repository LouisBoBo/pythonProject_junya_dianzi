namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetReaderCode_Args
    {
        public string readerip { get; set; }
        public int pageindex { get; set; } = 1;
        public int pagesize { get; set; } = 20;

    }
    public class GetReaderCode_ReturnArgs
    {
        public DateTime ReaderTime { get; set; }
        public string Content { get; set; }
    }
}
