namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 预警机制
    /// </summary>
    [SugarTable("TBL_UD_DF_WARNING")]
    public class TBL_UD_DF_WARNING : ModelBase
    {
        /// <summary>
        /// 模块(0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)
        /// </summary>
        public string CMODULE { get; set; }
        /// <summary>
        /// 指标
        /// </summary>
        public string CINDICAROR { get; set; } = "";
        /// <summary>
        /// 达成状态
        /// </summary>
        public string CSTATUS { get; set; } = "";
        /// <summary>
        /// 目标
        /// </summary>
        public string CTARGET { get; set; } = "";
        /// <summary>
        /// 规则
        /// </summary>
        public string CRULE { get; set; } = "";
        /// <summary>
        /// 频率ID
        /// </summary>
        public long? CFREQUENCY { get; set; }
        /// <summary>
        /// 频率描述
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CFREQUENCY_DESC { get; set; }
        /// <summary>
        /// 表达式
        /// </summary>
        public string CEXPRESSION { get; set; } = "";
        /// <summary>
        /// 序号
        /// </summary>
        public int CSEQ { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; } = "";
        /// <summary>
        /// 数据源ID
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public long? CDATASOURCE_ID { get; set; }
        /// <summary>
        /// 数据集ID
        /// </summary>
        public long? CDATASET_ID { get; set; }
        /// <summary>
        /// 消息模板ID
        /// </summary>
        public long? CTEMPLATE_ID { get; set; }
        /// <summary>
        /// 调度任务ID
        /// </summary>
        public int? CSCHEDULE_TASK_ID { get; set; }

        /// <summary>
        /// 区域岗位
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_UD_DF_REGION> CDETAIL { get; set; }
        /// <summary>
        /// 岗位列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<long> CPOSITION_ID { get; set; }
        /// <summary>
        /// 模块名称
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMODULE_NAME { get; set; }
    }
}
