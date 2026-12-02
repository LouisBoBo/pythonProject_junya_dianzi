using CI.Server.Infrastructure;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_TEST_UPLOAD_ITEM : ModelBase
    {
        /// <summary>
        /// 主表ID
        /// </summary>
        public long CTEST_UPLOAD_ID { get; set; }
        /// <summary>
        /// 坐标
        /// </summary>
        public string COORDINATE { get; set; }
        /// <summary>
        /// 单元号
        /// </summary>
        public string CUNIT { get; set; }
        /// <summary>
        /// 设定值
        /// </summary>
        public string CTARGET { get; set; }
        /// <summary>
        /// 实测值
        /// </summary>
        public string CVALUE { get; set; }
        /// <summary>
        /// 结果
        /// </summary>
        public string CRESULT { get; set; }
    }
}
