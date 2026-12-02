namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 测试架申请附件请求
    /// </summary>
    public class TestFixtureAttachmentRequestDto
    {
        public long? CID { get; set; }
        public string? fileName { get; set; }
        public string? fileUrl { get; set; }
        public string? attachmentType { get; set; }
        public string? uploadAccount { get; set; }
        public string? uploadName { get; set; }
        public DateTime? uploadTime { get; set; }
        public string? uploadNode { get; set; }
        public long? fileSize { get; set; }
        public string? fileExtension { get; set; }
    }
}
