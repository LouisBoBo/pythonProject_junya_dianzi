namespace CI.Server.Plugins.SPC
{
    using CI.Server.Infrastructure;
    using SqlSugar;

    /// <summary>
    /// 管理阶段数据来源
    /// </summary>
    [SugarTable("TBL_IFS_PROCESS_INSPECTION_SPC")]
    public class TBL_SPC_DATA_SOURCE : ModelBase
    {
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
        /// 数据来源
        /// </summary>
        public string CSOURCE_NAME { get; set; }
    }
}
