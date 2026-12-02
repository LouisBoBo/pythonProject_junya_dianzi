namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架入库请求
    /// </summary>
    public class TestFixtureStockRequestDto
    {
        /// <summary>
        /// 申请单ID，关联TBL_TEST_FIXTURE_APPLY.CID
        /// </summary>
        public long applyId { get; set; }

        /// <summary>
        /// 入库日期，格式yyyy-MM-dd
        /// </summary>
        public string? stockDate { get; set; }

        /// <summary>
        /// 库位编号，测试架唯一标识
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
        /// 验收报告文件列表
        /// </summary>
        public List<TestFixtureAcceReportDto>? acceReports { get; set; }
    }

    /// <summary>
    /// 测试架验收报告文件
    /// </summary>
    public class TestFixtureAcceReportDto
    {
        /// <summary>
        /// 文件存储路径
        /// </summary>
        public string? CFILE_PATH { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        public string? CFILENAME { get; set; }

        /// <summary>
        /// 文件大小，单位字节
        /// </summary>
        public long? CFILE_SIZE { get; set; }

        /// <summary>
        /// 文件扩展名
        /// </summary>
        public string? CFILE_EXTENSION { get; set; }
    }
}
