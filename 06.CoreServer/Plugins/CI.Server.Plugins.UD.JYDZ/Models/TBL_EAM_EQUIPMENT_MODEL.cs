using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAM_EQUIPMENT_MODEL
    /// </summary>
    [SugarTable("TBL_EAM_EQUIPMENT_MODEL")]
    public class TBL_EAM_EQUIPMENT_MODEL : ModelBase
    {
	
        /// <summary>
        /// 资产编号
        /// </summary>
        public string? CEQUIPMENT_MODEL_CODE { get; set; }
    	
        /// <summary>
        /// 资产名称
        /// </summary>
        public string? CEQUIPMENT_MODEL_NAME { get; set; }
    	
        /// <summary>
        /// 资产描述
        /// </summary>
        public string? CEQUIPMENT_MODEL_DESC { get; set; }
    	
        /// <summary>
        /// 设备品牌ID
        /// </summary>
        public long? CEQUIPMENT_BRAND_ID { get; set; }
    	
        /// <summary>
        /// 是否适用所有产品
        /// </summary>
        public string? CIS_ALL { get; set; }
    	
        /// <summary>
        /// 关联方式
        /// </summary>
        public int? CLNK_WAY { get; set; }
    	
        /// <summary>
        /// 资产图片地址
        /// </summary>
        public string? CIMAGE_PATH { get; set; }
    	
        /// <summary>
        /// 资产类型ID
        /// </summary>
        public long? CEQUIPMENT_TYPE { get; set; }

        /// <summary>
        /// 状态 0 启用  1 禁用
        /// </summary>
        public int CSTATUS { get; set; }


    } 
}
