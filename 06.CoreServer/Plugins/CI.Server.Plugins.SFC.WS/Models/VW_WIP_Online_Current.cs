using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_WIP_Online_Current")]
    public class VW_WIP_Online_Current
    {
        public string ProductID { get; set; }
        public string FlowCardNo { get; set; }
        public string ProcessID { get; set; }
        public int Wip { get; set; }
        public string Unit { get; set; }
        public string LayoutFor { get; set; }
        public int SETperPCS { get; set; }
    }
}