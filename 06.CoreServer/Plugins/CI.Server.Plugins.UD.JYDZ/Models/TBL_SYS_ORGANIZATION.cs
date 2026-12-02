using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_SYS_ORGANIZATION
    /// </summary>
    [SugarTable("TBL_SYS_ORGANIZATION")]
    public class TBL_SYS_ORGANIZATION : ModelBase
    {
	
        /// <summary>
        /// 组织名称
        /// </summary>
        public string? CORG_NO { get; set; }
    	
        /// <summary>
        /// 组织名称
        /// </summary>
        public string? CORG_NAME { get; set; }
    	
        /// <summary>
        /// 组织描述
        /// </summary>
        public string? CORG_DESC { get; set; }
    	
        /// <summary>
        /// 组织描述
        /// </summary>
        public int? CSEQ { get; set; }
    	
        /// <summary>
        /// 父级组织ID
        /// </summary>
        public long? CPARENT_ORG_ID { get; set; }
    	
        /// <summary>
        /// 路径
        /// </summary>
        public string? CORG_PATH { get; set; }
    	
        /// <summary>
        /// 路径
        /// </summary>
        public string? CORG_NAME_PATH { get; set; }
    	
        /// <summary>
        /// 组织层级代码
        /// </summary>
        public string? CORG_LEVEL_CODE { get; set; }
    	
        /// <summary>
        /// 区隔标记
        /// </summary>
        public string? CDIVISION_FLAG { get; set; }
    	
        /// <summary>
        /// 组织名称
        /// </summary>
        public string? CAPI_PRE { get; set; }
    	
        /// <summary>
        /// 来源ID
        /// </summary>
        public string? CSOURCE_ID { get; set; }
    	
    } 
}
