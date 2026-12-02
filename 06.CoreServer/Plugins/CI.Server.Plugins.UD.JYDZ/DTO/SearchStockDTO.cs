namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class SearchStockDTO
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime? SDate { set; get; }
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime? EDate { get; set; }
        /// <summary>
        /// 通用搜索内容
        /// </summary>
        public string SearchKey { get; set; }
        /// <summary>
        /// 维修状态（）
        /// </summary>
        public string RepairStatus { get; set; } = "";
        /// <summary>
        /// 页码大小
        /// </summary>
        public int PageSize { get; set; }
        /// <summary>
        /// 页码
        /// </summary>
        public int PageIndex { get; set; }
        /// <summary>
        /// 账号
        /// </summary>
        public string Account { get; set; }
    }
}
