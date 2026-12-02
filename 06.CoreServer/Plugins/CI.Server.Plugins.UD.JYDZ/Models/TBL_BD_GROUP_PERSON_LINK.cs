using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_GROUP_PERSON_LINK
    /// </summary>
    [SugarTable("TBL_BD_GROUP_PERSON_LINK")]
    public class TBL_BD_GROUP_PERSON_LINK : ModelBase
    {
	
        /// <summary>
        /// 
        /// </summary>
        public long CSHIFT_GROUP_ID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public long CPERSON_ID { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string CREMARK { get; set; }
    	
    } 
}
