namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 检测数据和控制型控制图关联关系表
    /// </summary>
    [SugarTable("TBL_SPC_DATA_MONITOR_LINK")]
    public class TBL_SPC_DATA_MONITOR_LINK : ModelBase
    {
        /// <summary>
        /// 检测数据ID
        /// </summary>
        public long? CDATA_ID { get; set; }
        /// <summary>
        /// 控制型控制图ID
        /// </summary>
        public long? CCHART_ID { get; set; }
        /// <summary>
        /// 是否计算
        /// </summary>
        public string CIS_CALC { get; set; }
        /// <summary>
        /// 异常数
        /// </summary>
        public int? CEXCEPTION_NUM { get; set; }
    }
}
