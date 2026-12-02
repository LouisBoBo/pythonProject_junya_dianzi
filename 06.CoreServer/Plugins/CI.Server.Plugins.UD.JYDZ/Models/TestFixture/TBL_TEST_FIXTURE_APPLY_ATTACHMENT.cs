using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架申请附件
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_APPLY_ATTACHMENT")]
    public class TBL_TEST_FIXTURE_APPLY_ATTACHMENT : ModelBase
    {
        /// <summary>申请单ID，关联TBL_TEST_FIXTURE_APPLY.CID</summary>
        public long CAPPLY_ID { get; set; }

        /// <summary>附件类型，如申请附件、测试报告</summary>
        public string CATTACHMENT_TYPE { get; set; } = string.Empty;

        /// <summary>文件存储系统中的文件路径</summary>
        public string CFILE_PATH { get; set; } = string.Empty;

        /// <summary>文件名</summary>
        public string CFILENAME { get; set; } = string.Empty;

        /// <summary>文件大小，单位字节</summary>
        public long? CFILE_SIZE { get; set; }

        /// <summary>文件扩展名</summary>
        public string? CFILE_EXTENSION { get; set; }

        /// <summary>上传人工号</summary>
        public string? CUPLOAD_ACCOUNT { get; set; }

        /// <summary>上传人姓名</summary>
        public string? CUPLOAD_NAME { get; set; }

        /// <summary>上传时间</summary>
        public DateTime CUPLOAD_TIME { get; set; }

        /// <summary>上传节点</summary>
        public string CUPLOAD_NODE { get; set; } = string.Empty;
    }
}
