using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ
{  
    /// <summary>
    /// TBL_EAP_WARP_TEST_UPLOAD
    /// </summary>
    [SugarTable("TBL_EAP_WARP_TEST_UPLOAD")]
    public class TBL_EAP_WARP_TEST_UPLOAD : ModelBase
    {
	
        /// <summary>
        /// 机台编码
        /// </summary>
        public string? CMACHINE_CODE { get; set; }
    	
        /// <summary>
        /// 工单号
        /// </summary>
        public string? CORDER_NO { get; set; }
    	
        /// <summary>
        /// 料号
        /// </summary>
        public string? CITEM_NO { get; set; }
    	
        /// <summary>
        /// 批次号
        /// </summary>
        public string? CLOT_NO { get; set; }
    	
        /// <summary>
        /// 板件ID
        /// </summary>
        public string? CPLATE_IDEID { get; set; }
    	
        /// <summary>
        /// 板长
        /// </summary>
        public string? CPLATE_LENTH { get; set; }
    	
        /// <summary>
        /// 板宽
        /// </summary>
        public string? CPLATE_WIDTH { get; set; }
    	
        /// <summary>
        /// 板厚
        /// </summary>
        public string? Thickness { get; set; }
    	
        /// <summary>
        /// 翘曲上限值
        /// </summary>
        public string? UpperLimit_Warp { get; set; }
    	
        /// <summary>
        /// 翘曲下限值
        /// </summary>
        public string? UpperLimit_Blend { get; set; }
    	
        /// <summary>
        /// 检查值
        /// </summary>
        public string? TestingData { get; set; }
    	
        /// <summary>
        /// 判断结果
        /// </summary>
        public string? Determine { get; set; }
    	
        /// <summary>
        /// 检测时间
        /// </summary>
        public DateTime? TestingTime { get; set; }
    	
        /// <summary>
        /// 操作员
        /// </summary>
        public string? CUSER { get; set; }
    	
    } 
}
