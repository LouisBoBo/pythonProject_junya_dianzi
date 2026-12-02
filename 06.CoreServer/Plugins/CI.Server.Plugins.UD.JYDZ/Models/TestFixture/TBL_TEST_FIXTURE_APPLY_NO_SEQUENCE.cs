using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架申请工单号序号
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE")]
    public class TBL_TEST_FIXTURE_APPLY_NO_SEQUENCE : ModelBase
    {
        /// <summary>工单编号前缀，通常取流程CFLOW_PREFIX</summary>
        public string CNO_PREFIX { get; set; } = string.Empty;

        /// <summary>工单编号日期段，格式yyyyMMdd</summary>
        public string CNO_DATE { get; set; } = string.Empty;

        /// <summary>该前缀和日期已分配的最大序号</summary>
        public long CLAST_SEQUENCE { get; set; }
    }
}
