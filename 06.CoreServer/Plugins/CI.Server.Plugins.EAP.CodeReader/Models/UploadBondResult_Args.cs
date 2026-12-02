namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class UploadBondResult_Args
    {
        public Innercode[] innerCodes { get; set; }
        public string groupNo { get; set; }
        public string outterProject { get; set; }
        public string equipmentNo { get; set; }
        public string user { get; set; }
        public string materialcode { get; set; }
        public DateTime time { get; set; }
 
        public class Innercode
        {
            public string code { get; set; }
            public string name { get; set; }
        }
    }
}
