using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.SFC
{
    /// <summary>
    /// TBL_BD_ROUTE
    /// </summary>
    [SugarTable("TBL_BD_ROUTE")]
    public class TBL_BD_ROUTE : ModelBase
    {
        /// <summary>
        /// 流程分组ID
        /// </summary>
        public long? CROUTE_GROUP_ID { get; set; }
        /// <summary>
        /// 流程编号
        /// </summary>
        public string CROUTE_NO { get; set; }
        /// <summary>
        /// 版本号
        /// </summary>
        public string CVERSION { get; set; }
        /// <summary>
        /// 流程名称
        /// </summary>
        public string CROUTE_NAME { get; set; }
        /// <summary>
        /// 流程描述
        /// </summary>
        public string CROUTE_DESC { get; set; }
        /// <summary>
        /// 生效日期
        /// </summary>
        public DateTime? CDATE_START { get; set; }
        /// <summary>
        /// 时效日期
        /// </summary>
        public DateTime? CDATE_END { get; set; }
        /// <summary>
        /// 是否有效
        /// </summary>
        public string CIS_VALID { get; set; }
        /// <summary>
        /// 最新版本
        /// </summary>
        public string CIS_NEW { get; set; }
        /// <summary>
        /// 来源ID
        /// </summary>
        public string CSOURCE_ID { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CBODY { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CPARA { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }
    }
}
