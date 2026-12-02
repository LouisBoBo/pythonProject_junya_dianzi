using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{
    /// <summary>
    /// 保养模板与设备关联表
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_TEMP_WC_LINK")]
    public class TBL_EAM_EM_BY_TEMP_WC_LINK : ModelBase
    {

        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMP_ID { get; set; }

        /// <summary>
        /// 工作中心ID
        /// </summary>
        public long CWC_ID { get; set; }

    }
}
