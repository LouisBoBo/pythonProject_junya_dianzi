namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    /// <summary>
    /// 上传pcs set 打码结果参数
    /// </summary>
    public class RecordCodePNLLog_Args
    {
        public string pnlCode { get; set; }
        public Enum_pnlFace pnlFace { get; set; }
        public string code { get; set; }
        public double positionX { get; set; }
        public double positionY { get; set; }
        public Enum_type type { get; set; }
        public int no { get; set; }
        public Enum_codeType codeType { get; set; }

    }
    /// <summary>
    /// pnl面别
    /// </summary>
    public enum Enum_pnlFace 
    {
        Top = 0,
        Bot=1
    }
    /// <summary>
    /// 打印类型
    /// </summary>
    public enum Enum_type
    {
        PlainCode = 0,
        QRCode=1
    }
    /// <summary>
    /// 码类型
    /// </summary>
    public enum Enum_codeType
    {
        Lot = 0,
        Pnl=1,
        Set=2,
        Pcs=3,
    }
    public class RecordCodePNLLog_ReturnArgs
    {

    }
}
