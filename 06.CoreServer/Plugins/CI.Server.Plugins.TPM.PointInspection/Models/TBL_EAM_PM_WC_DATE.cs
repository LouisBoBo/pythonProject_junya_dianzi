using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.TPM.PointInspection.Models
{
    [SugarTable("TBL_EAM_PM_WC_DATE")]
    public class TBL_EAM_PM_WC_DATE : ModelBase
    {
        /// <summary>
        /// 设备ID
        /// </summary>
        public long CWC_ID { get; set; }
        /// <summary>
        /// 年
        /// </summary>
        public int CYEAR { get; set; }
        /// <summary>
        /// 月
        /// </summary>
        public int CMONTH { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public DateTime CDATE { get; set; }
        /// <summary>
        /// 班次（白班夜班）
        /// </summary>
        public string CSHIFT { get; set; }
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? CSTART_DATE { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? CEND_DATE { get; set; }

    }

    public class PM_WC_DATA: TBL_EAM_PM_WC_DATE
    {
        public string CTYPE {  get; set; }
    }
}
