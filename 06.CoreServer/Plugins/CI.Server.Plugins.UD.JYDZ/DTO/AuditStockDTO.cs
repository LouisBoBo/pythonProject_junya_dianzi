namespace CI.Server.Plugins.UD.JYDZ.DTO
{
    public class AuditStockDTO
    {
        /// <summary>
        /// 审核人
        /// </summary>
        public string CMATERIAL_AUDIT_MAN { get; set; }
        /// <summary>
        /// 需要审核的CID
        /// </summary>
        public List<long> CIDS { get; set; }
    }
}
