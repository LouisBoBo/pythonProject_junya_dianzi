using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架-流程管理
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_FLOW_INFO")]
    public class TBL_TEST_FIXTURE_FLOW_INFO : ModelBase
    {
        /// <summary>
        /// 流程名称
        /// </summary>
        public string? CFLOW_NAME { get; set; }

        /// <summary>
        /// 流程单号前缀，如CSJWF
        /// </summary>
        public string? CFLOW_PREFIX { get; set; }

        /// <summary>
        /// 流程描述
        /// </summary>
        public string? CFLOW_DESC { get; set; }
    }
}
