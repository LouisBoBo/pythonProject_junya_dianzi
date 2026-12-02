using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_BD_QUALIFICATION
    /// </summary>
    [SugarTable("TBL_BD_QUALIFICATION")]
    public class TBL_BD_QUALIFICATION : ModelBase
    {
	
        /// <summary>
        /// 用户关联ID
        /// </summary>
        public string? CUSER_NO { get; set; }
    	
        /// <summary>
        /// 资格证书
        /// </summary>
        public string? CQUALIFICATION { get; set; }
    	
    } 
}
