namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 检测数据异常表
    /// </summary>
    [SugarTable("TBL_SPC_EXCEPTION")]
    public class TBL_SPC_EXCEPTION : ModelBase
    {
        /// <summary>
        /// 控制型控制图ID
        /// </summary>
        public long CCHART_ID { get; set; }
        /// <summary>
        /// 检测数据关联ID
        /// </summary>
        public long CDATA_ID { get; set; }
        /// <summary>
        /// 控制图判异规则ID
        /// </summary>
        public long CRULE_ID { get; set; }
        /// <summary>
        /// 控制图类型
        /// 0:I控制图
        /// 1:MR控制图
        /// </summary>
        public int CCHART_TYPE { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
    }
}
