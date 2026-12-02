namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架报修请求
    /// </summary>
    public class TestFixtureRepairRequestDto
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long fixtureId { get; set; }

        /// <summary>
        /// 异常发生时间，格式yyyy-MM-dd
        /// </summary>
        public string? abnormalTime { get; set; }

        /// <summary>
        /// 异常描述
        /// </summary>
        public string? abnormalDesc { get; set; }
    }

    /// <summary>
    /// 测试架报废请求
    /// </summary>
    public class TestFixtureScrapRequestDto
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long fixtureId { get; set; }
    }

    /// <summary>
    /// 测试架维修完成请求
    /// </summary>
    public class TestFixtureFinishRepairDto
    {
        /// <summary>
        /// 报修记录ID，关联TBL_TEST_FIXTURE_REPAIR.CID
        /// </summary>
        public long repairId { get; set; }

        /// <summary>
        /// 异常原因
        /// </summary>
        public string? abnormalReason { get; set; }

        /// <summary>
        /// 处理措施
        /// </summary>
        public string? handleMeasure { get; set; }
    }

    /// <summary>
    /// 测试架维修记录列表行
    /// </summary>
    public class TestFixtureRepairListDto
    {
        /// <summary>
        /// 报修记录ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 测试架ID
        /// </summary>
        public long fixtureId { get; set; }

        /// <summary>
        /// 库位
        /// </summary>
        public string? location { get; set; }

        /// <summary>
        /// 生产型号
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 报修人工号
        /// </summary>
        public string? reportAccount { get; set; }

        /// <summary>
        /// 报修人
        /// </summary>
        public string? reportUser { get; set; }

        /// <summary>
        /// 报修时间
        /// </summary>
        public DateTime reportTime { get; set; }

        /// <summary>
        /// 异常描述
        /// </summary>
        public string? abnormalDesc { get; set; }

        /// <summary>
        /// 维修状态
        /// </summary>
        public string? fixStatus { get; set; }

        /// <summary>
        /// 维修人工号
        /// </summary>
        public string? fixAccount { get; set; }

        /// <summary>
        /// 维修人
        /// </summary>
        public string? fixUser { get; set; }

        /// <summary>
        /// 维修时间
        /// </summary>
        public DateTime? fixTime { get; set; }

        /// <summary>
        /// 异常原因
        /// </summary>
        public string? abnormalReason { get; set; }

        /// <summary>
        /// 处理措施
        /// </summary>
        public string? handleMeasure { get; set; }
    }
}
