using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_SHIFT_TIME
    /// </summary>
    [SugarTable("TBL_BD_SHIFT_TIME")]
    public class TBL_BD_SHIFT_TIME : ModelBase
    {
	
        /// <summary>
        /// 班次ID
        /// </summary>
        public long? CSHIFT_ID { get; set; }
    	
        /// <summary>
        /// 序号
        /// </summary>
        public int? CSEQ { get; set; }
    	
        /// <summary>
        /// 时间段ID
        /// </summary>
        public long? CTIME_SECTION_ID { get; set; }
    	
    } 
}
