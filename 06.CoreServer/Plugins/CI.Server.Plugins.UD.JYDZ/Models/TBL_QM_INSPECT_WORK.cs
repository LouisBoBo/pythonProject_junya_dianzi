using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_QM_INSPECT_WORK
    /// </summary>
    [SugarTable("TBL_QM_INSPECT_WORK")]
    public class TBL_QM_INSPECT_WORK : ModelBase
    {
	
        /// <summary>
        /// 工序ID
        /// </summary>
        public long? CPROCESS_ID { get; set; }
    	
        /// <summary>
        /// 点检限制用时(分钟)
        /// </summary>
        public long? CWORK_TIME { get; set; }
    	
    } 
}
