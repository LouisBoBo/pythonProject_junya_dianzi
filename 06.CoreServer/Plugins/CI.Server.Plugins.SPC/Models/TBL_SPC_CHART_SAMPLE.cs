namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 分析控制图样本数据
    /// </summary>
    [SugarTable("TBL_SPC_CHART_SAMPLE")]
    public class TBL_SPC_CHART_SAMPLE : ModelBase
    {
        /// <summary>
        /// 控制图ID
        /// </summary>
        public long? CCHART_ID { get; set; }
        /// <summary>
        /// 生产时间
        /// </summary>
        public DateTime CPRODUCTION_TIME { get; set; }
        /// <summary>
        /// 工厂编码
        /// </summary>
        public string CFACTORY_CODE { get; set; }
        /// <summary>
        /// 工厂名称
        /// </summary>
        public string CFACTORY_NAME { get; set; }
        /// <summary>
        /// 车间编码
        /// </summary>
        public string CWORKSHOP_CODE { get; set; }
        /// <summary>
        /// 车间名称
        /// </summary>
        public string CWORKSHOP_NAME { get; set; }
        /// <summary>
        /// 产线编码
        /// </summary>
        public string CLINE_CODE { get; set; }
        /// <summary>
        /// 产线名称
        /// </summary>
        public string CLINE_NAME { get; set; }
        /// <summary>
        /// 工序编码
        /// </summary>
        public string CPROCESS_CODE { get; set; }
        /// <summary>
        /// 工序名称
        /// </summary>
        public string CPROCESS_NAME { get; set; }
        /// <summary>
        /// 设备编码
        /// </summary>
        public string CEM_CODE { get; set; }
        /// <summary>
        /// 设备名称
        /// </summary>
        public string CEM_NAME { get; set; }
        /// <summary>
        /// 物料类型编码
        /// </summary>
        public string CMA_TYPE_CODE { get; set; }
        /// <summary>
        /// 物料类型名称
        /// </summary>
        public string CMA_TYPE_NAME { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string CMA_CODE { get; set; }
        /// <summary>
        /// 物料名称
        /// </summary>
        public string CMA_NAME { get; set; }
        /// <summary>
        /// 检测项目编码
        /// </summary>
        public string CTEST_ITEM_CODE { get; set; }
        /// <summary>
        /// 检测项目名称
        /// </summary>
        public string CTEST_ITEM_NAME { get; set; }
        /// <summary>
        /// 检测项目特性类型编码
        /// </summary>
        public string CTEST_ITEM_TYPE_CODE { get; set; }
        /// <summary>
        /// 检测项目特性类型名称
        /// </summary>
        public string CTEST_ITEM_TYPE_NAME { get; set; }
        /// <summary>
        /// 检测值
        /// </summary>
        public decimal CTEST_VALUE { get; set; }
        /// <summary>
        /// 批次号
        /// </summary>
        public string CBATCH_NO { get; set; }
        /// <summary>
        /// 单位
        /// </summary>
        public string CUNIT_NAME { get; set; }

        /// <summary>
        /// 分析状态
        /// 0:未导入
        /// 10:分析中
        /// 20:分析完成
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int CANALYSIS_STATE { get; set; }
        /// <summary>
        /// 控制图编码
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHART_CODE { get; set; }
        /// <summary>
        /// 监控参数
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CMONITOR_PARAM { get; set; }
        /// <summary>
        /// 上控制限
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CUCL_UP_LIMIT { get; set; }
        /// <summary>
        /// 下控制限
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public decimal? CUCL_LOW_LIMIT { get; set; }
        /// <summary>
        /// 子组大小
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public int? CGROUP_SIZE { get; set; }
        /// <summary>
        /// 均值/单值
        /// </summary>
        public decimal? CMEAN_VALUE { get; set; }
        /// <summary>
        /// 极差
        /// </summary>
        public decimal? CRANGE { get; set; }
        /// <summary>
        /// 组内标准差
        /// </summary>
        public decimal? CGROUP_STD { get; set; }
        /// <summary>
        /// 控制图类型
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CCHART_TYPE_NAME { get; set; }
        /// <summary>
        /// 数据来源
        /// </summary>
        public string CSOURCE_NAME { get; set; }
        /// <summary>
        /// 分析参数
        /// </summary>
        [SugarColumn(IsIgnore = true)]
        public string CANALYSIS_PARAM { get; set; }
        /// <summary>
        /// 分析次数
        /// </summary>
        public int? CANALYSIS_NUM { get; set; }
        /// <summary>
        /// 分析参数序号
        /// </summary>
        public int? CSEQ { get; set; }
    }
}
