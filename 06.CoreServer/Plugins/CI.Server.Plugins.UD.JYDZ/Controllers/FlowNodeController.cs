using CI.Server.Infrastructure;
using CI.Server.Plugins.UD.JYDZ.DTO.TestFixture;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试架-审批节点维护
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class FlowNodeController : BaseRepository<TBL_TEST_FIXTURE_FLOW_NODE>
    {
        public FlowNodeController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        /// <summary>
        /// 分页查询审批节点（查询条件：所属流程、节点名称）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetNodeList(string flowName, string nodeName, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                RefAsync<int> totalCount = 0;
                var datas = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE, TBL_TEST_FIXTURE_FLOW_INFO>((a, b) => new object[]
                {
                    JoinType.Left, a.CFLOW_ID == b.CID
                })
                    .Where((a, b) => a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(flowName), (a, b) => b.CFLOW_NAME.Contains(flowName))
                    .WhereIF(!string.IsNullOrWhiteSpace(nodeName), (a, b) => a.CNODE_NAME.Contains(nodeName))
                    .OrderBy((a, b) => a.CNODE_SEQ, OrderByType.Asc)
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select((a, b) => new FlowNodeListDto
                    {
                        CID = a.CID,
                        CFLOW_ID = a.CFLOW_ID,
                        CFLOW_NAME = b.CFLOW_NAME,
                        CNODE_SEQ = a.CNODE_SEQ,
                        CNODE_NAME = a.CNODE_NAME,
                        CNODE_TYPE = a.CNODE_TYPE,
                        CNODE_DESC = a.CNODE_DESC,
                        CUSER_MODIFIED = SqlFunc.Subqueryable<TBL_SYS_USER>()
                            .Where(u => u.CUSER_NAME == a.CUSER_MODIFIED)
                            .Select(u => u.CDISPLAY_NAME),
                        CDATETIME_MODIFIED = a.CDATETIME_MODIFIED
                    })
                    .ToOffsetPageAsync(pageIndex, pageSize, totalCount);

                // 填充每条节点的审批角色展示名（角色名实时join角色表）
                var nodeIds = datas.Select(x => x.CID).ToList();
                var links = new List<dynamic>();
                if (nodeIds.Count > 0)
                {
                    var linkRows = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE_ROLE, TBL_TEST_FIXTURE_FLOW_ROLE>((a, b) => new object[]
                    {
                        JoinType.Left, a.CROLE_ID == b.CID
                    })
                        .Where((a, b) => a.CSTATE == "A" && b.CSTATE == "A" && nodeIds.Contains(a.CNODE_ID.Value))
                        .Select((a, b) => new { a.CNODE_ID, b.CROLE_NAME })
                        .ToListAsync();
                    links.AddRange(linkRows);
                }
                foreach (var node in datas)
                {
                    node.CROLE_NAMES = string.Join("、", links.Where(x => x.CNODE_ID == node.CID).Select(x => (string)x.CROLE_NAME));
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
        /// 新增审批节点（同一流程下节点名称、节点顺序均不能重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddNode(TBL_TEST_FIXTURE_FLOW_NODE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (model.CFLOW_ID == null)
                {
                    rst.Success = false;
                    rst.Content = "所属流程不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CNODE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "节点名称不能为空！";
                    return rst;
                }
                var db = DBProvider.MainDB;
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CSTATE == "A" && a.CFLOW_ID == model.CFLOW_ID && a.CNODE_NAME == model.CNODE_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"该流程下节点名称[{model.CNODE_NAME}]已存在！";
                    return rst;
                }
                if (model.CNODE_SEQ != null && await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CSTATE == "A" && a.CFLOW_ID == model.CFLOW_ID && a.CNODE_SEQ == model.CNODE_SEQ).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"该流程下节点顺序[{model.CNODE_SEQ}]已存在！";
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
        /// 修改审批节点（同一流程下节点名称、节点顺序均不能与其他记录重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateNode(TBL_TEST_FIXTURE_FLOW_NODE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                var exists = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CID == model.CID).AnyAsync();
                if (!exists)
                {
                    rst.Success = false;
                    rst.Content = $"ID[{model.CID}]在系统不存在！";
                    return rst;
                }
                if (model.CFLOW_ID == null)
                {
                    rst.Success = false;
                    rst.Content = "所属流程不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CNODE_NAME))
                {
                    rst.Success = false;
                    rst.Content = "节点名称不能为空！";
                    return rst;
                }
                if (await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CFLOW_ID == model.CFLOW_ID && a.CNODE_NAME == model.CNODE_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"该流程下节点名称[{model.CNODE_NAME}]已存在！";
                    return rst;
                }
                if (model.CNODE_SEQ != null && await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CFLOW_ID == model.CFLOW_ID && a.CNODE_SEQ == model.CNODE_SEQ).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"该流程下节点顺序[{model.CNODE_SEQ}]已存在！";
                    return rst;
                }

                var result = await db.Updateable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_NODE
                    {
                        CFLOW_ID = model.CFLOW_ID,
                        CNODE_NAME = model.CNODE_NAME,
                        CNODE_TYPE = model.CNODE_TYPE,
                        CNODE_SEQ = model.CNODE_SEQ,
                        CNODE_DESC = model.CNODE_DESC,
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
        /// 删除审批节点（逻辑删除，同时删除其角色关联）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteNode(TBL_TEST_FIXTURE_FLOW_NODE model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var db = DBProvider.MainDB;
                await db.Ado.BeginTranAsync();
                await db.Updateable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_NODE
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CID == model.CID)
                    .ExecuteCommandAsync();
                await db.Updateable<TBL_TEST_FIXTURE_FLOW_NODE_ROLE>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_NODE_ROLE
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CNODE_ID == model.CID)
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
        /// 查询节点已配置审批角色（配置角色弹窗回显，角色名实时join角色表）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetNodeRoles(long nodeId)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_NODE_ROLE, TBL_TEST_FIXTURE_FLOW_ROLE>((a, b) => new object[]
                {
                    JoinType.Left, a.CROLE_ID == b.CID
                })
                    .Where((a, b) => a.CSTATE == "A" && b.CSTATE == "A" && a.CNODE_ID == nodeId)
                    .OrderBy((a, b) => a.CDATETIME_CREATED)
                    .Select((a, b) => new { roleId = b.CID, roleCode = b.CROLE_CODE, roleName = b.CROLE_NAME })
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
        /// 保存节点审批角色关联（先清后增，存角色主键）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> SaveNodeRoles(SaveNodeRolesDto dto)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (dto.nodeId == null)
                {
                    rst.Success = false;
                    rst.Content = "节点ID不能为空！";
                    return rst;
                }
                var db = DBProvider.MainDB;
                var nodeExists = await db.Queryable<TBL_TEST_FIXTURE_FLOW_NODE>()
                    .Where(a => a.CSTATE == "A" && a.CID == dto.nodeId).AnyAsync();
                if (!nodeExists)
                {
                    rst.Success = false;
                    rst.Content = "审批节点不存在！";
                    return rst;
                }

                await db.Ado.BeginTranAsync();
                await db.Deleteable<TBL_TEST_FIXTURE_FLOW_NODE_ROLE>()
                    .Where(a => a.CNODE_ID == dto.nodeId)
                    .ExecuteCommandAsync();
                var links = (dto.roleIds ?? new List<long>())
                    .Distinct()
                    .Select(roleId => new TBL_TEST_FIXTURE_FLOW_NODE_ROLE
                    {
                        CID = YitIdHelper.NextId(),
                        CDATETIME_CREATED = DateTime.Now,
                        CUSER_CREATED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now,
                        CUSER_MODIFIED = CurrentUserName,
                        CSTATE = "A",
                        CNODE_ID = dto.nodeId,
                        CROLE_ID = roleId
                    }).ToList();
                if (links.Count > 0)
                {
                    await db.Insertable(links).ExecuteCommandAsync();
                }
                await db.Ado.CommitTranAsync();
                rst.Success = true;
                rst.Content = "审批角色关联成功！";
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
