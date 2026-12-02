namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架申请综合查询请求（查询页面与导出共用同一组过滤条件）
    /// </summary>
    public class TestFixtureQueryRequestDto
    {
        /// <summary>申请单号（模糊）</summary>
        public string? ApplyNo { get; set; }

        /// <summary>申请人（模糊）</summary>
        public string? ApplyUserName { get; set; }

        /// <summary>申请时间起（yyyy-MM-dd）</summary>
        public string? ApplyStartDate { get; set; }

        /// <summary>申请时间止（yyyy-MM-dd）</summary>
        public string? ApplyEndDate { get; set; }

        /// <summary>生产编号（模糊）</summary>
        public string? ProdNo { get; set; }

        /// <summary>客户代码（模糊）</summary>
        public string? CustomerCode { get; set; }

        /// <summary>测试架类型（字典编码精确匹配）</summary>
        public string? FixtureType { get; set; }

        /// <summary>当前节点ID</summary>
        public long? NodeId { get; set; }

        /// <summary>流程状态：已撤销/进行中/已完成，进行中表示未完成且未撤销</summary>
        public string? FlowStatus { get; set; }

        /// <summary>当前审核人（模糊）</summary>
        public string? CurrentHandler { get; set; }

        /// <summary>完成时间起（yyyy-MM-dd）</summary>
        public string? FinishStartDate { get; set; }

        /// <summary>完成时间止（yyyy-MM-dd）</summary>
        public string? FinishEndDate { get; set; }

        /// <summary>页码，从1开始</summary>
        public int PageIndex { get; set; } = 1;

        /// <summary>每页条数</summary>
        public int PageSize { get; set; } = 10;
    }
}
