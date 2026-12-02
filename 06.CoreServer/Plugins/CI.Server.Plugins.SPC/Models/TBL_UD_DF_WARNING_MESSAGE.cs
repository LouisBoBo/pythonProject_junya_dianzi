namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// SPC预警通知消息
    /// </summary>
    [SugarTable("TBL_UD_DF_MESSAGE")]
    public class TBL_UD_DF_WARNING_MESSAGE : ModelBase
    {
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
        /// 消息类型(1:站内消息,10:企业邮箱,20:致信)
        /// </summary>
        public int CMESSAGE_TYPE { get; set; }
        /// <summary>
        /// 模块(0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)
        /// </summary>
        public string CMODULE { get; set; }
        /// <summary>
        /// 预警ID
        /// </summary>
        public long CWARNING_ID { get; set; }
        /// <summary>
        /// 模板ID
        /// </summary>
        public long CTEMPLATE_ID { get; set; }

        [SugarColumn(IsIgnore = true)]
        public List<TBL_UD_DF_WARNING_MESSAGE_USER> MessageUsers { get; set; } = new List<TBL_UD_DF_WARNING_MESSAGE_USER>();
    }
}
