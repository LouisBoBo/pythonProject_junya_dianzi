namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警岗位关系表
    /// </summary>
    [SugarTable("TBL_UD_DF_WARNING_POSITION")]
    public class TBL_UD_DF_WARNING_POSITION : ModelBase
    {
        /// <summary>
        /// 预警机制ID
        /// </summary>
        public long CWARNING_ID { get; set; }
        /// <summary>
        /// 岗位ID
        /// </summary>
        public long CPOSITION_ID { get; set; }
    }
}
