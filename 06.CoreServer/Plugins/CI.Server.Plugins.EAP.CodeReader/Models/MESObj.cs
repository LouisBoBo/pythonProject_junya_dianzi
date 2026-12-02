namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class MESResponse<T>
    {
        public T data { get; set; }
        public bool? success { get; set; }
        public string msg { get; set; }
        public int code { get; set; }
    }
    public class MESGetProjectRst
    {
        public string project { get; set; }
        public string layer { get; set; }
    }
}
