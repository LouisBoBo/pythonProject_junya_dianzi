using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_TIME_SECTION
    /// </summary>
    [SugarTable("TBL_BD_TIME_SECTION")]
    public class TBL_BD_TIME_SECTION : ModelBase
    {
	
        /// <summary>
        /// 开始时间
        /// </summary>
        public string? CSTART_TIME { get; set; }
    	
        /// <summary>
        /// 结束时间
        /// </summary>
        public string? CEND_TIME { get; set; }
    	
        /// <summary>
        /// 是否跨天
        /// </summary>
        public string? CIS_CROSS_DAY { get; set; }
    	
        /// <summary>
        /// 总时长
        /// </summary>
        public decimal? CTOTAL_TIME { get; set; }
    	
        /// <summary>
        /// 总工作时长
        /// </summary>
        public decimal? CTOTAL_WORK_TIME { get; set; }
    	
        /// <summary>
        /// 类型
        /// </summary>
        public long? CTYPE { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }

        [SugarColumn(IsIgnore = true)]
        public int CSEQ { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_CROSS_DAY_NAME
        {
            get { return CIS_CROSS_DAY == "1" ? "是" : "否"; }
        }
        [SugarColumn(IsIgnore = true)]
        public string CTYPE_CODE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CTYPE_NAME { get; set; }

    } 
}
