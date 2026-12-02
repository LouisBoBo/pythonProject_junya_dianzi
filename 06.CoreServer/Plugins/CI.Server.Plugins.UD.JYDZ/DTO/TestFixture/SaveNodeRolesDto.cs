namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 保存节点审批角色关联入参
    /// </summary>
    public class SaveNodeRolesDto
    {
        public long? nodeId { get; set; }
        public List<long>? roleIds { get; set; }
    }
}
