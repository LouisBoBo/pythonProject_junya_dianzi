namespace CI.Server.Plugins.QM.Assay.Models
{
    public class GET_ASSAY_LINE_REPORT
    {
        /// <summary>
        /// 
        /// </summary>
        public string itemCode { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public long[] wcID { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime startDt { get; set; }
        /// <summary>
        /// 
        /// </summary>
        public DateTime endDt { get; set; }
        /// <summary>
        /// 0:查询所有 1:常规分析(N) 2:开线前分析(Y)
        /// </summary>
        public string cisOpenLine { get; set; }
    }
}
