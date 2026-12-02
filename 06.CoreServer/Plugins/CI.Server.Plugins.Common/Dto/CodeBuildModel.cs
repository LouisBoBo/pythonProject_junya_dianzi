namespace CI.Server.Plugins.Common
{
    public class CodeBuildModel
    {
        /// <summary>
        /// 编码规则编号
        /// </summary>
        public string RuleCode { get; set; }
        /// <summary>
        /// 编码规则ID
        /// </summary>
        public long RuleID { get; set; }
        /// <summary>
        /// 编码规则参数
        /// </summary>
        public Dictionary<string, string> DicParam { get; set; }
        /// <summary>
        /// 生成编码数量
        /// </summary>
        public int Qty { get; set; }
        /// <summary>
        /// 是否更新数据库
        /// </summary>
        public bool IsUpdate { get; set; } = true;
    }
}
