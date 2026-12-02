using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_MI_PROCESS_GENERAL")]
    public class VW_MI_PROCESS_GENERAL
    {
        public string ProductID { get; set; }
        public string ProcessID { get; set; }
        public string ParamID { get; set; }
        public string ParamName { get; set; }
        public string ParamValue { get; set; }
        public int DisplayOrder { get; set; }
    }
}