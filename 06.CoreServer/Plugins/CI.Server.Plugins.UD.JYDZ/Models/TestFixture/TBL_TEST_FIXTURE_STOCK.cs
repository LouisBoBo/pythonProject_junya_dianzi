using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架入库台账
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_STOCK")]
    public class TBL_TEST_FIXTURE_STOCK : ModelBase
    {
        /// <summary>
        /// 所属申请单ID，关联TBL_TEST_FIXTURE_APPLY.CID
        /// </summary>
        public long CAPPLY_ID { get; set; }

        /// <summary>
        /// 所属申请单号（冗余快照）
        /// </summary>
        public string CAPPLY_NO { get; set; } = string.Empty;

        /// <summary>
        /// 入库日期
        /// </summary>
        public DateTime CSTOCK_DATE { get; set; }

        /// <summary>
        /// 库位，测试架的唯一标识
        /// </summary>
        public string CLOCATION { get; set; } = string.Empty;

        /// <summary>
        /// 生产型号，入库时由申请单自动带出
        /// </summary>
        public string? CPRODUCTION_MODEL { get; set; }

        /// <summary>
        /// 客户代码，入库时由申请单自动带出
        /// </summary>
        public string? CCUSTOMER_CODE { get; set; }

        /// <summary>
        /// 供应商，来自数据字典父编码TestFixtureSupplier，保存CDIC_CODE
        /// </summary>
        public string CSUPPLIER { get; set; } = string.Empty;

        /// <summary>
        /// 测试架类型，入库时由申请单自动带出
        /// </summary>
        public string? CFIXTURE_TYPE { get; set; }

        /// <summary>
        /// 测试架点数
        /// </summary>
        public int CFIXTURE_POINTS { get; set; }

        /// <summary>
        /// 使用寿命(次)，默认200000
        /// </summary>
        public int CLIFE_COUNT { get; set; }

        /// <summary>
        /// 报警次数，默认180000
        /// </summary>
        public int CALARM_COUNT { get; set; }

        /// <summary>
        /// 测试架状态：正常、已报修、已报废
        /// </summary>
        public string CFIXTURE_STATUS { get; set; } = string.Empty;

        /// <summary>
        /// 已使用次数，使用登记时累加
        /// </summary>
        public int CUSED_COUNT { get; set; }

        /// <summary>
        /// 最后使用时间，用于一年未使用筛选
        /// </summary>
        public DateTime? CLAST_USED_TIME { get; set; }

        /// <summary>
        /// 最后保养时间
        /// </summary>
        public DateTime? CLAST_MAINTAIN_TIME { get; set; }

        /// <summary>
        /// 报废时间
        /// </summary>
        public DateTime? CSCRAP_TIME { get; set; }

        /// <summary>
        /// 报废操作人工号
        /// </summary>
        public string? CSCRAP_ACCOUNT { get; set; }
    }
}
