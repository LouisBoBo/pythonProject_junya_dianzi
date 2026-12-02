using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;
using Yitter.IdGenerator;

namespace CI.Server.Plugins.UD.JYDZ.Controllers
{
    /// <summary>
    /// 测试架-流程管理
    /// </summary>
    [Route("api/jydz/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "JYDZ")]
    public class FlowManageController : BaseRepository<TBL_TEST_FIXTURE_FLOW_INFO>
    {
        public FlowManageController(IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContext,
            IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
        }

        /// <summary>
        /// 分页查询流程列表（查询条件：流程名称）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetFlowList(string flowName, int pageIndex, int pageSize)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                RefAsync<int> totalCount = 0;
                var datas = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO, TBL_SYS_USER>((a, b) => new object[]
                {
                    JoinType.Left, a.CUSER_MODIFIED == b.CUSER_NAME
                })
                    .Where((a, b) => a.CSTATE == "A")
                    .WhereIF(!string.IsNullOrWhiteSpace(flowName), (a, b) => a.CFLOW_NAME.Contains(flowName))
                    .OrderBy((a, b) => a.CDATETIME_MODIFIED, OrderByType.Desc)
                    .Select((a, b) => new TBL_TEST_FIXTURE_FLOW_INFO
                    {
                        CID = a.CID,
                        CFLOW_NAME = a.CFLOW_NAME,
                        CFLOW_PREFIX = a.CFLOW_PREFIX,
                        CFLOW_DESC = a.CFLOW_DESC,
                        CUSER_MODIFIED = SqlFunc.IsNull(b.CDISPLAY_NAME, a.CUSER_MODIFIED),
                        CDATETIME_MODIFIED = a.CDATETIME_MODIFIED
                    })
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
        /// 获取所属流程下拉（供审批节点维护使用）
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetFlowOptions()
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CSTATE == "A")
                    .OrderBy(a => a.CFLOW_NAME)
                    .Select(a => new { cid = a.CID, flowCode = a.CFLOW_PREFIX, flowName = a.CFLOW_NAME })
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
        /// 新增流程（流程名称、前缀均不能重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> AddFlow(TBL_TEST_FIXTURE_FLOW_INFO model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CFLOW_NAME))
                {
                    rst.Success = false;
                    rst.Content = "流程名称不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CFLOW_PREFIX))
                {
                    rst.Success = false;
                    rst.Content = "流程单号前缀不能为空！";
                    return rst;
                }
                if (await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CSTATE == "A" && a.CFLOW_NAME == model.CFLOW_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"流程名称[{model.CFLOW_NAME}]已存在！";
                    return rst;
                }
                if (await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CSTATE == "A" && a.CFLOW_PREFIX == model.CFLOW_PREFIX).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"流程单号前缀[{model.CFLOW_PREFIX}]已存在！";
                    return rst;
                }

                model.CID = YitIdHelper.NextId();
                model.CDATETIME_CREATED = DateTime.Now;
                model.CUSER_CREATED = CurrentUserName;
                model.CDATETIME_MODIFIED = DateTime.Now;
                model.CUSER_MODIFIED = CurrentUserName;
                model.CSTATE = "A";
                var result = await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();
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
        /// 修改流程（流程名称、前缀均不能与其他记录重复）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> UpdateFlow(TBL_TEST_FIXTURE_FLOW_INFO model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var item = await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CID == model.CID).FirstAsync();
                if (item == null)
                {
                    rst.Success = false;
                    rst.Content = $"ID[{model.CID}]在系统不存在！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CFLOW_NAME))
                {
                    rst.Success = false;
                    rst.Content = "流程名称不能为空！";
                    return rst;
                }
                if (string.IsNullOrWhiteSpace(model.CFLOW_PREFIX))
                {
                    rst.Success = false;
                    rst.Content = "流程单号前缀不能为空！";
                    return rst;
                }
                if (await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CFLOW_NAME == model.CFLOW_NAME).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"流程名称[{model.CFLOW_NAME}]已存在！";
                    return rst;
                }
                if (await DBProvider.MainDB.Queryable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .Where(a => a.CSTATE == "A" && a.CID != model.CID && a.CFLOW_PREFIX == model.CFLOW_PREFIX).AnyAsync())
                {
                    rst.Success = false;
                    rst.Content = $"流程单号前缀[{model.CFLOW_PREFIX}]已存在！";
                    return rst;
                }

                item.CFLOW_NAME = model.CFLOW_NAME;
                item.CFLOW_PREFIX = model.CFLOW_PREFIX;
                item.CFLOW_DESC = model.CFLOW_DESC;
                item.CUSER_MODIFIED = CurrentUserName;
                item.CDATETIME_MODIFIED = DateTime.Now;
                var result = await DBProvider.MainDB.Updateable(item).ExecuteCommandAsync();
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
        /// 删除流程（逻辑删除）
        /// </summary>
        [HttpPost]
        public async Task<FunctionResult> DeleteFlow(TBL_TEST_FIXTURE_FLOW_INFO model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var result = await DBProvider.MainDB.Updateable<TBL_TEST_FIXTURE_FLOW_INFO>()
                    .SetColumns(a => new TBL_TEST_FIXTURE_FLOW_INFO
                    {
                        CSTATE = "D",
                        CUSER_MODIFIED = CurrentUserName,
                        CDATETIME_MODIFIED = DateTime.Now
                    })
                    .Where(a => a.CID == model.CID)
                    .ExecuteCommandAsync();
                if (result > 0)
                {
                    rst.Success = true;
                    rst.Content = "删除成功！";
                }
                else
                {
                    rst.Success = false;
                    rst.Content = "删除失败！";
                }
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message.ToString();
            }
            return rst;
        }
    }
}
