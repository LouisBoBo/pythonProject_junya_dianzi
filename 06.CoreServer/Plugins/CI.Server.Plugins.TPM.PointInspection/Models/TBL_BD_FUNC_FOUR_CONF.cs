using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection.Models
{  
    /// <summary>
    /// TBL_BD_FUNC_FOUR_CONF
    /// </summary>
    [SugarTable("TBL_BD_FUNC_FOUR_CONF")]
    public class TBL_BD_FUNC_FOUR_CONF : ModelBase
    {
	
        /// <summary>
        /// 关联部门ID
        /// </summary>
        public long CORG_ID { get; set; }
    	
        /// <summary>
        /// 楼层（1/2）
        /// </summary>
        public string CFLOOR { get; set; }
    	
        /// <summary>
        /// 工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }
    	
        /// <summary>
        /// 主管ID
        /// </summary>
        public string CDIRECTOR_NO { get; set; }
    	
        /// <summary>
        /// 主管
        /// </summary>
        public string CDIRECTOR_NAME { get; set; }
    	
        /// <summary>
        /// 工艺工程师ID
        /// </summary>
        public string CENGINEER_GY_NO { get; set; }
    	
        /// <summary>
        /// 工艺工程师
        /// </summary>
        public string CENGINEER_GY_NAME { get; set; }
    	
        /// <summary>
        /// 品质工程师ID
        /// </summary>
        public string CENGINEER_PZ_NO { get; set; }
    	
        /// <summary>
        /// 品质工程师
        /// </summary>
        public string CENGINEER_PZ_NAME { get; set; }
    	
        /// <summary>
        /// 维护工程师ID
        /// </summary>
        public string CENGINEER_WH_NO { get; set; }
    	
        /// <summary>
        /// 维护工程师
        /// </summary>
        public string CENGINEER_WH_NAME { get; set; }
    	
        /// <summary>
        /// 车间名称
        /// </summary>
        public string? WORKSHOP_NAME { get; set; }
    	
    } 
}
