using SqlSugar;

namespace CI.Server.Plugins.QM.IPQC
{
    [SugarTable("VW_WIP_Online")]
    public class VW_WIP_Online
    {
        public string ProductID { get; set; }
        public string FlowCardNo { get; set; }
        public string ProcessID { get; set; }
    }
}