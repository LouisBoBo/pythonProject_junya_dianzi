using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_EAP_OVERHAUL_UPLOAD_ITEM
    /// </summary>
    [SugarTable("TBL_EAP_OVERHAUL_UPLOAD_ITEM")]
    public class TBL_EAP_OVERHAUL_UPLOAD_ITEM : ModelBase
    {
	
        /// <summary>
        /// 主表ID
        /// </summary>
        public long? OverhaulId { get; set; }
    	
        /// <summary>
        /// aoi 缺陷ID
        /// </summary>
        public long? AOIID { get; set; }
    	
        /// <summary>
        /// 缺陷代码
        /// </summary>
        public int? AOICODE { get; set; }
    	
        /// <summary>
        /// 操作员确认的缺陷代码
        /// </summary>
        public int? USERCODE { get; set; }
    	
        /// <summary>
        /// 操作员确认的缺陷名称
        /// </summary>
        public string? USERTEXT { get; set; }
    	
        /// <summary>
        /// 缺陷所在的SetID
        /// </summary>
        public string? STRIPIDTXT { get; set; }
    	
        /// <summary>
        /// 缺陷所在的pcsID
        /// </summary>
        public string? PIECEIDTXT { get; set; }
    	
        /// <summary>
        /// 图片路径
        /// </summary>
        public string? IMGPATH { get; set; }
    	
        /// <summary>
        /// 缺陷X坐标
        /// </summary>
        public decimal? X { get; set; }
    	
        /// <summary>
        /// 缺陷Y坐标
        /// </summary>
        public decimal? Y { get; set; }
    	
        /// <summary>
        /// 缺陷确认时间
        /// </summary>
        public DateTime? CONFRIMTIME { get; set; }
    	
    } 
}
