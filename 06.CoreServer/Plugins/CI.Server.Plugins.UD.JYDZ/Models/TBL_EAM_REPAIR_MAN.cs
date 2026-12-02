using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 指派人员列表
    /// </summary>
    [SugarTable("TBL_EAM_REPAIR_MAN")]
    public class TBL_EAM_REPAIR_MAN : ModelBase
    {
        /// <summary>
        /// 维修单ID
        /// </summary>
        public long CREPAIR_ID { get; set; }
        /// <summary>
        /// 维修单编号
        /// </summary>
        public string CREPAIR_CODE { get; set; }
        /// <summary>
        /// 指派人账号
        /// </summary>
        public string CREPAIR_MAN_CODE_PRE { get; set; }
        /// <summary>
        /// 指派人名称
        /// </summary>
        public string CREPAIR_MAN_NAME_PRE { get; set; }

        /// <summary>
        /// 开始时间
        /// </summary>

        public DateTime? CSTART_TIME { get; set; }

        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? CEND_TIME { get; set; }

    }
}
