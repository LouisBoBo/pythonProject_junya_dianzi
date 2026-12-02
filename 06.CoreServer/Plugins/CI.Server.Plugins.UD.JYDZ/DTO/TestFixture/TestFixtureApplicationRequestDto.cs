namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架申请表单请求
    /// </summary>
    public class TestFixtureApplicationRequestDto
    {
        public long? CID { get; set; }
        public long? flowId { get; set; }
        public string? applyNo { get; set; }
        public string? applicationType { get; set; }
        public string? prodNo { get; set; }
        public string? customerCode { get; set; }
        public decimal? boardThickness { get; set; }
        public int? testPoints { get; set; }
        public int? unitCount { get; set; }
        public int? existFixtureCount { get; set; }
        public string? fixtureType { get; set; }
        public string? provideItems { get; set; }
        public string? fixtureCostPayer { get; set; }
        public decimal? orderArea { get; set; }
        public DateTime? deliveryDate { get; set; }
        public List<TestFixtureAttachmentRequestDto>? attachList { get; set; }
    }
}
