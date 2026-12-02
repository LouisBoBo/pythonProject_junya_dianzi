using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection.Models
{  
    /// <summary>
    /// 保养区域设备表
    /// </summary>
    [SugarTable("TBL_EAM_AREA_DEVICE")]
    public class TBL_EAM_AREA_DEVICE : ModelBase
    {
	
        /// <summary>
        /// 设备编号
        /// </summary>
        public string? CDEVICE_CODE { get; set; }
    	
        /// <summary>
        /// 设备名称
        /// </summary>
        public string? CDEVICE_NAME { get; set; }
    	
        /// <summary>
        /// 保养人账号
        /// </summary>
        public string? CMAINTENANCE_PERSON { get; set; }
    	
        /// <summary>
        /// 保养时间（小时）
        /// </summary>
        public double? CMAINTENANCE_TIME { get; set; }
    	
        /// <summary>
        /// 保养频率
        /// </summary>
        public string? CMAINTENANCE_FREQUENCY { get; set; }
    	
        /// <summary>
        /// 保养开始时间
        /// </summary>
        public string? CMAINTENANCE_START_TIME { get; set; }
    	
        /// <summary>
        /// 保养类型
        /// </summary>
        public string? CMAINTENANCE_TYPE { get; set; }
    	
        /// <summary>
        /// 所属区域CID
        /// </summary>
        public long? CAREA_CID { get; set; }
    	
    } 
}
