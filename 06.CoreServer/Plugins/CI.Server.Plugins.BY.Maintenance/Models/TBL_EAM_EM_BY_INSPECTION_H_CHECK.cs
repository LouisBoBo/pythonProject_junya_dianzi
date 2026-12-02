using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{  
    /// <summary>
    /// 设备保养确认表
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_INSPECTION_H_CHECK")]
    public class TBL_EAM_EM_BY_INSPECTION_H_CHECK : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long? CTASK_ID { get; set; }
    	
        /// <summary>
        /// 确认状态（0待确认，1通过，2需复检）
        /// </summary>
        public int CIPQC_CHECK_STATUS { get; set; }
    	
        /// <summary>
        /// 确认备注
        /// </summary>
        public string? CIPQC_CHECK_REMARK { get; set; }
    	
    } 
}
