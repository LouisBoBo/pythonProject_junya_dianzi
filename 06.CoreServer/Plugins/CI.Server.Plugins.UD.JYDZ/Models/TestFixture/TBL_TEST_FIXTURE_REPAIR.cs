using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{
    /// <summary>
    /// 测试架报修/维修记录
    /// </summary>
    [SugarTable("TBL_TEST_FIXTURE_REPAIR")]
    public class TBL_TEST_FIXTURE_REPAIR : ModelBase
    {
        /// <summary>
        /// 测试架ID，关联TBL_TEST_FIXTURE_STOCK.CID
        /// </summary>
        public long CFIXTURE_ID { get; set; }

        /// <summary>
        /// 库位快照
        /// </summary>
        public string? CLOCATION { get; set; }

        /// <summary>
        /// 生产型号快照，与库位一起定位唯一测试架
        /// </summary>
        public string? CPRODUCTION_MODEL { get; set; }

        /// <summary>
        /// 异常发生时间
        /// </summary>
        public DateTime CABNORMAL_TIME { get; set; }

        /// <summary>
        /// 异常描述
        /// </summary>
        public string? CABNORMAL_DESC { get; set; }

        /// <summary>
        /// 报修人工号
        /// </summary>
        public string? CREPORT_ACCOUNT { get; set; }

        /// <summary>
        /// 报修人姓名
        /// </summary>
        public string? CREPORT_NAME { get; set; }

        /// <summary>
        /// 报修时间
        /// </summary>
        public DateTime CREPORT_TIME { get; set; }

        /// <summary>
        /// 维修状态：未维修、维修中、已维修
        /// </summary>
        public string CREPAIR_STATUS { get; set; } = string.Empty;

        /// <summary>
        /// 异常原因
        /// </summary>
        public string? CREPAIR_CAUSE { get; set; }

        /// <summary>
        /// 处理措施
        /// </summary>
        public string? CREPAIR_MEASURE { get; set; }

        /// <summary>
        /// 维修人工号
        /// </summary>
        public string? CREPAIR_ACCOUNT { get; set; }

        /// <summary>
        /// 维修人姓名
        /// </summary>
        public string? CREPAIR_NAME { get; set; }

        /// <summary>
        /// 维修完成时间
        /// </summary>
        public DateTime? CREPAIR_TIME { get; set; }
    }
}
