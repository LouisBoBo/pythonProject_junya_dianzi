namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// SPC预警原因分析和改善措施
    /// </summary>
    [SugarTable("TBL_UD_DF_WARNING_SOLUTION")]
    public class TBL_UD_DF_WARNING_SOLUTION : ModelBase
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public long CMESSAGE_ID { get; set; }
        /// <summary>
        /// 填写人
        /// </summary>
        public long CREPLIED_BY { get; set; }
        /// <summary>
        /// 填写时间
        /// </summary>
        public DateTime? CREPLIED_DATE { get; set; }
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CREASON { get; set; } = "";
        /// <summary>
        /// 改善措施
        /// </summary>
        public string CSOLUTION { get; set; } = "";
    }
}
