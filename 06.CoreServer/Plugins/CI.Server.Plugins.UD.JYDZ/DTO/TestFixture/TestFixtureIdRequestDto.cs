namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 仅按主键操作的请求，用于删除附件等场景
    /// </summary>
    public class TestFixtureIdRequestDto
    {
        public long CID { get; set; }
    }

    /// <summary>
    /// 撤销申请请求
    /// </summary>
    public class TestFixtureCancelRequestDto
    {
        public long CID { get; set; }

        /// <summary>
        /// 撤销原因
        /// </summary>
        public string? comment { get; set; }
    }

    /// <summary>
    /// Word 文档预览请求：已落库附件按 CID 取文件，新上传未保存附件按上传返回的地址取文件
    /// </summary>
    public class TestFixtureWordPreviewRequestDto
    {
        public long CID { get; set; }
        public string? url { get; set; }
        public string? fileName { get; set; }
        public string? extension { get; set; }
    }
}