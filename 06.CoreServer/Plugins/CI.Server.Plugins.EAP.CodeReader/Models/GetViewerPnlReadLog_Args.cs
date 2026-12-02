namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetViewerPnlReadLog_Args
    {
        public string ViewerNO { get; set; }
        public string OrderNO { get; set; }
    }
    public class GetViewerPnlReadLog_ReturnArgs
    {
        public string Content { get; set; }
        public string CORDER_NO { get; set; }
        public string CITEM_NO { get; set; }
        public DateTime? CDATETIME_CREATED { get; set; }
        public string CREADER_NAME { get; set; }
        public string IP { get; set; }
        public string CVIEWER_NAME { get; set; }
        public string CVIEWER_IP { get; set; }
    }
}
