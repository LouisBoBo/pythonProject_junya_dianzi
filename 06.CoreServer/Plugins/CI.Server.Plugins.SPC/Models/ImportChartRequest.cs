namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 导入控制图请求参数
    /// </summary>
    public class ImportChartRequest
    {
        /// <summary>
        /// 文件
        /// </summary>
        public IFormFile File { set; get; }
        /// <summary>
        /// 控制图类型(1:产品特性,2:过程特性)
        /// </summary>
        public int Classify { set; get; }
        /// <summary>
        /// 模板编号
        /// </summary>
        public string TemplateNo { set; get; }
    }
}
