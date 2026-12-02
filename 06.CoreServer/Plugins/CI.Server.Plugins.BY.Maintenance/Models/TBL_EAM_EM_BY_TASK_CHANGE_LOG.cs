using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.BY.Maintenance.Models
{  
    /// <summary>
    /// TBL_EAM_EM_BY_TASK_CHANGE_LOG
    /// </summary>
    [SugarTable("TBL_EAM_EM_BY_TASK_CHANGE_LOG")]
    public class TBL_EAM_EM_BY_TASK_CHANGE_LOG : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long? CTASK_ID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? COLD_TIME { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CNEW_TIME { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CREMARK { get; set; }

        /// <summary>
        /// µ÷¶È±¸×¢
        /// </summary>
        public string? CDISPATCH_REMARK { get; set; }

    } 
}
