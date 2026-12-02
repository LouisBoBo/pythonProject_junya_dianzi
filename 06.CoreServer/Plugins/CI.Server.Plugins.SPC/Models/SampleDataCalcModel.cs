namespace CI.Server.Plugins.SPC
{
    public class SampleDataCalcModel
    {
        /// <summary>
        /// ID
        /// </summary>
        public long Id { get; set; }
        /// <summary>
        /// 批次
        /// </summary>
        public string Batch { get; set; }
        /// <summary>
        /// 序号
        /// </summary>
        public int? Seq { get; set; }
        /// <summary>
        /// 时间
        /// </summary>
        public DateTime? Time { get; set; }
        /// <summary>
        /// 检测值
        /// </summary>
        public double Value { get; set; }
        /// <summary>
        /// 异常点描述
        /// </summary>
        public string Desc { get; set; }
        /// <summary>
        /// 在哪一侧
        /// </summary>
        public int Side { get; set; }
        /// <summary>
        /// 递增或递减
        /// </summary>
        public int Sort { get; set; }
        /// <summary>
        /// 控制图类型
        /// 0:I控制图
        /// 1:MR控制图
        /// </summary>
        public int ChartType { get; set; }
        /// <summary>
        /// 判异规则
        /// </summary>
        public List<(long Key, string Value)> Rules { get; set; }
    }
}