namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 审批节点列表出参（显式投影，避免实体全字段映射）
    /// </summary>
    public class FlowNodeListDto
    {
        public long CID { get; set; }
        public long? CFLOW_ID { get; set; }
        public string? CFLOW_NAME { get; set; }
        public int? CNODE_SEQ { get; set; }
        public string? CNODE_NAME { get; set; }
        public string? CNODE_TYPE { get; set; }
        public string? CNODE_DESC { get; set; }
        public string? CROLE_NAMES { get; set; }
        public string? CUSER_MODIFIED { get; set; }
        public DateTime? CDATETIME_MODIFIED { get; set; }
    }
}
