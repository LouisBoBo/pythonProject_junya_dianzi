using CI.Server.Infrastructure;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    public class TBL_EAP_DC_POINT_UPLOAD_ITEM : ModelBase
    {
        /// <summary>
        /// 
        /// </summary>
        public long CPOINT_UPLOAD_ID { get; set; }
        /// <summary>
        /// 检测单元
        /// </summary>
        public string CTEST_UNIT { get; set; }
        /// <summary>
        /// 第一个点
        /// </summary>
        public string CPOINT1 { get; set; }
        /// <summary>
        /// 第二个点
        /// </summary>
        public string CPOINT2 { get; set; }
        /// <summary>
        /// 第三个点
        /// </summary>
        public string CPOINT3 { get; set; }
        /// <summary>
        /// 第四个点
        /// </summary>
        public string CPOINT4 { get; set; }
        /// <summary>
        /// 目标值
        /// </summary>
        public string CEXPECTED { get; set; }
        /// <summary>
        /// 实际值
        /// </summary>
        public string CMEASURED { get; set; }
        /// <summary>
        /// 结果
        /// </summary>
        public string CRESULT { get; set; }

    }
}
