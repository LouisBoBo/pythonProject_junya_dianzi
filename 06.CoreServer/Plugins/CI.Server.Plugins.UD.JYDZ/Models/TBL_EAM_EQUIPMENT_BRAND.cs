using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAM_EQUIPMENT_BRAND
    /// </summary>
    [SugarTable("TBL_EAM_EQUIPMENT_BRAND")]
    public class TBL_EAM_EQUIPMENT_BRAND : ModelBase
    {
	
        /// <summary>
        /// 编码
        /// </summary>
        public string? CBRAND_CODE { get; set; }
    	
        /// <summary>
        /// 名称
        /// </summary>
        public string? CBRAND_NAME { get; set; }
    	
        /// <summary>
        /// 描述
        /// </summary>
        public string? CBRAND_DESC { get; set; }
    	
        /// <summary>
        /// 分类
        /// </summary>
        public string? CBRAND_TYPE { get; set; }
    	
        /// <summary>
        /// 企业
        /// </summary>
        public string? CBRAND_ENTERPRISE { get; set; }
    	
    } 
}
