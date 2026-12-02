namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetCodeReadLog_Args
    {
        public string Barcode { get; set; }
    }
    public class GetCodeReadLog_ReturnArgs
    {
        public DateTime ReadTime { get; set;}
        public string Barcode { get; set;}
        public string ReaderIP { get; set;}
        public string ReaderName { get; set;}
        public string ViewerIP { get; set;}
        public string ViewerName { get; set;}
        public string WC_NO { get; set;}
        public string WC_Name { get; set;}
    }
}
