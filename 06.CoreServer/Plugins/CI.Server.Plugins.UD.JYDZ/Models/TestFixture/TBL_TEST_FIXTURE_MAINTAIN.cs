using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架保养记录
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_MAINTAIN")]
    public class TBL_TEST_FIXTURE_MAINTAIN : ModelBase
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long CFIXTURE_ID { get; set; }

        /// <summary>
        /// 库位快照
        /// </summary>
        public string? CLOCATION { get; set; }

        /// <summary>
        /// 生产型号快照，与库位一起定位唯一测试架
        /// </summary>
        public string? CPRODUCTION_MODEL { get; set; }

        /// <summary>
        /// 保养类型，如定期保养、超期未使用保养
        /// </summary>
        public string? CMAINTAIN_TYPE { get; set; }

        /// <summary>
        /// 保养时间
        /// </summary>
        public DateTime CMAINTAIN_TIME { get; set; }

        /// <summary>
        /// 保养人工号
        /// </summary>
        public string? CMAINTAIN_ACCOUNT { get; set; }

        /// <summary>
        /// 保养人姓名
        /// </summary>
        public string? CMAINTAIN_NAME { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }
    }
}
