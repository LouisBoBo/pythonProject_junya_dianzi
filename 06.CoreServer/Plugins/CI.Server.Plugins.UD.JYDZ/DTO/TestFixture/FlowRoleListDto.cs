namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 审批角色列表出参（显式投影，避免实体全字段映射）
    /// </summary>
    public class FlowRoleListDto
    {
        public long CID { get; set; }
        public string? CROLE_CODE { get; set; }
        public string? CROLE_NAME { get; set; }
        public string? CROLE_TYPE { get; set; }
        public string? CROLE_DESC { get; set; }
        public string? CROLE_USERS { get; set; }
        public string? CUSER_MODIFIED { get; set; }
        public DateTime? CDATETIME_MODIFIED { get; set; }
    }
}
