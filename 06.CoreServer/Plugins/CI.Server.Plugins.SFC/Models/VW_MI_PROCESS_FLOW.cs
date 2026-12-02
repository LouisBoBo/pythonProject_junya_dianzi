using SqlSugar;

namespace CI.Server.Plugins.SFC
{

    [SugarTable("VW_MI_PROCESS_FLOW")]
    public class VW_MI_PROCESS_FLOW
    {
        public string ProductID { get; set; }
        public string ProcessID { get; set; }
        public int FlowIndex { get; set; }
        public string Remark { get; set; }
    }
}
