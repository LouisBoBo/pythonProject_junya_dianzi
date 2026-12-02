using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架验收报告表
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_ACCE_REPORT")]
    public class TBL_TEST_FIXTURE_ACCE_REPORT : ModelBase
    {
        /// <summary>
        /// 测试架入库ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        [SugarColumn(ColumnDescription = "测试架入库ID，关联TBL_TEST_FIXTURE_STOCK.CID")]
        public long CTEST_FIXTURE_STOCK_ID { get; set; }

        /// <summary>
        /// 文件存储系统中的文件标识
        /// </summary>
        [SugarColumn(Length = 1000, ColumnDescription = "文件存储系统中的文件标识")]
        public string CFILE_PATH { get; set; }

        /// <summary>
        /// 文件名
        /// </summary>
        [SugarColumn(Length = 256, ColumnDescription = "文件名")]
        public string CFILENAME { get; set; }

        /// <summary>
        /// 文件大小，单位字节
        /// </summary>
        [SugarColumn(ColumnDescription = "文件大小，单位字节")]
        public long? CFILE_SIZE { get; set; }

        /// <summary>
        /// 文件扩展名
        /// </summary>
        [SugarColumn(Length = 50, ColumnDescription = "文件扩展名")]
        public string CFILE_EXTENSION { get; set; }
    }
}