namespace CI.Server.Plugins.EAP.CodeReader.Models
{
    public class GetViewerReadCount_Args
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Stime { get; set; } = DateTime.Now.Date.AddDays(-1);
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime Etime { get; set; } = DateTime.Now.Date.AddDays(1);
        /// <summary>
        /// 工控机编号
        /// </summary>
        public string ViewerNO { get; set; }
    }
    public class GetViewerReadInfo_Args
    {
        /// <summary>
        /// 开始时间
        /// </summary>
        public DateTime Stime { get; set; } = DateTime.Now.Date.AddDays(-1);
        /// <summary>
        /// 结束时间
        /// </summary>
        public DateTime Etime { get; set; } = DateTime.Now.Date.AddDays(1);
        /// <summary>
        /// 工控机编号
        /// </summary>
        public string ViewerNO { get; set; }

        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 100;
    }
}
