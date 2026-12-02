namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 控制系数
    /// </summary>
    [SugarTable("TBL_SPC_FACTOR")]
    public class TBL_SPC_FACTOR : ModelBase
    {
        /// <summary>
        /// 子组容量
        /// </summary>
        public int? CN { get; set; }
        /// <summary>
        /// 系数值
        /// </summary>
        public decimal? CFACTOR { get; set; }
        /// <summary>
        /// 控制图类型
        /// </summary>
        public long? CCHART_TYPE { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
    }
}
