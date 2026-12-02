using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAM_EQUIPMENT_TYPE
    /// </summary>
    [SugarTable("TBL_EAM_EQUIPMENT_TYPE")]
    public class TBL_EAM_EQUIPMENT_TYPE : ModelBase
    {
	
        /// <summary>
        /// 编码
        /// </summary>
        public string? CEQUIPMENT_TYPE_CODE { get; set; }
    	
        /// <summary>
        /// 名称
        /// </summary>
        public string? CEQUIPMENT_TYPE_NAME { get; set; }
    	
        /// <summary>
        /// 描述
        /// </summary>
        public string? CEQUIPMENT_TYPE_DESC { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CEQUIPMENT_TYPE_GROUP { get; set; }
    	
    } 
}
