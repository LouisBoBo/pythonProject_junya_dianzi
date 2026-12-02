namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警管理人员岗位名单关系表
    /// </summary>
    [SugarTable("TBL_UD_DF_POSITION_USER_LINK")]
    public class TBL_UD_DF_POSITION_USER_LINK : ModelBase
    {
        /// <summary>
        /// 预警管理人员岗位名单ID
        /// </summary>
        public long? CPOSITION_USER_ID { get; set; }
        /// <summary>
        /// 岗位ID
        /// </summary>
        public long? CPOSITION_ID { get; set; }
        /// <summary>
        /// 人员ID
        /// </summary>
        public long? CUSER_ID { get; set; }
    }
}
