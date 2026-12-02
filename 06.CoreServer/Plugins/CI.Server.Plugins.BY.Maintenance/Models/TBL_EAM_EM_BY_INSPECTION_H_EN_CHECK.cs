using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{  
    /// <summary>
    /// TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK")]
    public class TBL_EAM_EM_BY_INSPECTION_H_EN_CHECK : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long? CTASK_ID { get; set; }
    	
        /// <summary>
        /// 确认状态（0待确认，1通过，2需复检）
        /// </summary>
        public int CENGINEERING_CHECK_STATUS { get; set; }
    	
        /// <summary>
        /// 确认备注
        /// </summary>
        public string? CENGINEERING_CHECK_REMARK { get; set; }
    	
    } 
}
