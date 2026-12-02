using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 设备保养-预防措施-附件
    /// </summary>
    [SugarTable("TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT")]
    public class TBL_EAM_EM_MAINTENANCE_PRECAUTION_ATTACHMENT : ModelBase
    {
        /// <summary>
        /// 设备保养-预防措施-ID
        /// </summary>
        public long CMAIN_ID { get; set; }

        /// <summary>
        /// 设备保养-预防措施-明细-ID
        /// </summary>
        public long CDTL_ID { get; set; }

        /// <summary>
        /// 附件路径
        /// </summary>
        public string CPATH { get; set; }
    }
}
