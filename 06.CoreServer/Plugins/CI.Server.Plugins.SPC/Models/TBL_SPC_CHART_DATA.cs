namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 分析控制图计算数据
    /// </summary>
    [SugarTable("TBL_SPC_CHART_DATA")]
    public class TBL_SPC_CHART_DATA : ModelBase
    {
        /// <summary>
        /// 控制图ID
        /// </summary>
        public long? CCHART_ID { get; set; }
        /// <summary>
        /// 类型(设定、计算)
        /// </summary>
        public string CTYPE { get; set; }
        /// <summary>
        /// 类别
        /// </summary>
        public string CCATEGORY { get; set; }
        /// <summary>
        /// 项目
        /// </summary>
        public string CKEY { get; set; }
        /// <summary>
        /// 值
        /// </summary>
        public object CVALUE { get; set; }
    }
}
