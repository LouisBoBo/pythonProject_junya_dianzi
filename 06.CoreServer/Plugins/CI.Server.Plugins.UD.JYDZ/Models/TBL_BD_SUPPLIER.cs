using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_BD_SUPPLIER
    /// </summary>
    [SugarTable("TBL_BD_SUPPLIER")]
    public class TBL_BD_SUPPLIER : ModelBase
    {
	
        /// <summary>
        /// 编号
        /// </summary>
        public string? CSUPPLIER_NO { get; set; }
    	
        /// <summary>
        /// 短编号
        /// </summary>
        public string? CSUPPLIER_SHORT_NO { get; set; }
    	
        /// <summary>
        /// 简称
        /// </summary>
        public string? CSUPPLIER_SHORT { get; set; }
    	
        /// <summary>
        /// 供应商
        /// </summary>
        public string? CSUPPLIER_NAME { get; set; }
    	
        /// <summary>
        /// 地址
        /// </summary>
        public string? CADDRESS { get; set; }
    	
        /// <summary>
        /// 联系电话
        /// </summary>
        public string? CPHONE { get; set; }
    	
        /// <summary>
        /// 联系人
        /// </summary>
        public string? CUSER { get; set; }
    	
        /// <summary>
        /// 邮箱
        /// </summary>
        public string? CEMAIL { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public string? CSOURCE_ID { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }
    	
        /// <summary>
        /// 描述
        /// </summary>
        public string? CSUPPLIER_DESC { get; set; }
    	
        /// <summary>
        /// 
        /// </summary>
        public long? CSUPPLIER_TYPE_ID { get; set; }
    	
    } 
}
