using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_PROCESS_USER")]
    public class VW_PROCESS_USER
    {
        public long CPROCESS_ID { get; set; }
        public string CPROCESS_NO { get; set; }
        public string CPROCESS_NAME { get; set; }
        public string CUSER_NAME { get; set; }
        public string CDISPLAY_NAME { get; set; }
    }
}