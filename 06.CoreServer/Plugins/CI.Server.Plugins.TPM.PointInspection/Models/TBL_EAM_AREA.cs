using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection.Models
{  
    /// <summary>
    /// 保养区域表
    /// </summary>
    [SugarTable("TBL_EAM_AREA")]
    public class TBL_EAM_AREA : ModelBase
    {
	
        /// <summary>
        /// 区域名称
        /// </summary>
        public string? CAREA_NAME { get; set; }
    	
        /// <summary>
        /// 区域编号
        /// </summary>
        public string? CAREA_CODE { get; set; }
        /// <summary>
        /// 设备数量
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int? count { get; set; }

    } 
}
