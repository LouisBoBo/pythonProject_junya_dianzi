namespace CI.Server.Plugins.UD.JYDZ.DTO.TestFixture
{
    /// <summary>
    /// 保存角色人员关联入参
    /// </summary>
    public class SaveRoleUsersDto
    {
        public string? roleCode { get; set; }
        public List<RoleUserItemDto>? users { get; set; }
    }
}
