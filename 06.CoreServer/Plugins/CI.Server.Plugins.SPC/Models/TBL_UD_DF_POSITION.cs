namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警管理人员岗位名单-岗位
    /// </summary>
    [SugarTable("TBL_UD_DF_POSITION")]
    public class TBL_UD_DF_POSITION : ModelBase
    {
        /// <summary>
        /// 区域ID
        /// </summary>
        public long CREGION_ID { get; set; }
        /// <summary>
        /// 岗位编码
        /// </summary>
        public string CCODE { get; set; }
        /// <summary>
        /// 岗位名称
        /// </summary>
        public string CNAME { get; set; }
        /// <summary>
        /// 备注
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 消息接收方式
        /// 10:邮件
        /// 20:致信
        /// </summary>
        public string CMESSAGE_TYPE { get; set; } = "";

        /// <summary>
        /// 是否选中
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public bool CIS_CHECKED { get; set; }
        /// <summary>
        /// 用户ID
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public long? CUSER_ID { get; set; }
        /// <summary>
        /// 用户名
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CUSER_NAME { get; set; }
    }
}
