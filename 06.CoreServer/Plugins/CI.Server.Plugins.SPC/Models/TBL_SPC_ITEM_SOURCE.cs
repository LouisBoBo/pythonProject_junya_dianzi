namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 检测项目来源
    /// </summary>
    [SugarTable("TBL_SPC_ITEM_SOURCE")]
    public class TBL_SPC_ITEM_SOURCE : ModelBase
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
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int? CSEQ { get; set; }
    }
}
