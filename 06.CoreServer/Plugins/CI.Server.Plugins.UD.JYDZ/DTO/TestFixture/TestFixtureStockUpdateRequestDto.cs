namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架入库记录编辑请求，校验规则与入库保持一致。
    /// </summary>
    public class TestFixtureStockUpdateRequestDto
    {
        /// <summary>
        /// 测试架入库记录ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 入库日期，格式yyyy-MM-dd
        /// </summary>
        public string? stockDate { get; set; }

        /// <summary>
        /// 库位编号
        /// </summary>
        public string location { get; set; } = string.Empty;

        /// <summary>
        /// 供应商，数据字典父编码TestFixtureSupplier的CDIC_CODE
        /// </summary>
        public string supplier { get; set; } = string.Empty;

        /// <summary>
        /// 测试架点数
        /// </summary>
        public int fixturePoints { get; set; }

        /// <summary>
        /// 使用寿命(次)
        /// </summary>
        public int lifeCount { get; set; }

        /// <summary>
        /// 报警次数
        /// </summary>
        public int alarmCount { get; set; }

        /// <summary>
        /// 验收报告文件列表（含已存在的报告与新上传的报告）
        /// </summary>
        public List<TestFixtureAcceReportDto>? acceReports { get; set; }
    }
}
