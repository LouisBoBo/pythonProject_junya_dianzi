using CI.Server.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using SqlSugar;

namespace CI.Server.Plugins.SPC
{
    /// <summary>
    /// 检测数据
    /// </summary>
    [Route("api/[controller]/[action]")]
    [ApiExplorerSettings(GroupName = "SPC")]
    public class SpcDataController : BaseRepository<TBL_SPC_DATA>
    {
        public SpcDataController(IUnitOfWork unitOfWork,
           IHttpContextAccessor httpContext,
           IConfiguration configuration, ILoggerFactory loggerFactory) : base(configuration, unitOfWork, httpContext, loggerFactory)
        {
            PluginCode = PluginConsts.PluginCode;
        }

        /// <summary>
        /// 获取检测项目列表
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetCheckItemList(string condition)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_ITEM>()
                    .Where(t => t.CSTATE == "A" && (t.CCODE.Contains(condition) || t.CNAME.Contains(condition)))
                    .ToListAsync();

                rst.Datas = datas;
                rst.TotalRows = datas.Count;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 获取检测数据
        /// </summary>
        [HttpGet]
        public async Task<FunctionResult> GetList(string condition, long? TEST_ITEM_ID, DateTime? START_TIME, DateTime? END_TIME, int start, int length)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                var exp = Expressionable.Create<TBL_SPC_DATA, TBL_SPC_ITEM>();

                if (!string.IsNullOrEmpty(condition))
                {
                    exp.And((a, b) => b.CNAME.Contains(condition));
                }
                if (TEST_ITEM_ID > 0)
                {
                    exp.And((a, b) => a.CTEST_ITEM_ID == TEST_ITEM_ID);
                }
                if (START_TIME != null && END_TIME != null)
                {
                    exp.And((a, b) => SqlFunc.Between(a.CDATETIME_CREATED.Date, START_TIME, END_TIME));
                }

                RefAsync<int> totalNumber = 0;
                var datas = await DBProvider.MainDB
                    .Queryable<TBL_SPC_DATA>()
                    .LeftJoin<TBL_SPC_ITEM>((a, b) => a.CTEST_ITEM_ID == b.CID)
                    .Where(exp.ToExpression())
                    .Select((a, b) => new TBL_SPC_DATA
                    {
                        CID = SqlFunc.GetSelfAndAutoFill(a.CID),
                        CTEST_ITEM_NAME = b.CNAME
                    })
                    .ToOffsetPageAsync(start, length, totalNumber);

                rst.Datas = datas;
                rst.TotalRows = totalNumber;
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 添加检测数据
        /// </summary>
        /// <param name="model">检测数据实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Add(TBL_SPC_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CBATCH_NO))
                {
                    throw new Exception("添加失败，检测批次号不能为空！");
                }
                if (await DBProvider.MainDB.Queryable<TBL_SPC_DATA>().AnyAsync(t => t.CBATCH_NO == model.CBATCH_NO))
                {
                    throw new Exception("添加失败，检测批次号不能重复！");
                }
                rst.TotalRows = await DBProvider.MainDB.Insertable(model).ExecuteCommandAsync();
                rst.Content = "添加检测数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 更新检测数据
        /// </summary>
        /// <param name="model">检测数据实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Update(TBL_SPC_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                if (string.IsNullOrWhiteSpace(model.CBATCH_NO))
                {
                    throw new Exception("更新失败，检测批次号不能为空！");
                }
                if (await DBProvider.MainDB.Queryable<TBL_SPC_DATA>().AnyAsync(t => t.CID != model.CID && t.CBATCH_NO == model.CBATCH_NO))
                {
                    throw new Exception("更新失败，检测批次号不能重复！");
                }
                rst.TotalRows = await DBProvider.MainDB.Updateable(model).ExecuteCommandAsync();
                rst.Content = "更新检测数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }

        /// <summary>
        /// 根据ID删除检测数据
        /// </summary>
        /// <param name="model">检测数据实体</param>
        [HttpPost]
        public override async Task<FunctionResult> Delete(TBL_SPC_DATA model)
        {
            FunctionResult rst = new FunctionResult();
            try
            {
                rst.TotalRows = await DBProvider.MainDB.Deleteable(model).ExecuteCommandAsync();
                rst.Content = "删除检测数据成功！";
            }
            catch (Exception ex)
            {
                rst.Success = false;
                rst.Content = ex.Message;
            }
            return rst;
        }
    }
}
