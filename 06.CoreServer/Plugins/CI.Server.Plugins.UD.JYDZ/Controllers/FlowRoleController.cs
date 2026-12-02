using CI.Server.Infrastructure;
using CI.Server.Plugins.ProjectManager;
using CI.Server.Plugins.UD.JYDZ.DTO.TestFixture;
using CI.Server.Plugins.UD.JYDZ.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试架-审批角色管理
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class FlowRoleController : BaseRepository<TBL_TEST_FIXTURE_FLOW_ROLE>
    {
        public FlowRoleController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        /// <summary>
        /// 分页查询审批角色（查询条件：角色名称、角色人员）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetRoleList(string roleName, string roleUser, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                // 按人员过滤：先找出配置了该人员的角色ID
                List<long> matchRoleIds = new List<long>();
                if (!string.IsNullOrWhiteSpace(roleUser))
                {
                    matchRoleIds = (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                        .Where(x => x.CSTATE == "A" && (x.CDISPLAY_NAME.Contains(roleUser) || x.CUSER_NAME.Contains(roleUser)))
                        .Select(x => x.CROLE_ID)
                        .ToListAsync())
                        .Where(id => id.HasValue)
                        .Select(id => id.Value)
                        .ToList();
                }

                RefAsync<int> totalCount = 0;
                var datas = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(roleName), a => a.CROLE_NAME.Contains(roleName))
                    .WhereIF(!string.IsNullOrWhiteSpace(roleUser), a => matchRoleIds.Contains(a.CID))
                    .OrderBy(a => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select(a => new FlowRoleListDto
                    {
                        CID = a.CID,
                        CROLE_CODE = a.CROLE_CODE,
                        CROLE_NAME = a.CROLE_NAME,
                        CROLE_TYPE = a.CROLE_TYPE,
                        CROLE_DESC = a.CROLE_DESC,
                        CUSER_MODIFIED = SqlFunc.Subqueryable<TBL_SYS_USER>()
                            .Where(u => u.CUSER_NAME == a.CUSER_MODIFIED)
                            .Select(u => u.CDISPLAY_NAME),
                        CDATETIME_MODIFIED = a.CDATETIME_MODIFIED
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                // 填充每条角色的人员展示名
                var roleIds = datas.Select(x => x.CID).ToList();
                var links = new List<dynamic>();
                if (roleIds.Count > 0)
                {
                    var linkRows = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                        .Where(x => x.CSTATE == "A" && x.CROLE_ID != null && roleIds.Contains(x.CROLE_ID.Value))
                        .Select(x => new { x.CROLE_ID, x.CDISPLAY_NAME })
                        .ToListAsync();
                    links.AddRange(linkRows);
                }
                foreach (var role in datas)
                {
                    role.CROLE_USERS = string.Join("、", links.Where(x => x.CROLE_ID == role.CID).Select(x => (string)x.CDISPLAY_NAME));
                }

                rst.TotalRows = totalCount;
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 新增审批角色（角色编码、角色名称均不能重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddRole(TBL_TEST_FIXTURE_FLOW_ROLE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CROLE_CODE))
                {
                    rst.Success = false;
                    rst.Content = "角色编码不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CROLE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "角色名称不能为空！";
                    return rst;
                }
                var db = DBProvider.MainDB;
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CROLE_CODE == model.CROLE_CODE).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"角色编码[{model.CROLE_CODE}]已存在！";
                    return rst;
                }
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CROLE_NAME == model.CROLE_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"角色名称[{model.CROLE_NAME}]已存在！";
                    return rst;
                }

                model.CID = YitIdHelper.NextId();
                model.CDATETIME_CREATED = DateTime.Now;
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                model.CSTATE = "A";
                var result = await db.Insertable(model).ExecuteCommandAsync();
                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "新增成功！";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "新增失败！";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 修改审批角色（角色编码、角色名称均不能与其他记录重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateRole(TBL_TEST_FIXTURE_FLOW_ROLE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var exists = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CID == model.CID).AnyAsync();
                if (!exists)
                {
                    rst.Success = false;
                    rst.Content = $"ID[{model.CID}]在系统不存在！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CROLE_CODE))
                {
                    rst.Success = false;
                    rst.Content = "角色编码不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CROLE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "角色名称不能为空！";
                    return rst;
                }
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CROLE_CODE == model.CROLE_CODE).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"角色编码[{model.CROLE_CODE}]已存在！";
                    return rst;
                }
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CROLE_NAME == model.CROLE_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"角色名称[{model.CROLE_NAME}]已存在！";
                    return rst;
                }

                var result = await db.Updateable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_ROLE
                    {
                        CROLE_CODE = model.CROLE_CODE,
                        CROLE_NAME = model.CROLE_NAME,
                        CROLE_TYPE = model.CROLE_TYPE,
                        CROLE_DESC = model.CROLE_DESC,
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CID == model.CID)
                    .ExecuteCommandAsync();
                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "修改成功！";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "修改数据失败！";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 删除审批角色（逻辑删除，同时删除其人员关联）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteRole(TBL_TEST_FIXTURE_FLOW_ROLE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                await db.Ado.BeginTranAsync();
                await db.Updateable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_ROLE
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CID == model.CID)
                    .ExecuteCommandAsync();
                await db.Updateable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_ROLE_USER
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CROLE_ID == model.CID)
                    .ExecuteCommandAsync();
                await db.Ado.CommitTranAsync();
                rst.Success = true;
                rst.Content = "删除成功！";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.Ado.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 分页查询可选人员（配置人员弹窗：查询条件部门、人员）
        /// 人员：TBL_SYS_USER（CUSER_NAME=工号，CDISPLAY_NAME=姓名）
        /// 部门：TBL_SYS_ORGANIZATION（CORG_NAME=部门名称）
        /// 关系：TBL_SYS_USER_ORG_MAP（CUSER_ID/CORG_ID关联双方主键CID）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetCandidateUsers(string dept, string keyword, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_SYS_USER, TBL_SYS_USER_ORG_MAP, Infrastructure.DB.TBL_SYS_ORGANIZATION>((a, b, c) => new object[]
                {
                    JoinType.Left, a.CID == b.CUSER_ID,
                    JoinType.Left, b.CORG_ID == c.CID
                })
                    .Where((a, b, c) => a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(dept), (a, b, c) => c.CORG_NAME.Contains(dept))
                    .WhereIF(!string.IsNullOrWhiteSpace(keyword), (a, b, c) => a.CUSER_NAME.Contains(keyword) || a.CDISPLAY_NAME.Contains(keyword))
                    .OrderBy((a, b, c) => a.CUSER_NAME)
                    .Select((a, b, c) => new { account = a.CUSER_NAME, userName = a.CDISPLAY_NAME, deptName = c.CORG_NAME })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);
                rst.TotalRows = totalCount;
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 查询角色已配置人员（查看人员弹窗）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetRoleUsers(string roleCode)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var roleIdList = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CROLE_CODE == roleCode)
                    .Select(a => a.CID)
                    .ToListAsync();
                if (roleIdList.Count == 0)
                {
                    rst.Success = true;
                    rst.Datas = new List<object>();
                    return rst;
                }
                var roleId = roleIdList[0];
                var datas = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                    .Where(a => a.CSTATE == "A" && a.CROLE_ID != null && a.CROLE_ID.Value == roleId)
                    .OrderBy(a => a.CDATETIME_CREATED)
                    .Select(a => new { account = a.CUSER_NAME, userName = a.CDISPLAY_NAME, deptName = a.CDEPT_NAME })
                    .ToListAsync();
                rst.Success = true;
                rst.Datas = datas;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }

        /// <summary>
        /// 保存角色人员关联（先清后增）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveRoleUsers(SaveRoleUsersDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var roleIdList = await db.Queryable<TBL_TEST_FIXTURE_FLOW_ROLE>()
                    .Where(a => a.CSTATE == "A" && a.CROLE_CODE == dto.roleCode)
                    .Select(a => a.CID)
                    .ToListAsync();
                if (roleIdList.Count == 0)
                {
                    rst.Success = false;
                    rst.Content = $"角色编码[{dto.roleCode}]不存在！";
                    return rst;
                }
                var roleId = roleIdList[0];

                await db.Ado.BeginTranAsync();
                await db.Deleteable<TBL_TEST_FIXTURE_FLOW_ROLE_USER>()
                    .Where(a => a.CROLE_ID != null && a.CROLE_ID.Value == roleId)
                    .ExecuteCommandAsync();
                var users = (dto.users ?? new List<RoleUserItemDto>())
                    .Where(u => !string.IsNullOrWhiteSpace(u.account))
                    .GroupBy(u => u.account)
                    .Select(g => g.First())
                    .Select(u => new TBL_TEST_FIXTURE_FLOW_ROLE_USER
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CSTATE = "A",
                        CROLE_ID = roleId,
                        CUSER_NAME = u.account,
                        CDISPLAY_NAME = u.userName,
                        CDEPT_NAME = u.deptName
                    }).ToList();
                if (users.Count > 0)
                {
                    await db.Insertable(users).ExecuteCommandAsync();
                }
                await db.Ado.CommitTranAsync();
                rst.Success = true;
                rst.Content = "人员关联成功！";
            }
            catch (Exception ex)
            {
                await DBProvider.MainDB.Ado.RollbackTranAsync();
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
    }
}
