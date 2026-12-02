namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警频率配置表
    /// </summary>
    [SugarTable("TBL_UD_DF_WARNING_FREQUENCY")]
    public class TBL_UD_DF_WARNING_FREQUENCY : ModelBase
    {
        /// <summary>
        /// 频率(Cron表达式)
        /// </summary>
        public string CSCHEDULE { get; set; } = "";
        /// <summary>
        /// 序号
        /// </summary>
        public int CSEQ { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; } = "";
    }
}
