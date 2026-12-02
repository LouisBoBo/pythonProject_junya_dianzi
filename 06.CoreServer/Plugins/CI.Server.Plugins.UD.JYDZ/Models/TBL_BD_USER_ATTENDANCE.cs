using CI.Server.Infrastructure;
using SqlSugar;

namespace CI.Server.Plugins.UD.JYDZ.Models
{
    [SugarTable("TBL_BD_USER_ATTENDANCE")]
    public class TBL_BD_USER_ATTENDANCE : ModelBase
    {
        /// <summary>
        /// 员工账号
        /// </summary>
        public string CUSER_NAME { get; set; }
        /// <summary>
        /// 部门ID
        /// </summary>
        public long? CWC_ID { get; set; }
        /// <summary>
        /// 资格证
        /// </summary>
        public string CQUALIFICATION { get; set; }
        /// <summary>
        /// 上班时间
        /// </summary>
        public DateTime? CWORK_TIME { get; set; }
        /// <summary>
        /// 下班时间
        /// </summary>
        public DateTime? COFF_TIME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CREMARK { get; set; }

        /// <summary>
        /// 班次
        /// </summary>
        public string CSHIFT { get; set; }
        /// <summary>
        /// 关键岗位
        /// </summary>
        public int? CKEY_POSITIONS { get; set; }
        /// <summary>
        /// 招聘专业化
        /// </summary>
        public int? CRECRUIT { get; set; }
        /// <summary>
        /// 培训专业化
        /// </summary>
        public int? CTRAIN { get; set; }
        /// <summary>
        /// 任职专业化
        /// </summary>
        public int? CAPPOINTMENT { get; set; }
        /// <summary>
        /// 日期
        /// </summary>
        public string CDATE { get; set; }
        [SugarColumn(IsIgnore = true)]
        public long? CUSER_ID { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CDISPLAY_NAME { get; set; }
        [SugarColumn(IsIgnore = true)]
        public string CWC_NO { get; set; }
    }
}
