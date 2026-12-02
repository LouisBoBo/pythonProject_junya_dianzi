namespace CI.Server.Plugins.UD.JYDZ
{
    public class AutoRuleDto
    {
        public long ruleID { get; set; }
        public Dictionary<string, string> dicParam { get; set; }
        public int qty { get; set; }
        public bool isUpdate { get; set; } = true;
    }
}
