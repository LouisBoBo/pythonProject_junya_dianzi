namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架使用记录新增/编辑请求
    /// </summary>
    public class TestFixtureUseRecordRequestDto
    {
        /// <summary>
        /// 使用记录ID，新增时为空或0
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 库位编号，与生产型号一起定位唯一测试架
        /// </summary>
        public string location { get; set; } = string.Empty;

        /// <summary>
        /// 生产型号，同一库位存在多个测试架时必填
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 使用次数，必须为大于0的正整数
        /// </summary>
        public int useCount { get; set; }
    }

    /// <summary>
    /// 测试架使用记录列表行
    /// </summary>
    public class TestFixtureUseRecordListDto
    {
        /// <summary>
        /// 使用记录ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long fixtureId { get; set; }

        /// <summary>
        /// 库位
        /// </summary>
        public string? location { get; set; }

        /// <summary>
        /// 生产型号，取测试架台账
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 使用次数
        /// </summary>
        public int useCount { get; set; }

        /// <summary>
        /// 使用人工号
        /// </summary>
        public string? useAccount { get; set; }

        /// <summary>
        /// 使用人，按工号关联用户显示名
        /// </summary>
        public string? useUser { get; set; }

        /// <summary>
        /// 使用日期
        /// </summary>
        public DateTime? useDate { get; set; }
    }

    /// <summary>
    /// 库位关联测试架信息，用于录入前的校验与预警提示
    /// </summary>
    public class TestFixtureLocationInfoDto
    {
        /// <summary>
        /// 库位
        /// </summary>
        public string? location { get; set; }

        /// <summary>
        /// 库位上是否存在未报废的测试架
        /// </summary>
        public bool hasFixture { get; set; }

        /// <summary>
        /// 测试架状态：正常、已报修、已报废，无测试架时为空
        /// </summary>
        public string? fixtureStatus { get; set; }

        /// <summary>
        /// 已使用次数
        /// </summary>
        public int usedCount { get; set; }

        /// <summary>
        /// 预警次数
        /// </summary>
        public int alarmCount { get; set; }

        /// <summary>
        /// 使用寿命(次)
        /// </summary>
        public int lifeCount { get; set; }

        /// <summary>
        /// 生产型号
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 库位上的测试架清单，供按生产型号定位唯一测试架
        /// </summary>
        public List<TestFixtureLocationFixtureDto> fixtures { get; set; } = new List<TestFixtureLocationFixtureDto>();
    }

    /// <summary>
    /// 库位上的测试架明细
    /// </summary>
    public class TestFixtureLocationFixtureDto
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long fixtureId { get; set; }

        /// <summary>
        /// 生产型号
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 测试架状态：正常、已报修、已报废
        /// </summary>
        public string? fixtureStatus { get; set; }

        /// <summary>
        /// 已使用次数
        /// </summary>
        public int usedCount { get; set; }

        /// <summary>
        /// 预警次数
        /// </summary>
        public int alarmCount { get; set; }

        /// <summary>
        /// 使用寿命(次)
        /// </summary>
        public int lifeCount { get; set; }
    }
}
