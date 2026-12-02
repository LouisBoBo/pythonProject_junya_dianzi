namespace CI.Server.Plugins.SPC
{
    public class SampleDataResponseModel
    {
        /// <summary>
        /// I控制图
        /// </summary>
        public object X { get; set; }
        /// <summary>
        /// MR控制图
        /// </summary>
        public object R { get; set; }
        /// <summary>
        /// 规格上限
        /// </summary>
        public double USL { get; set; }
        /// <summary>
        /// 规格下线
        /// </summary>
        public double LSL { get; set; }
        /// <summary>
        /// 拟合正态
        /// </summary>
        public object NORMDIST { get; set; }
        /// <summary>
        /// 过程能力
        /// </summary>
        public object PROCESS_CAPABILITY { get; set; }
    }

    public class SampleDataStatisticsModel : SampleDataResponseModel
    {
        /// <summary>
        /// I 控制图异常点数量趋势图
        /// </summary>
        public object X_OUTLIER_TREND_CHART { get; set; }
        /// <summary>
        /// MR 控制图异常点数量趋势图
        /// </summary>
        public object MR_OUTLIER_TREND_CHART { get; set; }
        /// <summary>
        /// Mean偏移趋势图
        /// </summary>
        public object MEAN_TREND_CHART { get; set; }
        /// <summary>
        /// Cp/Cpk趋势图
        /// </summary>
        public object CA_CPK_TREND_CHART { get; set; }
        /// <summary>
        /// COV趋势图
        /// </summary>
        public object COV_TREND_CHART { get; set; }
    }
}