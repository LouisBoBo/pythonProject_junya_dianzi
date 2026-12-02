namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架申请审批请求
    /// </summary>
    public class TestFixtureApproveRequestDto
    {
        public long CID { get; set; }
        public string? approveRemark { get; set; }

        /// <summary>
        /// 订单面积（计划部审核可编辑）
        /// </summary>
        public decimal? orderArea { get; set; }

        /// <summary>
        /// 治具费用支付方（计划部审核可编辑）
        /// </summary>
        public string? fixtureCostPayer { get; set; }

        /// <summary>
        /// 交期（计划部审核可编辑）
        /// </summary>
        public DateTime? deliveryDate { get; set; }

        /// <summary>
        /// 测试架类型（生产部审核可编辑）
        /// </summary>
        public string? fixtureType { get; set; }
    }
}
