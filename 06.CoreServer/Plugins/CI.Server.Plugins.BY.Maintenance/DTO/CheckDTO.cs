namespace CI.Server.Plugins.TPM.PointInspection.DTO
{
    public class CheckDTO
    {
        public long CID { get; set; }
        public string Account { get; set; }
        public string? Department { get; set; }
        /// <summary>
        /// 1通过，2不通过
        /// </summary>
        public int? status { get; set; }
        /// <summary>
        /// 审核内容
        /// </summary>
        public string? Remark {  get; set; }
    }
}
