using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.PCB.Package
{
    public class Auto_Rule_Model
    {
        public long ruleID { get; set; }
        public Dictionary<string, string> dicParam { get; set; }
        public int qty { get; set; }
        public bool isUpdate { get; set; } = true;
    }
}