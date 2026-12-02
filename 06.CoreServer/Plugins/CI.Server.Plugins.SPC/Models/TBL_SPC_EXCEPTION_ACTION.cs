namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 检测数据异常处理表
    /// </summary>
    [SugarTable("TBL_SPC_EXCEPTION_ACTION")]
    public class TBL_SPC_EXCEPTION_ACTION : ModelBase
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
        /// 是否需要LOP
        /// </summary>
        public char CIS_LOP { get; set; } = 'N';
        /// <summary>
        /// 是否已处理
        /// </summary>
        public char CIS_HANDLED { get; set; } = 'Y';
        /// <summary>
        /// 临时处置措施
        /// </summary>
        public string CHANDLED_CONTENT { get; set; }
        /// <summary>
        /// 异常点颜色
        /// </summary>
        public string CPOINT_COLOR { get; set; }
        /// <summary>
        /// 描述
        /// </summary>
        public string CDESC { get; set; }
        /// <summary>
        /// 控制图类型
        /// </summary>
        public int CCHART_TYPE { get; set; }

        /// <summary>
        /// 判异规则列表
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public List<TBL_SPC_RULE> CRULES { get; set; }
    }
}
