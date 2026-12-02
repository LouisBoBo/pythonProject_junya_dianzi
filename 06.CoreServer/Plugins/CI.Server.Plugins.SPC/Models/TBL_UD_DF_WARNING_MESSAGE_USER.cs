namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// SPC预警消息接收用户
    /// </summary>
    [SugarTable("TBL_UD_DF_MESSAGE_USER")]
    public class TBL_UD_DF_WARNING_MESSAGE_USER : ModelBase
    {
        /// <summary>
        /// 消息ID
        /// </summary>
        public long? CMESSAGE_ID { get; set; }
        /// <summary>
        /// 接收人
        /// </summary>
        public long? CUSER_ID { get; set; }
        /// <summary>
        /// 通知时间
        /// </summary>
        public DateTime CSEND_TIME { get; set; }
        /// <summary>
        /// 发送状态(1:待发送,2:已发送,3:发送失败)
        /// </summary>
        public int CSTATUS { get; set; }
        /// <summary>
        /// 是否已读(0:未读,1:已读)
        /// </summary>
        public int CIS_READ { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }
    }
}
