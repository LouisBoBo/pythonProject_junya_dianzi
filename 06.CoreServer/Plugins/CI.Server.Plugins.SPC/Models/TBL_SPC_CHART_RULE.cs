using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 判异规则
    /// </summary>
    [SugarTable("TBL_SPC_CHART_RULE")]
    public class TBL_SPC_CHART_RULE : ModelBase
    {
        /// <summary>
        /// 控制图ID
        /// </summary>
        public long CCHART_ID { get; set; }
        /// <summary>
        /// 判异规则
        /// </summary>
        public long CRULE_ID { get; set; }
        /// <summary>
        /// 参数
        /// </summary>
        [SugarColumn(IsJson = true)]
        public double[] CPARAM { get; set; }
    }
}
