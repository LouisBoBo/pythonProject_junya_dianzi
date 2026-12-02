namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架保养请求，支持多选批量保养
    /// </summary>
    public class TestFixtureMaintainRequestDto
    {
        /// <summary>
        /// 测试架ID集合，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public List<long> fixtureIds { get; set; } = new List<long>();

        /// <summary>
        /// 保养备注
        /// </summary>
        public string? remark { get; set; }
    }

    /// <summary>
    /// 待保养测试架列表行
    /// </summary>
    public class TestFixtureMaintainListDto
    {
        /// <summary>
        /// 测试架ID
        /// </summary>
        public long CID { get; set; }

        /// <summary>
        /// 库位
        /// </summary>
        public string? location { get; set; }

        /// <summary>
        /// 生产型号
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 测试架类型，保存字典编码
        /// </summary>
        public string? fixtureType { get; set; }

        /// <summary>
        /// 上次使用时间
        /// </summary>
        public DateTime? lastUsedTime { get; set; }

        /// <summary>
        /// 上次保养时间
        /// </summary>
        public DateTime? lastMaintainTime { get; set; }
    }

    /// <summary>
    /// 测试架保养记录列表行
    /// </summary>
    public class TestFixtureMaintainRecordListDto
    {
        /// <summary>
        /// 保养记录ID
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
        /// 生产型号，优先取保养记录快照
        /// </summary>
        public string? productionModel { get; set; }

        /// <summary>
        /// 测试架类型，保存字典编码
        /// </summary>
        public string? fixtureType { get; set; }

        /// <summary>
        /// 保养人工号
        /// </summary>
        public string? maintainAccount { get; set; }

        /// <summary>
        /// 保养人员，按工号关联用户显示名
        /// </summary>
        public string? maintainUser { get; set; }

        /// <summary>
        /// 保养时间
        /// </summary>
        public DateTime? maintainTime { get; set; }

        /// <summary>
        /// 保养类型
        /// </summary>
        public string? maintainType { get; set; }

        /// <summary>
        /// 备注
        /// </summary>
        public string? remark { get; set; }
    }
}
