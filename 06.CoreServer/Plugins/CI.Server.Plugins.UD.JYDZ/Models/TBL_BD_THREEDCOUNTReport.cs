using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    /// <summary>
    /// 三次元统计数据报表
    /// </summary>
    [SugarTable("TBL_BD_THREEDCOUNTReport")]
    public class TBL_BD_THREEDCOUNTReport : ModelBase
    {
        /// <summary>
        /// 日期(添加数据的日期)
        /// </summary>
        public DateTime THREED_DATETIME { get; set; }

        /// <summary>
        /// 工序
        /// </summary>
        public string? CPROCESS_NAME { get; set; }

        ///// <summary>
        ///// 项目
        ///// </summary>
        //public string? ITEM { get; set; }

        /// <summary>
        /// 白班总次数
        /// </summary>
        public int? CSHIFT_WHITE_COUNT { get; set; }

        /// <summary>
        /// 白班不合次数
        /// </summary>
        public int? CSHIFT_WHITE_NG { get; set; }

        /// <summary>
        /// 总数不合格率(白班)
        /// </summary>
        public string? COUNT_NG_RATE { get; set; }

        /// <summary>
        /// 备注(白班)
        /// </summary>
        public string? CSHIFT_WHITE_REMARK { get; set; }

        /// <summary>
        /// 晚班总次数
        /// </summary>
        public int? CSHIFT_NIGHT_COUNT { get; set; }

        /// <summary>
        /// 晚班不合格次数
        /// </summary>
        public int? CSHIFT_NIGHT_NG { get; set; }

        /// <summary>
        /// 总数不合格率(晚班)
        /// </summary>
        public string? COUNT_NIGHT_NG_RATE { get; set; }

        /// <summary>
        /// 备注(晚班)
        /// </summary>
        public string? COUNT_NIGHT_REMARK { get; set; }
    }
}
