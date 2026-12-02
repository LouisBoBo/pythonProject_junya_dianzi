using SqlSugar;

namespace CI.Server.Plugins.SFC.WS
{
    [SugarTable("VW_WIP_Online")]
    public class VW_WIP_Online
    {
        public string ProductID { get; set; }
        public string FlowCardNo { get; set; }
        public string ProcessID { get; set; }
        public int Wip { get; set; }

        public int PANELS { get; set; }
        public int SETS_QTY { get; set; }
    }
}