namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 消息模板
    /// </summary>
    [SugarTable("TBL_UD_DF_MESSAGE_TEMPLATE")]
    public class TBL_UD_DF_WARNING_MESSAGE_TEMPLATE : ModelBase
    {
        /// <summary>
        /// 模板编码
        /// </summary>
        public string CCODE { get; set; } = "";
        /// <summary>
        /// 标题
        /// </summary>
        public string CTITLE { get; set; } = "";
        /// <summary>
        /// 子标题
        /// </summary>
        public string CSUB_TITLE { get; set; } = "";
        /// <summary>
        /// 正文
        /// </summary>
        public string CCONTENT { get; set; } = "";
        /// <summary>
        /// 参数
        /// </summary>
        public string CPARAMS { get; set; } = "";
        /// <summary>
        /// 模板类型
        /// </summary>
        public string CTEMPLATE_TYPE { get; set; }
        /// <summary>
        /// 模板类型名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CTEMPLATE_TYPE_NAME { get; set; }
    }
}
