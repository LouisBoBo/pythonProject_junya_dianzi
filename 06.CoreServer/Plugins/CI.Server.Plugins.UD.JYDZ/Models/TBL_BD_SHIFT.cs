using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{  
    /// <summary>
    /// TBL_BD_SHIFT
    /// </summary>
    [SugarTable("TBL_BD_SHIFT")]
    public class TBL_BD_SHIFT : ModelBase
    {
	
        /// <summary>
        /// 班次编号
        /// </summary>
        public string? CSHIFT_NO { get; set; }
    	
        /// <summary>
        /// 班次名称
        /// </summary>
        public string? CSHIFT_NAME { get; set; }
    	
        /// <summary>
        /// 班次类型
        /// </summary>
        public long? CSHIFT_TYPE { get; set; }
    	
        /// <summary>
        /// 开始时间
        /// </summary>
        public string? CSTART_TIME { get; set; }
    	
        /// <summary>
        /// 结束时间
        /// </summary>
        public string? CEND_TIME { get; set; }
    	
        /// <summary>
        /// 总时长
        /// </summary>
        public decimal? CTOTAL_TIME { get; set; }
    	
        /// <summary>
        /// 是否跨天
        /// </summary>
        public string? CIS_CROSS_DAY { get; set; }
    	
        /// <summary>
        /// 表达式
        /// </summary>
        public string? CEXPRESSION { get; set; }
    	
        /// <summary>
        /// 备注
        /// </summary>
        public string? CREMARK { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CIS_CROSS_DAY_NAME
        {
            get { return CIS_CROSS_DAY == "1" ? "是" : "否"; }
        }
        [SugarColumn(IsIgnore = true)]
        public bool IS_CHECK
        {
            get { return CIS_CROSS_DAY == "1" ? true : false; }
        }
        [SugarColumn(IsIgnore = true)]
        public string CSHIFT_TYPE_NAME { get; set; }

    } 
}
