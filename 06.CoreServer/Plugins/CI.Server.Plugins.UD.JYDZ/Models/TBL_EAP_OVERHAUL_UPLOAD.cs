using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_EAP_OVERHAUL_UPLOAD
    /// </summary>
    [SugarTable("TBL_EAP_OVERHAUL_UPLOAD")]
    public class TBL_EAP_OVERHAUL_UPLOAD : ModelBase
    {
	
        /// <summary>
        /// AOI设备编号
        /// </summary>
        public string? CMACHINE_AOI { get; set; }
    	
        /// <summary>
        /// 料号
        /// </summary>
        public string? CITEM_NO { get; set; }
    	
        /// <summary>
        /// 类别
        /// </summary>
        public string? CSTAGE { get; set; }
    	
        /// <summary>
        /// 批次
        /// </summary>
        public string? CLOT { get; set; }
    	
        /// <summary>
        /// 层别
        /// </summary>
        public string? CLAYER { get; set; }
    	
        /// <summary>
        /// 复测机编号
        /// </summary>
        public string? CMACHINE_CODE { get; set; }
    	
        /// <summary>
        /// 正反面的层别
        /// </summary>
        public string? CLAYERS { get; set; }
    	
        /// <summary>
        /// 操作员
        /// </summary>
        public string? CUSER { get; set; }
    	
        /// <summary>
        /// 板二维码
        /// </summary>
        public string? CBARCODE { get; set; }
    	
        /// <summary>
        /// 批次数量
        /// </summary>
        public string? CBOARDCOUNT { get; set; }
    	
        /// <summary>
        /// 板序号
        /// </summary>
        public int? CBOARDIDX { get; set; }
    	
        /// <summary>
        /// 开始检板时间
        /// </summary>
        public string? CSTARTTIME { get; set; }
    	
        /// <summary>
        /// 检板结束时间
        /// </summary>
        public string? CENDTIME { get; set; }
    	
        /// <summary>
        /// Set数量
        /// </summary>
        public int? SETCOUNT { get; set; }
    	
        /// <summary>
        /// pcs数量
        /// </summary>
        public int? PCSCOUNT { get; set; }
    	
        /// <summary>
        /// 是否A面
        /// </summary>
        public int? ISLAYERA { get; set; }
    	
        /// <summary>
        /// 是否报废
        /// </summary>
        public int? ISSCRAP { get; set; }
    	
        /// <summary>
        /// 是否双面
        /// </summary>
        public int? DUAL { get; set; }
    	
    } 
}
