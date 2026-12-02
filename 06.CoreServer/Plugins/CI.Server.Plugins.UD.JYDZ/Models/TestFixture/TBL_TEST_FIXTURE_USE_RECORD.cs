using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架使用记录
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_USE_RECORD")]
    public class TBL_TEST_FIXTURE_USE_RECORD : ModelBase
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long CFIXTURE_ID { get; set; }

        /// <summary>
        /// 库位编号
        /// </summary>
        public string CLOCATION { get; set; } = string.Empty;

        /// <summary>
        /// 使用次数，默认1
        /// </summary>
        public int CUSE_COUNT { get; set; }
    }
}
