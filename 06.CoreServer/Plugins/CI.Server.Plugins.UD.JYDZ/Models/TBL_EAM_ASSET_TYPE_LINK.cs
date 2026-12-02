using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAM_ASSET_TYPE_LINK
    /// </summary>
    [SugarTable("TBL_EAM_ASSET_TYPE_LINK")]
    public class TBL_EAM_ASSET_TYPE_LINK : ModelBase
    {
	
        /// <summary>
        /// 资产ID
        /// </summary>
        public long? CASSET_ID { get; set; }
    	
        /// <summary>
        /// 资产分类ID
        /// </summary>
        public long? CASSET_TYPE_ID { get; set; }
    	
    } 
}
