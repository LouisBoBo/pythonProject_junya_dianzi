namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 分析控制图请求参数实体
    /// </summary>
    /// <param name="CID">控制图ID</param>
    /// <param name="CDATAS">检测数据</param>
    public record AnalysisRequestModel(long CID, List<TBL_SPC_CHART_SAMPLE> CDATAS);

    /// <summary>
    /// 预警请求参数实体
    /// </summary>
    public class EarlyWarnRequestModel
    {
        /// <summary>
        /// 预警模块(0:SPC,1:中间品,2:成品,3:来料,4:设计产能,5:认证产能)
        /// </summary>
        public string CMODULE { get; set; }
        /// <summary>
        /// 预警ID
        /// </summary>
        public long? CID { get; set; }
    }

    /// <summary>
    /// 保存SPC预警原因分析和改善措施请求参数实体
    /// </summary>
    public class EarlyWarnSolutionRequestModel
    {
        /// <summary>
        /// 预警消息ID
        /// </summary>
        public long CID { get; set; }
        /// <summary>
        /// 原因分析
        /// </summary>
        public string CREASON { get; set; }
        /// <summary>
        /// 改善措施
        /// </summary>
        public string CSOLUTION { get; set; }
    }
}