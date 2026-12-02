namespace CI.Server.Plugins.SPC
{
    public class SearchChartRequestModel
    {
        /// <summary>
        /// 查询时间：0全部时间，1：本年度，2：本季度，3：本月度，4：当天，5：自定义，默认值：0
        /// </summary>
        public int TimeType { get; set; }
        /// <summary>
        /// 自定义时间范围
        /// </summary>
        public CustomTimeModel CustomTime { get; set; }
        /// <summary>
        /// 时间维度/分组（0：年，1：季，2：月，3：周，4：日）
        /// 空间分组（0：工厂，1：车间，2：产线，3：物料类型，4：物料编码）
        /// 这里为了保持和异常点数量看板一致,将时间分组与空间分组放在一起
        /// 如:[0,2] 表示时间分组为年,空间分组为产线
        /// </summary>
        public int[] TimeDim { get; set; }
        /// <summary>
        /// 来料信息/生产信息
        /// </summary>
        public IncomeInfoModel IncomeInfo { get; set; }
        /// <summary>
        /// 物料信息
        /// </summary>
        public ItemInfoModel ItemInfo { get; set; }
        /// <summary>
        /// 检测信息
        /// </summary>
        public CheckInfoModel CheckInfo { get; set; }
        /// <summary>
        /// SPC分类（1：过程特性，2：产品特性(中间品)，3：产品特性(成品)）
        /// </summary>
        public int CalcDim { get; set; }
        /// <summary>
        /// 控制图ID
        /// </summary>
        public long ChartId { get; set; }
        /// <summary>
        /// 判异规则
        /// </summary>
        public long[] Rules { get; set; }
        /// <summary>
        /// 监控状态
        /// 0:未开启
        /// 10:检测中
        /// 20:已关闭
        /// </summary>
        public int? Status { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 每页记录数
        /// </summary>
        public int PageSize { get; set; }
    }
    /// <summary>
    /// 自定义时间范围
    /// </summary>
    public class CustomTimeModel
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime StartDate { get; set; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime EndDate { get; set; }
    }
    /// <summary>
    /// 来料信息
    /// </summary>
    public class IncomeInfoModel
    {
        /// <summary>
        /// 工厂
        /// </summary>
        public string Factory { get; set; }
        /// <summary>
        /// 车间
        /// </summary>
        public string Workshop { get; set; }
        /// <summary>
        /// 产线
        /// </summary>
        public string Line { get; set; }
        /// <summary>
        /// 设备
        /// </summary>
        public string Device { get; set; }
    }
    /// <summary>
    /// 物料信息
    /// </summary>
    public class ItemInfoModel
    {
        /// <summary>
        /// 工序
        /// </summary>
        public string Process { get; set; }
        /// <summary>
        /// 物料类型
        /// </summary>
        public string ItemType { get; set; }
        /// <summary>
        /// 物料编码
        /// </summary>
        public string ItemCode { get; set; }
    }
    /// <summary>
    /// 检测信息
    /// </summary>
    public class CheckInfoModel
    {
        /// <summary>
        /// 特性类型
        /// </summary>
        public string CheckType { get; set; }
        /// <summary>
        /// 检测项目
        /// </summary>
        public string CheckItem { get; set; }
    }
}
