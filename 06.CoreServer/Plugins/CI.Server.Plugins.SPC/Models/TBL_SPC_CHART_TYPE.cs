namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 控制图类型
    /// </summary>
    [SugarTable("TBL_SPC_CHART_TYPE")]
    public class TBL_SPC_CHART_TYPE : ModelBase
    {
        /// <summary>
        /// 编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 名称
        /// </summary>
        public string CNAME { get; set; }
        /// <summary>
        /// 父级节点
        /// </summary>
        public long? CPARENT { get; set; }
        /// <summary>
        /// 控制图种类（计量型、计数型）
        /// </summary>
        public string CCHART_TYPE { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int? CSEQ { get; set; }
    }
}
