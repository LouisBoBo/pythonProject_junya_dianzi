namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public enum GetViewerinfoMode
    {
        Simple,
        Full
    }
    public class GetCodeViewerInfo_Args
    {
        public GetViewerinfoMode Mode { get; set; }
        public List<string> IpList { get; set; }
    }
    public class GetCodeViewerInfo_ReturnArgs 
    {
        public string ServerIP { get; set; } = "10.201.48.32";
        public ushort ServerPort { get; set; } = 6936;
        public string ViewNo { get; set; }
        public string ViewName { get; set; }
        public string ViewIP { get; set; }
        public ushort ViewPort { get; set; }

        public List<GetCodeViewerInfo_ReadInfo> Readers { get; set; }
        public List<ReaderCodeInfo> Top100CodeList { get; set; }
    }
    public class GetCodeViewerInfo_ReadInfo
    {
        public string ReaderNo { get; set; }
        public string ReaderName { get; set; }
        public string ReaderIP { get; set; }
        public string ReaderPort { get; set; }
        public string ReaderOnline { get; set; }
    }
    public class ReaderCodeInfo
    {
        public DateTime Time { get; set; }
        public string IP { get; set; }
        public string ReaderName { get; set; }
        public string Content { get; set; }
        public string LotNo { get; set; }
        public string ItemNo { get; set; }
    }

}
